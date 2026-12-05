using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversaryEnterRewardProgressItem : GridProxyAbstract<AnniversarySubActivityDataBase>
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int TxtValue = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(AnniversarySubActivityDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		(int, int) currentProgress = data.GetCurrentProgress();
		int item = currentProgress.Item1;
		int item2 = currentProgress.Item2;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{item}/{item2}", true);
		}
		Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(data.GetActivityId());
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			string text3;
			if (!activityConfig.HasValue)
			{
				text3 = "";
			}
			else
			{
				Activity value = activityConfig.Value;
				text3 = value.Title;
			}
			text2.ShowTextNew(text3);
		}
	}
}
