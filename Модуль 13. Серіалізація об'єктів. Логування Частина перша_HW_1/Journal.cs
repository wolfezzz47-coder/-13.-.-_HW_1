using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace Модуль_13._Серіалізація_об_єктів._Логування_Частина_перша_HW_1;

[Description("Журнал")]
public class Journal
{
    [Description("Назва журналу")]
    public string Name { get; set; } = "";

    [Description("Назва видавництва")]
    public string Publisher { get; set; } = "";

    [Description("Дата випуску")]
    public DateTime ReleaseDate { get; set; }

    [Description("Кількість сторінок")]
    public int Pages { get; set; }

    [Description("Список статей")]
    public List<Article> Articles { get; set; } = new();

    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"«{Name}» — видавництво «{Publisher}», " +
                      $"{ReleaseDate:dd.MM.yyyy}, {Pages} стор.");
        sb.AppendLine($"  Статей: {Articles.Count}");
        for (int i = 0; i < Articles.Count; i++)
            sb.AppendLine($"  [{i + 1}] {Articles[i]}");
        return sb.ToString().TrimEnd();
    }
}
