namespace InsuCore.Shared.Models
{
    public class RoleManagement
    {
        public int roleId { get; set; }
        public RoleManagementAction action { get; set; }
        public string UserCode { get; set; }
    }
    public enum RoleManagementAction
    {   Adding,
        Removing
    }
}
