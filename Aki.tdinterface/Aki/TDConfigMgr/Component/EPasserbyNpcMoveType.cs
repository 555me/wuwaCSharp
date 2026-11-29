using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Component;

[EnumExtensions]
public enum EPasserbyNpcMoveType
{
	Spline,
	[EnumStringMember("NPCLift")]
	NpcLift
}
