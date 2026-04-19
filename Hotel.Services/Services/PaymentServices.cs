using AutoMapper;
using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Services.Spcifications;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.Services
{
    public class PaymentServices (IunitOfWork iunitOfWork,IMapper mapper ) : IPaymentServices
    {
        public async Task<PaymentDto> GetPaymentHistory(int PaymentId)
        {
            var spec = new PaymentSpecifications(PaymentId);
            var result = await iunitOfWork.genaricRepository<Payment,int>().GetById(PaymentId);
            return mapper.Map<PaymentDto>(result);
        }

        public async Task ProcessPayment(PaymentDto payment)
        {
            var pay = mapper.Map<Payment>(payment);
            await iunitOfWork.genaricRepository<Payment, int>().AddAsync(pay);
        }

        public async Task<PaymentDto> RefundPayment(int paymentid)
        {
            var spec = new PaymentSpecifications(paymentid);
            var result = await iunitOfWork.genaricRepository<Payment, int>().GetById(spec);
            return mapper.Map<PaymentDto>(result);
        }
    }
}
