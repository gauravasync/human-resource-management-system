using Microsoft.Data.SqlClient;
using System.Data;
using WebAppCore.Helpers;
using WebAppCore.Models;

namespace WebAppCore.Data
{
    public class DataAccessLayer
    {
        private readonly DatabaseHelper _db;

        #region Constructort
        public DataAccessLayer(DatabaseHelper db)
        {
            _db = db;
        }
        #endregion

        #region Main Menu
        public List<MenuMaster> GetAllMenus()
        {
            var menus = new List<MenuMaster>();
            var dt = _db.ExecuteReader("[dbo].[MAIN_MEMUMASTER_SELECT]");

            foreach (DataRow row in dt.Rows)
            {
                menus.Add(new MenuMaster
                {
                    MenuId = Convert.ToInt32(row["MENUID"]),
                    MenuName = row["MENU_NAME"].ToString(),
                    ControllerName = row["CONTROLLER_NAME"].ToString(),
                    ActionName = row["ACTION_NAME"].ToString(),
                    AreaName = row["AREA_NAME"].ToString(),
                    IconClass = row["ICON_CLASS"].ToString(),
                    ParentMenuId = row["PARENT_MENUID"] == DBNull.Value ? null : Convert.ToInt32(row["PARENT_MENUID"]),
                    DisplayOrder = Convert.ToInt32(row["DESPLAY_ORDER"]),
                    IsActive = Convert.ToBoolean(row["ISACTIVE"])
                });
            }

            return menus;
        }
        #endregion

        #region [Get Menu By User]
        public List<MenuMaster> GetMenusByUser(int userId)
        {
            var menus = new List<MenuMaster>();

            SqlParameter[] parameters =
            {
                new SqlParameter("@USERID", userId)
            };

            var dt = _db.ExecuteReader("[dbo].[GET_MENUS_BY_USER]", parameters);

            foreach (DataRow row in dt.Rows)
            {
                menus.Add(new MenuMaster
                {
                    MenuId = Convert.ToInt32(row["MENUID"]),
                    MenuName = row["MENU_NAME"].ToString(),
                    ControllerName = row["CONTROLLER_NAME"].ToString(),
                    ActionName = row["ACTION_NAME"].ToString(),
                    AreaName = row["AREA_NAME"].ToString(),
                    IconClass = row["ICON_CLASS"].ToString(),
                    ParentMenuId = row["PARENT_MENUID"] == DBNull.Value ? null : Convert.ToInt32(row["PARENT_MENUID"]),
                    DisplayOrder = Convert.ToInt32(row["DESPLAY_ORDER"])
                });
            }

            return menus;
        }
        #endregion

        #region [Get Page Access Rights]
        public AccessRights GetPageRights(int userId, string controller, string action)
        {
            SqlParameter[] parameters =
            {
                  new SqlParameter("@USERID", userId),
                 new SqlParameter("@Controller", controller),
                 new SqlParameter("@Action", action)
            };

            DataTable dt = _db.ExecuteReader("[dbo].[GET_PAGE_RIGHTS]", parameters);

            if (dt.Rows.Count == 0)
                return new AccessRights { CanView = false };

            DataRow row = dt.Rows[0];

            return new AccessRights
            {
                CanView = Convert.ToBoolean(row["CAN_VIEW"]),
                CanAdd = Convert.ToBoolean(row["CAN_ADD"]),
                CanEdit = Convert.ToBoolean(row["CAN_EDIT"]),
                CanDelete = Convert.ToBoolean(row["CAN_DELETE"])
            };
        }
        #endregion

        #region Role Menu Access Management        
        public List<RoleMaster> GetAllRoles()
        {
            var roles = new List<RoleMaster>();
            var dt = _db.ExecuteReader("[dbo].[GET_ALL_ROLES]");

            foreach (DataRow row in dt.Rows)
            {
                roles.Add(new RoleMaster
                {
                    RoleId = Convert.ToInt32(row["ROLEID"]),
                    RoleName = row["ROLENAME"].ToString()
                });
            }

            return roles;
        }

        // Get Role Menu Access for a specific role
        public List<RoleMenuAccess> GetRoleMenuAccess(int roleId)
        {
            var accessList = new List<RoleMenuAccess>();

            SqlParameter[] parameters =
            {
                 new SqlParameter("@ROLEID", roleId)
            };

            var dt = _db.ExecuteReader("[dbo].[GET_ROLE_MENU_ACCESS]", parameters);

            foreach (DataRow row in dt.Rows)
            {
                accessList.Add(new RoleMenuAccess
                {
                    //AccessId = Convert.ToInt32(row["ACCESSID"]),
                    RoleId = Convert.ToInt32(row["ROLEID"]),
                    MenuId = Convert.ToInt32(row["MENUID"]),
                    MenuName = row["MENU_NAME"].ToString(),
                    CanView = Convert.ToBoolean(row["CAN_VIEW"]),
                    CanAdd = Convert.ToBoolean(row["CAN_ADD"]),
                    CanEdit = Convert.ToBoolean(row["CAN_EDIT"]),
                    CanDelete = Convert.ToBoolean(row["CAN_DELETE"])
                });
            }

            return accessList;
        }

        // Save Role Menu Access (Insert/Update)
        public void SaveRoleMenuAccess(List<RoleMenuAccess> accessList)
        {
            foreach (var access in accessList)
            {
                SqlParameter[] parameters =
                {
            new SqlParameter("@ROLEID", access.RoleId),
            new SqlParameter("@MENUID", access.MenuId),
            new SqlParameter("@CAN_VIEW", access.CanView),
            new SqlParameter("@CAN_ADD", access.CanAdd),
            new SqlParameter("@CAN_EDIT", access.CanEdit),
            new SqlParameter("@CAN_DELETE", access.CanDelete)
        };

                _db.ExecuteNonQuery("[dbo].[SAVE_ROLE_MENU_ACCESS]", parameters);
            }
        }

