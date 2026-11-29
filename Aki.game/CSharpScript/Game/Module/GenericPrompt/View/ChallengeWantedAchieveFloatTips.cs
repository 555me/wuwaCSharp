using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class ChallengeWantedAchieveFloatTips : GenericPromptFloatTipsBase
{
	public ChallengeWantedAchieveFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void SetMainText(params IReadOnlyList<object?> param)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		if (!string.IsNullOrEmpty(Data?.MainTextObj?.TextKey))
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(Data.MainTextObj.TextKey);
			if (!StringUtils.IsBlank(configTextByKey))
			{
				string[] array = new string[param.Count];
				for (int i = 0; i < param.Count; i++)
				{
					array[i] = param[i]?.ToString();
				}
				if (text != null)
				{
					text.SetText(StringUtils.Format(configTextByKey, array), true);
				}
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		GenericPromptTypes value = TypeConfig.Value;
		if (!StringUtils.IsBlank(value.GeneralText))
		{
			LguiUtil instance = LguiUtil.Instance;
			value = TypeConfig.Value;
			instance.SetLocalTextNew(text, value.GeneralText, param);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		if (!string.IsNullOrEmpty(Data?.ExtraTextObj?.TextKey))
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(Data.ExtraTextObj.TextKey);
			if (!StringUtils.IsBlank(configTextByKey))
			{
				string[] array = new string[param.Count];
				for (int i = 0; i < param.Count; i++)
				{
					array[i] = param[i]?.ToString();
				}
				if (text != null)
				{
					text.SetText(StringUtils.Format(configTextByKey, array), true);
				}
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		GenericPromptTypes value = TypeConfig.Value;
		if (!StringUtils.IsBlank(value.GeneralExtraText))
		{
			LguiUtil instance = LguiUtil.Instance;
			value = TypeConfig.Value;
			instance.SetLocalTextNew(text, value.GeneralExtraText, param);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}
}
