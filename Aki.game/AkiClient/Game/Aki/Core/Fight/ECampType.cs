using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/ECampType.ECampType")]
public enum ECampType : byte
{
	不生效,
	对自己,
	对敌方,
	对友方,
	对自己和友方,
	对自己和敌方,
	全部,
	ECampType_MAX
}
