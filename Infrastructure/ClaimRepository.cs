

using StatusEngineApi.Domain.Entities;
using StatusEngineApi.Domain.Repositories;

namespace StatusEngineApi.Infrastructure
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly List<Claim> _db = new()
    {
        new Claim
        {
            Id = "1",
            Protocolo = "ABC123",
            Status = ClaimStatus.EmAnalise,
            DataCriacao = DateTime.UtcNow.AddDays(-2),
            ValorSolicitado = 1000,
            PossuiPendencias = false
        },
        new Claim
        {
            Id = "2",
            Protocolo = "RECUSADO1",
            Status = ClaimStatus.Recusado,
            DataCriacao = DateTime.UtcNow.AddDays(-5),
            ValorSolicitado = 500,
            PossuiPendencias = true
        }
    };

        public Task<Claim> GetByProtocolo(string protocolo)
        {
            var result = _db.FirstOrDefault(x => x.Protocolo == protocolo);

            return Task.FromResult(result);
        }

        public Task Save(Claim claim)
        {
            _db.Add(claim);
            return Task.CompletedTask;
        }
    }
}
