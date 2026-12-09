using UnityEngine;
using UnityEngine.Events;

public enum EnemyType
{
    None,
    Grunt,
    Sprint,
    Juggernaut,
    Disrupt
}

// enemy script for rewards and death events
public class Enemy : MonoBehaviour
{
    public float baseHealth = 100f; // starting health at round one
    public float healthPerWave = 20f; // health increase gained each round
    public int startWave = 1; // wave when this enemy begins spawning
    public int spReward = 10; // skill points rewarded on kill
    public float healthMultiplier = 1f;
    public EnemyType enemyType = EnemyType.None;
    public UnityEvent onKilled; // event triggered when killed

    public float distanceTravelled = 0f; // distance travelled along path

    private Health health; // reference to health component
    private EnemyFeedback feedback; // hit and death visuals for this enemy
    private Vector3 lastPosition; // previous position to calculate distance travelled

    // setup starting values and listen for death on start
    void Start()
    {
        lastPosition = transform.position;
        health = GetComponent<Health>();

        // every enemy gets hit flash health bar and death burst from its prefab
        feedback = GetComponent<EnemyFeedback>();

        if (health != null)
        {
            health.onDeath.AddListener(OnDeath);
        }
    }

    // update distance travelled along path
    void Update()
    {
        float distanceThisFrame = Vector3.Distance(transform.position, lastPosition);
        distanceTravelled += distanceThisFrame;
        lastPosition = transform.position;
    }

    // reward sp and dispatch kill event when enemy dies
    void OnDeath()
    {
        // stop walking so it stays where it fell while the death burst plays
        EnemyMovement movement = GetComponent<EnemyMovement>();

        if (movement != null)
        {
            movement.enabled = false;
        }

        if (feedback != null)
        {
            feedback.PlayDeath();
        }

        // keep the reward clear of the damage numbers below it
        FloatingText.SpawnWorld(transform.position + Vector3.up * 2.8f, "+" + spReward + " SP", new Color(0.3f, 0.95f, 0.4f), 1.1f);

        if (HUD.instance != null)
        {
            HUD.instance.AddSP(spReward, false);
        }

        if (ReserveBench.instance != null)
        {
            ReserveBench.instance.OnEnemyKilled(spReward);
        }

        if (onKilled != null)
        {
            onKilled.Invoke();
        }
    }
}
