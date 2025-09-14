using System.ComponentModel.DataAnnotations;
namespace CFFILEUPLOAD.Models

{
    public class Product
    {
        [Key]
        public int PID { get; set; }
        public String NAME { get; set; }
        public String BRAND { get; set; }

        public string ImgName { get; set; }

    }
}
