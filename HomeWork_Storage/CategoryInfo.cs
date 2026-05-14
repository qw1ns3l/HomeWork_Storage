using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage
{
    /*
     Структура уместна здесь потому что:
     1 CategoryInfo — маленький объект данных
     2 категория не должна изменяться после создания
     3 не требуется наследование
     4 структуры хорошо подходят для значимых immutable-данных
    */

    public readonly struct CategoryInfo
    {
        public string Name { get; }

        public string Code { get; }

        public CategoryInfo(
            string name,
            string code)
        {
            Name = name;
            Code = code;
        }

        public override string ToString()
        {
            return $"{Name} ({Code})";
        }
    }
}
