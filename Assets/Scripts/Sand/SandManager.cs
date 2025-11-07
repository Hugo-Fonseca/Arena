using UnityEngine;
using UnityEngine.InputSystem;

public class SandManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 50;
    public int height = 30;
    public float updateTime = 0.05f;
    public GameObject cellPrefab;

    private bool[,] grid;
    private GameObject[,] cellObjects;
    private float timer;
    private bool isPaused = false;

    void Start()
    {
        grid = new bool[width, height];
        cellObjects = new GameObject[width, height];

        InputManager.Instance.OnPause += TogglePause;
        InputManager.Instance.OnRestart += RestartSimulation;
        InputManager.Instance.OnClear += ClearSimulation;
        InputManager.Instance.OnToggleCell += SpawnRandomSand; // click izquierdo -> dejar caer

        GenerateGrid();
        UpdateVisuals(); // Inicializar visuales
    }

    void Update()
    {
        if (isPaused) return;

        timer += Time.deltaTime;
        if (timer >= updateTime)
        {
            Step();
            UpdateVisuals();
            timer = 0f;
        }
    }

    void TogglePause()
    {
        isPaused = !isPaused;
        Debug.Log(isPaused ? "Simulación pausada" : "Simulación reanudada");
    }

    void ClearSimulation()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                grid[x, y] = false;

        UpdateVisuals();
    }

    void RestartSimulation()
    {
        ClearSimulation();
        Debug.Log("Simulación reiniciada");
    }

    void GenerateGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject cell = Instantiate(cellPrefab, new Vector3(x, y, 0), Quaternion.identity);
                cell.transform.parent = transform;
                cellObjects[x, y] = cell;
            }
        }
    }

    void SpawnRandomSand() // Dejar caer un grano de arena en una posición aleatoria en la parte superior
    {
        int x = Random.Range(0, width); // Posición aleatoria en X
        int y = height - 1;   // Parte superior

        if (!grid[x, y])
        {
            grid[x, y] = true;
            Debug.Log($"Nuevo grano en {x},{y}");
        }
    }

    void Step()
    {
        // Crear nuevo grid
        bool[,] newGrid = new bool[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (!grid[x, y]) continue;

                int newX = x;
                int newY = y;

                // Movimiento hacia abajo
                if (y > 0 && !grid[x, y - 1])
                {
                    newY = y - 1;
                }
                else
                {
                    bool moved = false; 

                    if (y > 0 && x > 0 && !grid[x - 1, y - 1]) // Intenta moverse en diagonal izquierda
                    {
                        newX = x - 1;
                        newY = y - 1;
                        moved = true;
                    }
                    else if (y > 0 && x < width - 1 && !grid[x + 1, y - 1]) // Intenta moverse en diagonal derecha
                    {
                        newX = x + 1;
                        newY = y - 1;
                        moved = true;
                    }

                    if (!moved) // No se pudo mover
                    {
                        newX = x;
                        newY = y;
                    }
                }

                newGrid[newX, newY] = true;
            }
        }

        grid = newGrid;
    }

    void UpdateVisuals()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var rend = cellObjects[x, y].GetComponent<SpriteRenderer>();
                rend.color = grid[x, y] ? Color.yellow : Color.white;
            }
        }
    }
}
