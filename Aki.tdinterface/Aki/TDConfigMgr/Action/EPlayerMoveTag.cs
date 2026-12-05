using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EPlayerMoveTag
{
	[EnumStringMember("载具.摩托.移动.高速行驶")]
	VehicleMotorHighSpeed,
	[EnumStringMember("载具.摩托.移动.低速行驶")]
	VehicleMotorLowSpeed,
	[EnumStringMember("载具.摩托.移动.环视.低速行驶")]
	VehicleMotorPanoramaLowSpeed,
	[EnumStringMember("载具.摩托.移动.环视.低速行驶2")]
	VehicleMotorPanoramaLowSpeed2
}
