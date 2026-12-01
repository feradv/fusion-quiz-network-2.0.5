using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


//Clase que almacenar� m�s tarde en una lista de valores referentes a los jugadores para gestionar el ranking del juego
public class rankingData
{
    public string playerName { get; set; }
    public string playerScore {get; set;}
}

/// <summary>
/// Handles displaying the winners of the game
/// </summary>
public class TriviaEndGame : MonoBehaviour
{
    [Tooltip("Displays the top three winners.")]
    public TriviaEndGamePlayer[] winnerDisplays;

    [Tooltip("Displays the rest of the players.")]
    public List<TextMeshProUGUI> restPlayers;

    [Tooltip("Displays the ranking of the players.")]
    public List<TextMeshProUGUI> rankingPlayers;

    [Tooltip("Displays the number of total rounds.")]
    public TextMeshProUGUI rondasTotales;

    //Contador de rondas. Empieza en la ronda 1 y se va incrementando
    int contadorRondas = 1;

    //Almacena la puntuaci�n total de cada jugador al finalizar cada partida
    public int totalPuntuacion = 0;

    //Lista que almacena los valores del nombre del jugador y su puntuaci�n, y crea el ranking
    List<rankingData> rankingList = new List<rankingData>();

    /// <summary>
    /// Shows the list of winners.
    /// </summary>
    /// <param name="winners">The list of winning players</param>
    public void Show(List<TriviaPlayer> winners)
    {
        // Iterates through the winner displayers and shows them if a winner is available.
        for (int i =0; i < winners.Count;  i++)
        {
            if (i < 3)
            {
                winnerDisplays[i].Show(winners[i], i);
            }
            else
            {
                restPlayers[i].text = winners[i].nameText.text + " - " + winners[i].scoreText.text;
            }

            //Dependiendo del n�mero de jugadores activos, ocultamos partes del podio para evitar mostrar datos erroneos
            if (winners.Count == 1)
            {
                winnerDisplays[1].Hide();
                winnerDisplays[2].Hide();
            } 
            else if (winners.Count == 2)
            {
                winnerDisplays[2].Hide();
            }

            //Solo agregamos los datos de los jugadores en la lista del ranking en la ronda 1, ya que no pueden entrar m�s jugadores a la partida una vez empezada
            if (contadorRondas == 1)
            {
                rankingList.Add(new rankingData { playerName = winners[i].nameText.text.ToString(), playerScore = winners[i].scoreText.text.ToString() });
            }
        }

        //Arrancamos el ranking mediante b�squeda cruzada entre dos listas a partir de los nombres de los jugadores
        if (contadorRondas > 1)
        {
            for (int a = 0; a < winners.Count; a++)
            {
                for (int b = 0; b < winners.Count; b++)
                {
                    if (winners[a].nameText.text.Equals(rankingList[b].playerName))
                    {
                        totalPuntuacion = int.Parse(winners[a].scoreText.text + int.Parse(rankingList[b].playerScore));
                        rankingList[b].playerScore = totalPuntuacion.ToString();
                    }
                }
            }
        }

        //Ordenamos la lista en descendente
        rankingList.Sort((x, y) => int.Parse(y.playerScore) - int.Parse(x.playerScore));

        //Recorremos la lista del ranking y vamos mostrando los datos en el Scroll View
        for (int x = 0; x < winners.Count; x++)
        {
            rankingPlayers[x].text = rankingList[x].playerName + " - " + rankingList[x].playerScore;
        }

        //Aumentamos el n�mero de rondas en 1 y lo mostramos por pantalla
        rondasTotales.text = rondasTotales.text + " " + contadorRondas++.ToString();

        gameObject.SetActive(true);
    }

    /// <summary>
    /// Hides the end game display.
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}