using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.BaseConfig;

[EnumExtensions]
public enum EAppType
{
	[EnumStringMember("Development")]
	DEVELOPMENT,
	[EnumStringMember("Prerelease")]
	PREREKEASE,
	[EnumStringMember("Product")]
	PRODUCT
}
