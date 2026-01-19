using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants
{
    public static class AppMessages
    {
        public const string INSERTED = "Inserted Successfully";
        public const string UPDATED = "Updated Successfully";
        public const string DELETED = "Deleted Successfully";
        public const string INVALID_ID = "This is invalid Id";
        public const string INVALID_PRICE = "This is invalid Price";
        public const string INAVILD_PAGING = "Inavild Page Size and Page Index";
        public const string NULL_DATA = "Can't find this data in the table!";
        public const string INTERNAL_SERVER = "Internal Server Error";
        public const string NOT_FOUND = "Not Found";
        public const string BAD_REQUEST = "Bad Request";
        public const string UNAUTHORIZED = "Unauthorized";
        public const string REGISTERED_EMAIL = "Email is already registered!";
        public const string REGESTERED_USER = "Username is already registered!";
        public const string INVALID_CREDIENTIALS = "This is Invaild Credientials";
        public const string INVALID_IDorRole = "Invalid user ID or Role";
        public const string ASSIGNED_ROLE = "User already assigned to this role";
        public const string WRONG = "Something went wrong";
        public const string INVALID_TOKEN = "Invalid token";
        public const string INACTIVE_TOKEN = "Inactive token";
        public const string INVALID_EMAIL = "This is invalid Email";
        public const string FAILDE_USER_DELETE = "Can't delete this User!";
        public const string UNAUTHENTICATED = "Token is not authenticated";
        public const string REQUIRED_TOKEN = "Token is required!";
        public const string NOTFOUND_USER = "Can't find User!";
        public const string LOGOUT = "Logged out successfully";
    }
}
