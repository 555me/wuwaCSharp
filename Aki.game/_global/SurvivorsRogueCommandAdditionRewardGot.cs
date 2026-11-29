using System.Collections.Generic;
using Aki.Protocol;

public class SurvivorsRogueCommandAdditionRewardGot : SurvivorsRogueCommandBaseObtain
{
	public override string ToString()
	{
		return $"[AdditionRewardGot] Count: {GetSurvivorsOption().GoodsDetails.Count} ";
	}

	public SurvivorsRogueCommandAdditionRewardGot(ESurvivorsRogueCommandType type)
		: base(type)
	{
	}

	protected override void OnBindView()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (ObtainViewProxy == null)
		{
			return;
		}
		bool selectOn = false;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GoodsDetail goodsDetail in GetSurvivorsOption().GoodsDetails)
		{
			SurvivorsGainData survivorsGainData = goodsDetail.SurvivorsGainData;
			if (survivorsGainData == null)
			{
				continue;
			}
			string text = ((object)survivorsGainData.DataCase/*cast due to constrained. prefix*/).ToString();
			if (!(text == "Proto_SurvivorsRoleLv"))
			{
				if (text == "Proto_SurvivorsWeaponLv")
				{
					int weaponId = survivorsGainData.SurvivorsWeaponLv.WeaponId;
					hashSet.Add(weaponId);
				}
			}
			else
			{
				selectOn = true;
			}
		}
		ObtainViewProxy.GetRoleStatePanel()?.RoleGrid?.SetSelectOn(selectOn);
		foreach (int item in hashSet)
		{
			ObtainViewProxy.GetRoleStatePanel()?.GetWeaponGrid(item)?.SetSelectOn(bUp: true);
		}
	}

	private SurvivorsOption GetSurvivorsOption()
	{
		return Data.RoleOrWeaponUpView.SurvivorsOption;
	}

	public override ISurvivorsObtainViewInfo? GetViewInfo()
	{
		SurvivorsOption survivorsOption = GetSurvivorsOption();
		return new SurvivorsObtainViewInfo
		{
			CaptionId = "SurvivorPropObtain_ScreenName",
			TitleId = "SurvivorsItemAcquireAdditionallyTitle",
			ButtonId = "SurvivorsTreasure_ConfirtButton",
			ChooseData = GetChooseData(survivorsOption),
			GoodsList = (IList<GoodsDetail>)survivorsOption.GoodsDetails
		};
	}
}
