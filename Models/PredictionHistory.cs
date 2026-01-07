using System.ComponentModel.DataAnnotations;

namespace Tudor_Coborzan_Lab4_M.Models
{
    public class PredictionHistory
    {
        [Key] // Acesta îi spune bazei de date: "Asta e Cheia Primară!"
        public int Id { get; set; }
        public float PassengerCount { get; set; }
        public float TripTimeInSecs { get; set; }
        public float TripDistance { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public float PredictedPrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
