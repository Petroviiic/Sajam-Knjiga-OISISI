using Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace WpfClient.DTO
{
    public class AuthorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string FirstName { get; set; } 
        public string LastName { get; set; }
        public string IdCardNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        // Potrebno za 8.26 - validacija sefa izdavaca (min 5 god iskustva) 
        public int YearsOfExperience { get; set; }
        // Za prikaz adrese u gridu
        public string Address { get; set; }

        public AuthorDTO(Author author) 
        {
            Id = author.Id;
            FirstName = author.FirstName;
            LastName = author.LastName;
            IdCardNumber = author.IdCardNumber;
            DateOfBirth = author.DateOfBirth;
            Email = author.Email;
            YearsOfExperience = author.YearsOfExperience;
            Address = author.Address?.ToString() ?? "";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
