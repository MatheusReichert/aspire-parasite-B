var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.B>("b");

builder.Build().Run();
