using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager instance;

    public List<IEffect> columnEffects { get; private set; } //les 3 effets assignés à chaque colonne
    
    [SerializeField, Header("Settings"),
     Tooltip(
         "Il faut mettre 3 variables, la première est au bout de combien de seconde le premier effet s'active, ensuite la seconde est le nombre de seconde où le prochain effet va s'activer après le premier ")]
    private float[] effectActivationTimes = { 20, 40, 40 };
    
    [SerializeField, Header("References")]
    private List<ScriptableObject> availableEffects; //liste des effets (ScriptableObjects) définis via l'inspecteur

    [SerializeField] private EffectUI _effectUI;

    private List<IEffect> selectedEffects; //les 3 effets sélectionnés aléatoirement

    private List<bool> columnEffectsIsRevealed;

    private EventManager eventManager;

    private void Awake()
    {
        PreInitialize();
    }

    private void PreInitialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        eventManager = EventManager.instance;
        eventManager.OnUnitPlaced += OnUnitPlaced;

        UpdateIsRevealedList();

        ConvertAvailableEffects(); //cast des ScriptableObjects en IEffect

        SelectRandomEffects(); //la sélection des 3 effets aléatoires

        AssignEffectsToColumns(); //enfin, l'assignation des 3 effets aux 3 colonnes

        StartCoroutine(ActivateEffectsAtIntervals());
    }

    private void OnDestroy()
    {
        eventManager.OnUnitPlaced -= OnUnitPlaced; //désinscription à l'événement
    }

    private void UpdateIsRevealedList()
    {
        columnEffectsIsRevealed = new List<bool>();

        for (int i = 0; i < 3; i++)
        {
            columnEffectsIsRevealed.Add(false);
        }
    }

    private void ConvertAvailableEffects()
    {
        selectedEffects = new List<IEffect>();

        foreach (var effect in availableEffects)
        {
            if (effect is IEffect effectInstance)
            {
                selectedEffects.Add(effectInstance);
            }
            else
            {
                Debug.LogWarning($"L'effet {effect.name} ne peut pas être converti en IEffect");
            }
        }

        if (selectedEffects.Count < 3)
        {
            Debug.LogError("Il faut plus d'effet, il y en a moins de 3");
        }
    }

    private void SelectRandomEffects()
    {
        List<IEffect> shuffledEffects = new List<IEffect>(selectedEffects);
        Shuffle(shuffledEffects); //on mélange la liste pour prendre les trois premiers

        selectedEffects = new List<IEffect>();
        for (int i = 0; i < 3; i++)
        {
            selectedEffects.Add(shuffledEffects[i]);
        }
    }

    private void AssignEffectsToColumns()
    {
        columnEffects = new List<IEffect>();

        for (int i = 0; i < 3; i++) //1 effet par grande colonne
        {
            columnEffects.Add(selectedEffects[i]);
            _effectUI.UpdateEffectNames(selectedEffects[i].GetType().Name, i);
        }
    }

    private void OnUnitPlaced(Vector2 position, Unit unit, int columnIndex)
    {
        //  int bigColumnIndex = position.x / 2; //calcul de la "grande colonne"
        //  bigColumnIndex = Mathf.Clamp(bigColumnIndex, 0, 2); //empêche d'accéder à un index hors-limites

        //  columnEffects[bigColumnIndex].ApplyEffect(player, ai);
    }

    private void Shuffle<T>(List<T> list)
    {
        //algorithme de Fisher-Yates shuffle qui permet de mélanger et que j'ai fait moi-même dans un ancien projet

        System.Random random = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            (list[n], list[k]) = (list[k], list[n]); //swap
        }
    }

    private void RevealEffect(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= columnEffects.Count)
        {
            Debug.LogError($"index de colonne {columnIndex} hors limite");
            return;
        }

        IEffect effect = columnEffects[columnIndex];
        columnEffectsIsRevealed[columnIndex] = true;

        _effectUI.UpdateEffectAnnouncement(effect, columnIndex);
    }

    private IEnumerator ActivateEffectsAtIntervals()
    {
        for (int i = 0; i < effectActivationTimes.Length; i++)
        {
            yield return new WaitForSeconds(effectActivationTimes[i]);

            RevealEffect(i);
        }
    }

    public bool IsColumnRevealed(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= columnEffectsIsRevealed.Count)
        {
            Debug.LogError($"Index {columnIndex} hors limite");
            return false;
        }

        return columnEffectsIsRevealed[columnIndex];
    }
    
    public void ApplyEffectOnUnit(Unit unit, bool isPlayer, IEffect effectToApply)
    {
        effectToApply.ApplyEffect(unit,isPlayer);
    }
}