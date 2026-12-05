using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Component;

[EnumExtensions]
public enum EPhantomExhibitSizeType
{
	Small,
	[EnumStringMember("Medium")]
	Big,
	Huge
}
