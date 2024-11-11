using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.Customers;
using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Entities.Installments;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class EFCustomerLoanQuery(EfDataContext context) : CustomerLoanQuery
    {

        public double Rate(int customerLoanId)
        {
            var dto = (from customerLoan in context.Set<CustomerLoan>()
                       where customerLoan.Id == customerLoanId
                       join customerFinancial in context.Set<CustomerFinancial>()
                       on customerLoan.CustomerId equals customerFinancial.CustomerId
                       join loanOffer in context.Set<LoanOffer>()
                       on customerLoan.LoanOfferId equals loanOffer.Id


                       select new RateDTO()
                       {
                           Property = customerFinancial.Property,
                           Income = customerFinancial.Income,
                           Job = customerFinancial.JobType,
                           TotalAmount = loanOffer.TotalAmount,
                           IsThereAnyDelayed = customerLoan.Installments.Any(_ => _.IsDelayed == true),
                           DelayedInstalmentsPenalty = customerLoan.Installments.Count(_ => _.IsDelayed == true) * 5,

                       }).FirstOrDefault();

            double propertyRate = 0;
            double incomeRate = 0;
            double jobRate = 0;
            double totalRate = 0;

            if (dto.Job == Job.employee)
                jobRate = 20;
            else if (dto.Job == Job.Selfemployed)
                jobRate = 10;
            if (dto.Income >= 10000000)
                incomeRate = 20;
            else if (5000000 < dto.Income && dto.Income < 10000000)
                incomeRate = 10;
            if (dto.TotalAmount < dto.Property * 0.2)
                propertyRate = 20;
            if (dto.Property * 0.5 < dto.TotalAmount && dto.TotalAmount < dto.Property * 0.7)
                propertyRate = 10;
            totalRate = propertyRate + incomeRate + jobRate;
            if (dto.IsThereAnyDelayed == false)
                totalRate += 30;
            totalRate -= dto.DelayedInstalmentsPenalty;

            return totalRate;
        }
        public List<GetCustomerLoanRefundingAndDelayedDto> GetRefundingAndDelayedReport()
        {

            var query = (from customerLoan in context.Set<CustomerLoan>()
                         where customerLoan.Status == CustomerLoanStatus.Refunding || customerLoan.Status == CustomerLoanStatus.Delayed
                         join loanOffer in context.Set<LoanOffer>()
                         on customerLoan.LoanOfferId equals loanOffer.Id
                         select new GetCustomerLoanRefundingAndDelayedDto()
                         {
                             CustomerLoanID = customerLoan.Id,
                             Status = customerLoan.Status,


                             TotalPaid = customerLoan.Installments
                                 .Count(installment => installment.PaidDate != null)
                                 * loanOffer.MounthlyAmount,


                             RemainingInstallmentsCount = customerLoan.Installments
                                 .Count(installment => installment.PaidDate == null)
                         })
                        .ToList();
            return query;


        }

        public List<HighRiskCustomersDto> HighRiskCustomersReport()
        {
            var query = (from customerLoan in context.Set<CustomerLoan>()
                         where customerLoan.Installments.Count(installment => installment.IsDelayed == true) >= 2
                         join customer in context.Set<Customer>()
                         on customerLoan.CustomerId equals customer.Id
                         select new HighRiskCustomersDto()
                         {
                             CustomerId = customer.Id,
                             CustomerName = customer.Name,
                             CustomerLastName = customer.LastName,
                             NationalCode = customer.NationalCode,
                             PhoneNumber = customer.PhoneNumber,
                             Email = customer.Email,


                         }).ToList();

            return query;
        }
        public List<ClosedCustomerLoansDtos> ClosedCustomerLoansReport()
        {
            var query = (from customerLoan in context.Set<CustomerLoan>()
                         join loanOffer in context.Set<LoanOffer>()
                         on customerLoan.LoanOfferId equals loanOffer.Id
                         where customerLoan.Status == CustomerLoanStatus.Closed
                         select new ClosedCustomerLoansDtos()
                         {
                             CustomerLoanID = customerLoan.Id,
                             TotalAmount = loanOffer.TotalAmount,
                             InstallmentsCount = loanOffer.DurationAsMounth,
                             TotalLateFees = customerLoan.Installments
                                 .Count(installment => installment.IsDelayed == true)
                                 * loanOffer.MountlyPenalty
                         }).ToList();

            return query;
        }

        public List<MounthlyIncomeReportDto> MonthlyIncomeReport()
        {

            var firstInstallmentPaidDate = context.Set<Installment>()
                .Where(_ => _.PaidDate != null)
                .OrderBy(_ => _.PaidDate)
                .FirstOrDefault()?.PaidDate;

            var lastInstallmentPaidDate = context.Set<Installment>()
                .Where(_ => _.PaidDate != null)
                .OrderByDescending(_ => _.PaidDate)
                .FirstOrDefault()?.PaidDate;

            DateTime startMonth = new DateTime(firstInstallmentPaidDate.Value.Year, firstInstallmentPaidDate.Value.Month, 1);
            DateTime endMonth = new DateTime(lastInstallmentPaidDate.Value.Year, lastInstallmentPaidDate.Value.Month, 1).AddMonths(1);


            var loanData = (from customerLoan in context.Set<CustomerLoan>()
                            join loanOffer in context.Set<LoanOffer>()
                            on customerLoan.LoanOfferId equals loanOffer.Id
                            from installment in customerLoan.Installments
                            where installment.PaidDate != null
                            select new
                            {
                                InstallmentPaidDate = installment.PaidDate,
                                InterestIncome = loanOffer.MounthlyAmount,
                                LateFeeIncome = loanOffer.MountlyPenalty
                            }).ToList();

            var monthlyReport = new List<MounthlyIncomeReportDto>();

            for (var currentMonth = startMonth; currentMonth < endMonth; currentMonth = currentMonth.AddMonths(1))
            {
                var monthlyData = loanData.Where(data =>
                     data.InstallmentPaidDate >= currentMonth &&
                     data.InstallmentPaidDate < currentMonth.AddMonths(1)).ToList();

                double totalInterestIncome = monthlyData.Sum(data => data.InterestIncome);
                double totalLateFeeIncome = monthlyData.Sum(data => data.LateFeeIncome);

                monthlyReport.Add(new MounthlyIncomeReportDto
                {
                    YearMonth = currentMonth,
                    TotalInterestIncome = totalInterestIncome,
                    TotalLateFeeIncome = totalLateFeeIncome,
                    TotalIncome = totalInterestIncome + totalLateFeeIncome
                });
            }


            return monthlyReport;
        }

        public AddInstallmentsDto? AddInstallmentsQuery(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
                    where customerLoan.Id == customerLoanId
                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select new AddInstallmentsDto()
                    {
                        Status = customerLoan.Status,
                        CustomerLoanStartDate = customerLoan.StartDate.Value,
                        LoanOfferInstallmentsCount = loanOffer.DurationAsMounth

                    }).FirstOrDefault();
        }
        public bool DoesClose(int customerLoanId)
        {
            if (GetTotaLaPaiment(customerLoanId) == GetTotalPaid(customerLoanId))
                return true;
            else
                return false;
        }
        private double? GetTotalPaid(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
                    where customerLoan.Id == customerLoanId
                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select
                    loanOffer.MounthlyAmount * customerLoan.Installments.Count(_ =>
                    _.IsDelayed != null) +
                    (loanOffer.MountlyPenalty * customerLoan.Installments.Count(_ =>
                    _.IsDelayed == true))
                    ).FirstOrDefault();
        }
        private double? GetTotaLaPaiment(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
                    where customerLoan.Id == customerLoanId
                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select
                    (loanOffer.MounthlyAmount * loanOffer.DurationAsMounth)
                    + (loanOffer.MountlyPenalty * customerLoan.Installments.Count(_ =>
                    _.IsDelayed == true))
                    ).FirstOrDefault();
            {
            }
        }
    }
}