using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.Flow;

public class TalkRecord
{
	public ITalkItem TalkItem { get; set; }

	public bool IsOption { get; set; }

	public int? OptionIndex { get; set; }
}
