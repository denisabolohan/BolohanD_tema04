using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace ConsoleApp3_1
{
    // Clasa care gestioneaza camera 3D in proiectie izometrica
    class Camera3DIsometric
    {
        private const float MOVEMENT_SPEED = 1f;

        public Vector3 Eye { get; private set; }
        public Vector3 Target { get; private set; }
        public Vector3 UpVector { get; private set; }

        // Constructor cu pozitii implicite
        public Camera3DIsometric()
        {
            Eye = new Vector3(200, 175, 25);
            Target = new Vector3(0, 25, 0);
            UpVector = Vector3.UnitY;
        }

        // Constructor cu parametri personalizati
        public Camera3DIsometric(Vector3 eye, Vector3 target, Vector3 up)
        {
            Eye = eye;
            Target = target;
            UpVector = up;
        }

        // Configureaza camera in OpenGL
        public void SetCamera()
        {
            var viewMatrix = Matrix4.LookAt(Eye, Target, UpVector);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref viewMatrix);
        }

        // Muta camera cu un offset dat
        private void MoveCamera(Vector3 offset)
        {
            Eye += offset;
            Target += offset;
            SetCamera();
        }

        // Muta camera la dreapta
        public void MoveRight() => MoveCamera(new Vector3(0, 0, -MOVEMENT_SPEED));
        
        // Muta camera la stanga
        public void MoveLeft() => MoveCamera(new Vector3(0, 0, MOVEMENT_SPEED));
        
        // Muta camera inainte
        public void MoveForward() => MoveCamera(new Vector3(-MOVEMENT_SPEED, 0, 0));
        
        // Muta camera inapoi
        public void MoveBackward() => MoveCamera(new Vector3(MOVEMENT_SPEED, 0, 0));
        
        // Muta camera in sus
        public void MoveUp() => MoveCamera(new Vector3(0, MOVEMENT_SPEED, 0));
        
        // Muta camera in jos
        public void MoveDown() => MoveCamera(new Vector3(0, -MOVEMENT_SPEED, 0));
    }
}
