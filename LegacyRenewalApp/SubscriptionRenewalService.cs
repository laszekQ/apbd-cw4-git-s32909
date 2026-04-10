using System;
using LegacyRenewalApp.factories;
using LegacyRenewalApp.interfaces;
using LegacyRenewalApp.policies;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly IBillingGateway _billingGateway = BillingGatewayFactory.GetBillingGateway();
        private readonly decimal _seatCost = 12m;
        
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            IInvoiceInfoChecker infoChecker = InfoCheckerFactory.GetChecker(); 
            infoChecker.Check(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            var customerRepository = UserRepoFactory.GetCustomerRepo();
            var planRepository = SubscriptionPlanFactory.GetSubscriptionPlanRepo();

            var customer = customerRepository.GetById(customerId);
            var plan = planRepository.GetByCode(normalizedPlanCode);

            infoChecker.CheckCustomer(customer);

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * _seatCost) + plan.SetupFee;
            
            IDiscountCalculator discountCalculator = CalculatorFactory.GetDiscountCalculator();
            Discount segmentDiscount =
                discountCalculator.CalculateSegmentDiscount(baseAmount, customer.Segment, plan.IsEducationEligible);

            Discount loyaltyDiscount =
                discountCalculator.CalculateLoyaltyDiscount(baseAmount, customer.YearsWithCompany, useLoyaltyPoints, customer.LoyaltyPoints);

            Discount teamDiscount =
                discountCalculator.CalculateTeamDiscount(baseAmount, seatCount);
            
            decimal discountAmount = segmentDiscount.DiscountAmount + loyaltyDiscount.DiscountAmount + teamDiscount.DiscountAmount;
            string notes = segmentDiscount.Note + loyaltyDiscount.Note + teamDiscount.Note;

            Discount subtotalAfterDiscountsStruct = discountCalculator.CalculateDiscountSubtotal(baseAmount, discountAmount);
            
            decimal subtotalAfterDiscount = subtotalAfterDiscountsStruct.DiscountAmount;
            notes += subtotalAfterDiscountsStruct.Note;

            decimal supportFee = 0m;
            if (includePremiumSupport)
            {
                if (normalizedPlanCode == "START")
                {
                    supportFee = 250m;
                }
                else if (normalizedPlanCode == "PRO")
                {
                    supportFee = 400m;
                }
                else if (normalizedPlanCode == "ENTERPRISE")
                {
                    supportFee = 700m;
                }

                notes += "premium support included; ";
            }

            decimal paymentFee = 0m;
            if (normalizedPaymentMethod == "CARD")
            {
                paymentFee = (subtotalAfterDiscount + supportFee) * 0.02m;
                notes += "card payment fee; ";
            }
            else if (normalizedPaymentMethod == "BANK_TRANSFER")
            {
                paymentFee = (subtotalAfterDiscount + supportFee) * 0.01m;
                notes += "bank transfer fee; ";
            }
            else if (normalizedPaymentMethod == "PAYPAL")
            {
                paymentFee = (subtotalAfterDiscount + supportFee) * 0.035m;
                notes += "paypal fee; ";
            }
            else if (normalizedPaymentMethod == "INVOICE")
            {
                paymentFee = 0m;
                notes += "invoice payment; ";
            }
            else
            {
                throw new ArgumentException("Unsupported payment method");
            }

            ITaxCalculator taxCalculator = CalculatorFactory.GetTaxCalculator();
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxCalculator.CalculateTax(taxBase, customer.Country);
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes.Trim(),
                GeneratedAt = DateTime.UtcNow
            };
            
            _billingGateway.SaveInvoice(invoice);
            _billingGateway.SendEmail(customer.Email, customer.FullName, normalizedPlanCode, invoice.FinalAmount);

            return invoice;
        }
    }
}
