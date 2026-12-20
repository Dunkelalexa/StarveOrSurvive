using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CreatureSpawner creatureSpawner;
    [SerializeField] private FoodSpawner foodSpawner;

    [Header("Round")]
    [Tooltip("How many seconds the creatures must survive.")]
    [SerializeField, Min(1f)] private float roundDuration = 90f;

    [Header("Events")]
    public UnityEvent<float> OnTimeChanged;
    public UnityEvent<int> OnCreatureCountChanged;
    public UnityEvent<int> OnFoodLeftChanged;
    public UnityEvent OnWon;
    public UnityEvent OnLost;

    private float timeLeft;
    private bool playing;

    void Awake()
    {
        if (OnTimeChanged == null)
            OnTimeChanged = new UnityEvent<float>();

        if (OnCreatureCountChanged == null)
            OnCreatureCountChanged = new UnityEvent<int>();

        if (OnFoodLeftChanged == null)
            OnFoodLeftChanged = new UnityEvent<int>();

        if (OnWon == null)
            OnWon = new UnityEvent();

        if (OnLost == null)
            OnLost = new UnityEvent();
    }

    void OnEnable()
    {
        if (creatureSpawner == null || foodSpawner == null)
        {
            Debug.LogError("GameManager: assign the Creature Spawner and Food Spawner in the Inspector.", this);
            enabled = false;
            return;
        }

        Creature.AnySpawned += HandleCreatureCountChanged;
        Creature.AnyDied += HandleCreatureCountChanged;
        foodSpawner.OnFoodSpawned.AddListener(HandleFoodSpawned);
    }

    void OnDisable()
    {
        Creature.AnySpawned -= HandleCreatureCountChanged;
        Creature.AnyDied -= HandleCreatureCountChanged;

        if (foodSpawner == null) return;

        foodSpawner.OnFoodSpawned.RemoveListener(HandleFoodSpawned);
    }

    void Start()
    {
        timeLeft = roundDuration;
        playing = true;

        OnTimeChanged.Invoke(timeLeft);
        OnCreatureCountChanged.Invoke(Creature.All.Count);
        OnFoodLeftChanged.Invoke(foodSpawner.FoodLeft);
    }

    void Update()
    {
        if (!playing)
            return;

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        OnTimeChanged.Invoke(timeLeft);

        if (timeLeft <= 0f)
        {
            EndRound(Creature.All.Count > 0);
        }
    }

    void HandleCreatureCountChanged(Creature _)
    {
        OnCreatureCountChanged.Invoke(Creature.All.Count);

        if (playing && Creature.All.Count == 0 && creatureSpawner.CreaturesLeft == 0)
        {
            EndRound(false);
        }
    }

    void HandleFoodSpawned(Food _) => OnFoodLeftChanged.Invoke(foodSpawner.FoodLeft);

    void EndRound(bool won)
    {
        playing = false;

        if (won)
            OnWon.Invoke();
        else
            OnLost.Invoke();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
