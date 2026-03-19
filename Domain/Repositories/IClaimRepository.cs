using StatusEngineApi.Domain.Entities;

namespace StatusEngineApi.Domain.Repositories
{
    public interface IClaimRepository
    {
        Task Save(Claim claim);
        Task<Claim> GetByProtocolo(string protocolo);
    }
}
