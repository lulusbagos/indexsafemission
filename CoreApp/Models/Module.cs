using System.Dynamic;
using System.Reflection;

namespace CoreApp.Models
{
    public class Module
    {
        public static readonly string PERMIT = "PM";  // Changed from "10" to "PM"
        public static readonly string SPECIAL_PERMIT = "SPP";  // Changed from "20" to "SPP"
        public static readonly string SIMPER = "SP";  // ✅ Changed from "30" to "SP"
        public static readonly string COMMISSIONING = "CM";  // Changed from "40" to "CM"

        public static string GetName(string value)
        {
            switch (value)
            {
                case "PM": return "PERMIT";  // Updated
                case "SPP": return "SPECIAL_PERMIT";  // Updated
                case "SP": return "SIMPER";  // ✅ Updated
                case "CM": return "COMMISSIONING";  // Updated
                // Legacy support
                case "10": return "PERMIT";
                case "20": return "SPECIAL_PERMIT";
                case "30": return "SIMPER";
                case "40": return "COMMISSIONING";
                default: return "Unknown";
            }
        }

        public static string GetValue(string moduleName)
        {
            switch (moduleName)
            {
                case "PERMIT": return "PM";  // Updated
                case "SPECIAL_PERMIT": return "SPP";  // Updated
                case "SIMPER": return "SP";  // ✅ Updated
                case "COMMISSIONING": return "CM";  // Updated
                default: return "Unknown";
            }
        }

        public static List<object> GetList()
        {
            var modules = new List<object>();

            // Get all the static fields in the Module class
            var fields = typeof(Module).GetFields(BindingFlags.Public | BindingFlags.Static);

            foreach (var field in fields)
            {
                modules.Add(new
                {
                    Name = field.Name,
                    Value = field.GetValue(null) // Get the value of the static field
                });
            }

            return modules;
        }
    }

    public class JenisPermit
    {
        public static readonly string PERMIT = "10";
        public static readonly string TEMPORARY = "20";
        public static readonly string VISITOR = "30";

        public static string GetName(string value)
        {
            switch (value)
            {
                case "10": return "PERMIT";
                case "20": return "TEMPORARY";
                case "30": return "VISITOR";
                default: return "Unknown";
            }
        }

        public static string GetValue(string moduleName)
        {
            switch (moduleName)
            {
                case "PERMIT": return PERMIT;
                case "TEMPORARY": return TEMPORARY;
                case "VISITOR": return VISITOR;
                default: return "Unknown";
            }
        }
    }

    public class TipePengajuan
    {
        public static readonly string BARU = "1";
        public static readonly string PERPANJANGAN = "2";
        public static readonly string SKILL_UP = "3";
        public static string GetTipeName(string value)
        {
            switch (value)
            {
                case "1": return "BARU";
                case "2": return "PERPANJANGAN";
                case "3": return "SKILL_UP";
                default: return "Unknown";
            }
        }
        public static string GetValue(string moduleName)
        {
            switch (moduleName)
            {
                case "BARU": return "1";
                case "PERPANJANGAN": return "2";
                case "SKILL_UP": return "3";
                default: return "0";
            }
        }
    }

    public class JenisKegiatan
    {
        public static readonly string BEKERJA_DI_AREA_TERBATAS = "BEKERJA_DI_AREA_TERBATAS";
        public static readonly string BEKERJA_DENGAN_PANAS = "BEKERJA_DENGAN_PANAS";
        public static readonly string BEKERJA_DIDEKAT_ATAU_DIATAS_AIR = "BEKERJA_DIDEKAT_ATAU_DIATAS_AIR";
        public static readonly string BEKERJA_DI_KETINGGIAN = "BEKERJA_DI_KETINGGIAN";
        public static readonly string BEKERJA_DIDEKAT_HANTARAN_LISTRIK = "BEKERJA_DIDEKAT_HANTARAN_LISTRIK";

        public static List<object> GetList()
        {
            var modules = new List<object>();
            var fields = typeof(JenisKegiatan).GetFields(BindingFlags.Public | BindingFlags.Static);

            foreach (var field in fields)
            {
                dynamic item = new ExpandoObject();
                item.Name = field.Name;
                item.Value = field.GetValue(null);
                modules.Add(item);
            }

            return modules;
        }
    }

    public class StatusApproval
    {
        public static readonly string CREATED = "CREATED";
        public static readonly string DRAFT = "DRAFT";
        public static readonly string APPROVED = "APPROVED";
        public static readonly string REJECTED = "REJECTED";
        public static readonly string WAITING = "WAITING";
        public static readonly string COMPLETE = "COMPLETE";
        public static readonly string REVISION = "REVISION";
        public static readonly string PRINTED = "PRINTED";
        public static readonly string CLOSED = "CLOSED";
        public static readonly string CANCELED = "CANCELED";
        public static readonly string READY_TO_PRINT = "READY_TO_PRINT";

        public static List<object> GetList()
        {
            var modules = new List<object>();

            // Get all the static fields in the Module class
            var fields = typeof(StatusApproval).GetFields(BindingFlags.Public | BindingFlags.Static);

            foreach (var field in fields)
            {
                modules.Add(new
                {
                    Name = field.Name,
                    Value = field.GetValue(null) // Get the value of the static field
                });
            }

            return modules;
        }
    }
}
