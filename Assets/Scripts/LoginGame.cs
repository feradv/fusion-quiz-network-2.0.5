using TMPro;
using UnityEngine;

public class LoginGame : MonoBehaviour
{
    [SerializeField] GameObject newPlayerPanel;
    [SerializeField] MongoDBTest bdGame;
    [SerializeField] TMP_InputField playerName;
    [SerializeField] TMP_InputField playerPassword;

    bool isPlayerExist = false;

    public void NewPlayerButton()
    {
        newPlayerPanel.SetActive(true);
    }

    public async void LoginButton()
    {

        var loginData = bdGame.GetDataFromDB();
        var dataResult = await loginData;

        foreach (var item in dataResult)
        {
                if (string.Compare(item.playerName, playerName.text) == 0 && string.Compare(item.playerPassword, playerPassword.text) == 0)
                    isPlayerExist = true;
        }

        if (isPlayerExist == true)
        {
            Debug.Log("Login Successfull");
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Invalid user or password. Try again.");
            playerName.text = string.Empty;
            playerPassword.text = string.Empty;
        }
    }

    public void ExitButton()
    {
        Application.Quit();
    }
}
