using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CFFILEUPLOAD.Models
{
    public class VMProduct
    {
        [Key]
        [Required]
        public int PID { get; set; }
        [Required(ErrorMessage = "Please the Product Name !")]
        [DisplayName("PRODUCT NAME")]

        public String NAME { get; set; }
        public String BRAND { get; set; }


        [Required(ErrorMessage = "Please Upload the Product Image")]
        public IFormFile ImgName { get; set; }
    }
}
