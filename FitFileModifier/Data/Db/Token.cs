using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitFileModifier.Data.Db { 
    public class Token { 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TokenId { get; set; }
        [Column("Token")]
        public string TokenValue { get; set; }  = ""; 
        public string TokenName { get; set; } = "";
    }
}