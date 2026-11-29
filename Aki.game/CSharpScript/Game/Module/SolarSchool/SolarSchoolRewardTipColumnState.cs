using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

internal sealed class SolarSchoolRewardTipColumnState
{
	public readonly UUIVerticalLayout Layout;

	public readonly UUIItem ParentUiItem;

	public float ChildHeight;

	public float SliderHeight;

	public readonly Queue<SolarSchoolRewardTipData> RewardTipQueue;

	public SolarSchoolRewardTipItemBase? PendingRewardTipItem;

	public EItemLoadState NextRewardTipLoadState;

	public float NextRewardTipElapsedTime;

	public SolarSchoolRewardTipColumnState(UUIVerticalLayout layout, Queue<SolarSchoolRewardTipData> rewardTipQueue)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Layout = layout;
		ParentUiItem = ((ULGUIBehaviour)layout).RootUIComp.Get();
		RewardTipQueue = rewardTipQueue;
		((ULGUIBehaviour)layout).SetEnable(false);
	}

	public SolarSchoolRewardTipData? DequeueRewardTip()
	{
		SolarSchoolRewardTipData result = default;
		if (!RewardTipQueue.TryPop(ref result))
		{
			return null;
		}
		return result;
	}

	public void ResetPendingRewardTip()
	{
		PendingRewardTipItem = null;
		NextRewardTipLoadState = EItemLoadState.None;
		NextRewardTipElapsedTime = 0f;
	}
}
