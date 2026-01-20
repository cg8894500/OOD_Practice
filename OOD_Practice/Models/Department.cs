using System;

namespace OOD_Practice.Models
{
    public class Department : IDepartment
    {
        private readonly List<IEmployee> _employees = new List<IEmployee>();


        public IReadOnlyList<IEmployee> Employees => _employees.AsReadOnly(); // 實作員工清單 只讀屬性
        
        //public IReadOnlyList<IEmployee> Employees3 { get {return _employees;} } // 實作員工清單 只讀屬性
        //public IList<IEmployee> Employees2 => _employees; // 實作員工清單 只讀屬性
       
        //public IEmployee[] Employees4 { get {return _employees.ToArray();} } // 實作員工清單 只讀屬性
        
        public string Name { get; } // 實作部門名稱 唯讀屬性

        public Department(string departmentName) // 傳入部門名稱的建構式
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("部門名稱不可為空", nameof(departmentName)); // 檢查部門名稱不可為空或空白

            Name = departmentName;
        }

        public virtual void AddEmployee(IEmployee employee) // 實作新增員工方法 允許子類別覆寫
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), "員工不可為空");
            }

            if (employee.Department != null && !ReferenceEquals(employee.Department, this))
            {
                throw new InvalidOperationException("員工已屬於其他部門");
            }

            if (_employees.Contains(employee))
            {
                throw new InvalidOperationException("員工已存在於此部門");
            }

            _employees.Add(employee);

            employee.SetDepartment(this); // 雙向關聯 設定員工的部門為此部門 為了維持資料一致性
        }

        public virtual void RemoveEmployee(IEmployee employee) // 實作移除員工方法 允許子類別覆寫
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), "員工不可為空");
            }
            _employees.Remove(employee);

            employee.SetDepartment(null); // 雙向關聯 移除時 同步將員工部門關聯設定為null 為了維持資料一致性
        }
    }
}
