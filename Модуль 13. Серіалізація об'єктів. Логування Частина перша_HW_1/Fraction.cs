using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Модуль_13._Серіалізація_об_єктів._Логування_Частина_перша_HW_1;

public class Fraction
{
    [Description("Чисельник дробу")]
    public int Numerator { get; set; }

    [Description("Знаменник дробу (не 0)")]
    public int Denominator { get; set; }

    // Для зручного виводу
    public override string ToString() => $"{Numerator}/{Denominator}";

    // Обчислення десяткового значення (для контролю)
    public double Value => Denominator != 0 ? (double)Numerator / Denominator : double.NaN;
}
