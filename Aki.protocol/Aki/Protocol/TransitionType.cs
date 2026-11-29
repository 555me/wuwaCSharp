using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TransitionType
{
	[OriginalName("Empty")]
	Empty,
	[OriginalName("PlayEffect")]
	PlayEffect,
	[OriginalName("PlayMp4")]
	PlayMp4,
	[OriginalName("CenterText")]
	CenterText,
	[OriginalName("FadeInScreen")]
	FadeInScreen,
	[OriginalName("Seamless")]
	Seamless,
	[OriginalName("WithCharacterDisplay")]
	WithCharacterDisplay,
	[OriginalName("WithCustomLoading")]
	WithCustomLoading,
	[OriginalName("WithSpine")]
	WithSpine,
	[OriginalName("WithSpecialCustomLoading")]
	WithSpecialCustomLoading,
	[OriginalName("PlayFlow")]
	PlayFlow
}
