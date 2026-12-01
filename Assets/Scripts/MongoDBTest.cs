using MongoDB.Bson;
using MongoDB.Driver;
using Mono.Cecil.Cil;
using System.Collections.Generic;
using UnityEngine;


public class PlayerInfo
{
    public string playerName {  get; set; }
    public int playerScore { get; set; }
}

public class MongoDBTest : MonoBehaviour
{
    private const string MONGO_URI = "mongodb+srv://fad1004_db_user:P8yk8aEyOA1sEdz3@quizgamecluster.qrxvhtr.mongodb.net/";
    private const string DATABASE_NAME = "testDatabase";
    private MongoClient client;
    private IMongoDatabase db;
    private IMongoCollection<BsonDocument> collection;

    List<PlayerInfo> playerInfoList;

    void Start()
    {

        client = new MongoClient(MONGO_URI);
        db = client.GetDatabase(DATABASE_NAME);
        collection = db.GetCollection<BsonDocument>("QuizGameCollection");

        playerInfoList = new List<PlayerInfo>();

        SaveDataToDataBase("player", 123);
        ShowDataBaseInfo();
    }

    public async void SaveDataToDataBase(string playerName, int playerScore)
    {
        var document = new BsonDocument { { playerName, playerScore} };
        await collection.InsertOneAsync(document);
    }

    public async void ShowDataBaseInfo()
    {
        var allPlayerInfo = collection.FindAsync(new BsonDocument());
    }
}
