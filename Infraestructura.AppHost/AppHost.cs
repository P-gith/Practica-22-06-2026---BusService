var builder = DistributedApplication.CreateBuilder(args);

var bus = builder.AddAzureServiceBus("Bus").RunAsEmulator();
var cola = bus.AddServiceBusQueue("Cola");

builder.AddAsbEmulatorUi("Emulador", bus);

builder.AddProject<Projects.ApiA>("ApiA").WithExternalHttpEndpoints().WithReference(bus);
builder.AddProject<Projects.ApiB>("ApiB").WithExternalHttpEndpoints().WithReference(bus);

builder.Build().Run();
