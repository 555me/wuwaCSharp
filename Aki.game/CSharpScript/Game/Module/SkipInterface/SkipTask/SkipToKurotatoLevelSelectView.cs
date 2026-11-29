using System;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToKurotatoLevelSelectView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Finish();
		int levelId = Convert.ToInt32(data[0]);
		KurotatoActivityData kurotatoActivityData = KurotatoActivityController.Instance?.GetActivityData();
		Nullable val = KurotatoConfig.Instance?.GetLevelConfig(levelId);
		if (kurotatoActivityData != null && val.HasValue)
		{
			KurotatoLevel value = val.Value;
			if (kurotatoActivityData.IsStageEntranceUnLock((EKurotatoLevelMode)value.LevelGroup))
			{
				KurotatoLevelSelectViewData kurotatoLevelSelectViewData = new KurotatoLevelSelectViewData();
				kurotatoLevelSelectViewData.LevelId = levelId;
				UiManager.Instance.OpenView(EUiViewName.KurotatoLevelSelectView, kurotatoLevelSelectViewData);
				return;
			}
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("KurotatoLevelLockedTip");
	}
}
