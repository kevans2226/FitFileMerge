using MongoDB.Driver;
using FitFileModifier.Data.Db;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using MongoDB.Bson;

namespace FitFileModifier.Services;


public class UserService
{
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<RefreshTokenEntry> _refreshTokens; 
    public UserService(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDb:ConnectionString"]);
        var database = client.GetDatabase(config["MongoDb:Database"]);
        
        _users = database.GetCollection<User>("Users");
        _refreshTokens = database.GetCollection<RefreshTokenEntry>("RefreshTokens");
    }

    public async Task<User?> GetUser(string username)
    {
        return await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
    }

    public async Task<bool> RegisterUser(string username, string password, CancellationToken cancellation = default)
    {
        if (await GetUser(username) is not null) return false;

        var passwordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        var user = new User { Username = username, PasswordHash = passwordHash, Id = ObjectId.GenerateNewId().ToString() };
        await _users.InsertOneAsync(user, cancellation);
        return true;
    }

    public async Task<bool> ValidateUser(string username, string password)
    {
        var user = await GetUser(username);
        if (user == null) return false;

        var passwordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        return user.PasswordHash == passwordHash;
    }
    
    public async Task<RefreshTokenEntry> GetRefreshToken(string refreshToken, CancellationToken cancellation = default)
    {
        var filter = Builders<BsonDocument>.Filter.Eq("Token", refreshToken);
        var result = await _refreshTokens.Find(r => r.Token == refreshToken).FirstOrDefaultAsync(cancellation);
        await _refreshTokens.DeleteOneAsync(r => r.Token == refreshToken, cancellation);
        
        return result;
    }

    public async Task<RefreshTokenEntry> SaveRefreshToken(string userName, string refresh, DateTime expiryTime, CancellationToken cancellation = default)
    {
        // Delete All Old Refresh tokens for users 
        await _refreshTokens.DeleteManyAsync(r => r.Username == userName, cancellation);
        
        var refreshToken = new RefreshTokenEntry()
        {
            Token = refresh, 
            Username = userName, 
            ExpiryDate = expiryTime
        };
        
        await _refreshTokens.InsertOneAsync(refreshToken, cancellation);

        return refreshToken; 
    }
}
