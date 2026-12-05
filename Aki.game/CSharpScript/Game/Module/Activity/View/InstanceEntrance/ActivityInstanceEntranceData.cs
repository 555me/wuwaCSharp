using System;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityInstanceEntranceData
{
	private ActivityEntrancePointData? ActivityEntrancePointData;

	private ActivityEntranceDescInfoData? ActivityEntranceDescInfoData;

	private ActivityEntranceSelectItemData? ActivityEntranceSelectItemData;

	private ActivityEntranceCaptionItemData? ActivityEntranceCaptionItemData;

	private ActivityEntranceDropDownData? ActivityEntranceDropDownData;

	private ActivityEntranceMonsterPreviewData? ActivityEntranceMonsterPreviewData;

	private Action<int>? ClickConfirmCallBack;

	public ActivityEntrancePointData? GetActivityEntrancePointData()
	{
		return ActivityEntrancePointData;
	}

	public ActivityEntranceDescInfoData? GetActivityEntranceDescInfoData()
	{
		return ActivityEntranceDescInfoData;
	}

	public ActivityEntranceSelectItemData? GetActivityEntranceSelectItemData()
	{
		return ActivityEntranceSelectItemData;
	}

	public ActivityEntranceCaptionItemData? GetActivityEntranceCaptionItemData()
	{
		return ActivityEntranceCaptionItemData;
	}

	public ActivityEntranceDropDownData? GetActivityEntranceDropDownData()
	{
		return ActivityEntranceDropDownData;
	}

	public ActivityEntranceMonsterPreviewData? GetActivityEntranceMonsterPreviewData()
	{
		return ActivityEntranceMonsterPreviewData;
	}

	public Action<int>? GetClickConfirmCallBack()
	{
		return ClickConfirmCallBack;
	}

	public static ActivityInstanceEntranceData Create(ActivityEntrancePointData activityEntrancePointData, ActivityEntranceDescInfoData activityEntranceDescInfoData, ActivityEntranceSelectItemData activityEntranceSelectItemData, ActivityEntranceCaptionItemData activityEntranceCaptionItemData, ActivityEntranceDropDownData activityEntranceDropDownData, ActivityEntranceMonsterPreviewData activityEntranceMonsterPreviewData, Action clickConfirmCallBack)
	{
		return new ActivityInstanceEntranceData
		{
			ActivityEntrancePointData = activityEntrancePointData,
			ActivityEntranceDescInfoData = activityEntranceDescInfoData,
			ActivityEntranceSelectItemData = activityEntranceSelectItemData,
			ActivityEntranceCaptionItemData = activityEntranceCaptionItemData,
			ActivityEntranceMonsterPreviewData = activityEntranceMonsterPreviewData,
			ActivityEntranceDropDownData = activityEntranceDropDownData,
			ClickConfirmCallBack = (int _) =>
			{
				clickConfirmCallBack?.Invoke();
			}
		};
	}
}
