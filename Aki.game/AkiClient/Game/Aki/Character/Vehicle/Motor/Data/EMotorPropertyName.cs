using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Vehicle.Motor.Data;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Vehicle/Motor/Data/EMotorPropertyName.EMotorPropertyName")]
public enum EMotorPropertyName : byte
{
	冲刺相关配置_全部_,
	加减速配置_全部_,
	重力标量,
	平衡配置_全部_,
	速度相关,
	动力相关,
	转向性能相关,
	倒车性能相关,
	前后轮刹车摩擦力,
	翱翔配置_全部_,
	新版漂移配置_全部_,
	EMotorPropertyName_MAX
}
