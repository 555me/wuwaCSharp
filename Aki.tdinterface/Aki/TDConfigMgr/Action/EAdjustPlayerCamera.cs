using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EAdjustPlayerCamera
{
	[EnumStringMember("关卡.Common.镜头调整")]
	Basic,
	[EnumStringMember("关卡.Common.镜头.横版镜头")]
	Horizontal,
	[EnumStringMember("关卡.Common.镜头.对话镜头")]
	Dialog,
	[EnumStringMember("关卡.Common.镜头.固定镜头")]
	Fixed,
	[EnumStringMember("关卡.Common.镜头.锁轴镜头")]
	AxisLock,
	[EnumStringMember("关卡.Common.镜头.第一人称镜头")]
	FirstPerson,
	[EnumStringMember("关卡.Common.镜头.固定镜头看向目标")]
	FixedLookAt,
	[EnumStringMember("关卡.Common.镜头.固定位置监控镜头")]
	FixedSurveillance,
	[EnumStringMember("关卡.Common.镜头.区域焦点镜头")]
	ZoneFollow
}
