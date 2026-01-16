namespace OOD_Practice.Models
{
    // 定義角色列舉型別
    public enum Role
    {
        主管,
        專案管理師,
        工程師
    }

    public interface IEmployee
    {
        string EmployeeID { get; } // 唯讀屬性 只需要get
        string Name { get; set; }
        DateTime HireDate { get; set; }
        
        IDepartment? Department { get; } // 部門唯讀屬性 型別為部門 可null的原因為員工可能尚未被指派部門或是移除員工方法

        void SetDepartment(IDepartment? department); // 設定部門方法

        // 計算年資多載方法(多載方法指同一個方法名稱，但參數不同)
        double CalculateSeniority(); // 計算年資多載方法1 不帶參數
        double CalculateSeniority(DateTime referenceDate); // 計算年資多載方法2 帶一個日期型別的參數
    }
}
