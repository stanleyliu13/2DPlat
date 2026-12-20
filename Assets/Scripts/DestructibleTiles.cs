using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

    TileBase[,] uniGrid;


    List<Vector3> points = new();    // Start is called before the first frame update
    void Start()
    {

        CompositeCollider2D = GetComponent<CompositeCollider2D>();
        destructibletilemap = GetComponent<Tilemap>();



        destructibletilemap.CompressBounds();

        //uniGrid = Get2DTileArray();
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

            Vector2 center = circle.bounds.center;
            float radius = circle.bounds.extents.x;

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




        /*
        bool groundedPixelChecker(bool[,] visited, int row, int col)
        {

            if(row < 0 || col < 0 || row >= visited.GetLength(0) || col >= visited.GetLength(1))  return false;
            if (visited[row,col]) return false;

            visited[row,col] = true;


            Vector3Int cell = new Vector3Int(destructibletilemap.cellBounds.xMin + row, destructibletilemap.cellBounds.yMin + col, 0);



            if (uniGrid[row, col] == null)
            {
                return false;
            }

            if (destructibletilemap.GetCellCenterWorld(cell).y < 0) return true;



            if (groundedPixelChecker(visited, row + 1, col)) return true;
            if (groundedPixelChecker(visited, row - 1, col)) return true;
            if (groundedPixelChecker(visited, row, col + 1)) return true;
            if (groundedPixelChecker(visited, row, col - 1)) return true;



            return false;
        }

        public TileBase[,] Get2DTileArray()
        {

                BoundsInt bounds = destructibletilemap.cellBounds;
                TileBase[] allTiles = destructibletilemap.GetTilesBlock(bounds);
                TileBase[,] grid = new TileBase[bounds.size.x, bounds.size.y];

                for (int x = 0; x < bounds.size.x; x++)
                {
                    for (int y = 0; y < bounds.size.y; y++)
                    {
                        grid[x, y] = allTiles[x + y * bounds.size.x];
                    }
                }

                return grid;
            }


        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("CanBreakWall")) return;

            CircleCollider2D circle = collision.collider as CircleCollider2D;




            if (circle != null)
            {

                Vector2 center = circle.bounds.center;
                float radius = circle.bounds.extents.x;

                Vector3 cellSize = destructibletilemap.cellSize;
                float pad = Mathf.Max(cellSize.x, cellSize.y) * 0.5f;
                float checkRadius = radius + pad;

                Vector3Int min = destructibletilemap.WorldToCell(circle.bounds.min);
                Vector3Int max = destructibletilemap.WorldToCell(circle.bounds.max);







                List<int[,]> destroyedDexes = new List<int[,]>();


                for (int x = min.x - 1; x <= max.x + 1; x++)
                {
                    for (int y = min.y - 1; y <= max.y + 1; y++)
                    {

                        Vector3Int cell = new Vector3Int(x, y, 0);
                        if (!destructibletilemap.HasTile(cell)) continue;


                        Vector2 cellCenter = destructibletilemap.GetCellCenterWorld(cell);
                        if (Vector2.Distance(center, cellCenter) <= checkRadius)
                        {


                            int[,] rc = new int[1, 2];

                            rc[0, 0] = x;
                            rc[0, 1] = y;
                            destroyedDexes.Add(rc);


                            destructibletilemap.SetTile(cell, null);
                        }
                    }
                }



                uniGrid = Get2DTileArray();



                for (int i = 0; i < destroyedDexes.Count; i++)
                {

                    int n = destroyedDexes[i][0, 0] - destructibletilemap.cellBounds.xMin;
                    int m = destroyedDexes[i][0, 1] - destructibletilemap.cellBounds.yMin;



                    if (uniGrid[n, m + 1] != null)
                    {
                        bool[,] visitedArr = new bool[uniGrid.GetLength(0), uniGrid.GetLength(1)];

                        if (!groundedPixelChecker(visitedArr, n, m + 1))
                        {
                            for (int j = 0; j < visitedArr.GetLength(0); j++)
                            {
                                for (int k = 0; k < visitedArr.GetLength(1); k++)
                                {
                                    if (visitedArr[j, k] == true)
                                    {
                                        if (visitedArr[j, k])
                                        {
                                            Vector3Int cell = new Vector3Int(destructibletilemap.cellBounds.xMin + j, destructibletilemap.cellBounds.yMin + k, 0);
                                            destructibletilemap.SetTile(cell, null);

                                            uniGrid[j, k] = null;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (uniGrid[n, m - 1] != null)
                    {
                        bool[,] visitedArr = new bool[uniGrid.GetLength(0), uniGrid.GetLength(1)];

                        if (!groundedPixelChecker(visitedArr, n, m - 1))
                        {
                            for (int j = 0; j < visitedArr.GetLength(0); j++)
                            {
                                for (int k = 0; k < visitedArr.GetLength(1); k++)
                                {
                                    if (visitedArr[j, k] == true)
                                    {
                                        if (visitedArr[j, k])
                                        {
                                            Vector3Int cell = new Vector3Int(destructibletilemap.cellBounds.xMin + j, destructibletilemap.cellBounds.yMin + k, 0);
                                            destructibletilemap.SetTile(cell, null);

                                            uniGrid[j, k] = null;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (uniGrid[n + 1, m] != null)
                    {
                        bool[,] visitedArr = new bool[uniGrid.GetLength(0), uniGrid.GetLength(1)];

                        if (!groundedPixelChecker(visitedArr, n + 1, m))
                        {
                            for (int j = 0; j < visitedArr.GetLength(0); j++)
                            {
                                for (int k = 0; k < visitedArr.GetLength(1); k++)
                                {
                                    if (visitedArr[j, k] == true)
                                    {
                                        if (visitedArr[j, k])
                                        {
                                            Vector3Int cell = new Vector3Int(destructibletilemap.cellBounds.xMin + j, destructibletilemap.cellBounds.yMin + k, 0);
                                            destructibletilemap.SetTile(cell, null);

                                            uniGrid[j, k] = null;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (uniGrid[n - 1, m] != null)
                    {
                        bool[,] visitedArr = new bool[uniGrid.GetLength(0), uniGrid.GetLength(1)];

                        if (!groundedPixelChecker(visitedArr, n - 1, m))
                        {
                            for (int j = 0; j < visitedArr.GetLength(0); j++)
                            {
                                for (int k = 0; k < visitedArr.GetLength(1); k++)
                                {
                                    if (visitedArr[j, k] == true)
                                    {
                                        if (visitedArr[j, k])
                                        {
                                            Vector3Int cell = new Vector3Int(destructibletilemap.cellBounds.xMin + j, destructibletilemap.cellBounds.yMin + k, 0);
                                            destructibletilemap.SetTile(cell, null);

                                            uniGrid[j, k] = null;
                                        }
                                    }
                                }
                            }
                        }
                    }



                }

            }





        }

        */
    }




