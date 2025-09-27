# 🏙️ CairoSteps API  

CairoSteps API is a **learning project** built with **.NET 8** to demonstrate how to design and implement a production-ready **RESTful API**.  

The project represents **Cairo’s regions and streets**, allowing users to:  
- Identify which **region** a street belongs to.  
- Get the **difficulty level** of walking in a specific street (Easy, Medium, Hard).  
- Access structured data that helps in evaluating the suitability of different areas for walking.  

The main purpose is to apply **Clean Architecture principles**, **best practices**, and **real-world techniques** to build a scalable and maintainable API.  

---

## 🚀 Features  

- ✅ **Entity Framework Core** with **Code First** approach & migrations.  
- ✅ **Repository Pattern** for clean separation of data access logic.  
- ✅ **Domain Driven Design (DDD)** to create domain-first models.  
- ✅ **RESTful Principles** applied in API design.  
- ✅ **Clean Code practices**, shortcuts, and tips for maintainability.  
- ✅ **Validation** in ASP.NET Core Web API using attributes and **FluentValidation**.  
- ✅ **Dependency Injection** with interfaces and abstractions.  
- ✅ **AutoMapper** for mapping between Entities and DTOs.  
- ✅ **Authentication & Role-based Authorization** with **ASP.NET Identity**.  
- ✅ **JWT Tokens** for API authentication.  
- ✅ **Role Management** (Admin/User).  
- ✅ **Filtering, Sorting, and Pagination** on data endpoints.  
- ✅ **API Versioning** to support multiple versions of the API.  
- ✅ **Swagger** and **Postman** for testing and documenting the API.  

---

## 🛠️ Tech Stack  

- [ASP.NET Core 8](https://learn.microsoft.com/en-us/aspnet/core)  
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core)  
- [AutoMapper](https://automapper.org/)  
- [ASP.NET Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)  
- [JWT Authentication](https://jwt.io/)  
- [FluentValidation](https://docs.fluentvalidation.net/)  
- [Swagger](https://swagger.io/)  
- [Postman](https://www.postman.com/)  

---

## 📂 Domain Models  

### 👤 ApplicationUser  
Represents an application user extending the built-in **ASP.NET IdentityUser**, with additional properties for customization.  
- **Id**: Unique identifier for the user.  
- **UserName**: Login username.  
- **Email**: User’s email address.  
- **PasswordHash**: Encrypted password.  
- **Roles**: Collection of roles assigned to the user (Admin, User, etc.).  
- **Name**: Additional property representing the full name of the user.  

---

### 🌍 Region  
Represents a **geographical region** within Cairo.  
- **Id**: Unique identifier of the region.  
- **Name**: Name of the region (e.g., Nasr City, Maadi).  
- **Description**: General details about the region.  
- **CreatedTime**: Record creation timestamp.  
- **UpdatedTime**: Record update timestamp.  
- **Streets**: Collection of streets that belong to this region.  

---

### 🛣️ Street  
Represents a **street** belonging to a specific region.  
- **Id**: Unique identifier of the street.  
- **Name**: Name of the street.  
- **DifficultyLevel**: Walking difficulty on this street (Easy, Medium, Hard).  
- **CreatedTime**: Record creation timestamp.  
- **UpdatedTime**: Record update timestamp.  
- **RegionId**: Foreign key linking the street to its region.  
- **Region**: Navigation property to the related region.  

---

## 📖 Purpose  

The purpose of this project is to provide a **realistic API development experience** by:  
- Building a structured and maintainable RESTful API.  
- Applying **authentication & authorization**.  
- Showcasing how to handle **domain models and their relationships**.  
- Practicing with **real-world design patterns** and techniques.  
