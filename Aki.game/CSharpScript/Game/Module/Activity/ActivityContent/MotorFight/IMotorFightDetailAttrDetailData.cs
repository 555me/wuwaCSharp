using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public interface IMotorFightDetailAttrDetailData
{
	MotorFightAttrShow Config { get; set; }

	EMotorFightAttrShowType Type { get; set; }
}
