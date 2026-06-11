using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SabemiTec.Application.DTO
{
   public class PaymentWebhookRequest
    {
        public string? IdTransacao { get; set; }
        public string? IdContrato { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataPagamento { get; set; }
        public string? Status { get; set; }
    }
}
