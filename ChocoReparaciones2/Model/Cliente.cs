using System.ComponentModel.DataAnnotations;

namespace ChocoReparaciones2.Model;

public class Cliente
{
    [Key]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
    public string Nombres { get; set; }
    [Required(ErrorMessage ="El campo Apellidos es obigatorio")]
    public string Apellidos { get; set; }
    //maybe string for cedula
    [Required(ErrorMessage = "El campo Cedula es obigatorio")]
    public int Cedula { get; set; }
    [Required(ErrorMessage = "El campo Telefono es obigatorio")]
    public string Telefono { get; set; }
    public string? TelefonoSecundario { get; set; }
    public String? Email  { get; set; }
    [Required(ErrorMessage = "El campo Direccion es obigatorio")]

    public string Direccion { get; set; }

}
