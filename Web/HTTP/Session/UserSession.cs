using System;

namespace Es.Udc.DotNet.MiniPortal.Web.HTTP.Session
{
    [Serializable]
    public class UserSession
    {
        private string login;
        private string firstName;

        public string Login
        {
            get { return login; }
            set { login = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }
    }
}