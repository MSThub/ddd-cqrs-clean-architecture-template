using System.Data;
using Template.Persistence;
using Template.Persistence.Infrastructures.PersistenceConfig;
using Autofac;
using Microsoft.Data.SqlClient;
using Template.Application;
using Template.Contracts.DateTime;
using Template.Contracts.Handlers;
using Template.Contracts.Persistence;
using Template.Infrastructure.DateTime;
using Template.Persistence.Configurations.Dapper;
using Template.Persistence.Configurations.EntityFramework;

namespace Template.RestAPI.Configurations.Services;

public class AutofacBusinessModule : Module
{
    private readonly IPersistenceConfig _persistenceConfig;

    private const string ConnectionStringKey = "connectionString";

    public AutofacBusinessModule(IConfiguration configuration)
    {
        _persistenceConfig =
            EFPersistence.BuildPersistenceConfig(configuration);
    }

    protected override void Load(ContainerBuilder builder)
    {
        var persistentAssembly = typeof(IPersistentAssembly).Assembly;
        var applicationAssembly = typeof(IApplicationAssembly).Assembly;
        
        builder.RegisterAssemblyTypes(persistentAssembly)
            .AssignableTo<IRepository>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        
        builder.RegisterAssemblyTypes(persistentAssembly)
            .AssignableTo<IQuery>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        
        builder.RegisterAssemblyTypes(applicationAssembly)
            .AsClosedTypesOf(typeof(ICommandHandler<,>))
            .InstancePerLifetimeScope();
        
        builder.RegisterAssemblyTypes(applicationAssembly)
            .AsClosedTypesOf(typeof(ICommandHandler<>))
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(applicationAssembly)
            .AsClosedTypesOf(typeof(IQueryHandler<,>))
            .InstancePerLifetimeScope();

        builder.RegisterType<EFDataContext>()
            .WithParameter(
                ConnectionStringKey, _persistenceConfig.ConnectionString)
            .AsSelf()
            .InstancePerLifetimeScope();

        builder.RegisterType<EFWriteDataContext>()
            .WithParameter(
                ConnectionStringKey, _persistenceConfig.ConnectionString)
            .AsSelf()
            .InstancePerLifetimeScope();

        builder.RegisterType<EFReadDataContext>()
            .WithParameter(
                ConnectionStringKey, _persistenceConfig.ReadConnectionString)
            .AsSelf()
            .InstancePerLifetimeScope();
        
        builder.RegisterType<SqlConnection>()
            .WithParameter(
                ConnectionStringKey,
                _persistenceConfig.ConnectionString)
            .As<IDbConnection>()
            .InstancePerLifetimeScope();
        
        builder.RegisterType<DateTimeProvider>()
            .As<IDateTimeProvider>()
            .SingleInstance();
        
        builder.RegisterInstance(_persistenceConfig)
            .As<IPersistenceConfig>()
            .SingleInstance();

        builder.RegisterType<DapperConnectionFactory>()
            .InstancePerLifetimeScope();

        base.Load(builder);
    }
}