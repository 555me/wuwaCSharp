using Aki.Config;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadStateCommonParam
{
	public float OutMonsterHalfHeight;

	public float OutTopMargin;

	public float OutHorizontalMargin;

	public bool DrawHeadStateSocket;

	public void Init()
	{
		OutMonsterHalfHeight = ConfigCommonParamById.GetFloatConfig("HeadStateOutMonsterHeight").Value / 2f;
		OutTopMargin = ConfigCommonParamById.GetFloatConfig("HeadStateOutTopMargin").Value;
		OutHorizontalMargin = ConfigCommonParamById.GetFloatConfig("HeadStateOutHorizontalMargin").Value;
	}
}
