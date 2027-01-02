namespace WebAppCore.Models
{
    public class MenuMaster
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string? AreaName { get; set; }
        public string? IconClass { get; set; }
        public int? ParentMenuId { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
