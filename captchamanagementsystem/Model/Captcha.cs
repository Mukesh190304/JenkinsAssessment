namespace CaptchaManagement
{
    public class CaptchaInfo
    {
        public int Id { get; set; }              
        public string CaptchaToken { get; set; }  
        public string Status { get; set; }        
        public string Provider { get; set; }      
    }
}
