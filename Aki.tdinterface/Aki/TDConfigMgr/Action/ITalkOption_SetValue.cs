using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITalkOption_SetValue
{
	public string? TidTalkOption;

	public int? TextId;

	public int? PlotLineId;

	public string? PlotLineKey;

	public int? Icon;

	public IChangeIcon? ChangeIcon;

	public bool? ReadMarkEnabled;

	public List<ActionInfo>? Actions;

	public ETalkOptionStyle? OptionStyle;

	public ITalkOptionPreConditionBase? PreCondition;

	public bool? _folded;

	public EEditFlag? _editFlag;

	public IOptionLockTip? OptionLockTip;

	public ITalkOptionParamType? TypeParams;

	public bool? HiddenOption;

	public ITalkOptionFocusPerformance? FocusPerformance;

	public string? EdOptionComment;
}
