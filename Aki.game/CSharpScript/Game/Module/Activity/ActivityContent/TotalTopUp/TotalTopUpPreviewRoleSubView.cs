using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPreviewRoleSubView : TotalTopUpPreviewSubViewBase
{
	private List<int> TrailIdList = new List<int>();

	private int PropsItemId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickCheckItem)),
			(1, new Action(OnClickCheckRole))
		};
	}

	public override void ShowPreview(ITotalTopUpPreviewViewParam param)
	{
		if (param != null && param.RewardData?.TotalTopUpRolePackageData != null)
		{
			TotalTopUpRolePackageData totalTopUpRolePackageData = param.RewardData.TotalTopUpRolePackageData;
			TrailIdList = new List<int>(totalTopUpRolePackageData.RoleTrialIdList);
			PropsItemId = totalTopUpRolePackageData.ItemId;
		}
	}

	private void OnClickCheckItem()
	{
		ItemController.Instance.OpenItemTipsByItemId(PropsItemId, canSkip: false);
	}

	private void OnClickCheckRole()
	{
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, TrailIdList);
	}
}
