using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class SurvivorsRogueCommandWeaponSelect : SurvivorsRogueCommandBaseObtain
{
	private int CurrentUnlockWeaponIndex;

	public SurvivorsRogueCommandWeaponSelect(ESurvivorsRogueCommandType type)
		: base(type)
	{
	}

	protected override void OnUpdate()
	{
		CurrentUnlockWeaponIndex = SurvivorsRogueModel.Instance.GainData.WeaponGainMap.Count;
	}

	protected override void OnBindView()
	{
		if (ObtainViewProxy != null)
		{
			ObtainViewProxy.OnGoodsSelected = OnGoodsSelected;
			ObtainViewProxy.OnSeqStartFinished = OnSeqStartFinished;
		}
	}

	public override string ToString()
	{
		return $"[WeaponSelect] Count: {GetSurvivorsOption().GoodsDetails.Count} ";
	}

	private SurvivorsOption GetSurvivorsOption()
	{
		return Data.WeaponSelectView.SurvivorsOption;
	}

	private void OnSeqStartFinished()
	{
		ObtainViewProxy?.GetRoleStatePanel()?.GetWeaponGridByIndex(CurrentUnlockWeaponIndex)?.SetSingleAnim(ESurvivorsSequenceName.Unlock.ToString());
	}

	private void OnGoodsSelected(int incId, bool bSelected)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (!bSelected || ObtainViewProxy == null)
		{
			return;
		}
		SurvivorsRogueRoleStatePanel roleStatePanel = ObtainViewProxy.GetRoleStatePanel();
		RepeatedField<GoodsDetail> goodsDetails = GetSurvivorsOption().GoodsDetails;
		GoodsDetail val = null;
		foreach (GoodsDetail item in goodsDetails)
		{
			SurvivorsGainData survivorsGainData = item.SurvivorsGainData;
			if (survivorsGainData != null && survivorsGainData.IncId == incId)
			{
				val = item;
				break;
			}
		}
		if (val == null)
		{
			return;
		}
		SurvivorsRogueWeaponStateGrid weaponGridByIndex = roleStatePanel.GetWeaponGridByIndex(CurrentUnlockWeaponIndex);
		if (weaponGridByIndex == null)
		{
			return;
		}
		int configId = val.SurvivorsGainData.ConfigId;
		RepeatedField<int> evolves = val.SurvivorsGainData.SurvivorsWeapon.Evolves;
		SurvivorsWeaponEvolve value = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponDefaultEvolve(configId).Value;
		evolves.Add(value.Id);
		SurvivorsWeaponGainData weaponData = new SurvivorsWeaponGainData(val.SurvivorsGainData.IncId, configId, val.SurvivorsGainData.SurvivorsWeapon);
		SurvivorsWeaponGridData data = new SurvivorsWeaponGridData
		{
			WeaponData = weaponData,
			IsLock = false,
			IsDisable = false
		};
		weaponGridByIndex.Refresh(data, isSelected: false, CurrentUnlockWeaponIndex);
		weaponGridByIndex.SetSingleAnim(ESurvivorsSequenceName.PreSelect.ToString());
		foreach (SurvivorsWeaponGainData value2 in SurvivorsRogueModel.Instance.GainData.WeaponGainMap.Values)
		{
			if (value2.Data.WeaponBondId == 0)
			{
				roleStatePanel.GetWeaponGrid(value2.ConfigId)?.SetDisConnected();
			}
		}
		int weaponBondOwnedWeaponId = SurvivorsRogueModel.Instance.GainData.GetWeaponBondOwnedWeaponId(configId);
		if (weaponBondOwnedWeaponId != 0)
		{
			SurvivorsRogueWeaponStateGrid? weaponGrid = roleStatePanel.GetWeaponGrid(weaponBondOwnedWeaponId);
			int gridIndex = weaponGrid.GridIndex;
			int distance = Math.Abs(CurrentUnlockWeaponIndex - gridIndex) - 1;
			weaponGrid.SetConnected(directionLeft: false, distance);
			weaponGridByIndex.SetConnected(directionLeft: true, distance);
		}
	}

	public override ISurvivorsObtainViewInfo? GetViewInfo()
	{
		SurvivorsOption survivorsOption = GetSurvivorsOption();
		return new SurvivorsObtainViewInfo
		{
			CaptionId = "SurvivorWeaponSelection_ScreenName",
			TitleId = "SurvivorsNewWeapon_Title",
			ButtonId = "SurvivorsNewWeapon_ConfirtButton",
			ChooseData = GetChooseData(survivorsOption, ESurvivorsObtainMode.SingleSelect),
			GoodsList = (IList<GoodsDetail>)survivorsOption.GoodsDetails
		};
	}
}
