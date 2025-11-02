using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace ConsoleApp3_1
{
    // Clasa care deseneaza sistemul de coordonate XYZ
    class Axes
    {
        private const int AXIS_LENGTH = 75;
        private const float LINE_WIDTH = 1.0f;

        private static readonly Color X_AXIS_COLOR = Color.Red;
        private static readonly Color Y_AXIS_COLOR = Color.ForestGreen;
        private static readonly Color Z_AXIS_COLOR = Color.RoyalBlue;

        public bool IsVisible { get; private set; }

        // Constructor care initializeaza axele ca vizibile
        public Axes()
        {
            IsVisible = true;
        }

        // Face axele vizibile
        public void Show() => IsVisible = true;
        
        // Face axele invizibile
        public void Hide() => IsVisible = false;
        
        // Schimba vizibilitatea axelor
        public void ToggleVisibility() => IsVisible = !IsVisible;

        // Deseneaza sistemul de axe XYZ
        public void Draw()
        {
            if (!IsVisible) 
                return;

            GL.LineWidth(LINE_WIDTH);
            GL.Begin(PrimitiveType.Lines);

            DrawAxis(X_AXIS_COLOR, new Vector3(AXIS_LENGTH, 0, 0)); // Axa X
            DrawAxis(Y_AXIS_COLOR, new Vector3(0, AXIS_LENGTH, 0)); // Axa Y
            DrawAxis(Z_AXIS_COLOR, new Vector3(0, 0, AXIS_LENGTH)); // Axa Z

            GL.End();
        }

        // Deseneaza o axa de la origine la punctul dat
        private static void DrawAxis(Color color, Vector3 endPoint)
        {
            GL.Color3(color);
            GL.Vertex3(Vector3.Zero);
            GL.Vertex3(endPoint);
        }
    }
}
