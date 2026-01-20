namespace OOD_Practice.Models
{
    public class Employee_IT : Employee
    {
        public Role RoleType { get; set; } // 需求1.9.5: 角色類型屬性，型別為角色列舉型別

        // base(id, name)先呼叫父類別建構式 自動加入資訊部 確保資訊部員工一定屬於資訊部
        public Employee_IT(string id, string name) : base(id, name) // 需求1.9.2: 建構式傳入員編、姓名，初始化父類別
        {
            // 需求1.9.3: 部門屬於資訊部 - 透過資訊部的AddEmployee建立雙向關聯
            Department department = new Department("資訊部");
            this.SetDepartment(department);
        }

        // internal override void SetDepartment(IDepartment? department) // 需求1.9.4: 複寫設定部門內部方法
        // {
        //     // 需求1.9.4.1: 傳入的部門只能是資訊部(或null)
        //     if (department != null && department.Name != "資訊部")
        //     {
        //         throw new InvalidOperationException("資訊部員工只能被指派至資訊部。");
        //     }
        //
        //     base.SetDepartment(department);
        // }
        
        internal void SetDepartment(IDepartment? department) // 需求1.9.4: 複寫設定部門內部方法
        {
            // 需求1.9.4.1: 傳入的部門只能是資訊部(或null)
            if (department != null && department.Name != "資訊部")
            {
                throw new InvalidOperationException("資訊部員工只能被指派至資訊部。");
            }


            IEmployee IEmployee = (IEmployee)this;
            IEmployee.SetDepartment(department);
            //base.SetDepartment(department);
        }
    }
}
