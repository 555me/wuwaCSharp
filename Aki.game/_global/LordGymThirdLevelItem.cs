using Aki.Config;
using UnrealEngine;

public class LordGymThirdLevelItem : LordGymDifficultyItem
{
	private class EComponent
	{
		public const int NumSprite = 1;
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos[1] = (1, typeof(UUISprite));
	}

	protected override void SetLevelText(LordGym config)
	{
		string text = config.Difficulty.ToString();
		SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}", new string[2] { text, text }), GetSprite(1), setSize: true);
	}
}
