using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(EnemigoZombie))]
public class BossHabilidades : MonoBehaviour
{
    private EnemigoZombie _zombie;
    private bool _habActiva = false;

    [Header("Boss Config")]
    public string nombreBoss = "BEAN CRASHER";
    public float saludMaxBoss = 150f; // Reducido nuevamente de 250 por ser esponja de balas
    public float escalaBoss = 3f;

    [Header("Flight Settings")]
    public float alturaVuelo = 5.0f;
    public float velocidadVuelo = 4.5f;
    public float velocidadRotacion = 3.5f;
    public float amplitudHover = 0.5f;
    public float frecuenciaHover = 2f;
    public float distanciaIdealXz = 12f;
    private float _hoverTimer = 0f;

    [Header("Spawneo de Zombies (Llamar Enjambre)")]
    public float cooldownSpawn = 12f;
    public int cantidadZombiesSpawn = 5;
    public float radioSpawn = 12f;
    [Tooltip("Obligatorio asignar el prefab de zombie del nivel 1 aquí")]
    public GameObject prefabZombieSpawneado;

    [Header("Melee (Cuerpo a Cuerpo)")]
    public float danioMelee = 10f;
    public float distanciaMelee = 5f;
    public float cooldownMelee = 2f;
    private float _tMelee = 0f;

    [Header("Lanzamiento de Proyectil")]
    public float fuerzaLanz = 22f;
    public float cooldownLanz = 1.3f; // Cada 1.3s lanza una ráfaga
    public float danioProyectil = 15f; // Danio ajustado por ráfaga
    public int proyectilesPorRafaga = 3;
    public float tiempoEntreRafaga = 0.15f;
    public GameObject prefabProyectil;
    public Transform puntoLanzamiento;

    [Header("Ground Pound")]
    public float danioOnda = 35f;
    public float radioOnda = 10f;
    public float altSalto = 8f;
    public float cooldownGP = 9f;
    public float duracionDescenso = 0.5f;

    [Header("Air Dash / Charge")]
    public float velCharge = 22f;
    public float durCharge = 1.5f;
    public float danioCharge = 40f;
    public float cooldownCharge = 12f;

    private float _tLanz, _tGP, _tCharge, _tSpawn;
    private bool _combateIniciado = false;

    private void Awake()
    {
        _zombie = GetComponent<EnemigoZombie>();
        transform.localScale = Vector3.one * escalaBoss;
    }

    private void Start()
    {
        _tLanz = 3f;
        _tGP = 6f;
        _tCharge = 10f;
        _tSpawn = 4f; // Primer spawn rápido

        if (_zombie != null)
        {
            _zombie.saludMaxima = saludMaxBoss;
            _zombie.saludActual = saludMaxBoss;

            // Disable NavMeshAgent — boss flies freely
            if (_zombie._agente != null)
                _zombie._agente.enabled = false;
        }
    }

    private void Update()
    {
        if (_zombie == null || _zombie._objetivo == null || _zombie.saludActual <= 0) return;

        // ===== WAIT FOR PREPARATION PHASE TO END =====
        if (BossLevelDirector.Instancia != null && BossLevelDirector.Instancia.EstaEnPreparacion())
            return; // Do NOTHING during preparation

        if (!_combateIniciado)
        {
            _combateIniciado = true;
            // Reset cooldowns when combat actually starts
            _tLanz = 2f;
            _tGP = 5f;
            _tCharge = 8f;
            _tSpawn = 2f; 
        }

        // Fly and track
        if (!_habActiva)
        {
            LogicaVueloYTracking();
            IntentarMelee();
        }

        if (_habActiva) return;

        _tLanz -= Time.deltaTime;
        _tGP -= Time.deltaTime;
        _tCharge -= Time.deltaTime;
        _tSpawn -= Time.deltaTime;

        float dist = Vector3.Distance(transform.position, _zombie._objetivo.position);

        // Priority 1: Spawn zombies
        if (_tSpawn <= 0f && prefabZombieSpawneado != null)
        {
            StartCoroutine(HabilidadSpawnear());
        }
        // Priority 2: Charge when far away (air dash)
        else if (_tCharge <= 0f && dist > 16f)
        {
            StartCoroutine(HabilidadCharge());
        }
        // Priority 3: Ground pound when medium range
        else if (_tGP <= 0f && dist < 18f && dist > 5f)
        {
            StartCoroutine(HabilidadGP());
        }
        // Priority 4: Throw projectile
        else if (_tLanz <= 0f)
        {
            EjecutarLanz();
        }
    }

