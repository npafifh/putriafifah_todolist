REST API sederhana untuk mengelola Todo List menggunakan ASP.NET Core Web API dan SQLite.

---

## 📌 Teknologi yang Digunakan

* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* SQLite
* Swagger (OpenAPI)

---

## 🚀 Cara Menjalankan Project

1. Clone repository ini

2. Buka project menggunakan Visual Studio 2022

3. Pastikan sudah menginstall:

   * .NET 8 SDK

4. Jalankan migration database:

   Buka **Package Manager Console**, lalu jalankan:

   ```
   Add-Migration InitialCreate
   Update-Database
   ```

5. Tekan **Ctrl + F5** atau klik **Run**

6. Buka Swagger di:

   ```
   https://localhost:{port}/swagger
   ```

---

## 🗄 Database

Database menggunakan **SQLite** dengan file:

```
todolist.db
```

Database dibuat menggunakan Entity Framework Core Migration.

---

## 📂 Struktur Project

```
/Controllers
/Models
/Data
```

---

## 📌 Endpoint API

### 1️⃣ Create Todo

```
POST /api/todos
```

Body:

```json
{
  "title": "Belajar ASP.NET Core"
}
```

---

### 2️⃣ Get All Todos

```
GET /api/todos
```

---

### 3️⃣ Get Todo By Id

```
GET /api/todos/{id}
```

---

### 4️⃣ Complete Todo

```
PUT /api/todos/{id}/complete
```

Mengubah status `IsCompleted` menjadi `true`.

---

### 5️⃣ Delete Todo

```
DELETE /api/todos/{id}
```

---

## ✅ Fitur

* Menggunakan async/await
* Validasi Title tidak boleh kosong
* Return HTTP Status Code sesuai standar (200, 201, 404)
* Menggunakan GUID sebagai Id
* Database SQLite

---

## 👩‍💻 Author

Afifah
