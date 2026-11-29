using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EMotorFightAttrShowType, string> motorFightAttrShowTypeToName = new Dictionary<EMotorFightAttrShowType, string>
	{
		{
			EMotorFightAttrShowType.MainGun,
			"MotorFightGame_UIAttriDesc_01"
		},
		{
			EMotorFightAttrShowType.Wingman,
			"MotorFightGame_UIAttriDesc_02"
		},
		{
			EMotorFightAttrShowType.Common,
			"MotorFightGame_UIAttriDesc_03"
		}
	};
}
