using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameManager>();
                if (instance == null)
                    instance = new GameObject(nameof(GameManager)).AddComponent<GameManager>();
            }
            return instance;
        }
    }

    [SerializeField]
    private float fallHeight = -10f;

    // 씬을 넘어 유지되는 게임 전체 데이터
    public int DeathCount { get; private set; }
    public float PlayTime { get; private set; }

    // 현재 씬 데이터 (씬이 로드될 때마다 다시 찾음)
    private Player player;
    private Rigidbody playerRigid;
    private Vector3 spawnPosition;
    private bool isLoading = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        if (player == null) return;

        PlayTime += Time.deltaTime;

        if (player.transform.position.y < fallHeight)
        {
            DeathCount++;
            Respawn();
        }
    }

    public void CompleteLevel()
    {
        if (isLoading) return;
        isLoading = true;

        int nextIndex = (SceneManager.GetActiveScene().buildIndex + 1) % SceneManager.sceneCountInBuildSettings;
        SceneManager.LoadSceneAsync(nextIndex);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLoading = false;

        player = FindFirstObjectByType<Player>();
        if (player == null) return;
        playerRigid = player.GetComponent<Rigidbody>();

        SpawnPoint spawnPoint = FindFirstObjectByType<SpawnPoint>();
        spawnPosition = spawnPoint != null ? spawnPoint.transform.position : player.transform.position;
        Respawn();
    }

    private void Respawn()
    {
        playerRigid.linearVelocity = Vector3.zero;
        playerRigid.angularVelocity = Vector3.zero;
        playerRigid.position = spawnPosition;
        player.transform.position = spawnPosition;
    }
}
