using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.Util;

[EnumExtensions]
public enum ESpecialValue
{
	[EnumStringMember("___undefined___")]
	Undefined,
	[EnumStringMember("___NaN___")]
	NaN,
	[EnumStringMember("___Infinity___")]
	Infinity,
	[EnumStringMember("___-Infinity___")]
	InfinityNegative,
	[EnumStringMember("___BI___")]
	BigInt,
	[EnumStringMember("___1B___")]
	BooleanTrue,
	[EnumStringMember("___0B___")]
	BooleanFalse
}
