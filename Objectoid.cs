using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Drawing;

namespace ConsoleApp3_1
{
    // Reprezinta un cub 3D colorat care poate cadea sub actiunea gravitatiei
    class Objectoid
    {
        private static readonly Random colorRandomizer = new Random();
        private const float GRAVITY_ACCELERATION = -30f;

        public bool IsVisible { get; private set; }
        public Color Color { get; private set; }
        public Vector3 Position { get; private set; }
        public float Size { get; private set; }

        private float verticalVelocity;
        private bool isGrounded;
        private readonly float groundLevel;

        // Constructor cu toate parametrii
        public Objectoid(Vector3 position, float size, Color color)
        {
            Position = position;
            Size = size;
            Color = color;
            IsVisible = true;
            verticalVelocity = 0f;
            isGrounded = false;
            groundLevel = size / 2f;
        }

        // Constructor cu culoare aleatoare
        public Objectoid(Vector3 position, float size)
            : this(position, size, GenerateRandomColor()) { }

        // Constructor implicit
        public Objectoid() 
            : this(new Vector3(0f, 50f, 0f), 6f) { }

        // Genereaza o culoare aleatoare
        private static Color GenerateRandomColor()
        {
            return Color.FromArgb(
                colorRandomizer.Next(256), 
                colorRandomizer.Next(256), 
                colorRandomizer.Next(256));
        }

        // Schimba vizibilitatea cubului
        public void ToggleVisibility() => IsVisible = !IsVisible;
        public void Hide() => IsVisible = false;
        public void Show() => IsVisible = true;

        // Actualizeaza pozitia cubului aplicand gravitatia
        // Daca gravityEnabled este false, cubul ramane pe loc
        public void Update(float deltaTime, bool gravityEnabled)
        {
            if (!gravityEnabled || isGrounded) 
                return;

            verticalVelocity += GRAVITY_ACCELERATION * deltaTime;
            var newPosition = Position;
            newPosition.Y += verticalVelocity * deltaTime;

            if (newPosition.Y <= groundLevel)
            {
                newPosition.Y = groundLevel;
                verticalVelocity = 0f;
                isGrounded = true;
            }

            Position = newPosition;
        }

        // Deseneaza cubul in pozitia curenta
        public void Draw()
        {
            if (!IsVisible) 
                return;

            GL.PushMatrix();
            GL.Translate(Position);
            GL.Color3(Color);

            var halfSize = Size / 2f;
            DrawCubeFaces(halfSize);

            GL.PopMatrix();
        }

        // Deseneaza toate fetele cubului
        private static void DrawCubeFaces(float halfSize)
        {
            GL.Begin(PrimitiveType.Quads);

            // Structura optimizata pentru fetele cubului
            var vertices = new[]
            {
                // Fata superioara
                (new Vector3(-halfSize, +halfSize, -halfSize), new Vector3(0f, 1f, 0f)),
                (new Vector3(+halfSize, +halfSize, -halfSize), new Vector3(0f, 1f, 0f)),
                (new Vector3(+halfSize, +halfSize, +halfSize), new Vector3(0f, 1f, 0f)),
                (new Vector3(-halfSize, +halfSize, +halfSize), new Vector3(0f, 1f, 0f)),
                
                // Fata inferioara
                (new Vector3(-halfSize, -halfSize, +halfSize), new Vector3(0f, -1f, 0f)),
                (new Vector3(+halfSize, -halfSize, +halfSize), new Vector3(0f, -1f, 0f)),
                (new Vector3(+halfSize, -halfSize, -halfSize), new Vector3(0f, -1f, 0f)),
                (new Vector3(-halfSize, -halfSize, -halfSize), new Vector3(0f, -1f, 0f)),
                
                // Fata frontala
                (new Vector3(-halfSize, -halfSize, +halfSize), new Vector3(0f, 0f, 1f)),
                (new Vector3(-halfSize, +halfSize, +halfSize), new Vector3(0f, 0f, 1f)),
                (new Vector3(+halfSize, +halfSize, +halfSize), new Vector3(0f, 0f, 1f)),
                (new Vector3(+halfSize, -halfSize, +halfSize), new Vector3(0f, 0f, 1f)),
                
                // Fata posterioara
                (new Vector3(+halfSize, -halfSize, -halfSize), new Vector3(0f, 0f, -1f)),
                (new Vector3(+halfSize, +halfSize, -halfSize), new Vector3(0f, 0f, -1f)),
                (new Vector3(-halfSize, +halfSize, -halfSize), new Vector3(0f, 0f, -1f)),
                (new Vector3(-halfSize, -halfSize, -halfSize), new Vector3(0f, 0f, -1f)),
                
                // Fata stanga
                (new Vector3(-halfSize, -halfSize, -halfSize), new Vector3(-1f, 0f, 0f)),
                (new Vector3(-halfSize, +halfSize, -halfSize), new Vector3(-1f, 0f, 0f)),
                (new Vector3(-halfSize, +halfSize, +halfSize), new Vector3(-1f, 0f, 0f)),
                (new Vector3(-halfSize, -halfSize, +halfSize), new Vector3(-1f, 0f, 0f)),
                
                // Fata dreapta
                (new Vector3(+halfSize, -halfSize, +halfSize), new Vector3(1f, 0f, 0f)),
                (new Vector3(+halfSize, +halfSize, +halfSize), new Vector3(1f, 0f, 0f)),
                (new Vector3(+halfSize, +halfSize, -halfSize), new Vector3(1f, 0f, 0f)),
                (new Vector3(+halfSize, -halfSize, -halfSize), new Vector3(1f, 0f, 0f))
            };

            foreach (var (vertex, normal) in vertices)
            {
                GL.Normal3(normal);
                GL.Vertex3(vertex);
            }

            GL.End();
        }
    }
}
