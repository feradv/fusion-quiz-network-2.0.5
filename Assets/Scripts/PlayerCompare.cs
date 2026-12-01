using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCompare : MonoBehaviour
{
    int countEqualPlayer = 0;
    List<TriviaPlayer> playerList;

    void Start()
    {
        playerList = new List<TriviaPlayer>();

        for (int x = 0; x < TriviaPlayer.TriviaPlayerRefs.Count; x++)
        {
            playerList.Add(TriviaPlayer.TriviaPlayerRefs[x]);
        }

        if (TriviaPlayer.TriviaPlayerRefs.Count != 0)
        {
            for (int i = 0; i < TriviaPlayer.TriviaPlayerRefs.Count; i++)
            {
                for (int j = 0; j < playerList.Count; j++)
                {
                    if (TriviaPlayer.TriviaPlayerRefs[i].PlayerName.Equals(playerList[j].PlayerName))
                    {
                        TriviaPlayer.TriviaPlayerRefs[i].nameText.text = TriviaPlayer.TriviaPlayerRefs[i].PlayerName + countEqualPlayer++.ToString();
                    }
                }
            }
        }
    }
}
