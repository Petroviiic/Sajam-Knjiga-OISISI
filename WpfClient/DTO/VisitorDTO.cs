using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfClient.DTO
{
    public class VisitorDTO
    {
        public int Id { get; set; }
        public string MembershipCardNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public int MembershipYear { get; set; } 
        public string Status { get; set; }
        public double AverageRating { get; set; }

        public VisitorDTO(Visitor visitor)
        {
            Id = visitor.Id;
            MembershipCardNumber = visitor.MembershipCardNumber;
            FirstName = visitor.FirstName;
            LastName = visitor.LastName;
            Address = visitor.Address?.ToString() ?? "";
            MembershipYear = visitor.MembershipYear;
            Status = visitor.Status.ToString(); 
            AverageRating = visitor.AverageRating;   
        }

    }
}
