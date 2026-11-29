using Aki.TDConfigMgr.Action;

public interface ISpecialTransitionViewParams
{
	int? SpineId { get; set; }

	string? BgPath { get; set; }

	ICustomShowUi? CustomShowUi { get; set; }

	string? AkEvent { get; set; }
}
