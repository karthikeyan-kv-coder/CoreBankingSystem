using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CoreBankingSystem.Models
{
    public class Customer
    {
        public int CIFNumber { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string PAN { get; set; }

        [Required]
        public string Aadhaar { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public int BranchId { get; set; }
    }
}
