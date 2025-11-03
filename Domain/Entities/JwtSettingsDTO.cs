namespace Domain.Entities
{
    public class JwtSettingsDTO
    {
        public string Key { get; set; } = string.Empty;

        public int ExpireMinutes { get; set; }

        public string Name { get; set; } = string.Empty;
    }

}
