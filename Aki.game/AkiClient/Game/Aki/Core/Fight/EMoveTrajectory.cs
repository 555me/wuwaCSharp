using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EMoveTrajectory.EMoveTrajectory")]
public enum EMoveTrajectory : byte
{
	默认,
	追踪子弹,
	限时命中子弹,
	围绕中心旋转,
	时间限制抛物线子弹,
	角度限制抛物线子弹,
	跟随目标,
	EMoveTrajectory_MAX
}
