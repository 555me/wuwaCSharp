using System.Runtime.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

[EnumExtensions]
public enum ERealmBetweenAnim
{
	[EnumMember(Value = "AniOpen")]
	AniOpen,
	[EnumMember(Value = "AniClose")]
	AniClose
}
