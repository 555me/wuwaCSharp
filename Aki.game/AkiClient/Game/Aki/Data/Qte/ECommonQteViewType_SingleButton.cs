using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Qte/ECommonQteViewType_SingleButton.ECommonQteViewType_SingleButton")]
public enum ECommonQteViewType_SingleButton : byte
{
	单按钮通用界面,
	单按钮点击3D界面,
	聚焦点击按钮,
	单按钮无图标快启动界面,
	圆环单击界面,
	缩圈单击界面,
	区间点击界面,
	HuntBulbs缩圈点击,
	ECommonQteViewType_MAX
}
