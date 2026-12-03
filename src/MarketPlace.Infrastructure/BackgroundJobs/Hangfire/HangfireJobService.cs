using System;
using System.Linq.Expressions;
using Hangfire;
using MarketPlace.Application.Common.Interfaces.BackgroundJobs;

namespace MarketPlace.Infrastructure.BackgroundJobs.Hangfire;

public class HangfireJobService(IBackgroundJobClient backgroundJobClient) : IBackgroundJobService
{
    public string Enqueue<T>(Expression<Func<T, Task>> methodCall)
    {
        return backgroundJobClient.Enqueue(methodCall); // 
    }
}
