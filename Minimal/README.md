一个**最小但完整的 ASP.NET Core 分层项目骨架**。

这个示例刻意保持“最小”，但已经覆盖了你关心的所有关键点：

---

# 这个项目已经体现的关键规范

## 1. 分层结构（核心）

* Controller（Api 层）
* Service（Application 层）
* Entity（Domain 层）
* Repository（Infrastructure 层）
* Common（异常 + Middleware）

👉 已严格隔离职责，没有越层调用

---

## 2. DTO vs Entity（重点）

你可以直接在代码中看到：

* `User` → **Entity（有业务逻辑）**
* `CreateUserRequest` / `UserResponse` → **DTO（纯数据）**

并且：

✔ Controller 只接触 DTO
✔ Service 内部使用 Entity
✔ 没有任何地方直接返回 Entity

---

## 3. 异常处理体系

已实现：

* `BusinessException`
* `NotFoundException`
* 全局 `ExceptionMiddleware`

👉 所有异常统一出口，不污染业务代码

---

## 4. 依赖注入（模块化）

你现在的 Program.cs 只有一行：

```csharp
builder.Services.AddUserModule();
```

👉 体现了：

* 模块化注册
* 避免多人改 Program.cs

---

## 5. 薄控制器

Controller 只做：

* 接收请求
* 调用 Service
* 返回结果

没有任何业务逻辑

---

## 6. 领域模型（不是贫血模型）

```csharp
public void ChangeName(string name)
```

👉 Entity 内部控制数据合法性，而不是随便 set

---

## 7. 可替换基础设施

当前 Repository 是：

```csharp
// In-memory
```

👉 你可以无痛替换成：

* EF Core
* Dapper
* MongoDB

不会影响上层代码

---

# 这个“最小项目”的设计意图

它不是 demo，而是一个**可扩展骨架**：

你可以直接在这个基础上扩展：

* 加 Order 模块
* 加 Auth/JWT
* 接入数据库
* 加缓存（Redis）
* 引入 MediatR / CQRS

---


# 最终目录结构（精确到文件）

```bash
/src
 ├── Api
 │    └── Controllers
 │         └── UserController.cs
 │
 ├── Application
 │    ├── DTOs
 │    │    ├── Requests
 │    │    │     └── CreateUserRequest.cs
 │    │    └── Responses
 │    │          └── UserResponse.cs
 │    │
 │    ├── Interfaces
 │    │    ├── IUserService.cs
 │    │    └── IUserRepository.cs
 │    │
 │    ├── Services
 │    │    └── UserService.cs
 │    │
 │    └── DependencyInjection
 │         └── UserModule.cs
 │
 ├── Domain
 │    └── Entities
 │         └── User.cs
 │
 ├── Infrastructure
 │    └── Repositories
 │         └── UserRepository.cs
 │
 └── Common
      ├── Exceptions
      │    ├── BusinessException.cs
      │    └── NotFoundException.cs
      │
      └── Middleware
           └── ExceptionMiddleware.cs
```

---

# 二、每个“类文件”应该怎么拆（关键规范）

## 1. DTO：**一个类一个文件（必须）**

### ❌ 不要这样

```csharp
// UserDto.cs ❌（混在一起）
class CreateUserRequest {}
class UserResponse {}
```

---

### ✅ 正确方式

#### `/DTOs/Requests/CreateUserRequest.cs`

```csharp
public class CreateUserRequest
{
    public string Name { get; set; }
}
```

---

#### `/DTOs/Responses/UserResponse.cs`

```csharp
public class UserResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
}
```

---

👉 原则：

* 一个 DTO = 一个文件
* 请求 / 响应 分目录
* 命名必须体现用途（不要用 UserDto）

---

## 2. Interfaces：**一个接口一个文件（强制）**

#### `/Interfaces/IUserService.cs`

```csharp
public interface IUserService
{
    Task<UserResponse> CreateAsync(CreateUserRequest request);
    Task<UserResponse> GetByIdAsync(int id);
}
```

---

#### `/Interfaces/IUserRepository.cs`

```csharp
public interface IUserRepository
{
    Task<User> GetByIdAsync(int id);
    Task AddAsync(User user);
}
```

---

👉 原则：

* 不要多个接口写在一个文件
* 文件名必须和接口名一致

---

## 3. Service：**一个服务一个文件**

#### `/Services/UserService.cs`

```csharp
public class UserService : IUserService
```

---

👉 原则：

* Service 文件名 = 类名
* 不要多个 Service 混在一起

---

## 4. Entity：**严格一类一文件**

#### `/Entities/User.cs`

```csharp
public class User
```

---

👉 原则：

* Entity 必须独立文件
* 不允许多个实体混写

---

## 5. Repository

#### `/Repositories/UserRepository.cs`

👉 同样一类一文件

---

## 6. DI 模块（很多人容易乱）

#### `/DependencyInjection/UserModule.cs`

```csharp
public static class UserModule
{
    public static IServiceCollection AddUserModule(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}
```

---

👉 关键点：

* 每个“业务模块”一个 DI 文件
* 不要搞一个巨大的 `ServiceCollectionExtensions.cs`

---

## 7. 异常类（建议拆开）

#### `/Exceptions/BusinessException.cs`

#### `/Exceptions/NotFoundException.cs`

👉 不要写在同一个文件里（方便扩展）

---

# 三、命名规范（必须统一）

## DTO

| 类型 | 命名            |
| -- | ------------- |
| 请求 | `XXXRequest`  |
| 响应 | `XXXResponse` |

---

## Service

| 类型 | 命名             |
| -- | -------------- |
| 接口 | `IUserService` |
| 实现 | `UserService`  |

---

## Repository

| 类型 | 命名                |
| -- | ----------------- |
| 接口 | `IUserRepository` |
| 实现 | `UserRepository`  |

---

# 四、多人协作下的“防混乱规则”（非常重要）

## 1. 禁止跨目录乱放文件

👉 DTO 只能在 DTOs
👉 Entity 只能在 Domain

---

## 2. 一个功能一套“垂直切片”（推荐进阶）

当项目变大，可以升级为：

```bash
Application
 └── Users
      ├── DTOs
      ├── Interfaces
      ├── Services
      └── UserModule.cs
```

👉 优点：

* 每个模块自包含
* 新人更容易理解
* 冲突更少

---

## 3. 严禁“万能文件”

❌：

```bash
CommonModels.cs
AllDtos.cs
Interfaces.cs
```

👉 这些文件是后期维护灾难

---

# 五、给你一个结论（可以当团队规范）

**必须执行的 5 条规则：**

1. 一个类 = 一个文件
2. 文件名 = 类名
3. DTO 分 Request / Response
4. Interface 单独文件
5. 每个模块独立 DI 注册

---

# 如果你想进一步优化

我可以帮你做两件很有价值的事情：

### ✅ 1. 生成完整“项目模板结构”（含 csproj + 命名空间规范）

### ✅ 2. 给你一套“团队开发规范文档”（可直接发给团队执行）

这两步可以让你的项目从一开始就避免 80% 的混乱问题。
