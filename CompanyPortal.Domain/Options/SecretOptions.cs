using System.ComponentModel.DataAnnotations;

namespace CompanyPortal.Domain.Options;

public sealed class SecretOptions
{
    public const string SectionName = "Secrets"; 
    

    public DatabaseSecrets ConnectionStrings { get; set; } = null!;
    public JwtSecrets JWT { get; set; } = null!;
}

public sealed class DatabaseSecrets
{
    [Required]
    public string DefaultConnection  { get; init; } = null!;
}

public sealed class JwtSecrets
{
    [Required]
    [MinLength(32)]
    public string Key { get; init; } = null!;
    
    [Required]
    public string Issuer { get; init; } = null!;
    
    [Required]
    public string Audience { get; init; } = null!;
    
    [Required]
    [Range(1, 1440)]
    public int AccessTokenExpirationMinutes { get; init; }
}


