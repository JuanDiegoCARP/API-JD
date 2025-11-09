using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Proyecto_Final___Inmobiliaria.ApiInmobiliaria.models;

 

    [Table("contrato")]
    public class Contratos
    {
        [Key]
        public int id { get; set; } // este es PK, no suele necesitar validación

        [Required(ErrorMessage = "El inquilino es obligatorio.")]
        public int id_inquilino { get; set; }

        [Required(ErrorMessage = "El inmueble es obligatorio.")]
        public int id_inmueble { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime fecha_inicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime fecha_fin { get; set; }

        [Required(ErrorMessage = "El monto mensual es obligatorio.")]
        [Range(1, double.MaxValue, ErrorMessage = "El monto mensual debe ser mayor a 0.")]
        public decimal monto_mensual { get; set; }

        [Required(ErrorMessage = "Debe registrarse quién creó el contrato.")]
        public int? id_usuario_creador { get; set; }

        public DateTime? fecha_recision { get; set; }   
        public decimal? multa { get; set; }              
        public bool? multa_pagada { get; set; } = false;

        // este puede ser null hasta que alguien finalice el contrato
        public int? id_usuario_finalizador { get; set; }
    }
