using System;
using System.ComponentModel.DataAnnotations;

namespace GNstyle_n.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Gmail { get; set; }

        public string Telefono { get; set; }

        public DateTime FechaNacimiento { get; set; }
    }
}