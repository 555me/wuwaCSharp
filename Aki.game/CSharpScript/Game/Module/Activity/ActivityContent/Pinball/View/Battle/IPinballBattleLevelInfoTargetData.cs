namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public interface IPinballBattleLevelInfoTargetData
{
	bool IsSpecial { get; set; }

	bool IsFinish { get; set; }

	string Desc { get; set; }

	int Value { get; set; }
}
