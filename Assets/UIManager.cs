using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Pickup Info UI")]
    // Text UI to show the dollar value of the picked up object
    public TextMeshProUGUI dollarValueText;

    // Text UI to show the health percentage of the picked up object
    public TextMeshProUGUI healthPercentageText;

    [Header("Placed Info UI")]
    // Text UI to show the total money value of all objects.
    public TextMeshProUGUI totalMoneyText;

    // Running total of money from all placed objects
    public int totalMoney = 0;

    // Reference to the currently picked up ObjectPickup instance
    public ObjectPickup currentPickedObject;

    void Update()
    {
        // Updates both pickup and placed object UI every frame
        UpdatePickupInfoUI();
        UpdatePlacedInfoUI();
    }

    // Set the currently picked object and update UI as needed
    public void SetCurrentPickedObject(ObjectPickup objPickup)
    {
        currentPickedObject = objPickup;
        UpdatePickupInfoUI();
    }

    // Update UI elements to reflect picked up object
    private void UpdatePickupInfoUI()
    {
        if (currentPickedObject != null)
        {
            // get the PlantScript to show info
            PlantScript plant = currentPickedObject.GetComponent<PlantScript>();
            if (plant != null)
            {
                // display dollar and health values
                dollarValueText.text = $"Dollar Value: ${plant.DollarValue}";
                healthPercentageText.text = $"Health Percentage: {plant.HealthPercentage:F1}%";
                return;
            }
        }

        // if theres no picked objects, show blank
        dollarValueText.text = "Dollar Value: -";
        healthPercentageText.text = "Health Percentage: -";
    }

    // calculate and update UI for total money from all objects at plcepoints
    private void UpdatePlacedInfoUI()
    {
        totalMoney = 0;

        // sum of dollar values
        foreach (GameObject obj in SpawnerScript.placedObjects)
        {
            if (obj == null) continue;

            PlantScript plant = obj.GetComponent<PlantScript>();
            if (plant != null)
            {
                totalMoney += plant.DollarValue;
            }
        }

        // update total money in UI
        totalMoneyText.text = $"Total Money: ${totalMoney}";
    }
}
