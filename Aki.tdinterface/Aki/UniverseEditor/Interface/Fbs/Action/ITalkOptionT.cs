using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionT
{
	public string TidTalkOption { get; set; }

	public int TextId { get; set; }

	public int PlotLineId { get; set; }

	public string PlotLineKey { get; set; }

	public int Icon { get; set; }

	public IChangeIconT ChangeIcon { get; set; }

	public bool ReadMarkEnabled { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public ETalkOptionStyle OptionStyle { get; set; }

	public TTalkOptionPreConditionUnion PreCondition { get; set; }

	public bool _Folded { get; set; }

	public EEditFlag _EditFlag { get; set; }

	public IOptionLockTipT OptionLockTip { get; set; }

	public TTalkOptionParamUnion TypeParams { get; set; }

	public bool HiddenOption { get; set; }

	public ushort NullMask { get; set; }

	public ITalkOptionT()
	{
		TidTalkOption = null;
		TextId = 0;
		PlotLineId = 0;
		PlotLineKey = null;
		Icon = 0;
		ChangeIcon = null;
		ReadMarkEnabled = false;
		Actions = null;
		OptionStyle = ETalkOptionStyle.Default;
		PreCondition = null;
		_Folded = false;
		_EditFlag = EEditFlag.Add;
		OptionLockTip = null;
		TypeParams = null;
		HiddenOption = false;
		NullMask = 0;
	}
}
