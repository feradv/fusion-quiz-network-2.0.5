using TMPro;
using UnityEngine;

public class NewPlayerBD : MonoBehaviour
{

    [SerializeField] GameObject loginPanel;
    [SerializeField] MongoDBTest bdGame;
    [SerializeField] TMP_InputField playerName;
    [SerializeField] TMP_InputField playerPassword;

    public void ReturnButton()
    {
        gameObject.SetActive(false);
        loginPanel.SetActive(true);
    }

    public void ConfirmButton()
    {
        try
        {
            bdGame.SaveDataToDataBase(playerName.text, playerPassword.text, 0, 0);
            gameObject.SetActive(false);
            loginPanel.SetActive(true);
        }
        catch
        {
            Debug.Log("Cannot create the player. Try again.");
        }

    }
}
