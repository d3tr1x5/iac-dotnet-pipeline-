# iac-dotnet-pipeline-

# Automated Infrastructure & CI/CD Pipeline

Этот проект демонстрирует подход "Инфраструктура как код" (IaC) и настройку автоматизированного жизненного цикла приложения.

## 🛠 Технологический стек
* **Приложение:** C# / .NET 8 API
* **Веб-сервер / Прокси:** Nginx
* **Контейнеризация:** Docker, Docker Compose
* **Infrastructure as Code (IaC):** Terraform
* **CI/CD:** GitHub Actions

## ⚙️ Архитектура
1. Запросы приходят на **Nginx** (порт 80).
2. Nginx выступает в роли reverse-proxy и маршрутизирует трафик в контейнер с **.NET API** по внутренней сети Docker.
3. Инфраструктура поднимается через **Terraform** (AWS EC2 + Security Groups). Сервер автоматически инициируется (User Data) для установки Docker.

## 🚀 Как запустить локально
1. Клонируйте репозиторий:
   ```bash
   git clone [https://github.com/yourusername/devops-portfolio-project.git](https://github.com/yourusername/devops-portfolio-project.git)
   cd devops-portfolio-project
   docker-compose up -d