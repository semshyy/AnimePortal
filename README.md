# ⛩️ AnimePortal - Comprehensive Anime & Community Platform

AnimePortal is a modern, feature-rich web platform designed for anime enthusiasts. It allows users to discover, watch, and discuss anime while engaging with a dynamic community.

---

## 📖 Overview

Built with **ASP.NET Core**, this project follows clean architecture principles and scalable design patterns. The platform delivers a personalized anime experience through features like user profiles, favorites, comments, and interactive content.

---

## 🤖 AI Integration

To enhance user experience and prevent unwanted spoilers, the platform includes an intelligent moderation system:

### 🚫 AI Spoiler Detection
Comments are analyzed before publication. If a spoiler is detected, the system either flags it or hides it behind a warning.

### 🛡️ Content Moderation
Ensures a safe and enjoyable environment for all users.

---

## 🚀 Core Features

### 📺 Anime Management
Comprehensive database with titles, studios, ratings, release dates, and streaming links.

### ✍️ Blog System
Users can read and share anime-related articles and news.

### 🧠 Interactive Quizzes
Test anime knowledge and track scores.

### 💬 Advanced Commenting System
Users can comment on anime, episodes, and blog posts.

### 👤 User Accounts (Identity)
Custom user model with profile details and avatar support.

### ❤️ Favorites System
Save and manage a personal watchlist.

### 📊 Ratings & Analytics
Track views, votes, and average ratings dynamically.

---

## 🛠️ Tech Stack

- **Backend:** ASP.NET Core 9 (MVC)  
- **Database:** Microsoft SQL Server  
- **ORM:** Entity Framework Core  
- **Authentication:** ASP.NET Identity (Custom AppUser)  
- **AI Integration:** NLP-based Spoiler Detection  
- **Architecture:** Controller - Service - ViewModel (MVC Pattern)  
- **Frontend:** HTML, CSS, JavaScript, Bootstrap  

---

## 📂 Project Structure

### Main Entities

- **Anime** – Stores anime details such as title, description, studio, and ratings.  
- **Episode** – Manages episode-specific data and video sources.  
- **AppUser** – Extended Identity model with additional user information.  
- **Comment** – Flexible commenting system used across multiple modules.  
- **AnimeCategory** – Many-to-Many relationship between anime and genres.  

---

## 📄 License

This project was developed for **educational purposes only**.  
It demonstrates practical experience in building a full-stack web application using modern technologies, including clean architecture, user authentication, and AI-powered content moderation.

The project reflects hands-on skills in software design, database management, and scalable system development.  
It is not intended for commercial use.

---

## 📌 Author

Developed by **Shams Ellazova**
