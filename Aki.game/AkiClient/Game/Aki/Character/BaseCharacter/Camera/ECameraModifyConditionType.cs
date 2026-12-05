using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/ECameraModifyConditionType.ECameraModifyConditionType")]
public enum ECameraModifyConditionType : byte
{
	角色拥有Tag,
	锁定目标拥有Tag,
	臂长范围,
	锁定目标处于镜头左边,
	与锁定目标相对高度,
	与锁定目标的相对Yaw,
	当前pitch范围,
	与锁定目标的距离,
	范围阻挡检测,
	相机位于锁定目标连线轴的左侧,
	相机位于锁定目标连线轴的右侧,
	与角色的相对Yaw,
	ECameraModifyConditionType_MAX
}
