using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPageRewardViewModel
{
	public int ActivityId;

	public string IconPath = string.Empty;

	public ETotalTopUpPreviewFunction PreviewFunction;

	public string PreviewContentId = string.Empty;

	public bool ShowCheckItem;

	public int ShowRewardCount;

	public ETotalTopUpClaimFunction ClaimFunction;

	private readonly TotalTopUpRewardData RewardData;

	private readonly TotalTopUpPageViewModel PageViewModel;

	public readonly int Index;

	public int Score => RewardData?.Score ?? 0;

	public ETotalTopUpRewardState State => RewardData?.State ?? ETotalTopUpRewardState.Lock;

	public int RewardConfigId => RewardData?.Id ?? 0;

	public int RewardItemId => RewardData?.FirstItemId ?? 0;

	public int RewardCount => RewardData?.FirstItemCount ?? 0;

	public TotalTopUpPageRewardViewModel(TotalTopUpRewardData rewardData, TotalTopUpPageViewModel pageViewModel, int index = 0)
	{
		RewardData = rewardData;
		PageViewModel = pageViewModel;
		Index = index;
		ActivityId = PageViewModel.ActData?.Id ?? 0;
	}

	public void InitData()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(RewardData?.FirstItemId ?? 0);
		if (itemConfigData == null)
		{
			(string, object) reference = ("ItemId", RewardData?.FirstItemId ?? 0);
			TotalTopUpUtil.Error("奖励物品配置不存在", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		if (RewardData == null)
		{
			TotalTopUpUtil.Error("奖励数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IconPath = itemConfigData.Icon;
		int id = RewardData.Id;
		Nullable rewardConfigById = TotalTopUpConfig.Instance.GetRewardConfigById(id);
		object obj;
		TotalTopUpReward val;
		if (!rewardConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			val = rewardConfigById.GetValueOrDefault();
			obj = val.PreviewContentId;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		PreviewContentId = (string)obj;
		int previewFunction;
		if (!rewardConfigById.HasValue)
		{
			previewFunction = 0;
		}
		else
		{
			val = rewardConfigById.Value;
			previewFunction = val.PreviewFunction;
		}
		PreviewFunction = (ETotalTopUpPreviewFunction)previewFunction;
		int claimFunction;
		if (!rewardConfigById.HasValue)
		{
			claimFunction = 0;
		}
		else
		{
			val = rewardConfigById.Value;
			claimFunction = val.ClaimFunction;
		}
		ClaimFunction = (ETotalTopUpClaimFunction)claimFunction;
		int showCheckItem;
		if (!rewardConfigById.HasValue)
		{
			showCheckItem = 0;
		}
		else
		{
			val = rewardConfigById.GetValueOrDefault();
			showCheckItem = (val.ShowPreviewIcon ? 1 : 0);
		}
		ShowCheckItem = (byte)showCheckItem != 0;
		int showRewardCount;
		if (!rewardConfigById.HasValue)
		{
			showRewardCount = 0;
		}
		else
		{
			val = rewardConfigById.GetValueOrDefault();
			showRewardCount = val.ShowRewardCount;
		}
		ShowRewardCount = showRewardCount;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("ConfigMain", (TotalTopUpConfig.Instance == null) ? "null" : "exist");
		buffer[1] = ("ConfigId", id);
		ref(string, object) reference2 = ref buffer[2];
		int? num;
		if (!rewardConfigById.HasValue)
		{
			num = null;
		}
		else
		{
			val = rewardConfigById.GetValueOrDefault();
			num = val.PreviewFunction;
		}
		reference2 = ("PreviewFunction", ((object)num) ?? ((object)0));
		ref(string, object) reference3 = ref buffer[3];
		int? num2;
		if (!rewardConfigById.HasValue)
		{
			num2 = null;
		}
		else
		{
			val = rewardConfigById.GetValueOrDefault();
			num2 = val.ClaimFunction;
		}
		reference3 = ("ClaimFunction", ((object)num2) ?? ((object)0));
		ref(string, object) reference4 = ref buffer[4];
		int num3;
		if (!rewardConfigById.HasValue)
		{
			num3 = 0;
		}
		else
		{
			val = rewardConfigById.GetValueOrDefault();
			num3 = (val.ShowPreviewIcon ? 1 : 0);
		}
		reference4 = ("ShowPreview", (byte)num3 != 0);
		TotalTopUpUtil.Debug("初始化奖励Config", buffer);
	}

	public void Claim()
	{
		PageViewModel.Claim(this);
	}

	public void PreviewReward()
	{
		PageViewModel.Preview(this);
	}
}
