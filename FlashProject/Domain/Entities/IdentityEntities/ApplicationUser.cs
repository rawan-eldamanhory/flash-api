using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.IdentityEntities
{
    public class ApplicationUser : IdentityUser
    {
        public List<RefreshToken> RefreshTokens {get; set;}
    }
}
