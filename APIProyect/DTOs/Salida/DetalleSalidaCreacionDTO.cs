using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Salida
{
    public class DetalleSalidaCreacionDTO
    {
        [Required(ErrorMessage = "El código de producto es requerido")]
        [StringLength(50)]
        public string CodProducto { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int StockSalida { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un producto")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido")]
        public int IdProducto { get; set; }

    }
}
