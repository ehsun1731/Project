using LoanManagementSystem.Persistence.Ef;
using LoanManagementSystem.Persistence.Ef.CustomerFinancials;
using LoanManagementSystem.Persistence.Ef.CustomerLoans;
using LoanManagementSystem.Persistence.Ef.Customers;
using LoanManagementSystem.Persistence.Ef.Installments;
using LoanManagementSystem.Persistence.Ef.LoanOffers;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans;
using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.Installments;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.LoanOffers;
using LoanManagementSystem.Services.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<EfDataContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<UnitOfWork, EfUnitOfWork>();

builder.Services.AddScoped<CustomerService, CustomerAppService>();
builder.Services.AddScoped<CustomerRepository, EFCustomerRepository>();
builder.Services.AddScoped<CustomerQuery, EFCustomerQuery>();

builder.Services.AddScoped<CustomerFinanciallService, CustomerFinanciallAppService>();
builder.Services.AddScoped<CustomerFinanciallRepository, EFCustomerFinancialRepository>();
builder.Services.AddScoped<CustomerFinanciallQuery, EFCustomerFinanciallQuery>();

builder.Services.AddScoped<CustomerLoanService, CustomerLoanAppService>();
builder.Services.AddScoped<CustomerLoanRepository, EFCustomerLoanRepository>();
builder.Services.AddScoped<CustomerLoanQuery, EFCustomerLoanQuery>();

builder.Services.AddScoped<LoanOfferService, LoanOfferAppService>();
builder.Services.AddScoped<LoanOfferRepository, EFLoanOfferRepository>();
builder.Services.AddScoped<LoanOfferQuery, EFLoanOfferQuery>();

builder.Services.AddScoped<InstallmentService, InstallmentAppService>();
builder.Services.AddScoped<InstallmentRepository, EFInstallmentRepository>();
builder.Services.AddScoped<InstallmentQuery, EFInstallmentQueries>();

builder.Services.AddScoped<UpdateStatusDelayedCustomerLoanHandler, UpdateStatusDelayedCustomerLoanCommandHandler>();
builder.Services.AddScoped<UpdateStatusRefundingCustomerloanHandler, UpdateStatusRefundingCustomerLoanCommandHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();