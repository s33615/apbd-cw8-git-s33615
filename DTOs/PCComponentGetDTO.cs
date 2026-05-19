namespace ComputerApi.DTOs
{
    public class PCComponentGetDTO
    {
        public string ComponentCode { get; set; } = null!;
        public string ComponentName { get; set; } = null!;
        public int Amount { get; set; }
    }
}