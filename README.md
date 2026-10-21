# DVLD - Driving & Vehicle Licenses Department System (v1)

## 📖 Project Overview

DVLD (Driving and Vehicle Licenses Department) is a full-stack desktop application developed as part of Course 19 on Programming Advices platform.

The system simulates real-world operations of a driving license department, including managing people, users, vehicles, applications, and licensing services.

It is built using C# and .NET Framework with Windows Forms and follows a 3-tier architecture.

🎥 **Project Demo:** [Watch the Demo Video](https://drive.google.com/file/d/1WhZNGneGEHYkNSLeV_LZonS6PHwD_vdW/view?usp=sharing)

---

## ⚙️ Features

### 👤 People & Users Management

- Add, update, and delete people
- Convert people into system users
- Manage user accounts and authentication

### 🚗 Driving Licenses

- Issue local driving licenses
- Renew expired licenses
- Replace lost or damaged licenses
- Issue international licenses (for eligible categories)

### 🧪 Tests System

Licenses are issued only after passing all required tests:

- Vision Test
- Written Test
- Street Test

### 🚦 Additional Services

- Detain and release driving licenses
- Manage application types and system services
- Manage permissions for system users
- Vehicle registration and plate management

---

## 🏗️ Architecture

The project is built using a **3-Tier Architecture**:

- Presentation Layer (Windows Forms UI)
- Business Layer
- Data Access Layer

---

## 🛠️ Technologies Used

- C# (.NET Framework)
- Windows Forms (WinForms)
- SQL Server
- ADO.NET
- 3-Tier Architecture
- Custom Authentication System

---

## 🗄️ Database Setup

There are two ways to set up the database:

### 1️⃣ Using Backup File (.bak)

- Restore the provided `.bak` file using SQL Server
- Recommended for quick setup

### 2️⃣ Using SQL Script (.sql)

- Run the provided `DVLDScript.sql`
- This will create the database schema and tables manually

👉 Choose the method that works best for you.

---

## 📦 Project Structure
