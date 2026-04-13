using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Enums
{
    public enum InventoryStatus
    {
        Черновик=1,
        ВПроцессе=2,
        Завершена=3,
        Утверждена=4,
        Отменена=5
    }
}
