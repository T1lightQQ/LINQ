using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    readonly struct CategoryInfo
    {
        public readonly string Name;
        public readonly string Code;

        public CategoryInfo(string name, string code)
        {
            Name = name;
            Code = code;
        }

        public override string ToString()
        {
            return Name + " (" + Code + ")";
        }

        /*
        структура здесь подходит потому что

        1. CategoryInfo это просто набор данных
        2. структура маленькая
        3. категории не должны изменяться
        4. тут не нужно наследование
        */
    }
}
