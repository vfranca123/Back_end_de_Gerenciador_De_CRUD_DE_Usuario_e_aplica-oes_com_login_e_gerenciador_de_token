using System;

namespace Api.Models.User {


    public class Permission
	{
        public string aplication { get; set; } = string.Empty;
        public Level level { get; set; }= Level.employee;
	}
}
