using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class DestructibleTiles : MonoBehaviour
{
    public Tilemap destructibletilemap;
    public Vector3Int cellPosition;
    public Vector3Int cellPosition2;
    public Vector3Int cellPosition3;
    public Vector3Int cellPosition4;
    public Vector3Int cellPosition5;
    public Vector3Int cellPosition6;
    public Vector3Int cellPosition7;
    public Vector3Int cellPosition8;
    public Vector3Int cellPosition9;

    CompositeCollider2D CompositeCollider2D;

    List<Vector3> points = new();    // Start is called before the first frame update
    void Start()
    {

        CompositeCollider2D = GetComponent<CompositeCollider2D>();
        destructibletilemap = GetComponent<Tilemap>();
    }
    private void OnDrawGizmos()
    {
        

    }
    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("CanBreakWall")) return;

        CircleCollider2D circle = collision.collider as CircleCollider2D;
        if (circle != null)
        {

            // World-space center and radius (accounts for offset and scale)
            Vector2 center = circle.bounds.center;
            float radius = circle.bounds.extents.x;

            // Pad by half a cell so a tile counts if any part of it is inside the circle
            Vector3 cellSize = destructibletilemap.cellSize;
            float pad = Mathf.Max(cellSize.x, cellSize.y) * 0.5f;
            float checkRadius = radius + pad;

            Vector3Int min = destructibletilemap.WorldToCell(circle.bounds.min);
            Vector3Int max = destructibletilemap.WorldToCell(circle.bounds.max);

            for (int x = min.x - 1; x <= max.x + 1; x++)
            {
                for (int y = min.y - 1; y <= max.y + 1; y++)
                {
                    Vector3Int cell = new Vector3Int(x, y, 0);
                    if (!destructibletilemap.HasTile(cell)) continue;

                    Vector2 cellCenter = destructibletilemap.GetCellCenterWorld(cell);
                    if (Vector2.Distance(center, cellCenter) <= checkRadius)
                    {
                        destructibletilemap.SetTile(cell, null);
                    }
                }
            }
        }
    }


    //constantly destroy in front of it!!!
}