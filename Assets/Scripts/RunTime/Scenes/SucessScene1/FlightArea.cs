using UnityEngine;

public class FlightArea
{
    public Vector3 Center { get; private set; }
    public float Width { get; private set; }
    public float Depth { get; private set; }
    public float Height { get; private set; }
    public float TargetEdgeMargin { get; private set; }
    public float BoundaryDistance { get; private set; }

    public void Set(Vector3 center, float width, float depth, float height, float targetEdgeMargin, float boundaryDistance)
    {
        Center = center;
        Width = Mathf.Max(width, 0.01f);
        Depth = Mathf.Max(depth, 0.01f);
        Height = height;
        TargetEdgeMargin = Mathf.Max(targetEdgeMargin, 0f);
        BoundaryDistance = Mathf.Max(boundaryDistance, 0f);
    }

    public Vector3 GetCorner(int index)
    {
        float halfWidth = Width * 0.5f;
        float halfDepth = Depth * 0.5f;
        float x = (index == 1 || index == 2) ? halfWidth : -halfWidth;
        float z = (index == 2 || index == 3) ? halfDepth : -halfDepth;
        return new Vector3(Center.x + x, Height, Center.z + z);
    }

    public Vector3 GetRandomTarget()
    {
        float halfWidth = Width * 0.5f;
        float halfDepth = Depth * 0.5f;
        float insetX = Mathf.Min(TargetEdgeMargin, halfWidth * 0.9f);
        float insetZ = Mathf.Min(TargetEdgeMargin, halfDepth * 0.9f);
        float x = Random.Range(Center.x - halfWidth + insetX, Center.x + halfWidth - insetX);
        float z = Random.Range(Center.z - halfDepth + insetZ, Center.z + halfDepth - insetZ);
        return new Vector3(x, Height, z);
    }

    public bool IsOutside(Vector3 worldPosition)
    {
        float halfWidth = Width * 0.5f;
        float halfDepth = Depth * 0.5f;
        return worldPosition.x < Center.x - halfWidth
            || worldPosition.x > Center.x + halfWidth
            || worldPosition.z < Center.z - halfDepth
            || worldPosition.z > Center.z + halfDepth;
    }

    public Vector3 ClampPosition(Vector3 worldPosition)
    {
        float halfWidth = Width * 0.5f;
        float halfDepth = Depth * 0.5f;
        worldPosition.x = Mathf.Clamp(worldPosition.x, Center.x - halfWidth, Center.x + halfWidth);
        worldPosition.y = Height;
        worldPosition.z = Mathf.Clamp(worldPosition.z, Center.z - halfDepth, Center.z + halfDepth);
        return worldPosition;
    }

    public bool IsNearBoundary(Vector3 worldPosition)
    {
        float halfWidth = Width * 0.5f;
        float halfDepth = Depth * 0.5f;
        float minX = Center.x - halfWidth + BoundaryDistance;
        float maxX = Center.x + halfWidth - BoundaryDistance;
        float minZ = Center.z - halfDepth + BoundaryDistance;
        float maxZ = Center.z + halfDepth - BoundaryDistance;
        return worldPosition.x <= minX || worldPosition.x >= maxX || worldPosition.z <= minZ || worldPosition.z >= maxZ;
    }
}
