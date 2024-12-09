using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AI : Character
{
    [SerializeField] private List<AIProfileData> aiProfiles;

    private AIBehavior aiBehavior;

    private List<int> columnWeight;
    private int totalWeight;

    private BaseState currentState;
    private SecondState secondState = new SecondState();

    public SecondState SecondState => secondState;


    private void Start()
    {
       // Initialize();
    }

    protected override void Initialize()
    {
        AIProfileData aiProfile = RandomProfile();

        SetAIBehavior(aiProfile.aiBehaviorProfile);
        StartingDeck(aiProfile.aiDeckProfile);
        SetName(aiProfile.aiNameProfile);
        SetLeaguePoints(aiProfile.aiLeaguePointProfile);
        SetMaxHealth(aiProfile.aiHealthProfile);
        
        currentState = SecondState;

        currentState.Entry(this);
    }
    
    private void Update()
    {
        //currentState.Update(this);
    }


    private AIProfileData RandomProfile()
    {
        int randomNumber = Random.Range(0, aiProfiles.Count);

        return aiProfiles[randomNumber];
    }

    private void SetAIBehavior(AIBehavior newAIBehavior)
    {
        aiBehavior = newAIBehavior;
    }

    protected override void PlaceUnit(Unit unit, Vector2Int position)
    {
    }

    private void CalculateWeightColumn()
    {
        //trois variables importance de la voie, menace et riposte active. A chaque fois l'IA doit regarder toutes les voies. 
        //l'importance sera une sorte de poids tel qu'une loot table
        //la riposte active est le nombre d'unités déjà envoyé pour défendre la voie
    }

    private void ExecuteActions()
    {
    }
    
    public void SwitchState(BaseState newState)
    {
        //La state machine c'est du test, je ne pense pas que ça soit réellement utile
        currentState?.Exit(this);
        currentState = newState;
        currentState.Entry(this);
    }
}