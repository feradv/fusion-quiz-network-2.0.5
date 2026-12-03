using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using WebSocketSharp;

public class MongoDBTest : MonoBehaviour
{
    private const string MONGO_URI = "mongodb+srv://fad1004_db_user:P8yk8aEyOA1sEdz3@quizgamecluster.qrxvhtr.mongodb.net/";
    private const string DATABASE_NAME = "testDatabase";
    private MongoClient client;
    private IMongoDatabase db;
    private IMongoCollection<BsonDocument> collection;

    void Start()
    {
        try
        {
            client = new MongoClient(MONGO_URI);
            db = client.GetDatabase(DATABASE_NAME);
            collection = db.GetCollection<BsonDocument>("QuizGameCollection");

            Debug.Log("Connection established!");
        }
        catch
        {
            Debug.Log("Conection to the server failed...");
        }
    }

    public async void SaveDataToDataBase(string playerName, string playerPassword, int playerMaxScore, int playerWins)
    {
        var document = new BsonDocument { { "playerName", playerName }, { "playerPassword", playerPassword }, { "playerMaxScore", playerMaxScore }, { "playerWins", playerWins } };
        await collection.InsertOneAsync(document);
    }

    public async Task<List<Login>> GetDataFromDB()
    {
        var allDataInCollection = collection.FindAsync(new BsonDocument());
        var dataAwaited = await allDataInCollection;

        List<Login> loginData = new List<Login>();
        foreach (var data in dataAwaited.ToList())
        {
            loginData.Add(Deserialize(data.ToString()));
        }

        return loginData;
    }

    private Login Deserialize(string rawJson)
    {
        //{ "_id" : ObjectId("6b11879f9c147430cc5e3b97"), "playerName" : "test", "playerPassword" : "test", "playerMaxScore" : 0, "playerWins" : 0 }
        var loginData = new Login();

        var stringWithoutID = rawJson.Substring(rawJson.IndexOf("Name") + 9);
        var playerName = stringWithoutID.Substring(0, stringWithoutID.IndexOf(",") - 1);
        
        stringWithoutID = rawJson.Substring(rawJson.IndexOf("Password") + 13);
        var playerPassword = stringWithoutID.Substring(0, stringWithoutID.IndexOf(",") - 1);
        
        stringWithoutID = rawJson.Substring(rawJson.IndexOf("Score") + 9);
        var playerMaxScore = stringWithoutID.Substring(0, stringWithoutID.IndexOf(","));
       
        stringWithoutID = rawJson.Substring(rawJson.IndexOf("Wins") + 8);
        var playerWins = stringWithoutID.Substring(0, stringWithoutID.IndexOf("}") - 1);

        loginData.playerName = playerName;
        loginData.playerPassword = playerPassword;
        loginData.playerMaxScore = int.Parse(playerMaxScore);
        loginData.playerWins = int.Parse(playerWins);

        return loginData;

    }

    public class Login
    {
        public string playerName {  get; set; }
        public string playerPassword { get; set; }
        public int playerMaxScore {  get; set; }
        public int playerWins { get; set; }
    }
}
