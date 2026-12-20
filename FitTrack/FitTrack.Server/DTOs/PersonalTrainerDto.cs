namespace FitTrack.Server.DTOs
{
    public class PersonalTrainerDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public PersonalTrainerDto() { }
        public PersonalTrainerDto(int id, string email)
        {
            Id = id;
            Email = email;
        }
    }
}
