namespace StatusEngineApi.Domain.Entities
{
    public enum ClaimStatus
    {
        Criado,
        EmAnalise,
        AguardandoDocumentos,
        Aprovado,
        Recusado
    }

    public class Claim
    {
        public string Id { get; set; }
        public string Protocolo { get; set; }

        public ClaimStatus Status { get; set; }

        public DateTime DataCriacao { get; set; }
        public DateTime? DataAnalise { get; set; }

        public decimal ValorSolicitado { get; set; }

        public bool PossuiPendencias { get; set; }
    }
}
