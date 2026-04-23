# 🚗 Fawry Quantum Internship Challenge - Car Factory System

## 📌 Overview
This project is an implementation of a Car Factory system using Object-Oriented Programming (OOP) principles in C#.

It demonstrates the use of design patterns such as:
- Strategy Pattern
- Factory Pattern
- Dependency Injection
- Composition over Inheritance

---

## 🏗️ System Design

### 🚗 Car
- Controls the car speed (0 → 200)
- Delegates behavior to the engine
- Supports:
  - Start
  - Stop
  - Accelerate (+20)
  - Brake (-20)
  - Change Engine

---

### ⚙️ Engines

#### 1. GasEngine
- Traditional fuel-based engine

#### 2. ElectricEngine
- Electric-powered engine

#### 3. HybridEngine
- Combines Gas & Electric engines
- Behavior:
  - Speed < 50 → Electric Engine
  - Speed ≥ 50 → Gas Engine
- Uses dynamic switching (Strategy routing)

---

### 🏭 CarFactory
- Responsible for creating cars based on engine type
- Encapsulates object creation logic

---

## 🧠 Design Patterns Used

### 🔹 Strategy Pattern
- `IEngine` acts as the strategy interface
- Different engines provide different behaviors

### 🔹 Factory Pattern
- `CarFactory` creates cars without exposing creation logic

---

## ▶️ How to Run

1. Open the project in Visual Studio
2. Run the application
3. The console will demonstrate:
   - Car operations
   - Engine switching
   - Hybrid behavior

---

## 🧪 Sample Output
