using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FootballBetting.Models
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public string LogoUrl { get; set; }

        [Required]
        [MaxLength(3)]
        public string Initials { get; set; }

        [Required]
        public decimal Budget { get; set; }



        [ForeignKey(nameof(TeamColor))]
        public int TeamColorId { get; set; }

        [ForeignKey(nameof(SecondColor))]
        public int SecondColorId { get; set; }

        [ForeignKey(nameof(Town))]
        public int TownId { get; set; }


        public ICollection<Game> HomeGames { get; set; } = new List<Game>();

        public ICollection<Game> AwayGames { get; set; } = new List<Game>();

        public ICollection<Player> Players { get; set; } = new List<Player>();



        public Color TeamColor { get; set; }
        public Color SecondColor { get; set; }
        public Town Town { get; set; }

    }
}
