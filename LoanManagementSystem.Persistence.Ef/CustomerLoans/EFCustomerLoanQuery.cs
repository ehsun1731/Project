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
     
    }
}