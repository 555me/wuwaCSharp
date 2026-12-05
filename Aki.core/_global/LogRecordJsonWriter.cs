using System.Text;
using CSharpScript.Core.Common;

public static class LogRecordJsonWriter
{
	public static string EscapeJsString(string value)
	{
		StringBuilder stringBuilder = null;
		for (int i = 0; i < value.Length; i++)
		{
			char c = value[i];
			string text;
			switch (c)
			{
			case '"':
				text = "\\\"";
				break;
			case '\\':
				text = "\\\\";
				break;
			case '\b':
				text = "\\b";
				break;
			case '\t':
				text = "\\t";
				break;
			case '\n':
				text = "\\n";
				break;
			case '\f':
				text = "\\f";
				break;
			case '\r':
				text = "\\r";
				break;
			default:
				if (c < ' ')
				{
					int num = c;
					text = "\\u" + num.ToString("x4");
				}
				else
				{
					text = null;
				}
				break;
			}
			string text2 = text;
			if (text2 == null)
			{
				stringBuilder?.Append(c);
				continue;
			}
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(value.Length + 16);
				stringBuilder.Append(value, 0, i);
			}
			stringBuilder.Append(text2);
		}
		return stringBuilder?.ToString() ?? value;
	}

	public static string? Write(ILogRecord content)
	{
		if (!(content is LogRecord r))
		{
			if (content is LogReportRecord r2)
			{
				return WriteLogReportRecord(r2);
			}
			return Json.Stringify(content);
		}
		return WriteLogRecord(r);
	}

	private static string WriteLogRecord(LogRecord r)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("{\"Sp\":").Append(r.Sp);
		if (r.Ed.HasValue)
		{
			stringBuilder.Append(",\"Ed\":").Append(r.Ed.Value);
		}
		stringBuilder.Append(",\"Context\":").Append(r.Context ?? "{}");
		if (r.P4V != null)
		{
			stringBuilder.Append(",\"P4V\":\"").Append(EscapeJsString(r.P4V)).Append('"');
		}
		if (r.Br != null)
		{
			stringBuilder.Append(",\"Br\":\"").Append(EscapeJsString(r.Br)).Append('"');
		}
		stringBuilder.Append(",\"PlayerId\":").Append(r.PlayerId);
		stringBuilder.Append(",\"Id\":").Append(r.Id);
		stringBuilder.Append(",\"Level\":\"").Append(EscapeJsString(r.Level)).Append('"');
		stringBuilder.Append(",\"Module\":\"").Append(EscapeJsString(r.Module)).Append('"');
		if (r.Category != null)
		{
			stringBuilder.Append(",\"Category\":\"").Append(EscapeJsString(r.Category)).Append('"');
		}
		stringBuilder.Append(",\"Author\":\"").Append(EscapeJsString(r.Author)).Append('"');
		stringBuilder.Append(",\"Msg\":\"").Append(EscapeJsString(r.Msg)).Append('"');
		if (r.Stack != null)
		{
			stringBuilder.Append(",\"Stack\":\"").Append(EscapeJsString(r.Stack)).Append('"');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	private static string WriteLogReportRecord(LogReportRecord r)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("{\"Sp\":").Append(r.Sp);
		if (r.Ed.HasValue)
		{
			stringBuilder.Append(",\"Ed\":").Append(r.Ed.Value);
		}
		stringBuilder.Append(",\"PlayerId\":").Append(r.PlayerId);
		stringBuilder.Append(",\"Num\":").Append(r.Num);
		stringBuilder.Append(",\"Detail\":").Append(r.Detail);
		if (r.P4V != null)
		{
			stringBuilder.Append(",\"P4V\":\"").Append(EscapeJsString(r.P4V)).Append('"');
		}
		if (r.Br != null)
		{
			stringBuilder.Append(",\"Br\":\"").Append(EscapeJsString(r.Br)).Append('"');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}
}
