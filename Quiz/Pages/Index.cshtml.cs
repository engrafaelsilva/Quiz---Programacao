using Microsoft.AspNetCore.Mvc.RazorPages;
using Quiz.Models;

namespace Quiz.Pages
{
    public class IndexModel : PageModel
    {
        public List<Question> Questions { get; set; } = new();

        public void OnGet() => LoadQuestions();

        private void LoadQuestions()
        {
            Questions = new List<Question>
            {
                new() { Id = 1,  Text = "O que significa ASP em ASP.NET?",
                        Options = new() { "Active Server Pages", "Advanced Server Program", "Application Service Provider" }, CorrectOption = 0 },
                new() { Id = 2,  Text = "Qual linguagem é mais comum no backend do .NET?",
                        Options = new() { "Java", "C#", "Python" }, CorrectOption = 1 },
                new() { Id = 3,  Text = "O que é CLR no .NET?",
                        Options = new() { "Common Language Runtime", "Code Language Runner", "Compiled Linker Runtime" }, CorrectOption = 0 },
                new() { Id = 4,  Text = "Qual desses é um framework front-end?",
                        Options = new() { "React", "C#", "SQL" }, CorrectOption = 0 },
                new() { Id = 5,  Text = "Qual banco de dados é relacional?",
                        Options = new() { "MongoDB", "PostgreSQL", "Redis" }, CorrectOption = 1 },
                new() { Id = 6,  Text = "Qual palavra-chave cria uma classe em C#?",
                        Options = new() { "class", "struct", "object" }, CorrectOption = 0 },
                new() { Id = 7,  Text = "Qual tipo representa texto em C#?",
                        Options = new() { "char", "string", "text" }, CorrectOption = 1 },
                new() { Id = 8,  Text = "Qual operador concatena strings em C#?",
                        Options = new() { "+", "&&", "::" }, CorrectOption = 0 },
                new() { Id = 9,  Text = "Qual comando instala pacotes no .NET CLI?",
                        Options = new() { "dotnet add package", "nuget get", "dotnet install" }, CorrectOption = 0 },
                new() { Id = 10, Text = "HTTP: qual método é idempotente?",
                        Options = new() { "POST", "PUT", "PATCH" }, CorrectOption = 1 },
                new() { Id = 11, Text = "Qual status HTTP significa 'Não Encontrado'?",
                        Options = new() { "401", "404", "500" }, CorrectOption = 1 },
                new() { Id = 12, Text = "Qual estrutura representa coleção indexada mutável em C#?",
                        Options = new() { "List<T>", "IEnumerable<T>", "Tuple" }, CorrectOption = 0 },
                new() { Id = 13, Text = "Qual palavra-chave trata exceções?",
                        Options = new() { "try/catch", "if/else", "when/error" }, CorrectOption = 0 },
                new() { Id = 14, Text = "Qual comando cria um projeto Razor Pages?",
                        Options = new() { "dotnet new webapp", "dotnet new mvc", "dotnet new razor" }, CorrectOption = 0 },
                new() { Id = 15, Text = "Qual é o gerenciador de dependências do .NET?",
                        Options = new() { "npm", "NuGet", "pip" }, CorrectOption = 1 },
                new() { Id = 16, Text = "Em REST, recursos são identificados por…",
                        Options = new() { "URLs/URIs", "Cookies", "Headers-only" }, CorrectOption = 0 },
                new() { Id = 17, Text = "Qual tipo armazena valores true/false em C#?",
                        Options = new() { "boolean", "bool", "bit" }, CorrectOption = 1 },
                new() { Id = 18, Text = "Qual palavra-chave define método assíncrono?",
                        Options = new() { "await", "async", "task" }, CorrectOption = 1 },
                new() { Id = 19, Text = "Qual estrutura lê dados somente avanço em C# para DB?",
                        Options = new() { "DbDataReader", "DataSet", "XmlDocument" }, CorrectOption = 0 },
                new() { Id = 20, Text = "Qual content-type para JSON?",
                        Options = new() { "text/json", "application/json", "application/x-json" }, CorrectOption = 1 }
            };
        }
    }
}