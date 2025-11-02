using OpenTK.Graphics;
using OpenTK.Input;
using OpenTK;
using System;
using System.Collections.Generic;
using System.Drawing;
using OpenTK.Graphics.OpenGL;

namespace ConsoleApp3_1
{
    // Fereastra principala a aplicatiei 3D
    // Gestioneaza randarea, input-ul de la utilizator si logica aplicatiei
    class Window3D : GameWindow
    {
        private const int DEFAULT_WIDTH = 1280;
        private const int DEFAULT_HEIGHT = 768;
        private const int COLOR_DEPTH = 32;
        private const int DEPTH_BITS = 24;
        private const int STENCIL_BITS = 0;
        private const int ANTIALIAS_SAMPLES = 8;
        private const float FIELD_OF_VIEW = MathHelper.PiOver4;
        private const float NEAR_PLANE = 1f;
        private const float FAR_PLANE = 512f;

        private static readonly Color DEFAULT_BACKGROUND_COLOR = Color.FromArgb(49, 50, 51);
        private const int MIN_CUBE_HEIGHT = 20;
        private const int MAX_CUBE_HEIGHT = 100;

        private KeyboardState previousKeyboardState;
        private MouseState previousMouseState;

        private readonly Randomizer randomizer;
        private readonly Axes axes;
        private readonly Grid grid;
        private readonly Camera3DIsometric camera;
        private readonly List<Objectoid> sceneObjects;

        public bool GravityEnabled { get; private set; } = true;

        // Constructor care initializeaza fereastra si componentele
        public Window3D() 
            : base(DEFAULT_WIDTH, DEFAULT_HEIGHT, 
                  new GraphicsMode(COLOR_DEPTH, DEPTH_BITS, STENCIL_BITS, ANTIALIAS_SAMPLES))
        {
            VSync = VSyncMode.On;

            randomizer = new Randomizer();
            axes = new Axes();
            grid = new Grid();
            camera = new Camera3DIsometric();
            sceneObjects = new List<Objectoid>();

            DisplayHelpMenu();
        }

        // Se apeleaza la incarcarea ferestrei
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeOpenGLSettings();
        }

