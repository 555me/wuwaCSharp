using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EBaseCurveType.EBaseCurveType")]
public enum EBaseCurveType : byte
{
	线性,
	二阶_凹函数,
	二阶_凸函数,
	三阶_凹函数,
	三阶_凸函数,
	三阶_S函数,
	三阶_反S函数,
	幂函数_凹函数,
	幂函数_凸函数,
	幂函数_S函数,
	幂函数_反S函数,
	幂函数_抛物线,
	缓入缓出,
	缓入急出,
	急入缓出,
	急入急出,
	资产曲线,
	EBaseCurveType_MAX
}
