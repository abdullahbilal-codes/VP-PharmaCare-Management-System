using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Helpers
{
    public static class SessionManager
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.Role == "Admin"; }
        }

        public static bool IsPharmacist
        {
            get { return CurrentUser != null && CurrentUser.Role == "Pharmacist"; }
        }

        public static bool IsCashier
        {
            get { return CurrentUser != null && CurrentUser.Role == "Cashier"; }
        }

        public static bool CanManagePurchases
        {
            get { return IsAdmin || IsPharmacist; }
        }

        public static bool CanManageUsers
        {
            get { return IsAdmin; }
        }
    }
}
