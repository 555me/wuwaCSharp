using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFailedTeleportT
{
	public IPosAT Position { get; set; }

	public int PositionEntityId { get; set; }

	public bool IsConfirm { get; set; }

	public int ConfirmId { get; set; }

	public TTeleportTransitionOptionUnion TransitionOption { get; set; }

	public bool GravityFlip { get; set; }

	public byte NullMask { get; set; }

	public IFailedTeleportT()
	{
		Position = null;
		PositionEntityId = 0;
		IsConfirm = false;
		ConfirmId = 0;
		TransitionOption = null;
		GravityFlip = false;
		NullMask = 0;
	}
}
