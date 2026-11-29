using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymUnlockTipView : UiViewBase
{
	private class EComponents
	{
		public const int UnLockText = 0;
	}

	public LordGymUnlockTipView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnBeforeShow()
	{
		int lordId = (int)OpenParam;
		RefreshLord(lordId);
	}

	private void RefreshLord(int lordId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
		if (lordGymConfig.HasValue)
		{
			LordGym value = lordGymConfig.Value;
			if (value.Version == 2)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_LordGymNewDifficultyUnlock_Text");
			}
			else if (value.Version == 3)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_LordGymNewDifficultyUnlock_Text");
			}
			else
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.GymTitle, (string)null);
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "LordGymUnLock", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew ?? ""));
			}
			if (!LordGymModel.Instance.GetLordGymHasRead(lordId))
			{
				LordGymController.Instance.ReadLordGym(lordId);
			}
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		CloseMe();
	}
}
