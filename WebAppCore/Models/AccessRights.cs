namespace WebAppCore.Models
{
    public class AccessRights
    {
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

    public class RoleMaster
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }

    public class RoleMenuAccess
    {
        public int AccessId { get; set; }
        public int RoleId { get; set; }
        public int ParentMenuId { get; set; }
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

    public class RoleAccessViewModel
    {
        public int SelectedRoleId { get; set; }
        public List<RoleMaster> Roles { get; set; }
       
    }

    public class RoleMenuAccessViewModel
    {
        public int RoleId { get; set; }
        public List<RoleMaster> Roles { get; set; }
        public string RoleName { get; set; }
        public List<RoleMenuAccess> MenuAccessList { get; set; }
    }

    public class UserRoleAssignViewModel
    {
        public List<EmployeeMaster> Users { get; set; }
        public List<RoleMaster> Roles { get; set; }

        public int SelectedUserId { get; set; }
        public int SelectedRoleId { get; set; }

        public string? SelectedUserName { get; set; }
    }




}
