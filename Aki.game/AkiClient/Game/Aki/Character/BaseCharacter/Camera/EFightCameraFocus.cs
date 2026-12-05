using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraFocus.EFightCameraFocus")]
public enum EFightCameraFocus : byte
{
	None,
	臂旋转Yaw过渡最小速度,
	臂旋转Yaw过渡最大速度,
	臂旋转Yaw过渡与目标Yaw角度最大差值,
	强锁定_启动左右对峙,
	强锁定_左右对峙_交换角度,
	强锁定_左右对峙_交换冷却,
	软锁定_镜头偏角最小值,
	软锁定_镜头偏角最大值,
	软锁定_锁定时相机臂偏移Y,
	强锁定_锁定时相机臂偏移Y,
	强锁定_输入灵敏度Yaw,
	强锁定_输入灵敏度Pitch,
	强锁定_输入灵敏度Yaw_手柄,
	强锁定_输入灵敏度Pitch_手柄,
	强锁定_切换目标_输入衰减律,
	强锁定_切换目标_角度系数,
	强锁定_切换目标_距离系数,
	强锁定_镜头偏角最小值,
	强锁定_镜头偏角最大值,
	强锁定_镜头俯仰角最小值,
	强锁定_镜头俯仰角最大值,
	软锁定_镜头Yaw输入解锁速度,
	软锁定_镜头Pitch输入解锁速度,
	软锁定_输入灵敏度Yaw,
	软锁定_输入灵敏度Pitch,
	软锁定_输入灵敏度Yaw_手柄,
	软锁定_输入灵敏度Pitch_手柄,
	臂旋转过渡速度最小系数_目标距离_,
	臂旋转过渡速度最大系数_目标距离_,
	臂旋转过渡速度最大距离_目标距离_,
	臂旋转过渡速度最小距离_目标距离_,
	强锁定_切换目标_启动速度,
	强锁定_切换目标_启动速度_手柄,
	臂旋转Pitch过渡最小速度,
	臂旋转Pitch过渡最大速度,
	臂旋转Pitch过渡与目标Pitch角度最大差值,
	软锁定_镜头输入缓冲时间,
	软锁定_镜头Yaw输入启动速度,
	软锁定_镜头Pitch输入启动速度,
	强锁定_左右对峙_启动距离阈值,
	强锁定_左右对峙_锁定方向,
	EFightCameraFocus_MAX
}
