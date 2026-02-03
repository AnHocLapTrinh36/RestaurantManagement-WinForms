
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public static class AppSession
    {
        public static Employee CurrentUser {  get; set; }
    }
}
