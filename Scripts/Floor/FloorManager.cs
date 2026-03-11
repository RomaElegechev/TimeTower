using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class FloorManager : MonoBehaviour
{
    public static FloorManager Instance { get; private set; }

    public event EventHandler<int> OnBossSpawned;
    public event EventHandler<int> OnFloorStarted;
    public event EventHandler<int> OnFloorCompleted;

    public event EventHandler<float> IncreaseCrystalCost;
    public event EventHandler<float> IncreaseItemChestCost;

    [SerializeField] private Generator[] _generatorPrefab;
    [SerializeField] private EnemiesSO _bosses;
    [SerializeField] private Lift _lift;

    [SerializeField] private Vector2 _spawnAreaMin = new Vector2(-10, -10);
    [SerializeField] private Vector2 _spawnAreaMax = new Vector2(10, 10);
    [SerializeField] private float _minDistBetweenGenerators = 3f;
    [SerializeField] private float _minDistanceFromLift = 10f;

    [SerializeField] private int _numberLifts = 3;

    [SerializeField] private float _timeChargeGenerator = 30f;
    [SerializeField] private int _baseChargeCost = 100;
    [SerializeField] private float _multiplierCostFloor = 1.5f;
    [SerializeField] private float _increaseTimeGenerator = 5f;

    [SerializeField] private GameObject _crystalPrefab;
    [SerializeField] private float _costLevelCrystal = 100f;
    [SerializeField] private float _increaseCostCrystal = 1.25f;

    [SerializeField] private GameObject _keyGeneratorPrefab;
    [SerializeField] private GameObject _brakeKeyPrefab;
    [SerializeField] private GameObject _KeyPrefab;
    [SerializeField] private int _baseCostKeyGenerator = 100;
    [SerializeField] private int _keyCostKeyGenerator = 1;

    [SerializeField] private GameObject _itemChestPrefab;
    [SerializeField] private float _costItemChest = 100f;
    [SerializeField] private float _increaseCostItemChest = 1.25f;

    [SerializeField] private int _minNumberSpawnChests = 2;
    [SerializeField] private int _maxNumberSpawnChests = 5;
    [SerializeField] private float _minDistanceBetweenChests = 5f;

    [SerializeField] private GameObject _sphereDamagePrefab;
    [SerializeField] private GameObject _sphereHealthPrefab;
    [SerializeField] private GameObject _sphereLuckyPrefab;

    private float _DecreaseCostCharge = 1f;
    private float _timeStartFloor;

    private List<Generator> _generators = new List<Generator>();
    private List<GameObject> _keyGenerators = new List<GameObject>();
    private List<GameObject> _levelCrystals = new List<GameObject>();
    private List<GameObject> _keys = new List<GameObject>();
    private List<GameObject> _chests = new List<GameObject>();
    private List<GameObject> _floorChests = new List<GameObject>();
    private List<GameObject> _spheres = new List<GameObject>();

    private GameObject _currentBoss;

    private bool _isBossSpawned = false;
    private bool _isFloorCompleted = false;
    private bool _canTakeDamage = true;
    private bool _isLate = false;

    private int _currentFloor = 1;
    private int _numberOffGenerator = 3;
    private int _chargeCost;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _chargeCost = (int)(_baseChargeCost * _DecreaseCostCharge);

        StartFloor(_currentFloor);
    }

    private void Update()
    {
        if (Time.time - _timeStartFloor > 3 * (_timeChargeGenerator * _numberLifts + _increaseTimeGenerator * _numberLifts * 2) && !_isLate)
        {
            _isLate = true;
            ChangeMusic();
        } 
    }


    public void SpawnCrystal(Vector3 position)
    {
        GameObject levelCrystal = Instantiate(_crystalPrefab, position, Quaternion.identity);
        _levelCrystals.Add(levelCrystal);
        LevelCrystal levelCrystalScript = levelCrystal.GetComponent<LevelCrystal>();

        levelCrystalScript.Setup(_costLevelCrystal);
        levelCrystalScript.OnCrystalUsed += OnLevelCrystalUsed;

        SoundManager.Instance.PlaySFX("LevelCrystal", transform.position);
    }

    public void SpawnItemChest(Vector3 position)
    {
        GameObject itemChest = Instantiate(_itemChestPrefab, position, Quaternion.identity);

        ItemChest itemChestScript = itemChest.GetComponent<ItemChest>();

        itemChestScript.Setup((int)(_costItemChest), 1);
        itemChestScript.OnChestUsed += ItemChest_OnChestUsed;

        _chests.Add(itemChest);
        SoundManager.Instance.PlaySFX("SpawnChest", transform.position);
    }

    public void SpawnBrakeKey(Vector3 position)
    {
        GameObject BrakeKey = Instantiate(_brakeKeyPrefab, position, Quaternion.identity);
        _keys.Add(BrakeKey);

        SoundManager.Instance.PlaySFX("BrakeKey", transform.position);
    }

    public void SpawnKey(Vector3 position)
    {
        GameObject Key = Instantiate(_KeyPrefab, position, Quaternion.identity);
        _keys.Add(Key);

        SoundManager.Instance.PlaySFX("Key", transform.position);
    }
    
    public void SpawnDamageSphere(Vector3 position)
    {
        GameObject DamageSphere = Instantiate(_sphereDamagePrefab, position, Quaternion.identity);
        _spheres.Add(DamageSphere);

        SoundManager.Instance.PlaySFX("SpawnSphere", transform.position);
    }

    public void SpawnHealthSphere(Vector3 position)
    {
        GameObject HealthSphere = Instantiate(_sphereHealthPrefab, position, Quaternion.identity);
        _spheres.Add(HealthSphere);

        SoundManager.Instance.PlaySFX("SpawnSphere", transform.position);
    }

    public void SpawnLuckySphere(Vector3 position)
    {
        GameObject LuckySphere = Instantiate(_sphereLuckyPrefab, position, Quaternion.identity);
        _spheres.Add(LuckySphere);

        SoundManager.Instance.PlaySFX("SpawnSphere", transform.position);
    }

    public int NumberFloor() => _currentFloor;

    public int NumberOffGenerator() => _numberOffGenerator;

    public float CostLevelCrystal() => _costLevelCrystal;

    public bool IsToLate() => Time.time - _timeStartFloor > 6 * (_timeChargeGenerator * _numberLifts + _increaseTimeGenerator * _numberLifts * 2);

    public bool IsLate() => _isLate;

    public bool IsCloseToLate() => 3 * (_timeChargeGenerator * _numberLifts + _increaseTimeGenerator * _numberLifts * 2) - (Time.time - _timeStartFloor) < 60;

    public bool FloorCompleted() => _isFloorCompleted;

    public bool CanTakeDamage() => _canTakeDamage;

    public void TimeChargeUpgrade(float value)
    {
        _timeChargeGenerator -= value;
        foreach (var generator in _generators)
        {
            generator.DecreaseTime(value);
        }
    }

    public void CostChargeUpgrade(float value)
    {
        _DecreaseCostCharge -= value;
        foreach (var generator in _generators)
        {
            generator.DecreaseCost(_DecreaseCostCharge);
        }
    }

    private void Generator_OnStartCharged(object sender, int e)
    {
        if (e == 1)
        {
            foreach (var generator in _generators)
            {
                generator.IcreaseCost(_chargeCost);
                generator.IncreaseTime(_increaseTimeGenerator);
            }
        }
    }

    private void OnLevelCrystalUsed(object sender, int e)
    {
        if (e == 1)
        {
            _costLevelCrystal *= _increaseCostCrystal;
            IncreaseCrystalCost?.Invoke(this, _increaseCostCrystal);
        }
    }

    private void ItemChest_OnChestUsed(object sender, int e)
    {
        if (e == 1)
        {
            _costItemChest *= _increaseCostItemChest;
            IncreaseItemChestCost?.Invoke(this, _increaseCostItemChest);
        }
    }

    private void ChangeMusic()
    {
        if (Player.Instance.IsAlive())
        {
            if (_isBossSpawned && !_isFloorCompleted)
            {
                SoundManager.Instance.PlayMusic("BossFight", transform.position);
            }
            else if (_isLate)
            {
                SoundManager.Instance.PlayMusic("LateLevel", transform.position);
            }
            else
            {
                SoundManager.Instance.PlayMusic("DefaultLevel", transform.position);
            }
        }
    }

    private void OnGeneratorCharged()
    {
        SoundManager.Instance.PlaySFX("GeneratorOn", transform.position);

        _numberOffGenerator--;
        if (_numberOffGenerator <= 0)
        {
            SpawnBossWave();
        }
    }

    private void OnBossDie(object sender, EventArgs e)
    {
        _lift.OnElevatorUsed += OnElevatorUsed;
        _isFloorCompleted = true;
        Interface.Instance.AnimationGoal("Используй лифт");

        SoundManager.Instance.PlaySFX("LiftOn", transform.position);
        OnFloorCompleted?.Invoke(this, _currentFloor);

        ChangeMusic();
    }

    private void OnElevatorUsed()
    {
        _lift.OnElevatorUsed -= OnElevatorUsed;
        _canTakeDamage = false;
        Player.Instance.enabled = false;
        SoundManager.Instance.PlaySFX("LiftButton", transform.position);
        ClearCurrentFloor();
        StartCoroutine(RestartFloor());
    }

    private void StartFloor(int FloorNumber)
    {
        _timeStartFloor = Time.time;
        _isLate = false;
        Interface.Instance.AnimationGoal($"Найди и включи генераторы: осталось ({_numberLifts})");
        ChangeMusic();

        _currentFloor = FloorNumber;
        _numberOffGenerator = _numberLifts + ((_currentFloor - 1) / 2);
        _isBossSpawned = false;
        _isFloorCompleted = false;

        SpawnGenerators();
        SpawnKeyGenerator();
        SpawnChests();

        OnFloorStarted?.Invoke(this, _currentFloor);
    }

    private void SpawnGenerators()
    {
        _generators.Clear();

        for (int i = 0; i < _numberLifts + ((_currentFloor - 1) / 2); i++)
        {
            Vector3 generatorPos = FindValidPosGenerator();
            Generator generatorPrefab = _generatorPrefab[UnityEngine.Random.Range(0, _generatorPrefab.Length)];

            Generator generator = Instantiate(generatorPrefab, generatorPos, Quaternion.identity);

            generator.Setup(OnGeneratorCharged, _timeChargeGenerator, _chargeCost);
            generator.OnStartCharged += Generator_OnStartCharged;

            _generators.Add(generator);
        }
    }

    private void SpawnKeyGenerator()
    {
        Vector2 keyGeneratorPos = FindValidPosBoss();
        GameObject keyGenerator = Instantiate(_keyGeneratorPrefab, keyGeneratorPos, Quaternion.identity);

        KeyGenerator keyGeneratorScript = keyGenerator.GetComponent<KeyGenerator>();
        keyGeneratorScript.Setup(_baseCostKeyGenerator, _keyCostKeyGenerator);

        _keyGenerators.Add(keyGenerator);
    }

    private void SpawnChests()
    {
        _floorChests.Clear();

        for (int i = 0; 
            i < UnityEngine.Random.Range(_minNumberSpawnChests, _maxNumberSpawnChests + 1); i++)
        {
            Vector3 chestPos = FindValidChestPos();
            GameObject chest = Instantiate(_itemChestPrefab, chestPos, Quaternion.identity);

            ItemChest itemChestScript = chest.GetComponent<ItemChest>();

            itemChestScript.Setup((int)(_costItemChest), 1);
            itemChestScript.OnChestUsed += ItemChest_OnChestUsed;

            _floorChests.Add(chest);
        }
    }

    private Vector3 FindValidChestPos()
    {
        int maxAttemps = 150;
        int attemps = 0;
        bool valid = true;

        while (attemps < maxAttemps)
        {
            Vector3 chestPos = new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);

            if (Vector3.Distance(chestPos, _lift.transform.position) >= _minDistanceFromLift)
            {
                foreach (var chest in _floorChests)
                {
                    if (Vector3.Distance(chestPos, chest.transform.position) < _minDistanceBetweenChests)
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                {
                    return chestPos;
                }
            }

            attemps++;
        }

        return new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);
    }

    private Vector3 FindValidPosGenerator()
    {
        int maxAttemps = 150;
        int attemps = 0;
        bool valid = true;

        while (attemps < maxAttemps)
        {
            Vector3 generatorPos = new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);
            
            if (Vector3.Distance(generatorPos, _lift.transform.position) >= _minDistanceFromLift)
            {
                foreach (var generator in _generators)
                {
                    if (Vector3.Distance(generatorPos, generator.transform.position) < _minDistBetweenGenerators)
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                {
                    return generatorPos;
                }
            }

            attemps++;
        }

        return new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);
    }

    private Vector3 FindValidPosBoss()
    {
        int maxAttemps = 100;
        int attemps = 0;

        while (attemps < maxAttemps)
        {
            Vector3 BossPos = new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);

            if (Vector3.Distance(BossPos, Player.Instance.transform.position) >= _minDistanceFromLift)
            {
                return BossPos;
            }
            attemps++;
        }

        return new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);
    }

    private void SpawnBossWave()
    {
        _isBossSpawned = true;
        Interface.Instance.AnimationGoal("Убей босса");
        ChangeMusic();

        GameObject typeBoss = EnemySpawner.Instance.SelectRandomEnemyByWeight(_bosses);
        Vector3 bossPos = FindValidPosBoss();
        _currentBoss = Instantiate(typeBoss, bossPos, Quaternion.identity);

        EnemyEntity bossEntity = _currentBoss.GetComponent<EnemyEntity>();
        bossEntity.OnDie += OnBossDie;
    }

    private void ClearCurrentFloor()
    {
        foreach (var generator in _generators)
        {
            if (generator != null)
            {
                Destroy(generator.gameObject);
            }
        }
        _generators.Clear();

        foreach (var keyGenerator in _keyGenerators)
        {
            if (keyGenerator != null)
            {
                Destroy(keyGenerator.gameObject);
            }
        }
        _keyGenerators.Clear();

        foreach(var levelCrystal in _levelCrystals)
        {
            if (levelCrystal != null)
            {
                Destroy(levelCrystal.gameObject);
            }
        }
        _levelCrystals.Clear();

        foreach (var key in _keys)
        {
            if (key != null)
            {
                Destroy(key.gameObject);
            }
        }
        _keys.Clear();

        foreach (var chest in _chests)
        {
            if (chest != null)
            {
                Destroy(chest.gameObject);
            }
        }
        _chests.Clear();

        foreach (var sphere in _spheres)
        {
            if (sphere != null)
            {
                Destroy(sphere.gameObject);
            }
        }
        _spheres.Clear();

        foreach (var chest in _floorChests)
        {
            if (chest != null)
            {
                Destroy(chest.gameObject);
            }
        }

        if (_currentBoss != null)
        {
            Destroy(_currentBoss);
        }

        Player.Instance.ResetSpheres();
        EnemySpawner.Instance.StartNewFloor();
    }

    private IEnumerator RestartFloor()
    {
        yield return new WaitForSeconds(2);
        _isBossSpawned = false;
        _isFloorCompleted = false;
        Player.Instance.transform.position = Vector3.zero;
        Player.Instance.enabled = true;
        _currentFloor++;

        _chargeCost = 
            (int)(_baseChargeCost + (_baseChargeCost / 3f) * (_currentFloor - 1) * _DecreaseCostCharge);

        _baseCostKeyGenerator = (_baseCostKeyGenerator * _currentFloor);

        _lift.OnElevatorUsed -= OnElevatorUsed;
        StartFloor(_currentFloor);
        _canTakeDamage = true;
    }
}
