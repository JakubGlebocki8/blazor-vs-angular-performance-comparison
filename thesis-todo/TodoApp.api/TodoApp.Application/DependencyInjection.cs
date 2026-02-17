using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.api.Application.Profiles;
using TodoApp.Application.Interfaces;
using TodoApp.Application.Services;

namespace TodoApp.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(TodoProfile).Assembly);
            services.AddScoped<ITodoService, TodoService>();
            return services;
        }
    }
}
