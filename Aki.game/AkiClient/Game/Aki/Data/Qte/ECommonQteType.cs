using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Qte/ECommonQteType.ECommonQteType")]
public enum ECommonQteType : byte
{
	单按钮点击型,
	单按钮连击型,
	单按钮滑动型,
	单按钮长按型,
	多按钮选项型,
	单按钮连续输入型,
	ECommonQteType_MAX
}
