using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPreviewWeaponSubView : TotalTopUpPreviewSubViewBase
{
	private List<int> TrailIdList = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIButtonComponent)) };
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickCheck)) };
	}

	public override void ShowPreview(ITotalTopUpPreviewViewParam param)
	{
		if (param != null && param.RewardData?.TotalTopUpWeaponPackageData != null)
		{
			TrailIdList = new List<int>(param.RewardData.TotalTopUpWeaponPackageData.WeaponTrialIdList);
		}
	}

	private void OnClickCheck()
	{
		List<WeaponDataBase> list = new List<WeaponDataBase>();
		foreach (int trailId in TrailIdList)
		{
			WeaponTrialData weaponTrialData = new WeaponTrialData();
			weaponTrialData.SetTrialId(trailId);
			list.Add(weaponTrialData);
			TotalTopUpUtil.Debug("预览武器试用ID", ("TrialId", (object)trailId));
		}
		WeaponPreviewViewParam param = new WeaponPreviewViewParam
		{
			WeaponDataList = list.ToArray(),
			SelectedIndex = 0
		};
		UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
	}
}
