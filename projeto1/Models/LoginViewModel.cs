namespace projeto1.Models
{
    public class LoginViewModel
    {
        //encapsulamento - modificadores get; e set;
        public int id { get; set; }
        public string nome { get; set; } = String.Empty;
        public string email { get; set; } = string.Empty;
        public string senha { get; set; } = String.Empty;
        public string nivel { get; set; } = "Funcionario";
     


    }
}
