# Fawry Quantum Internship Challenge - Car Factory System

## Overview
This project implements a Car Factory system using Object-Oriented Programming in C#.

It demonstrates:
- Clean OOP Design
  
---

## System Components

### Car
- Controls car speed (0 to 200)
- Supports:
  - Start
  - Stop
  - Accelerate (+20)
  - Brake (-20)
  - Change Engine

---

### Engines

#### GasEngine
- Standard fuel-based engine

#### ElectricEngine
- Electric-powered engine

#### HybridEngine
- Combines Gas and Electric engines
- Behavior:
  - Speed < 50 → Electric Engine
  - Speed ≥ 50 → Gas Engine
- Only one engine runs at a time

---

### CarFactory
- Creates Car objects based on engine type
- Encapsulates object creation logic

---

## How It Works
- Car controls speed
- Engine reacts to speed changes
- Hybrid engine switches behavior based on speed
- Factory creates cars with different engines

---

## How to Run
1. Open the project in Visual Studio
2. Run the application
3. Check console output for behavior

---

## Key Concepts
- Encapsulation
- Abstraction
- Polymorphism
- Separation of Concerns

## 🧪 Sample Output
<img width="968" height="975" alt="image" src="https://github.com/user-attachments/assets/1a3f78ba-2e15-4289-b3bd-6d3432504d6e" />
<img width="996" height="853" alt="image" src="https://github.com/user-attachments/assets/d4fe54bf-0af5-4460-ac9a-e9ee9d41becf" />
