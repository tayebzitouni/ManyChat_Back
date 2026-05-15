using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.SharedDtos
{
    public class FrontEndData
    {
        public string Url { get; set; }
        public string LoginPage { get; set; }
        public string RegisterPage { get; set; }
        public string ErrorPage { get; set; }
        public string ConfirmMailPage { get; set; }
        public string ResendConfirmMailPage { get; set; }
        public string ChangePasswordPage { get; set; }
        public string ForgotPasswordPage { get; set; }
        public string ResetPasswordPage { get; set; }
    }
}