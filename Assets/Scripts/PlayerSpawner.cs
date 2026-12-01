using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Localization.Editor;
using UnityEngine;
using UnityEngine.Localization.Settings;

/// <summary>
/// Basic player spawn based on the main shared mode sample.
/// </summary>
public class PlayerSpawner : SimulationBehaviour, IPlayerJoined, IPlayerLeft
{
    public GameObject PlayerPrefab;

    public void PlayerJoined(PlayerRef player)
    {
        if (player == Runner.LocalPlayer)
        {
            var resultingPlayer = Runner.Spawn(PlayerPrefab, new Vector3(0, 1, 0), Quaternion.identity);

            FusionConnector connector = GameObject.FindObjectOfType<FusionConnector>();
            if (connector != null)
            {
                var testPlayer = resultingPlayer.GetComponent<TriviaPlayer>();

                string playerName = connector.LocalPlayerName;

                if (string.IsNullOrEmpty(playerName))
                    testPlayer.PlayerName = resultingPlayer.StateAuthority.PlayerId.ToString();
                else
                    testPlayer.PlayerName = playerName;

                //Assigns a random avatar
                testPlayer.ChosenAvatar = Random.Range(0, testPlayer.avatarSprites.Length);
            }
        }

        FusionConnector.Instance?.OnPlayerJoin(Runner);
    }

    public void PlayerLeft(PlayerRef player)
    {
        if (TriviaPlayer.LocalPlayer != null)
            TriviaPlayer.LocalPlayer.IsMasterClient = Runner.IsSharedModeMasterClient;
    }
}
