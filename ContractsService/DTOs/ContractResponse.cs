namespace ContractsService.DTOs
{
    public class ContractResponse
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string PlayerFullName { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public int PlayerId { get; set; }
        public string Season { get; set; } = string.Empty;
        public decimal Salary { get; set; }
    }
}