using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Grid grid;
    public int pathNumber = 0;
    private Vector2Int[] path;
    private int nextGridNumber;
    public float speed = 2f;
    public int fortressDamage = 8; // sp damage dealt to fortress on breach
    private float pauseTimer = 0f; // how long the enemy is stuck for, 0 means it can move
    public float throwCooldown = 3f; // after being thrown it cant be thrown again for this long
    private float throwCooldownTimer = 0f; // time left before it can be thrown again

    public float throwDuration = 0.5f; // how long the enemy is in the air when thrown
    private float currentThrowDuration; // duration for this throw, without changing the base setting
    public float throwHeight = 2f; // how high it goes at the top of the arc
    private bool isThrown = false; // true while its flying through the air
    private float throwTimer = 0f; // how far through the throw it is
    private Vector3 throwStart; // where the throw started from
    private Vector3 throwEnd; // the cell its going to land on
    public float throwSpinSpeed = 720f; // how fast it tumbles in the air, degrees a second (2 flips a second)
    public Color landingDustColour = new Color(0.45f, 0.56f, 0.68f); // grey blue puff when it lands, same as the mechanic colour
    private Quaternion rotationBeforeThrow; // so it lands facing the way it was before the tumble

    public float floatHeight = 1f; // how high a bubbled enemy floats up
    public float floatSpeed = 3f; // how fast it rises into the air
    private bool isFloating = false; // true while its stuck in a magic bubble
    public float bubbleSize = 1.8f; // bubble size compared to the enemy, a bit bigger so it fits round it
    private GameObject bubble; // the bubble sphere, only exists while its bubbled
    public float bubblePulse = 0.08f; // how much the bubble wobbles in size, 0.08 = 8% bigger and smaller
    public float bubblePulseSpeed = 6f; // how fast it wobbles
    public Color bubblePopColour = new Color(0.6f, 0.3f, 0.85f); // purple shards when it pops, same as magic
    private float bubbleTime = 0f; // how long the current bubble has been up
    public float bubbleImmunity = 2f; // after a bubble pops it cant be bubbled again for this long
    private float bubbleImmunityTimer = 0f; // time left before it can be bubbled again

    public float wallStopDistance = 0.6f; // how close it gets to a wall cell before stopping (in cells)
    private ImaginaryWall blockingWall; // the wall in its way right now, null if the path is clear
    public float wallDamagePerSecond = 25f; // how fast this enemy chips away at a wall

    private void Start()
    {
        if (grid == null)
        {
            Debug.LogError("Error: Grid is null");
            enabled = false;
            return;
        }

        path = grid.GetPath(pathNumber);

        transform.position = grid.GetCellCenter(path[0]);
        nextGridNumber = 1;
    }

    private void Update()
    {
        if (path == null)
        {
            return;
        }

        // throw cooldown ticks down even while paused
        if (throwCooldownTimer > 0f)
        {
            throwCooldownTimer -= Time.deltaTime;
        }

        // same thing for the bubble immunity
        if (bubbleImmunityTimer > 0f)
        {
            bubbleImmunityTimer -= Time.deltaTime;
        }

        // flying through the air from a mechanic throw, cant walk till it lands
        if (isThrown)
        {
            UpdateThrow();
            return;
        }

        // dont move while paused, just count down till its free again
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;

            if (isFloating)
            {
                FloatUp();
                UpdateBubbleLook();
            }

            // bubble's done, once it starts walking again it'll drift back down to the path
            if (pauseTimer <= 0f)
            {
                isFloating = false;
                PopBubble();

                // give it a couple of seconds where magic cant freeze it again
                bubbleImmunityTimer = bubbleImmunity;
            }

            return;
        }

        if (nextGridNumber >= path.Length)
        {
            ReachFortress();
            return;
        }

        Vector3 targetPosition = grid.GetCellCenter(path[nextGridNumber]);

        // imaginary wall on the next cell, stop just before it instead of walking through
        blockingWall = ImaginaryWall.GetWallAt(path[nextGridNumber]);

        if (blockingWall != null && Vector3.Distance(transform.position, targetPosition) <= wallStopDistance * grid.cellSize)
        {
            // hit the wall while its waiting, every enemy stuck here adds damage so groups break it faster
            // once it breaks GetWallAt comes back null and it carries on walking
            blockingWall.TakeDamage(wallDamagePerSecond * Time.deltaTime);

            Enemy enemy = GetComponent<Enemy>();
            if (enemy != null && enemy.enemyType == EnemyType.Disrupt)
            {
                Health enemyHealth = GetComponent<Health>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(20f * Time.deltaTime);
                }
            }

            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            nextGridNumber++;
        }
    }

    // stops the enemy where it is for a bit (used by powers like the magic bubble)
    // if its already paused we keep whichever time is longer so a short hit doesnt cut a long one
    public void Pause(float duration)
    {
        if (duration > pauseTimer)
        {
            pauseTimer = duration;
        }
    }

    // true while the enemy is frozen
    public bool IsPaused()
    {
        return pauseTimer > 0f;
    }

    // gives the path cell a few steps in front of the enemy (imaginary walls go here)
    // returns false if thats past the end of the path
    public bool GetCellAhead(int cellsAhead, out Vector2Int cell)
    {
        cell = Vector2Int.zero;

        if (path == null)
        {
            return false;
        }

        // nextGridNumber is the cell its walking into, so count on from there
        int index = nextGridNumber + cellsAhead - 1;

        if (index < 0 || index >= path.Length)
        {
            return false;
        }

        cell = path[index];
        return true;
    }

    // magic bubble - freezes the enemy like Pause but also lifts it up into the air
    public void Bubble(float duration, Material bubbleMaterial)
    {
        Enemy enemy = GetComponent<Enemy>();
        if (enemy != null && enemy.enemyType == EnemyType.Disrupt)
        {
            return;
        }

        // bubble only just popped, let it walk for a bit so it cant be frozen forever
        if (bubbleImmunityTimer > 0f)
        {
            return;
        }

        // magic resistance aura around the disrupt enemies
        float auraRadius = 2f;
        auraRadius = auraRadius * grid.cellSize;

        foreach (Enemy nearbyEnemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            if (nearbyEnemy.enemyType != EnemyType.Disrupt)
            {
                continue;
            }

            Health nearbyHealth = nearbyEnemy.GetComponent<Health>();
            if ((nearbyHealth == null) || (nearbyHealth.isDead) || (nearbyHealth.currentHealth <= 0f))
            {
                continue;
            }

            Vector3 offset = nearbyEnemy.transform.position - transform.position;
            offset.y = 0f;
            if (offset.magnitude <= auraRadius)
            {
                duration = duration * 0.75f;
                break;
            }
        }

        Pause(duration);
        isFloating = true;
        ShowBubble(bubbleMaterial);
    }

    // puts a see through sphere round the enemy, if theres already one we just keep it
    void ShowBubble(Material bubbleMaterial)
    {
        if (bubble != null || bubbleMaterial == null)
        {
            return;
        }

        bubble = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        // its just for looks so get rid of the collider, dont want towers or projectiles hitting it
        Destroy(bubble.GetComponent<Collider>());

        // child of the enemy so it moves with it and gets destroyed with it if it dies
        bubble.transform.SetParent(transform, false);
        bubble.transform.localPosition = Vector3.zero;
        bubble.transform.localScale = Vector3.zero; // starts tiny and grows in, see UpdateBubbleLook
        bubble.GetComponent<Renderer>().sharedMaterial = bubbleMaterial;
        bubbleTime = 0f;
    }

    // grows the bubble in quickly then makes it wobble a bit so it looks alive
    void UpdateBubbleLook()
    {
        if (bubble == null)
        {
            return;
        }

        bubbleTime += Time.deltaTime;

        // 0 to full size in 0.15 seconds
        float grow = Mathf.Clamp01(bubbleTime / 0.15f);
        float pulse = 1f + Mathf.Sin(bubbleTime * bubblePulseSpeed) * bubblePulse;

        bubble.transform.localScale = Vector3.one * bubbleSize * grow * pulse;
    }

    // removes the bubble when the freeze runs out, with a purple burst so it looks like it popped
    void PopBubble()
    {
        if (bubble != null)
        {
            BoltImpact.Spawn(bubble.transform.position, bubblePopColour);
            Destroy(bubble);
            bubble = null;
        }
    }

    // raises the enemy a bit each frame till its at float height above the path
    void FloatUp()
    {
        // use the path cell its on for the ground height, not where it is now
        // (otherwise if it gets bubbled mid throw it would float from up in the air)
        int currentCell = nextGridNumber - 1;

        if (currentCell < 0)
        {
            currentCell = 0;
        }

        float groundY = grid.GetCellCenter(path[currentCell]).y;

        Vector3 position = transform.position;
        position.y = Mathf.MoveTowards(position.y, groundY + floatHeight, floatSpeed * Time.deltaTime);
        transform.position = position;
    }

    // sends the enemy back down its path by a number of cells (for the mechanic throw)
    // it flies there in an arc, see UpdateThrow
    public void PushBack(int cells, float durationMultiplier = 1f)
    {
        if (path == null || cells <= 0)
        {
            return;
        }

        // was thrown not long ago, so ignore it this time (stops enemies getting juggled forever)
        if (throwCooldownTimer > 0f)
        {
            return;
        }

        throwCooldownTimer = throwCooldown;

        // enemy is somewhere between the cell before nextGridNumber and nextGridNumber,
        // so go back from the one its just left
        int landingCell = nextGridNumber - 1 - cells;

        // cant go further back than where it spawned
        if (landingCell < 0)
        {
            landingCell = 0;
        }

        // set up the flight instead of snapping straight there
        throwStart = transform.position;
        throwEnd = grid.GetCellCenter(path[landingCell]);
        throwTimer = 0f;
        currentThrowDuration = throwDuration * durationMultiplier;

        // only save the rotation if it wasnt already mid tumble, otherwise it'd land sideways
        if (!isThrown)
        {
            rotationBeforeThrow = transform.rotation;
        }

        isThrown = true;

        nextGridNumber = landingCell + 1;
    }

    // moves the enemy along the arc each frame until it lands
    void UpdateThrow()
    {
        throwTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(throwTimer / currentThrowDuration);

        // straight line from start to landing spot, then lift it up with a sine so it goes up and back down
        Vector3 position = Vector3.Lerp(throwStart, throwEnd, progress);
        position.y += Mathf.Sin(progress * Mathf.PI) * throwHeight;
        transform.position = position;

        // tumble backwards end over end, spinning round the axis side on to the way its flying
        Vector3 spinAxis = Vector3.Cross(Vector3.up, throwEnd - throwStart);

        if (spinAxis != Vector3.zero)
        {
            transform.Rotate(spinAxis.normalized, throwSpinSpeed * Time.deltaTime, Space.World);
        }

        // landed, stand back up and kick up some dust
        if (progress >= 1f)
        {
            isThrown = false;
            transform.rotation = rotationBeforeThrow;
            BoltImpact.Spawn(transform.position, landingDustColour);
        }
    }

    // damage fortress sp and destroy enemy
    private void ReachFortress()
    {
        int damage = fortressDamage;
        float breachMultiplier = 1f;

        if (EnemySpawner.instance != null)
        {
            // breaches get more dangerous as waves climb so a large sp pool still has risk
            float waveMultiplier = 1f + 0.25f * Mathf.Max(0, EnemySpawner.instance.currentWave - 1);
            breachMultiplier = waveMultiplier * EnemySpawner.instance.breachDamageMultiplier;
            damage = Mathf.RoundToInt(fortressDamage * breachMultiplier);
        }

        if (HUD.instance != null)
        {
            HUD.instance.DeductSP(damage);
            FloatingText.SpawnWorld(transform.position + Vector3.up * 1.1f, "-" + damage + " SP", new Color(1f, 0.3f, 0.25f), 1.3f);
        }

        // make the breach easy to notice without overwhelming the screen
        ScreenFlash.Flash(new Color(0.9f, 0.1f, 0.1f), 0.18f, 0.25f);
        CameraShake.Shake(0.12f, 0.2f);

        Destroy(gameObject);
    }
}
