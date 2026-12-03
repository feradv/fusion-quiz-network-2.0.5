using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Contains data for a single winner at the end of the game.
/// </summary>
public class TriviaEndGamePlayer : MonoBehaviour
{
    [Tooltip("TextMesh that displays the winner's name.")]
    public TextMeshProUGUI displayName;

    [Tooltip("TextMesh that displays the players's score.")]
    public TextMeshProUGUI displayScore;

    [Tooltip("Image that displays the winner's avatar icon.")]
    public Image avatar;

    [Tooltip("Image that displays the winner's expression icon.")]
    public Image expression;

    /// <summary>
    /// Shows this and displayers their info.
    /// </summary>
    /// <param name="player">The winning player</param>
    public void Show(TriviaPlayer player, int position)
    {
        gameObject.SetActive(true);
        displayName.text = player.PlayerName.Value;
        displayScore.text = player.Score.ToString();
        avatar.sprite = TriviaPlayer.TriviaPlayerRefs[position].avatarRenderer.sprite;

        if (position == 0)
            expression.sprite = player.facialExpressions[3].GetComponent<Image>().sprite;
        else
            expression.sprite = player.facialExpressions[2].GetComponent<Image>().sprite;
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
