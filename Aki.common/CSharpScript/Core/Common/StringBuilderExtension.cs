using System;
using System.Collections;
using System.Text;

namespace CSharpScript.Core.Common;

public static class StringBuilderExtension
{
	public static void AppendObject(this StringBuilder sb, object? o)
	{
		if (o == null)
		{
			return;
		}
		if (o is string value)
		{
			sb.Append(value);
		}
		else if (o is IEnumerable enumerable)
		{
			sb.Append('(');
			foreach (object item in enumerable)
			{
				sb.AppendObject(item);
				sb.Append(',');
			}
			if (sb[sb.Length - 1] == ',')
			{
				sb.Remove(sb.Length - 1, 1);
			}
			sb.Append(')');
		}
		else
		{
			sb.Append(o);
		}
	}

	public static void AppendParams(this StringBuilder sb, params ReadOnlySpan<(string, object?)> p)
	{
		if (p.IsEmpty)
		{
			return;
		}
		ReadOnlySpan<(string, object)> readOnlySpan = p;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			var (value, obj) = readOnlySpan[i];
			sb.Append('[');
			sb.Append(value);
			sb.Append(": ");
			if (obj != null)
			{
				sb.AppendObject(obj);
			}
			sb.Append(']');
		}
	}
}
