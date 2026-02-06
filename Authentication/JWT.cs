namespace E_CommerceApi.Authentication
{
    public class JWT
    {
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int Duration { get; set; }
        public string Key { get; set; }
    }
}
