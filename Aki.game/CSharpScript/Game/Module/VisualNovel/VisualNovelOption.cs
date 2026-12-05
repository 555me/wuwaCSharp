using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Dialogue;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelOption
{
	public int SourceIndex { get; }

	public string TextKey { get; }

	public int? TextId { get; }

	public int? PlotOptionId { get; }

	public bool ReadMarkEnabled { get; }

	public int? ConfirmBoxId { get; }

	public bool Hidden { get; }

	public bool HideWhenConditionUnmet { get; }

	public bool HideConditionTextWhenUnmet { get; }

	public string TextKeyWhenConditionUnmet { get; }

	public bool HasLockTip { get; }

	public string LockTipTextKey { get; }

	public ITalkOptionSystemCondition? Condition { get; }

	public IReadOnlyList<IVisualNovelPerformanceBase> Performances { get; }

	private VisualNovelOption(DialogueOption option)
	{
		ITalkOption config = option.Config;
		ITalkOptionParamType typeParams = config.TypeParams;
		ITalkOptionVisualNovel val = (ITalkOptionVisualNovel)(object)((typeParams is ITalkOptionVisualNovel) ? typeParams : null);
		ITalkOptionPreConditionBase preCondition = config.PreCondition;
		ITalkOptionSystemCondition val2 = (ITalkOptionSystemCondition)(object)((preCondition is ITalkOptionSystemCondition) ? preCondition : null);
		SourceIndex = option.Index;
		TextKey = config.TidTalkOption ?? string.Empty;
		TextId = config.TextId;
		PlotOptionId = ((val != null) ? val.PlotOptionId : ((int?)null));
		ReadMarkEnabled = config.ReadMarkEnabled == true;
		int? num;
		if (val == null)
		{
			num = null;
		}
		else
		{
			ITalkOptionVisualNovelDoubleConfirm doubleConfirm = val.DoubleConfirm;
			num = ((doubleConfirm != null) ? new int?(doubleConfirm.ConfirmBoxId) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		ConfirmBoxId = ((valueOrDefault > 0) ? new int?(valueOrDefault) : ((int?)null));
		Hidden = config.HiddenOption == true;
		HideWhenConditionUnmet = val2 != null && val2.HideWhenUnmet == true;
		HideConditionTextWhenUnmet = val2 != null && val2.HideConditionTextWhenUnmet == true;
		TextKeyWhenConditionUnmet = ((val2 != null) ? val2.TidReplaceTextWhenUnmet : null) ?? string.Empty;
		HasLockTip = config.OptionLockTip != null;
		LockTipTextKey = GetLockTipTextKey(config.OptionLockTip);
		Condition = val2;
		Performances = ((val != null) ? val.OptionPerformances : null) ?? new List<IVisualNovelPerformanceBase>();
	}

	public static VisualNovelOption Create(DialogueOption option)
	{
		return new VisualNovelOption(option);
	}

	private static string GetLockTipTextKey(IOptionLockTip? lockTip)
	{
		if (!string.IsNullOrEmpty((lockTip != null) ? lockTip.TidHintText : null))
		{
			return lockTip.TidHintText;
		}
		if (lockTip == null || !lockTip.HintTextId.HasValue)
		{
			return string.Empty;
		}
		return $"[TextId: {lockTip.HintTextId.Value}]";
	}
}
