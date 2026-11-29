using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewbieCourseV2RewardBannerPanel : UiPanelBase
{
	private static class ERewardBannerComponents
	{
		public const int SprIconLock = 0;

		public const int SprIcon = 1;

		public const int TxtRewardTitle = 2;

		public const int TxtRewardDesc = 3;

		public const int RedDot = 4;

		public const int BtnLookA = 5;
	}

	private int ActivityId;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickWeaponPreview));
		BtnBindInfo = list2;
	}

	public void SetActivityId(int activityId)
	{
		ActivityId = activityId;
	}

	public void RefreshWeaponPreviewEntrance()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ((ActivityId > 0) ? ActivityNewbieCourseV2Config.Instance.GetWeaponPreviewIdsForActivity(ActivityId) : Array.Empty<int>()).Length != 0;
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetRaycastTarget(flag);
			}
		}
	}

	private void OnClickWeaponPreview()
	{
		if (ActivityId <= 0)
		{
			return;
		}
		int[] weaponPreviewIdsForActivity = ActivityNewbieCourseV2Config.Instance.GetWeaponPreviewIdsForActivity(ActivityId);
		if (weaponPreviewIdsForActivity.Length != 0)
		{
			List<WeaponTrialData> list = BuildWeaponPreviewTrialDataList(weaponPreviewIdsForActivity);
			if (list.Count != 0)
			{
				WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
				WeaponDataBase[] weaponDataList = list.ToArray();
				weaponPreviewViewParam.WeaponDataList = weaponDataList;
				weaponPreviewViewParam.SelectedIndex = 0;
				WeaponPreviewViewParam param = weaponPreviewViewParam;
				UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
			}
		}
	}

	private List<WeaponTrialData> BuildWeaponPreviewTrialDataList(IReadOnlyList<int> previewIds)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		List<WeaponTrialData> list = new List<WeaponTrialData>();
		foreach (int previewId in previewIds)
		{
			if (previewId > 0)
			{
				Nullable trialWeaponConfig = WeaponConfig.Instance.GetTrialWeaponConfig(previewId);
				if (trialWeaponConfig.HasValue)
				{
					WeaponTrialData weaponTrialData = new WeaponTrialData();
					TrialWeaponInfo value = trialWeaponConfig.Value;
					weaponTrialData.SetTrialId(value.Id);
					list.Add(weaponTrialData);
				}
			}
		}
		return list;
	}
}
