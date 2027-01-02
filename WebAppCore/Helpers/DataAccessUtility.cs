using WebAppCore.Data;
using WebAppCore.Models;

namespace WebAppCore.Helpers
{
    public class DataAccessUtility
    {
        private static DataAccessLayer _dal;

        // Call this method from Program.cs to inject DAL instance
        public static void Initialize(DataAccessLayer dal)
        {
            _dal = dal;
        }

        public static AccessRights GetPageRights(int userId, string controller, string action)
        {
            return _dal.GetPageRights(userId, controller, action);
        }
    }
}
