using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum ETeleportTransitionType
{
	PlayMp4,
	PlayEffect,
	CenterText,
	Seamless,
	FadeInScreen,
	DigitalScreen,
	CharacterDisplay,
	CustomLoading,
	CustomScreen,
	SpecialCustomLoading,
	PlayFlow
}
