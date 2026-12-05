using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EMp4GamepadShakeCurve
{
	Linear,
	[EnumStringMember("Insine")]
	InSine,
	[EnumStringMember("Outsine")]
	OutSine
}
