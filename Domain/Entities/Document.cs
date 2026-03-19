namespace StatusEngineApi.Domain.Entities
{
    public enum DocumentStatus
    {
        Pendente,
        Aprovado,
        Rejeitado
    }

    public class Document
    {
        public string Id { get; set; }

        public string Protocolo { get; set; } // ligação com Claim / Notification

        public string Tipo { get; set; } // ex: RG, CNH, Nota Fiscal

        public DocumentStatus Status { get; set; }

        public DateTime DataEnvio { get; set; }
        public DateTime? DataAnalise { get; set; }

        public bool Valido => Status == DocumentStatus.Aprovado;
    }
}