    // ==================== ABILITY ZERO: SPAWN ZOMBIES ====================
    private IEnumerator HabilidadSpawnear()
    {
        _habActiva = true;
        _tSpawn = cooldownSpawn;

        // Animar un poco (quedarse en el aire y subir un poco)
        Vector3 orig = transform.position;
        Vector3 subida = orig + Vector3.up * 2f;
        
        float t = 0;
        while(t < 0.5f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(orig, subida, t/0.5f);
            yield return null;
        }

        // Spawn zombies alrededor del jugador en un anillo
        for (int i = 0; i < cantidadZombiesSpawn; i++)
        {
            Vector2 circulo = Random.insideUnitCircle.normalized * radioSpawn;
            Vector3 posSpawn = _zombie._objetivo.position + new Vector3(circulo.x, 0, circulo.y);
            
            // Raycast para encontrar el suelo
            RaycastHit hit;
            if (Physics.Raycast(posSpawn + Vector3.up * 10f, Vector3.down, out hit, 30f))
            {
                posSpawn = hit.point;
            }

            GameObject zGO = Instantiate(prefabZombieSpawneado, posSpawn, Quaternion.identity);
            
            // Configurar el zombie spawneado
            EnemigoZombie ez = zGO.GetComponent<EnemigoZombie>();
            if (ez == null) ez = zGO.AddComponent<EnemigoZombie>();
            
            // Hacerlos ligeramente más débiles y rápidos que los de nivel 1 normal si se quiere
            ez.saludMaxima = ez.saludMaxima * 0.8f;
            ez.saludActual = ez.saludMaxima;
            ez.velocidad = 5.5f; 

            // Asegurar que el collider esté bien
            if (zGO.GetComponent<Collider>() == null)
            {
                CapsuleCollider col = zGO.AddComponent<CapsuleCollider>();
                col.height = 1.9f;
                col.radius = 0.35f;
                col.center = new Vector3(0, 0.95f, 0);
            }
            
            // Esperar un frame entre spawns para evitar lag spikes
            yield return null;
        }

        // Bajar de nuevo
        t = 0;
        while(t < 0.5f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(subida, orig, t/0.5f);
            yield return null;
        }

        _habActiva = false;
    }

