using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public static class CameraUtils
    {
        // =========================================================
        // PUBLIC API
        // =========================================================
        public static bool IsWorldPositionInView(Vector3 worldPos, float viewportMargin = .1f) => IsWorldPositionInView(CameraSystem.MainCamera, worldPos, viewportMargin);

        public static bool IsWorldPositionInView(Camera cam, Vector3 worldPos, float viewportMargin)
        {
            Vector3 vp = cam.WorldToViewportPoint(worldPos);

            return vp.z > 0f &&
                   vp.x >= -viewportMargin && vp.x <= 1f + viewportMargin &&
                   vp.y >= -viewportMargin && vp.y <= 1f + viewportMargin;
        }

        public static bool IsBoundsVisibleInView(Bounds bounds, float worldMargin)
        {
            if (CameraSystem.MainCamera == null) return false;

            bounds.Expand(worldMargin);

            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(CameraSystem.MainCamera);
            return GeometryUtility.TestPlanesAABB(planes, bounds);
        }

        public static bool IsRendererVisible(Renderer renderer)
        {
            if (renderer == null) return false;

            return IsBoundsVisibleInView(renderer.bounds, 0);
        }

        public static bool ReflectDirectionIfOutOfBounds(Camera camera, Vector3 position, ref Vector3 direction, Vector3 plane)
        {
            bool reflected = false;

            Vector3 tl = ScreenToWorld(camera, Vector3.zero, plane);
            Vector3 tr = ScreenToWorld(camera, new Vector3(camera.pixelWidth, 0, 0), plane);
            Vector3 br = ScreenToWorld(camera, new Vector3(camera.pixelWidth, camera.pixelHeight, 0), plane);
            Vector3 bl = ScreenToWorld(camera, new Vector3(0, camera.pixelHeight, 0), plane);

            reflected |= ReflectIfCrossedEdge(position, ref direction, tl, tr);
            reflected |= ReflectIfCrossedEdge(position, ref direction, tr, br);
            reflected |= ReflectIfCrossedEdge(position, ref direction, br, bl);
            reflected |= ReflectIfCrossedEdge(position, ref direction, bl, tl);

            return reflected;
        }

        // =========================================================
        // PRIVATE API
        // =========================================================

        private static Vector3 ScreenToWorld(Camera camera, Vector3 screen, Vector3 plane)
        {
            Ray ray = camera.ScreenPointToRay(screen);

            Plane groundPlane = new(Vector3.up, plane);
            if (groundPlane.Raycast(ray, out float distance))
            {
                return ray.GetPoint(distance);
            }

            return Vector3.zero;
        }

        private static bool ReflectIfCrossedEdge(Vector3 position, ref Vector3 direction, Vector3 start, Vector3 end)
        {
            Vector3 edge = end - start;
            Vector3 normal = new Vector3(-edge.z, 0, edge.x).normalized;

            Vector3 toPoint = position - start;

            if (Vector3.Dot(toPoint, normal) < 0)
            {
                direction = Vector3.Reflect(direction, normal);
                direction.y = 0;
                direction.Normalize();
                return true;
            }

            return false;
        }
    }
}
