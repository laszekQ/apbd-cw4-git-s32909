using System;
using LegacyRenewalApp.factories;
using LegacyRenewalApp.interfaces;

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
                discountCalculator.CalculateLoyaltyDiscount(baseAmount, customer.YearsWithCompany);

            Discount teamDiscount =
                discountCalculator.CalculateTeamDiscount(baseAmount, seatCount);

            Discount loyaltyPointDiscount =
                discountCalculator.CalculateLoyaltyPoints(useLoyaltyPoints, customer.LoyaltyPoints);
            
            decimal discountAmount = segmentDiscount.DiscountAmount + loyaltyDiscount.DiscountAmount + 
                                     teamDiscount.DiscountAmount + loyaltyPointDiscount.DiscountAmount;
            string notes = segmentDiscount.Note + loyaltyDiscount.Note + teamDiscount.Note + loyaltyPointDiscount.Note;

            Discount subtotalAfterDiscountsStruct = discountCalculator.CalculateDiscountSubtotal(baseAmount, discountAmount);
            
            decimal subtotalAfterDiscount = subtotalAfterDiscountsStruct.DiscountAmount;
            notes += subtotalAfterDiscountsStruct.Note;

            ISupportFeeCalculator supportFeeCalculator = CalculatorFactory.GetSupportFeeCalculator();

            SupportFee supportSupportFee = supportFeeCalculator.CalculateSupportFee(normalizedPlanCode, includePremiumSupport);
            notes += supportSupportFee.Note;
            
            IPaymentFeeCalculator paymentFeeCalculator = CalculatorFactory.GetPaymentFeeCalculator();

            PaymentFee paymentFeeStruct = paymentFeeCalculator.CalculatePaymentFee(normalizedPaymentMethod);
            decimal paymentFee = 0m;
            if (normalizedPaymentMethod != "INVOICE")
                paymentFee = (subtotalAfterDiscount + supportSupportFee.Amount) * paymentFeeStruct.Multiplier;
            notes += paymentFeeStruct.Note;

            ITaxCalculator taxCalculator = CalculatorFactory.GetTaxCalculator();
            decimal taxBase = subtotalAfterDiscount + supportSupportFee.Amount + paymentFee;
            decimal taxAmount = taxCalculator.CalculateTax(taxBase, customer.Country);
            decimal finalAmount = taxBase + taxAmount;

            decimal checkedAmount = infoChecker.CheckInvoiceAmount(finalAmount);
            
            if (finalAmount < checkedAmount)
                notes += "minimum invoice amount applied; ";
            finalAmount = checkedAmount;

            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportSupportFee.Amount, 2, MidpointRounding.AwayFromZero),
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