        // Configureaza setarile OpenGL pentru randare 3D
        private void InitializeOpenGLSettings()
        {
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest);
        }

        // Se apeleaza cand se redimensioneaza fereastra
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateViewport();
            UpdateProjectionMatrix();
            camera.SetCamera();
        }

        // Actualizeaza viewport-ul si culoarea de fundal
        private void UpdateViewport()
        {
            GL.ClearColor(DEFAULT_BACKGROUND_COLOR);
            GL.Viewport(0, 0, Width, Height);
        }

        // Actualizeaza matricea de proiectie pentru perspectiva 3D
        private void UpdateProjectionMatrix()
        {
            var aspectRatio = (float)Width / Height;
            var projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(
                FIELD_OF_VIEW, aspectRatio, NEAR_PLANE, FAR_PLANE);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projectionMatrix);
        }

        // Se apeleaza la fiecare frame pentru logica aplicatiei
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            var currentKeyboard = Keyboard.GetState();
            var currentMouse = Mouse.GetState();

            ProcessMenuCommands(currentKeyboard);
            ProcessMouseInput(currentMouse);
            ProcessCameraMovement(currentKeyboard);
            UpdatePhysics(e.Time);

            previousKeyboardState = currentKeyboard;
            previousMouseState = currentMouse;
        }

        // Proceseaza comenzile de la tastatura
        private void ProcessMenuCommands(KeyboardState keyboard)
        {
            if (keyboard[Key.Escape]) 
                Exit();

            if (WasKeyJustPressed(keyboard, Key.H)) 
                DisplayHelpMenu();

            if (WasKeyJustPressed(keyboard, Key.R)) 
                ResetScene();

            if (WasKeyJustPressed(keyboard, Key.K)) 
                axes.ToggleVisibility();

            if (WasKeyJustPressed(keyboard, Key.B)) 
                ChangeBackgroundColor();

            if (WasKeyJustPressed(keyboard, Key.V)) 
                grid.ToggleVisibility();

            if (WasKeyJustPressed(keyboard, Key.G)) 
                ToggleGravity();
        }

        // Proceseaza input-ul de la mouse
        private void ProcessMouseInput(MouseState mouse)
        {
            if (IsLeftButtonClicked(mouse)) 
                AddRandomCube();

            if (IsRightButtonClicked(mouse)) 
                ClearAllObjects();
        }

        // Proceseaza miscarea camerei cu WASD si QE
        private void ProcessCameraMovement(KeyboardState keyboard)
        {
            if (keyboard[Key.W]) camera.MoveForward();
            if (keyboard[Key.S]) camera.MoveBackward();
            if (keyboard[Key.A]) camera.MoveLeft();
            if (keyboard[Key.D]) camera.MoveRight();
            if (keyboard[Key.Q]) camera.MoveUp();
            if (keyboard[Key.E]) camera.MoveDown();
        }

        // Actualizeaza fizica tuturor cuburilor din scena
        private void UpdatePhysics(double deltaTime)
        {
            var deltaTimeFloat = (float)deltaTime;
            foreach (var obj in sceneObjects)
            {
                obj.Update(deltaTimeFloat, GravityEnabled);
            }
        }

        // Verifica daca o tasta a fost apasata la acest frame
        private bool WasKeyJustPressed(KeyboardState current, Key key)
        {
            return current[key] && !previousKeyboardState[key];
        }

        // Verifica daca butonul stang al mouse-ului a fost apasat
        private bool IsLeftButtonClicked(MouseState current)
        {
            return current.LeftButton == ButtonState.Pressed && 
                   previousMouseState.LeftButton == ButtonState.Released;
        }

        // Verifica daca butonul drept al mouse-ului a fost apasat
        private bool IsRightButtonClicked(MouseState current)
        {
            return current.RightButton == ButtonState.Pressed && 
                   previousMouseState.RightButton == ButtonState.Released;
        }

        // Se apeleaza la fiecare frame pentru randarea scenei
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            RenderScene();

            SwapBuffers();
        }

        // Randarea tuturor elementelor din scena
        private void RenderScene()
        {
            grid.Draw();
            axes.Draw();
            
            foreach (var obj in sceneObjects)
            {
                obj.Draw();
            }
        }

        // Afiseaza meniul de ajutor in consola
        private void DisplayHelpMenu()
        {
            Console.WriteLine();
            Console.WriteLine("           MENIU");
            Console.WriteLine(" (H) - meniu");
            Console.WriteLine(" (ESC) - parasire aplicatie");
            Console.WriteLine(" (K) - schimbare vizibilitate sistem de axe");
            Console.WriteLine(" (R) - reseteaza scena la valori implicite");
            Console.WriteLine(" (B) - schimbare culoare de fundal");
            Console.WriteLine(" (V) - schimbare vizibilitate grid");
            Console.WriteLine(" (W, A, S, D, Q, E) - deplasare camera (izometric)");
            Console.WriteLine(" (G) - manipuleaza gravitatia");
            Console.WriteLine(" (Mouse clic stanga) - genereaza un nou obiect la o inaltime aleatoare");
            Console.WriteLine(" (Mouse clic dreapta) - curata lista de obiecte");
        }

        // Reseteaza scena la valorile implicite
        private void ResetScene()
        {
            GL.ClearColor(DEFAULT_BACKGROUND_COLOR);
            axes.Show();
            grid.Show();
            sceneObjects.Clear();
        }

        // Schimba culoarea de fundal la o culoare aleatoare
        private void ChangeBackgroundColor()
        {
            GL.ClearColor(randomizer.RandomColor());
        }

        // Activeaza sau dezactiveaza gravitatia
        private void ToggleGravity()
        {
            GravityEnabled = !GravityEnabled;
        }

        // Adauga un cub la o pozitie aleatoare cu inaltime aleatoare
        private void AddRandomCube()
        {
            var position = randomizer.Random3DPoint();
            position.Y = randomizer.RandomInt(MIN_CUBE_HEIGHT, MAX_CUBE_HEIGHT);
            sceneObjects.Add(new Objectoid(position, 6f));
        }

        // Sterge toate cuburile din scena
        private void ClearAllObjects()
        {
            sceneObjects.Clear();
        }
    }
}
