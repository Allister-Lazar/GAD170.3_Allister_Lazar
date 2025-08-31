using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantScript : MonoBehaviour
{
    // Dollar value of the plant based on health and base value
    public int DollarValue;

    // Current health percentage of the plant (0-100)
    public float HealthPercentage;

    // Fragility multiplier that affects how much damage is taken
    public float Fragility;

    // Base value before health multiplier is applied
    public int baseValue;

    void Start()
    {
        GenerateHealthPercentage();
        GenerateFragility();
        GenerateDollarValue();
    }

    void GenerateHealthPercentage()
    {
        // Range for randomly generating health
        HealthPercentage = Random.Range(40f, 100f);
    }

    void GenerateFragility()
    {
        // Range for randomly generating fragility
        Fragility = Random.Range(0.5f, 4.5f);
    }

    void GenerateDollarValue()
    {
        //Range for randomly generating base value
        baseValue = Random.Range(10, 20);

        // Dollar value scaled by health percentage
        DollarValue = Mathf.RoundToInt(baseValue * (HealthPercentage / 100f));
    }


    // Applies damage to health and reduces dollar value
    public void TakeDamage(float damageAmount)
    {
        HealthPercentage -= damageAmount;
        HealthPercentage = Mathf.Clamp(HealthPercentage, 0f, 100f);

        // dollar value updates based on new health post damage
        DollarValue = Mathf.RoundToInt(baseValue * (HealthPercentage / 100f));
    }
}
