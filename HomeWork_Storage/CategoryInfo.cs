using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage.Models;


// readonly struct уместен здесь, потому что: Имеет семантику значения, а не объекта.
// Не требует наследования. Неизменяемость повышает безопасность.
// Хранится эффективнее в памяти.

public readonly struct CategoryInfo
{
    public string Name { get; }

    public string Code { get; }

    public CategoryInfo(string name, string code)
    {
        Name = name;
        Code = code;
    }

    public override string ToString()
    {
        return $"{Name} ({Code})";
    }
}
