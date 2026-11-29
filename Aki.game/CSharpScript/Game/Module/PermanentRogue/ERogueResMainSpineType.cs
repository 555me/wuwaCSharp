using System.Runtime.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.PermanentRogue;

[EnumExtensions]
public enum ERogueResMainSpineType
{
	[EnumMember(Value = "IdleF")]
	Female,
	[EnumMember(Value = "IdleM")]
	Male
}
