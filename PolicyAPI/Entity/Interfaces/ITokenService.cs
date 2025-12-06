namespace PolicyApi.Entity.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string username);
    }
}
