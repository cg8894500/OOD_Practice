namespace OOD_Practice.Models
{
    public class Employee : IEmployee
    {
        public string EmployeeID { get; } // 員工編號 唯讀屬性

        public string Name { get; set; } // 員工姓名 可讀寫屬性

        public DateTime HireDate { get; set; } // 員工聘用日期 可讀寫屬性

        public IDepartment? Department { get; private set; } // 員工所屬部門 唯讀屬性 私有設定 確保只有內部或透過方法可以修改

        public Employee(string id, string name) // 建構式 傳入員工編號、姓名(聘用日期自動設為當前時間)
        {
            
            /*string.IsNullOrEmpty
            id.Trim(" ").Replace("_","").Replace("@","");
            string.IsNullOrEmpty*/
                
                
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("員編不可為空", nameof(id)); // 檢查員工編號不可為空或空白
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("姓名不可為空", nameof(name)); // 檢查員工姓名不可為空或空白
            EmployeeID = id;
            Name = name;
            HireDate = DateTime.Now;
        }

        // internal virtual void SetDepartment(IDepartment? department) // 設定部門方法 只有同專案內可呼叫(外部無法直接修改部門) 允許子類別覆寫並加入額外驗證
        // {
        //     Department = department;
        // }
        //
        // void IEmployee.SetDepartment(IDepartment? department) => SetDepartment(department); // 明確介面實作 設定部門 透過IEmployee介面呼叫時 會委派給internal方法
        //
        //

     
        void IEmployee.SetDepartment(IDepartment? department){
            Department = department;
        } // 明確介面實作 設定部門 透過IEmployee介面呼叫時 會委派給internal方法


        
        public double CalculateSeniority() // 計算年資多載方法1 不帶參數
        {
            return CalculateSeniority(DateTime.Now);
        }

        public double CalculateSeniority(DateTime referenceDate) // 計算年資多載方法2 帶一個日期型別的參數
        {
            if (referenceDate < HireDate)
            {
                throw new ArgumentNullException(nameof(referenceDate), "參考日期不可早於聘用日期");
            }
            
            double days = (referenceDate - HireDate).TotalDays;
            return Math.Round(days / 365.25, 2);
        }
    }
}
