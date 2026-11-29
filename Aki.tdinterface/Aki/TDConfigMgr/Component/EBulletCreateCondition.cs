using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Component;

[EnumExtensions]
public enum EBulletCreateCondition
{
	OnHit,
	OnMatching,
	OnCollision,
	[EnumStringMember("OnThrowDelayTime")]
	OnThrowTriggerTime,
	OpenGravityCollision
}
