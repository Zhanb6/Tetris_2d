using UnityEngine;

/// <summary>
/// Adds kinematic physics boundaries to the game board
/// This satisfies the physics requirement for kinematic objects
/// </summary>
public class BoardBoundary : MonoBehaviour
{
    public Board board;
    private Rigidbody2D rb2d;
    private BoxCollider2D[] boundaryColliders;

    private void Awake()
    {
        if (board == null)
        {
            board = GetComponent<Board>();
        }

        // Add kinematic rigidbody to the board
        rb2d = gameObject.AddComponent<Rigidbody2D>();
        rb2d.bodyType = RigidbodyType2D.Kinematic;
        rb2d.simulated = true;

        CreateBoundaryColliders();
    }

    private void CreateBoundaryColliders()
    {
        if (board == null) return;

        RectInt bounds = board.Bounds;
        
        // Create 4 invisible colliders for boundaries (left, right, bottom, top)
        GameObject boundaries = new GameObject("PhysicsBoundaries");
        boundaries.transform.SetParent(transform);
        boundaries.transform.localPosition = Vector3.zero;

        // Left boundary
        CreateWallCollider(boundaries.transform, "LeftWall", 
            new Vector2(bounds.xMin - 0.5f, bounds.center.y), 
            new Vector2(1f, bounds.height));

        // Right boundary
        CreateWallCollider(boundaries.transform, "RightWall", 
            new Vector2(bounds.xMax + 0.5f, bounds.center.y), 
            new Vector2(1f, bounds.height));

        // Bottom boundary
        CreateWallCollider(boundaries.transform, "BottomWall", 
            new Vector2(bounds.center.x, bounds.yMin - 0.5f), 
            new Vector2(bounds.width, 1f));

        // Top boundary (optional, for particle physics)
        CreateWallCollider(boundaries.transform, "TopWall", 
            new Vector2(bounds.center.x, bounds.yMax + 0.5f), 
            new Vector2(bounds.width, 1f));
    }

    private void CreateWallCollider(Transform parent, string name, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(parent);
        wall.transform.localPosition = position;
        wall.layer = LayerMask.NameToLayer("Default");

        // Add kinematic rigidbody
        Rigidbody2D wallRb = wall.AddComponent<Rigidbody2D>();
        wallRb.bodyType = RigidbodyType2D.Kinematic;
        wallRb.simulated = true;

        // Add box collider
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;
        collider.isTrigger = false;
    }
}
