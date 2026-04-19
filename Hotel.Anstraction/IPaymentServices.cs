using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Contracts
{
    public interface IPaymentServices
    {
        //ProcessPayment(paymentDto)
        //RefundPayment(paymentId)
        public Task  ProcessPayment (PaymentDto payment);
        public Task <PaymentDto> RefundPayment(int paymentid);
        public Task<PaymentDto> GetPaymentHistory(int guestId);
    }
}
