using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Proyecto_Final___Inmobiliaria.ApiInmobiliaria.models;

    public class Inmueble
    {   
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La Dirección es obligatoria")]
        [StringLength(100, ErrorMessage = "La Dirección debe tener menos de 100 caracteres")]
        public string direccion { get; set; } = "";

        [Required(ErrorMessage = "El Uso es obligatorio")]
        [RegularExpression(@"^(RESIDENCIAL|COMERCIAL)$", ErrorMessage = "El Uso debe ser 'RESIDENCIAL' o 'COMERCIAL'")]
        public string uso { get; set; } = "";

        [Required(ErrorMessage = "La cantidad de Ambientes es obligatoria")]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad de Ambientes debe ser un número positivo")]
        public int ambientes { get; set; }

        [StringLength(100, ErrorMessage = "Las Coordenadas deben tener menos de 100 caracteres")]
        public string imagen { get; set; } = "";

        [Required(ErrorMessage = "El Precio es obligatorio")]
        [Range(0, double.MaxValue, ErrorMessage = "El Precio debe ser un número positivo")]
        public decimal precio { get; set; }

        [Required(ErrorMessage = "El Estado es obligatorio")]
        [RegularExpression(@"^(DISPONIBLE|SUSPENDIDO|OCUPADO)$", ErrorMessage = "El Estado debe ser 'DISPONIBLE', 'SUSPENDIDO' o 'OCUPADO'")]
        public string estado { get; set; } = "";

        [Required(ErrorMessage = "El Propietario es obligatorio")]
        public int id_propietario { get; set; }

        [Required(ErrorMessage = "El Tipo es obligatorio")]
        public int id_tipo { get; set; }
    }
