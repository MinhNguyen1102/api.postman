# API Quản Lý Sản Phẩm - ASP.NET Web API

## Mô tả

API quản lý sản phẩm được xây dựng bằng ASP.NET, hỗ trợ thêm mới và truy vấn sản phẩm theo ID.

## Các API Endpoints

### 1. POST /api/products - Thêm mới sản phẩm

**Request:**
```
POST https://localhost:{port}/api/products
Content-Type: application/json
```

**Body (JSON):**
```json
{
    "Name": "Laptop Dell",
    "Price": 15000000
}
```

**Response thành công (201 Created):**
```json
{
    "Success": true,
    "Message": "Thêm sản phẩm thành công.",
    "Data": {
        "Id": 1,
        "Name": "Laptop Dell",
        "Price": 15000000
    }
}
```

**Response lỗi validate (400 Bad Request):**
```json
{
    "Success": false,
    "Errors": [
        {
            "Field": "Name",
            "Messages": ["Tên sản phẩm phải có tối thiểu 3 ký tự."]
        },
        {
            "Field": "Price",
            "Messages": ["Giá sản phẩm phải lớn hơn 0."]
        }
    ]
}
```

### 2. GET /api/products/{id} - Lấy sản phẩm theo ID

**Request:**
```
GET https://localhost:{port}/api/products/1
```

**Response thành công (200 OK):**
```json
{
    "Success": true,
    "Data": {
        "Id": 1,
        "Name": "Laptop Dell",
        "Price": 15000000
    }
}
```

**Response không tìm thấy (404 Not Found):**
```json
{
    "Success": false,
    "Message": "Không tìm thấy sản phẩm với ID = 99."
}
```

**Response lỗi validate ID (400 Bad Request):**
```json
{
    "Success": false,
    "Errors": [
        {
            "Field": "id",
            "Messages": ["ID phải là số nguyên dương (lớn hơn 0)."]
        }
    ]
}
```

### 3. GET /api/products - Lấy tất cả sản phẩm

**Request:**
```
GET https://localhost:{port}/api/products
```

**Response (200 OK):**
```json
{
    "Success": true,
    "Data": [
        {
            "Id": 1,
            "Name": "Laptop Dell",
            "Price": 15000000
        }
    ]
}
```

---

## Hướng dẫn chạy project

```bash
cd API.PostMan
dotnet run
```

Sau khi chạy, truy cập Swagger UI tại: `https://localhost:{port}/swagger`

---

## Hướng dẫn kết nối Front-end

### Web (JavaScript / Fetch API)

**Thêm sản phẩm:**
```javascript
const response = await fetch('https://localhost:{port}/api/products', {
    method: 'POST',
    headers: {
        'Content-Type': 'application/json'
    },
    body: JSON.stringify({
        Name: 'Laptop Dell',
        Price: 15000000
    })
});
const data = await response.json();
console.log(data);
```

**Lấy sản phẩm theo ID:**
```javascript
const response = await fetch('https://localhost:{port}/api/products/1');
const data = await response.json();
console.log(data);
```

### Web (Axios)

```javascript
import axios from 'axios';

const API_URL = 'https://localhost:{port}/api/products';

// Thêm sản phẩm
const res = await axios.post(API_URL, {
    Name: 'Laptop Dell',
    Price: 15000000
});

// Lấy sản phẩm theo ID
const product = await axios.get(`${API_URL}/1`);
```

### Mobile (React Native)

```javascript
// Thêm sản phẩm
const response = await fetch('https://{your-ip}:{port}/api/products', {
    method: 'POST',
    headers: {
        'Content-Type': 'application/json'
    },
    body: JSON.stringify({
        Name: 'Laptop Dell',
        Price: 15000000
    })
});
const data = await response.json();
```

> **Lưu ý:** Khi kết nối từ mobile, thay `localhost` bằng địa chỉ IP của máy chạy API (ví dụ: `192.168.1.100`).

### Postman

1. Mở Postman
2. Tạo request mới:
   - **POST** `https://localhost:{port}/api/products`
   - Tab **Body** → chọn **raw** → chọn **JSON**
   - Nhập body:
     ```json
     {
         "Name": "Laptop Dell",
         "Price": 15000000
     }
     ```
3. Nhấn **Send**

---

## Validation Rules

| Trường | Quy tắc | Thông báo lỗi |
|--------|---------|----------------|
| Name   | Bắt buộc, tối thiểu 3 ký tự | "Tên sản phẩm là bắt buộc." / "Tên sản phẩm phải có tối thiểu 3 ký tự." |
| Price  | Bắt buộc, lớn hơn 0 | "Giá sản phẩm là bắt buộc." / "Giá sản phẩm phải lớn hơn 0." |
| ID (param) | Số nguyên dương | "ID phải là số nguyên dương (lớn hơn 0)." |
