using Aki.TDConfigMgr.Action;

public class SpecialTransitionViewParams : ISpecialTransitionViewParams
{
	public int? SpineId { get; set; }

	public string? BgPath { get; set; }

	public ICustomShowUi? CustomShowUi { get; set; }

	public string? AkEvent { get; set; }
}
