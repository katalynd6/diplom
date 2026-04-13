using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Enums
{
    public enum TransactionType
    {
        Поступление=1,
        Продажа=2,
        Списание=3,
        ВозвратПоставщику=4,
        ВозвратОтПокупателя=5,
        Перемещение=6
    }
}
