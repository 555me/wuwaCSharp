using System.Runtime.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

[EnumExtensions]
public enum ERoadBookAnim
{
	[EnumMember(Value = "AniOpen")]
	AniOpen,
	[EnumMember(Value = "AniClose")]
	AniClose
}