        #endregion

        #region [Get users with assigned roles]
        public List<EmployeeMaster> GetUsersWithRoles()
        {
            var users = new List<EmployeeMaster>();
            var dt = _db.ExecuteReader("[dbo].[GET_USER_WITH_ROLE]");

            foreach (DataRow row in dt.Rows)
            {
                users.Add(new EmployeeMaster
                {
                    USERID = Convert.ToInt32(row["USERID"]),
                    EMP_NAME = row["EMP_NAME"].ToString(),
                    EMP_CODE = row["EMP_CODE"].ToString(),
                    Role = Convert.ToInt32(row["ROLEID"])
                });
            }

            return users;
        }
        #endregion

        #region [Save User Role]
        public void SaveUserRole(int userId, int roleId)
        {
            SqlParameter[] parameters = {
        new SqlParameter("@USERID", userId),
        new SqlParameter("@ROLEID", roleId)
        };

            _db.ExecuteNonQuery("[dbo].[SAVE_USER_ROLE]", parameters);
        }
        #endregion


        #region Get All Plants
        public List<Plant> GetAllPlants()
        {
            var plants = new List<Plant>();
            var dt = _db.ExecuteReader("[dbo].[GET_PLANT_MASTER]");

            foreach (DataRow row in dt.Rows)
            {
                plants.Add(new Plant
                {
                    ID = Convert.ToInt32(row["ID"]),
                    PLANT_NAME = row["PLANT_NAME"].ToString()
                });
            }

            return plants;
        }
        #endregion

        #region Get All Employees
        public List<EmployeeMaster> GetAllEmployees()
        {
            var employees = new List<EmployeeMaster>();
            var dt = _db.ExecuteReader("[dbo].[GET_EMPLOYEES_MASTER]");

            foreach (DataRow row in dt.Rows)
            {
                employees.Add(new EmployeeMaster
                {
                    USERID = Convert.ToInt32(row["USERID"]),
                    EMP_CODE = row["EMP_CODE"].ToString(),
                    EMP_NAME = row["EMP_NAME"].ToString(),
                    PLANTID = Convert.ToInt32(row["PLANTID"]),
                    PLANT_NAME = row["PLANT_NAME"].ToString(),
                    ProfilePhoto = row["ProfilePhoto"].ToString()
                });
            }

            return employees;
        }
        #endregion

        #region Insert / Update Employee
        public void InsertUpdateEmployee(EmployeeMaster emp)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@USERID", emp.USERID),
                new SqlParameter("@EMP_CODE", emp.EMP_CODE),
                new SqlParameter("@EMP_NAME", emp.EMP_NAME),
                new SqlParameter("@PLANTID", emp.PLANTID),
                new SqlParameter("@IS_ACTIVE", 1),
                new SqlParameter("@PROFILE_PHOTO",(object?)emp.ProfilePhoto ?? DBNull.Value),
                new SqlParameter("@PASSWORD", (object?)emp.EncryptedPassword ?? DBNull.Value)
            };

            _db.ExecuteNonQuery("[dbo].[INSERTUPDATE_EMPLOYEE_MASETR]", parameters);
        }
        #endregion

        #region Delete Employee
        public void DeleteEmployee(int userid)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@USERID", userid)
            };

            _db.ExecuteNonQuery("[dbo].[DELETE_EMPLOYEE_MASTER]", parameters);
        }
        #endregion

        #region Check if Employee Code Exists
        public bool EmployeeCodeExists(string empCode, int userId = 0)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@EMP_CODE", empCode),
                new SqlParameter("@USERID", userId)
        };

            object result = _db.ExecuteScalar("[dbo].[CHECK_EMPLOYEE_CODE_EXISTS]", parameters);
            return Convert.ToInt32(result) == 1;
        }
        #endregion

        #region User Login
        public EmployeeMaster? LoginUser(Login login)
        {
            SqlParameter[] parameters =
            {
                new("@Username", login.EMP_CODE)
            };

            DataTable dt = _db.ExecuteReader("[dbo].[sp_LoginUser]", parameters);

            if (dt.Rows.Count == 0)
                return null;

            string encryptedFromDb = dt.Rows[0]["Password"]?.ToString();
            string decryptedPassword = EncryptionHelper.Decrypt(encryptedFromDb);

            if (decryptedPassword != login.Password)
                return null;

            return new EmployeeMaster
            {
                USERID = Convert.ToInt32(dt.Rows[0]["USERID"]),
                EMP_CODE = dt.Rows[0]["EMP_CODE"].ToString(),
                EMP_NAME = dt.Rows[0]["EMP_NAME"].ToString(),
                PLANTID = Convert.ToInt32(dt.Rows[0]["PLANTID"]),
                ProfilePhoto = dt.Rows[0]["ProfilePhoto"]?.ToString(),
                Role = Convert.ToInt32(dt.Rows[0]["ROLEID"])
            };
        }


        #endregion

        #region Thought of Day
        public Thought GetThoughtOfTheDay()
        {
            Thought thought = null;
            var dt = _db.ExecuteReader("[dbo].[GET_THOUGHTOF_THEDAY]");
            foreach (DataRow dr in dt.Rows)
            {
                thought = new Thought
                {
                    ThoughtId = Convert.ToInt32(dr["THOUGHTID"]),
                    ThoughtText = dr["THOUGHT_TEXT"].ToString(),
                    Modifiedby = dr["MODIFIEDBY"].ToString()
                };
            }
            return thought;
        }
        #endregion

    }
}
