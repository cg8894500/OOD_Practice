namespace OOD_Practice.Models
{
    public interface IDepartment
    {
        string Name { get; } // 唯讀屬性 只需要get

        IReadOnlyList<IEmployee> Employees { get; } // IReadOnlyList<>為僅限讀取 只能取得不能設定

        void AddEmployee(IEmployee employee); // 加入員工方法
        void RemoveEmployee(IEmployee employee); // 移除員工方法
    }
}