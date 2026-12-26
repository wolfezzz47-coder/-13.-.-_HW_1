using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Модуль_13._Серіалізація_об_єктів._Логування_Частина_перша_HW_1;

[Description("Стаття журналу")]
public class Article
{
    [Description("Назва статті")]
    public string Title { get; set; } = "";

    [Description("Кількість символів")]
    public int CharCount { get; set; }

    [Description("Анонс статті")]
    public string Announcement { get; set; } = "";

    public override string ToString() =>
        $"«{Title}» ({CharCount} симв.) — {Announcement}";
}
