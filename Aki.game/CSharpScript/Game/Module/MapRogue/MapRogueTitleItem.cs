using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueTitleItem : UiPanelBase
{
	public Func<bool>? CheckCanBtnClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(0, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnClick)) };
	}

	protected override void OnStart()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo != null)
		{
			Nullable insGridConfigByInstId = MapRogueConfig.Instance.GetInsGridConfigByInstId(gameInfo.InstanceId);
			if (insGridConfigByInstId.HasValue)
			{
				UUIText text = GetText(1);
				LguiUtil instance = LguiUtil.Instance;
				RogueResInstGrid value = insGridConfigByInstId.Value;
				instance.SetLocalTextNew(text, value.Title);
				RefreshProgress();
			}
		}
	}

	public void RefreshProgress()
	{
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo != null)
		{
			int num = gameInfo.ExplorationCurrentProgress();
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RogueResExplore_3", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
	}

	private void OnBtnClick()
	{
		if (CheckCanBtnClick == null || CheckCanBtnClick())
		{
			MapRogueController.Instance.OpenExplore();
		}
	}
}
