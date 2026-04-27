using MyPortfolio.Shared.Models;
using System.Collections.Generic;

namespace MyPortfolio.Shared.Services;

public class PortfolioService
{
    public static List<Project> GetProjects()
    {
        return new List<Project>
        {
            new Project
            {
                Title = "Task Manager App",
                Description = "Full-stack task management application built with Blazor and .NET.",
                Technologies = new[] { ".NET", "Blazor", "Entity Framework" },
                Icon = "bi-check2-square",
                LiveUrl = "https://example.com/taskmanager",
                GithubUrl = "https://github.com/sivo24/taskmanager"
            },
            new Project
            {
                Title = "Weather Dashboard",
                Description = "Interactive weather app with forecasts and charts.",
                Technologies = new[] { "Blazor WASM", "Chart.js", "OpenWeather API" },
                Icon = "bi-cloud-sun",
                LiveUrl = "https://example.com/weather",
                GithubUrl = "https://github.com/sivo24/weatherdash"
            },
            new Project
            {
                Title = "E-Commerce Site",
                Description = "Modern e-commerce platform with shopping cart and payments.",
                Technologies = new[] { "Blazor Server", "Stripe", "SignalR" },
                Icon = "bi-cart3",
                LiveUrl = "https://example.com/shop",
                GithubUrl = "https://github.com/sivo24/ecom"
            },
            new Project
            {
                Title = "Portfolio Website",
                Description = "This very portfolio site you're viewing!",
                Technologies = new[] { "Blazor WASM", "Bootstrap" },
                Icon = "bi-laptop",
                LiveUrl = "/",
                GithubUrl = "https://github.com/sivo24/portfolio"
            },
            new Project
            {
                Title = "Chat Application",
                Description = "Real-time chat app using SignalR.",
                Technologies = new[] { "Blazor", "SignalR", "SQLite" },
                Icon = "bi-chat-dots",
                LiveUrl = "https://example.com/chat",
                GithubUrl = "https://github.com/sivo24/chatapp"
            },
            new Project
            {
                Title = "Blog Platform",
                Description = "Dynamic blogging site with Markdown editor.",
                Technologies = new[] { ".NET", "Blazor", "Markdig" },
                Icon = "bi-journal-text",
                LiveUrl = "https://example.com/blog",
                GithubUrl = "https://github.com/sivo24/blog"
            }
        };
    }

    public static List<Skill> GetSkills()
    {
        return new List<Skill>
        {
            new Skill { Name = ".NET / C#", Proficiency = 95 },
            new Skill { Name = "Blazor", Proficiency = 90 },
            new Skill { Name = "JavaScript", Proficiency = 85 },
            new Skill { Name = "SQL / EF Core", Proficiency = 88 },
            new Skill { Name = "Azure / Docker", Proficiency = 80 },
            new Skill { Name = "UI/UX Design", Proficiency = 75 }
        };
    }
}
