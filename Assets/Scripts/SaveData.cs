using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    // The name of the scene the player is currently in
    public string currentScene;

    // The player's health state (HPState enum as int)
    public int playerHPState;

    // The player's position (x, y, z)
    public float[] playerPosition;

    // The list of items in the player's inventory
    public List<string> inventoryItemNames = new List<string>();

    // The list of unique IDs of items the player has picked up
    // This prevents them from respawning
    public List<string> collectedItems = new List<string>();
}
