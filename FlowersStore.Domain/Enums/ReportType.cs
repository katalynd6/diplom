using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Enums
{
    public enum ReportType
    {
        ОстаткиТоваров = 1,
        ДвижениеТоваров = 2,
        ПродажиЗаПериод = 3,
        ИстекающийСрок = 4,
        Поставки = 5,
        ТоварыСИстекающимСроком = 6,
        ПоставкиОтПоставщиков = 7,
        Инвентаризация = 8,
        Прибыль = 9,
        ТопПродаж = 10
    }
}
