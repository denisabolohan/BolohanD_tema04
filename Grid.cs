using OpenTK.Graphics.OpenGL;
using System.Drawing;
using OpenTK;

namespace ConsoleApp3_1
{
    // Clasa care deseneaza un grid in planul XZ pentru referinta spatiala
    class Grid
    {
        private static readonly Color GRID_COLOR = Color.WhiteSmoke;
        private const int GRID_STEP = 10;
        private const int GRID_UNITS = 50;
        private const int GRID_BOUNDARY = GRID_STEP * GRID_UNITS;
        private const float MICRO_OFFSET = 1f; // Evita suprapunerea cu axele

        public bool IsVisible { get; private set; }

        // Constructor care initializeaza grid-ul ca vizibil
        public Grid()
        {
            IsVisible = true;
        }

        // Face grid-ul vizibil
        public void Show() => IsVisible = true;
        
        // Face grid-ul invizibil
        public void Hide() => IsVisible = false;
        
        // Schimba vizibilitatea grid-ului
        public void ToggleVisibility() => IsVisible = !IsVisible;

        // Deseneaza grid-ul in planul XZ
        public void Draw()
        {
            if (!IsVisible) 
                return;

            GL.Begin(PrimitiveType.Lines);
            GL.Color3(GRID_COLOR);

            // Linii paralele cu axa Oz
            for (int x = -GRID_BOUNDARY; x <= GRID_BOUNDARY; x += GRID_STEP)
            {
                GL.Vertex3(x + MICRO_OFFSET, 0, GRID_BOUNDARY);
                GL.Vertex3(x + MICRO_OFFSET, 0, -GRID_BOUNDARY);
            }

            // Linii paralele cu axa Ox
            for (int z = -GRID_BOUNDARY; z <= GRID_BOUNDARY; z += GRID_STEP)
            {
                GL.Vertex3(GRID_BOUNDARY, 0, z + MICRO_OFFSET);
                GL.Vertex3(-GRID_BOUNDARY, 0, z + MICRO_OFFSET);
            }

            GL.End();
        }
    }
}
