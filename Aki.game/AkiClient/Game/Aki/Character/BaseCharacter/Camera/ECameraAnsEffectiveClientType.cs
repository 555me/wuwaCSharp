using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/ECameraAnsEffectiveClientType.ECameraAnsEffectiveClientType")]
public enum ECameraAnsEffectiveClientType : byte
{
	单客户端_角色为中心_,
	全客户端_角色为中心_,
	锁定目标客户端_怪物为中心_,
	仇恨目标客户端_怪物为中心_,
	技能目标客户端_怪物为中心_,
	全客户端_怪物为中心_,
	锁定目标客户端_角色为中心_,
	单客户端_声骸为中心_,
	全客户端_声骸为中心_,
	单客户端_载具为中心_,
	全客户端_载具为中心_,
	单客户端_伴生物为中心_,
	全客户端_伴生物为中心_,
	仇恨目标客户端_角色为中心_,
	ECameraAnsEffectiveClientType_MAX
}
