using System.Text;

namespace System.Reflection.Metadata;

internal static class TypeNameHelpers
{
	internal static string Unescape(string name)
	{
		int num = name.IndexOf('\\');
		if (num < 0)
		{
			return name;
		}
		return Unescape(name, num);
		static string Unescape(string text, int indexOfEscapeCharacter)
		{
			Span<char> initialBuffer = stackalloc char[64];
			ValueStringBuilder valueStringBuilder = new ValueStringBuilder(initialBuffer);
			valueStringBuilder.EnsureCapacity(text.Length);
			valueStringBuilder.Append(text.AsSpan(0, indexOfEscapeCharacter));
			int num2 = indexOfEscapeCharacter;
			while (num2 < text.Length)
			{
				char c = text[num2++];
				if (c != '\\')
				{
					valueStringBuilder.Append(c);
				}
				else if (num2 < text.Length && text[num2] == '\\')
				{
					valueStringBuilder.Append(c);
					num2++;
				}
			}
			return valueStringBuilder.ToString();
		}
	}
}