    // ==================== FLIGHT & TRACKING ====================
    private void LogicaVueloYTracking()
    {
        Vector3 playerPos = _zombie._objetivo.position;
        Vector3 currentPos = transform.position;

        // Calculate direction on XZ plane only
        Vector3 dirToPlayerXZ = playerPos - currentPos;
        dirToPlayerXZ.y = 0;
        
        float distToPlayerXZ = dirToPlayerXZ.magnitude;
        Vector3 targetPos = currentPos;
        
        if (distToPlayerXZ > 0.1f)
        {
            Vector3 dirNormalized = dirToPlayerXZ / distToPlayerXZ;
            // The ideal position is exactly `distanciaIdealXz` away from player
            targetPos = playerPos - dirNormalized * distanciaIdealXz;
        }
        else
        {
            // Player is exactly under the boss, move anywhere
            targetPos = playerPos + transform.forward * distanciaIdealXz;
        }

        // Fly toward the player at height offset
        targetPos.y = playerPos.y + alturaVuelo;

        // Hover oscillation
        _hoverTimer += Time.deltaTime * frecuenciaHover;
        targetPos.y += Mathf.Sin(_hoverTimer) * amplitudHover;

        // Smooth, balanced movement
        transform.position = Vector3.MoveTowards(transform.position, targetPos, velocidadVuelo * Time.deltaTime);

        // Animate the zombie bones while flying
        _zombie._animTimer += Time.deltaTime * 6f;

        // Smooth rotation to face the player
        Vector3 dir = (playerPos - transform.position);
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, velocidadRotacion * Time.deltaTime);
        }
    }

    // ==================== MELEE ATTACK ====================
    private void IntentarMelee()
    {
        if (_tMelee > 0f)
        {
            _tMelee -= Time.deltaTime;
            return;
        }

        float dist = Vector3.Distance(transform.position, _zombie._objetivo.position);
        if (dist <= distanciaMelee)
        {
            SaludJugador salud = _zombie._objetivo.GetComponent<SaludJugador>();
            if (salud != null && !salud.EstaMuerto)
            {
                salud.RecibirDanio(danioMelee);
                _tMelee = cooldownMelee;
            }
        }
    }

    // ==================== ABILITY 1: PROJECTILE THROW (BURST) ====================
    private void EjecutarLanz()
    {
        if (prefabProyectil == null) return;
        _tLanz = cooldownLanz;
        StartCoroutine(RutinaRafagaDisparos());
    }

    private IEnumerator RutinaRafagaDisparos()
    {
        for (int i = 0; i < proyectilesPorRafaga; i++)
        {
            if (_zombie == null || _zombie._objetivo == null) break;

            Vector3 origin = puntoLanzamiento != null
                ? puntoLanzamiento.position
                : transform.position + transform.forward * 2f;

            Vector3 dir = (_zombie._objetivo.position - origin).normalized;

            GameObject proj = Instantiate(prefabProyectil, origin, Quaternion.LookRotation(dir));
            proj.transform.localScale = Vector3.one * 0.65f;

            // Damage and collision
            ProyectilBoss pb = proj.GetComponent<ProyectilBoss>();
            if (pb == null) pb = proj.AddComponent<ProyectilBoss>();
            pb.danio = danioProyectil;

            Collider col = proj.GetComponent<Collider>();
            if (col == null) col = proj.AddComponent<SphereCollider>();
            col.isTrigger = false;

            // Physics
            Rigidbody rb = proj.GetComponent<Rigidbody>();
            if (rb == null) rb = proj.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.AddForce(dir * fuerzaLanz, ForceMode.Impulse);

            Destroy(proj, 4.5f);
            
            // Wait before next projectile in the same burst
            yield return new WaitForSeconds(tiempoEntreRafaga);
        }
        _zombie._animTimer += 2f;
    }

    // ==================== ABILITY 2: GROUND POUND (FROM AIR) ====================
    private IEnumerator HabilidadGP()
    {
        _habActiva = true;
        _tGP = cooldownGP;

        // 1. WIND UP: Fly higher
        Vector3 startPos = transform.position;
        Vector3 windUpPos = startPos + Vector3.up * altSalto;
        float t = 0f;
        while (t < 0.7f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, windUpPos, t / 0.7f);
            yield return null;
        }

        // 2. SMASH: Rapid descent towards player ground position
        Vector3 targetGround = _zombie._objetivo.position;
        RaycastHit hit;
        if (Physics.Raycast(_zombie._objetivo.position + Vector3.up * 2f, Vector3.down, out hit, 20f))
            targetGround = hit.point;
        targetGround.x = _zombie._objetivo.position.x;
        targetGround.z = _zombie._objetivo.position.z;

        Vector3 smashStart = transform.position;
        t = 0f;
        while (t < duracionDescenso)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(smashStart, targetGround, t / duracionDescenso);
            yield return null;
        }

        // 3. IMPACT
        if (Vector3.Distance(transform.position, _zombie._objetivo.position) <= radioOnda)
        {
            SaludJugador s = _zombie._objetivo.GetComponent<SaludJugador>();
            if (s != null) s.RecibirDanio(danioOnda);
        }

        // Recovery
        yield return new WaitForSeconds(1.2f);
        _habActiva = false;
    }

    // ==================== ABILITY 3: AIR DASH CHARGE ====================
    private IEnumerator HabilidadCharge()
    {
        _habActiva = true;
        _tCharge = cooldownCharge;

        // Quick wind-up: face the player
        float prepTime = 0.8f;
        while (prepTime > 0)
        {
            Vector3 dir = (_zombie._objetivo.position - transform.position).normalized;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 10f);
            prepTime -= Time.deltaTime;
            yield return null;
        }

        // AIR DASH
        Vector3 chargeDir = (_zombie._objetivo.position - transform.position).normalized;
        float t = 0f;
        bool hitPlayer = false;
        while (t < durCharge && !hitPlayer)
        {
            t += Time.deltaTime;
            transform.position += chargeDir * velCharge * Time.deltaTime;
            _zombie._animTimer += Time.deltaTime * 20f;

            if (Vector3.Distance(transform.position, _zombie._objetivo.position) < 4.5f)
            {
                SaludJugador s = _zombie._objetivo.GetComponent<SaludJugador>();
                if (s != null) s.RecibirDanio(danioCharge);
                hitPlayer = true;
            }
            yield return null;
        }

        yield return new WaitForSeconds(1f);
        _habActiva = false;
    }
}
