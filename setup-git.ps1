# Скрипт для ініціалізації Git-репозиторію
# Запустіть цей скрипт після встановлення Git

git init
git add -A
git commit -m "Initial commit: WPF Digital Asset Manager

- MVVM архітектура (Models, ViewModels, Views, Services)
- Навігація між сторінками (Frame + Page)
- CRUD-операції для цифрових активів
- Локалізація українська/англійська
- Стилізація через ResourceDictionary
- Валідація даних
- Пошук та фільтрація
- In-memory сховище даних з тестовими записами"

Write-Host "Git repository initialized successfully!" -ForegroundColor Green
Write-Host "Next steps:"
Write-Host "  1. Create a repository on GitHub/GitLab"
Write-Host "  2. Run: git remote add origin <repository-url>"
Write-Host "  3. Run: git branch -M main"
Write-Host "  4. Run: git push -u origin main"
