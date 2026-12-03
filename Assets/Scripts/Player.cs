using System.Collections.Generic;
using UnityEngine;

public class Player :  MonoBehaviour
{
    private List<string> keyCardIds;

    public Player()
    {
        keyCardIds = new List<string>();
    }

    public bool addKeyCardId(string keyCardId)
    {
        if (keyCardIds.Contains(keyCardId))
            return false;

        keyCardIds.Add(keyCardId);
        return true;
    }

    public bool removeKeyCardId(string keyCardId)
    {
        if (!keyCardIds.Contains(keyCardId))
            return false;
        
        keyCardIds.Remove(keyCardId);
        return true;
    }

    public bool hasKeyCard(string keycard)
    {
        return keyCardIds.Contains(keycard);
    }
}