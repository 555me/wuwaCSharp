using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

internal abstract class DiceGameCollectTabViewBase : UiTabViewBase
{
	private int ActivityId;

	protected override void OnAfterShow()
	{
		ActivityId = ((ExtraParams is int num) ? num : 0);
		Refresh(ActivityId, DiceGameModel.Instance.GetViewData(ActivityId));
		UiViewSequence?.PlaySequence("Start");
	}

	protected void PlayItemSwitchSequence()
	{
		UiViewSequence?.PlaySequence("Switch");
	}

	protected override void AddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void RemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (activityId == ActivityId && IsShowOrShowing)
		{
			Refresh(ActivityId, DiceGameModel.Instance.GetViewData(ActivityId));
		}
	}

	protected string GetTabTitleKey()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (Params is UiDynamicTab val)
		{
			return val.TabName ?? string.Empty;
		}
		return string.Empty;
	}

	protected int AddCategoryItem(List<IMultiTemplateGridData> data, Dictionary<int, DiceGameCollectHeaderTemplateData> headers, int categoryId, bool unlocked, IMultiTemplateGridData item)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!headers.TryGetValue(categoryId, out DiceGameCollectHeaderTemplateData value))
		{
			Nullable gallery = DiceGameConfig.Instance.GetGallery(categoryId);
			object obj;
			if (!gallery.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameGallery valueOrDefault = gallery.GetValueOrDefault();
				obj = valueOrDefault.ListName;
			}
			string text = (string)obj;
			if (string.IsNullOrEmpty(text))
			{
				text = GetTabTitleKey();
			}
			value = new DiceGameCollectHeaderTemplateData
			{
				Data = new DiceGameCollectHeaderData(text, 0, 0)
			};
			headers.Add(categoryId, value);
			data.Add(value);
		}
		int num = value.Data.UnlockedCount;
		if (unlocked)
		{
			num++;
		}
		value.Data = value.Data with
		{
			UnlockedCount = num,
			TotalCount = value.Data.TotalCount + 1
		};
		int count = data.Count;
		data.Add(item);
		return count;
	}

	protected abstract void Refresh(int activityId, DiceGameViewData? snapshot);
}
