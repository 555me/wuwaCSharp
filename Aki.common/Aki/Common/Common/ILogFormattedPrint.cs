using UnrealEngine.Bulitin.Utils;

namespace Aki.Common.Common;

public interface ILogFormattedPrint
{
	string ToFormattedString();

	void ToFormattedString(UnsafeStringBuilder sb)
	{
		sb.Append(ToFormattedString());
	}
}
