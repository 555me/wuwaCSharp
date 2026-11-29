using System.Collections.Generic;
using Aki.Protocol;

public class SurvivorsRogueCommandRewardSelect : SurvivorsRogueCommandBaseObtain
{
	public SurvivorsRogueCommandRewardSelect(ESurvivorsRogueCommandType type)
		: base(type)
	{
	}

	public override string ToString()
	{
		return $"[RewardSelect] Count: {GetSurvivorsOption().GoodsDetails.Count} ";
	}

	private SurvivorsOption GetSurvivorsOption()
	{
		return Data.TokenSelectView.SurvivorsOption;
	}

	public override ISurvivorsObtainViewInfo? GetViewInfo()
	{
		SurvivorsOption survivorsOption = GetSurvivorsOption();
		return new SurvivorsObtainViewInfo
		{
			CaptionId = "SurvivorPropSelection_ScreenName",
			TitleId = "SurvivorsNewProp_Title",
			ButtonId = "SurvivorsNewProp_ConfirtButton",
			ChooseData = GetChooseData(survivorsOption, ESurvivorsObtainMode.SingleSelect),
			GoodsList = (IList<GoodsDetail>)survivorsOption.GoodsDetails
		};
	}
}
