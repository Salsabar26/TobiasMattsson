using FMODUnity;
using System.Collections;
using UnityEngine;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [ParamRef] public string combatParam;

    [Header("Combat")] 
    public EventReference combatRef;
    private EventInstance combatInstance;
    public float combatWaitTime = 3f;
    public bool inCombat = false;

    private Coroutine combatCoroutine;
    
    [Header("Boss")] 
    public int bossStageValue;
    public string bossParamName;

    //private Coroutine CombatTimer;

    // Denna kod förhindrar audio managern från att förstöras mellan scenbyten.
    void Awake()
    {
        if ((instance == null) && (instance != this))
        {
            Destroy(gameObject);
        }
        else if (instance == null || instance != this)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void Combat()
    {
        if (!inCombat)
        {
            RuntimeManager.StudioSystem.setParameterByName(combatParam, 1);
            StartCoroutine(CombatTimer());
            inCombat = true;
        }

        if (inCombat)
        {
            StopAllCoroutines();
            StartCoroutine(CombatTimer());
        }
    }

    private IEnumerator CombatTimer()
    {
        yield return new WaitForSeconds(combatWaitTime);
        RuntimeManager.StudioSystem.setParameterByName(combatParam, 0);
        inCombat = false;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayGameOverStinger()
    {
        //RuntimeManager.PlayOneShot();
    }

    public void PlaybossMusic()
    {

    }

    public void IncrementBossStage()
    {
        bossStageValue++;
        combatInstance.setParameterByName(bossParamName, bossStageValue);
    }

    public void ResetBossStageValue()
    {

    }

    public void StopBossMusic()
    {

    }
}
