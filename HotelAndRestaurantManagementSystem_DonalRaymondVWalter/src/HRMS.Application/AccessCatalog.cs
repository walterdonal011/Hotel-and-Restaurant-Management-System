namespace HRMS.Application;

public static class AccessCatalog
{
    public const string Admin = "Super Administrator";
    public static readonly Dictionary<string, string[]> Roles = new()
    {
        [Admin] = ["dashboard", "rooms", "reserve", "desk", "folio", "clean", "inspect", "maintain", "pos", "kitchen", "inventory", "purchase", "approve", "finance", "night", "reports", "admin", "hr", "catalog", "cashier", "guests"],
        ["Hotel General Manager"] = ["dashboard", "rooms", "reports", "approve", "finance"],
        ["Hotel Operations Manager"] = ["dashboard", "rooms", "desk", "inspect", "maintain", "reports"],
        ["Front Office Manager"] = ["dashboard", "rooms", "reserve", "desk", "folio", "guests"],
        ["Front Desk Officer"] = ["rooms", "reserve", "desk", "folio"],
        ["Receptionist"] = ["rooms", "desk", "folio"],
        ["Reservation Officer"] = ["rooms", "reserve"],
        ["Guest Relations Officer"] = ["rooms", "desk", "guests"],
        ["Housekeeping Supervisor"] = ["rooms", "clean", "inspect"],
        ["Housekeeping Staff"] = ["clean"],
        ["Maintenance Supervisor"] = ["maintain", "rooms"],
        ["Maintenance Staff"] = ["maintain"],
        ["Restaurant Manager"] = ["pos", "kitchen", "reports", "cashier"],
        ["Restaurant Cashier"] = ["pos", "cashier"],
        ["Waiter / Server"] = ["pos"],
        ["Kitchen Supervisor"] = ["kitchen", "inventory"],
        ["Kitchen Staff"] = ["kitchen"],
        ["Inventory Officer"] = ["inventory", "purchase"],
        ["Purchasing Officer"] = ["purchase"],
        ["Accountant"] = ["finance", "reports", "approve"],
        ["Human Resources Officer"] = ["hr"],
        ["Night Auditor"] = ["night", "finance", "reports"],
        ["Internal Auditor"] = ["reports"]
    };
    public static string[] Permissions => Roles[Admin];
}
public class WorkflowException(string message) : Exception(message);
