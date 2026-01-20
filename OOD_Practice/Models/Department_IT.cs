namespace OOD_Practice.Models
{
    public class Department_IT : Department
    {
        // // static屬於類別本身 不是物件
        // // readonly表示只能在宣告時或建構式中設定值
        // // 在類別第一次被使用時初始化 唯一實例
        // private static readonly Department_IT _instance = new Department_IT(); // 靜態唯讀欄位 儲存唯一實例
        // public static Department_IT Instance => _instance; // 公開靜態方法 回傳唯一實例

        // 外部不能建立此類別的實例
        // 只能透過Instance屬性取得唯一實例
        private Department_IT() : base("資訊部") // 需求1.8.2: 私有建構式 不帶參數 初始化父類別
        {
        }

        public override void AddEmployee(IEmployee employee) // 需求1.8.3: 複寫加入員工方法
        {
            // 需求1.8.3.1: 必須是沒有部門或屬於資訊部的員工才可以加入
            if (employee.Department != null && !ReferenceEquals(employee.Department, this))
            {
                throw new InvalidOperationException($"員工 {employee.Name} 已屬於 {employee.Department.Name}，只有沒有部門或屬於資訊部的員工才能加入資訊部。");
            }

            base.AddEmployee(employee); // 呼叫父類別的加入員工方法(已包含重複加入檢核)
        }
    }
}
