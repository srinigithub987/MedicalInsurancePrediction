namespace CommonGatewayApi.Entities.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string username);
    }
}
