// using Microsoft.AspNetCore.Mvc;
// using OOD_Practice.Models;
//
// namespace OOD_Practice.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class TestController : ControllerBase
//     {
//         /// <summary>
//         /// 測試1: 建立一般部門和員工
//         /// </summary>
//         [HttpGet("test1-basic-department")]
//         public IActionResult Test1_BasicDepartment()
//         {
//             try
//             {
//                 // 建立人資部
//                 var hrDept = new Department("人資部");
//
//                 // 建立員工
//                 var emp1 = new Employee("E001", "張三");
//                 var emp2 = new Employee("E002", "李四");
//
//                 // 加入員工到部門
//                 hrDept.AddEmployee(emp1);
//                 hrDept.AddEmployee(emp2);
//
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "建立一般部門成功",
//                     department = hrDept.Name,
//                     employeeCount = hrDept.Employees.Count,
//                     employees = hrDept.Employees.Select(e => new
//                     {
//                         e.EmployeeID,
//                         e.Name,
//                         e.HireDate,
//                         Department = e.Department?.Name
//                     })
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, error = ex.Message });
//             }
//             
//         }
//
//         /// <summary>
//         /// 測試2: 資訊部單例模式
//         /// </summary>
//         [HttpGet("test2-it-department-singleton")]
//         public IActionResult Test2_ITDepartmentSingleton()
//         {
//             try
//             {
//                 // 取得資訊部實例
//                 var itDept1 = Department_IT.Instance;
//                 var itDept2 = Department_IT.Instance;
//
//                 // 驗證是否為同一個實例
//                 bool isSameInstance = ReferenceEquals(itDept1, itDept2);
//
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "資訊部單例模式驗證",
//                     isSingleton = isSameInstance,
//                     departmentName = itDept1.Name,
//                     employeeCount = itDept1.Employees.Count
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// 測試3: 建立資訊部員工（自動加入資訊部）
//         /// </summary>
//         [HttpGet("test3-it-employee")]
//         public IActionResult Test3_ITEmployee()
//         {
//             try
//             {
//                 // 建立資訊部員工（建構式會自動加入資訊部）
//                 var itEmp = new Employee_IT("IT001", "王工程師");
//                 itEmp.RoleType = Role.工程師;
//
//                 var itDept = Department_IT.Instance;
//
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "資訊部員工自動加入資訊部",
//                     employee = new
//                     {
//                         itEmp.EmployeeID,
//                         itEmp.Name,
//                         itEmp.RoleType,
//                         Department = itEmp.Department?.Name
//                     },
//                     departmentEmployeeCount = itDept.Employees.Count
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// 測試4: 計算年資功能
//         /// </summary>
//         [HttpGet("test4-calculate-seniority")]
//         public IActionResult Test4_CalculateSeniority()
//         {
//             try
//             {
//                 var emp = new Employee("E003", "資深員工");
//
//                 // 設定到職日為一年前
//                 emp.HireDate = DateTime.Now.AddYears(-1);
//
//                 // 測試兩種多載方法
//                 var seniorityNow = emp.CalculateSeniority();
//                 var seniorityAtDate = emp.CalculateSeniority(DateTime.Now.AddMonths(6));
//
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "年資計算測試",
//                     employeeName = emp.Name,
//                     hireDate = emp.HireDate,
//                     seniorityNow = $"{seniorityNow} 年",
//                     seniorityIn6Months = $"{seniorityAtDate} 年"
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// 測試5: 防呆驗證 - 空白部門名稱
//         /// </summary>
//         [HttpGet("test5-validation-empty-department")]
//         public IActionResult Test5_ValidationEmptyDepartment()
//         {
//             try
//             {
//                 var dept = new Department(""); // 應該拋出例外
//                 return BadRequest(new { success = false, message = "驗證失敗：應該要拋出例外" });
//             }
//             catch (ArgumentException ex)
//             {
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "驗證成功：正確拋出例外",
//                     exceptionType = ex.GetType().Name,
//                     exceptionMessage = ex.Message
//                 });
//             }
//         }
//
//         /// <summary>
//         /// 測試6: 防呆驗證 - 員工重複加入同一部門
//         /// </summary>
//         [HttpGet("test6-validation-duplicate-employee")]
//         public IActionResult Test6_ValidationDuplicateEmployee()
//         {
//             try
//             {
//                 var dept = new Department("財務部");
//                 var emp = new Employee("E004", "會計師");
//
//                 dept.AddEmployee(emp);
//                 dept.AddEmployee(emp); // 第二次加入應該拋出例外
//
//                 return BadRequest(new { success = false, message = "驗證失敗：應該要拋出例外" });
//             }
//             catch (InvalidOperationException ex)
//             {
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "驗證成功：防止重複加入",
//                     exceptionType = ex.GetType().Name,
//                     exceptionMessage = ex.Message
//                 });
//             }
//         }
//
//         /// <summary>
//         /// 測試7: 防呆驗證 - 員工已屬於其他部門
//         /// </summary>
//         [HttpGet("test7-validation-employee-in-another-department")]
//         public IActionResult Test7_ValidationEmployeeInAnotherDepartment()
//         {
//             try
//             {
//                 var hrDept = new Department("人資部");
//                 var financeDept = new Department("財務部");
//                 var emp = new Employee("E005", "多才多藝員工");
//
//                 hrDept.AddEmployee(emp);
//                 financeDept.AddEmployee(emp); // 應該拋出例外
//
//                 return BadRequest(new { success = false, message = "驗證失敗：應該要拋出例外" });
//             }
//             catch (InvalidOperationException ex)
//             {
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "驗證成功：防止員工同時屬於多個部門",
//                     exceptionType = ex.GetType().Name,
//                     exceptionMessage = ex.Message
//                 });
//             }
//         }
//
//         /// <summary>
//         /// 測試8: 資訊部驗證 - 只能加入沒有部門或已屬於資訊部的員工
//         /// </summary>
//         [HttpGet("test8-it-department-validation")]
//         public IActionResult Test8_ITDepartmentValidation()
//         {
//             try
//             {
//                 var hrDept = new Department("人資部");
//                 var emp = new Employee("E006", "人資專員");
//                 hrDept.AddEmployee(emp);
//
//                 var itDept = Department_IT.Instance;
//                 itDept.AddEmployee(emp); // 應該拋出例外
//
//                 return BadRequest(new { success = false, message = "驗證失敗：應該要拋出例外" });
//             }
//             catch (InvalidOperationException ex)
//             {
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "驗證成功：資訊部只能加入無部門或已屬於資訊部的員工",
//                     exceptionType = ex.GetType().Name,
//                     exceptionMessage = ex.Message
//                 });
//             }
//         }
//
//         /// <summary>
//         /// 測試9: 資訊部員工驗證 - 不能被指派到其他部門
//         /// </summary>
//         [HttpGet("test9-it-employee-validation")]
//         public IActionResult Test9_ITEmployeeValidation()
//         {
//             try
//             {
//                 var itEmp = new Employee_IT("IT002", "資訊工程師");
//                 var hrDept = new Department("人資部");
//
//                 hrDept.AddEmployee(itEmp); // 應該拋出例外
//
//                 return BadRequest(new { success = false, message = "驗證失敗：應該要拋出例外" });
//             }
//             catch (InvalidOperationException ex)
//             {
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "驗證成功：資訊部員工無法轉調其他部門",
//                     exceptionType = ex.GetType().Name,
//                     exceptionMessage = ex.Message
//                 });
//             }
//         }
//
//         /// <summary>
//         /// 測試10: 移除員工功能
//         /// </summary>
//         [HttpGet("test10-remove-employee")]
//         public IActionResult Test10_RemoveEmployee()
//         {
//             try
//             {
//                 var dept = new Department("行銷部");
//                 var emp = new Employee("E007", "行銷專員");
//
//                 dept.AddEmployee(emp);
//                 int countAfterAdd = dept.Employees.Count;
//                 string deptBeforeRemove = emp.Department?.Name ?? "無";
//
//                 dept.RemoveEmployee(emp);
//                 int countAfterRemove = dept.Employees.Count;
//                 string deptAfterRemove = emp.Department?.Name ?? "無";
//
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "移除員工測試",
//                     countAfterAdd,
//                     deptBeforeRemove,
//                     countAfterRemove,
//                     deptAfterRemove,
//                     isRemovedSuccessfully = countAfterAdd == 1 && countAfterRemove == 0 && deptAfterRemove == "無"
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// 測試11: 介面式多型
//         /// </summary>
//         [HttpGet("test11-polymorphism")]
//         public IActionResult Test11_Polymorphism()
//         {
//             try
//             {
//                 // 使用介面型別接收不同實作
//                 IEmployee emp1 = new Employee("E008", "一般員工");
//                 IEmployee emp2 = new Employee_IT("IT003", "資訊部員工");
//
//                 IDepartment dept1 = new Department("業務部");
//                 IDepartment dept2 = Department_IT.Instance;
//
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "介面式多型測試",
//                     employee1 = new { Type = emp1.GetType().Name, emp1.Name },
//                     employee2 = new { Type = emp2.GetType().Name, emp2.Name },
//                     department1 = new { Type = dept1.GetType().Name, dept1.Name },
//                     department2 = new { Type = dept2.GetType().Name, dept2.Name }
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// 測試12: 完整情境測試
//         /// </summary>
//         [HttpGet("test12-complete-scenario")]
//         public IActionResult Test12_CompleteScenario()
//         {
//             try
//             {
//                 // 建立多個部門
//                 var itDept = Department_IT.Instance;
//                 var hrDept = new Department("人資部");
//                 var salesDept = new Department("業務部");
//
//                 // 建立不同類型的員工
//                 var itManager = new Employee_IT("IT001", "資訊主管") { RoleType = Role.主管 };
//                 var itPm = new Employee_IT("IT002", "專案經理") { RoleType = Role.專案管理師 };
//                 var itDev = new Employee_IT("IT003", "軟體工程師") { RoleType = Role.工程師 };
//
//                 var hrEmp = new Employee("HR001", "人資專員");
//                 hrDept.AddEmployee(hrEmp);
//
//                 var salesEmp = new Employee("SA001", "業務代表");
//                 salesDept.AddEmployee(salesEmp);
//
//                 // 設定到職日期
//                 itManager.HireDate = DateTime.Now.AddYears(-5);
//                 hrEmp.HireDate = DateTime.Now.AddYears(-3);
//
//                 return Ok(new
//                 {
//                     success = true,
//                     message = "完整情境測試",
//                     departments = new object[]
//                     {
//                         new
//                         {
//                             Name = itDept.Name,
//                             EmployeeCount = itDept.Employees.Count,
//                             Employees = itDept.Employees.Select(e => new
//                             {
//                                 e.EmployeeID,
//                                 e.Name,
//                                 Role = (e as Employee_IT)?.RoleType.ToString() ?? "N/A",
//                                 Seniority = $"{e.CalculateSeniority()} 年"
//                             })
//                         },
//                         new
//                         {
//                             Name = hrDept.Name,
//                             EmployeeCount = hrDept.Employees.Count,
//                             Employees = hrDept.Employees.Select(e => new
//                             {
//                                 e.EmployeeID,
//                                 e.Name,
//                                 Role = "N/A",
//                                 Seniority = $"{e.CalculateSeniority()} 年"
//                             })
//                         },
//                         new
//                         {
//                             Name = salesDept.Name,
//                             EmployeeCount = salesDept.Employees.Count,
//                             Employees = salesDept.Employees.Select(e => new
//                             {
//                                 e.EmployeeID,
//                                 e.Name,
//                                 Role = "N/A",
//                                 Seniority = $"{e.CalculateSeniority()} 年"
//                             })
//                         }
//                     }
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { success = false, error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// 執行所有測試
//         /// </summary>
//         [HttpGet("run-all-tests")]
//         public IActionResult RunAllTests()
//         {
//             var results = new List<object>();
//
//             // 執行每個測試並收集結果
//             var tests = new (string name, Func<IActionResult> test)[]
//             {
//                 ("測試1: 建立一般部門和員工", Test1_BasicDepartment),
//                 ("測試2: 資訊部單例模式", Test2_ITDepartmentSingleton),
//                 ("測試3: 建立資訊部員工", Test3_ITEmployee),
//                 ("測試4: 計算年資功能", Test4_CalculateSeniority),
//                 ("測試5: 防呆驗證-空白部門名稱", Test5_ValidationEmptyDepartment),
//                 ("測試6: 防呆驗證-員工重複加入", Test6_ValidationDuplicateEmployee),
//                 ("測試7: 防呆驗證-員工已屬於其他部門", Test7_ValidationEmployeeInAnotherDepartment),
//                 ("測試8: 資訊部驗證", Test8_ITDepartmentValidation),
//                 ("測試9: 資訊部員工驗證", Test9_ITEmployeeValidation),
//                 ("測試10: 移除員工功能", Test10_RemoveEmployee),
//                 ("測試11: 介面式多型", Test11_Polymorphism),
//                 ("測試12: 完整情境測試", Test12_CompleteScenario)
//             };
//
//             foreach (var (name, test) in tests)
//             {
//                 try
//                 {
//                     var result = test();
//                     results.Add(new { testName = name, status = "✓ 通過", result });
//                 }
//                 catch (Exception ex)
//                 {
//                     results.Add(new { testName = name, status = "✗ 失敗", error = ex.Message });
//                 }
//             }
//
//             var passedCount = results.Count(r => ((dynamic)r).status.Contains("✓"));
//             var totalCount = results.Count;
//
//             return Ok(new
//             {
//                 summary = $"測試完成: {passedCount}/{totalCount} 通過",
//                 results
//             });
//         }
//     }
// }
