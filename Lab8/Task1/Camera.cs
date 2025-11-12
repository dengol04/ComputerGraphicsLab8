using System;

namespace PlatonicSolids
{
    public class Camera
    {
        public Vector3 Position { get; set; }
        public Vector3 Target { get; set; }
        public Vector3 Up { get; set; } = new Vector3(0, 1, 0);
        public double FocalLength { get; set; } = 5.0;

        public Camera(Vector3 position, Vector3 target)
        {
            Position = position;
            Target = target;
        }

        //Преобразует точку в систему координат камеры
        public (double cx, double cy, double cz) WorldToCamera(Vector3 world)
        {
            Vector3 forward = Vector3.Subtract(Target, Position).Normalize();
            Vector3 right = Vector3.Cross(forward, Up).Normalize();
            Vector3 trueUp = Vector3.Cross(right, forward);

            Vector3 relative = Vector3.Subtract(world, Position);

            double cx = Vector3.Dot(relative, right);
            double cy = Vector3.Dot(relative, trueUp);
            double cz = Vector3.Dot(relative, forward);

            return (cx, cy, cz);
        }

        public (float x, float y, bool behind) ProjectPerspective(Vector3 world, int screenWidth, int screenHeight, double scale)
        {
            var (cx, cy, cz) = WorldToCamera(world);

            if (cz <= 1e-6) 
                return (0, 0, true);

            double f = FocalLength / cz;
            double sx = cx * f * scale + screenWidth / 2.0;
            double sy = -cy * f * scale + screenHeight / 2.0;
            return ((float)sx, (float)sy, false);
        }

        public (float x, float y, bool behind) ProjectOrthographic(Vector3 world, int screenWidth, int screenHeight, double scale)
        {
            var (cx, cy, cz) = WorldToCamera(world);
            if (cz <= 1e-6) return (0, 0, true);

            double sx = cx * scale + screenWidth / 2.0;
            double sy = -cy * scale + screenHeight / 2.0;
            return ((float)sx, (float)sy, false);
        }
    }
}
