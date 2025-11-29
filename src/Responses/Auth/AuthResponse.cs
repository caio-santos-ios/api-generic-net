namespace api_generic.src.Responses.Auth
{
    public class AuthResponse
    {
        public string Token {get;set;} = string.Empty; 
        public string RefreshToken  {get;set;} = string.Empty; 
        public string Role {get;set;} = string.Empty; 
        public string Id {get;set;} = string.Empty; 
    }
}