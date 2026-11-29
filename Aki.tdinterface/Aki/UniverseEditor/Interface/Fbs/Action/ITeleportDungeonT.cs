namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportDungeonT
{
	public int DungeonId { get; set; }

	public bool IsRegroup { get; set; }

	public int LocationEntityId { get; set; }

	public TTeleportTransitionOptionUnion TransitionOption { get; set; }

	public bool IsNeedSecondaryConfirmation { get; set; }

	public bool UseLocationEntityGravity { get; set; }

	public bool ContinueSave { get; set; }

	public bool IsBanMapSound { get; set; }

	public byte NullMask { get; set; }

	public ITeleportDungeonT()
	{
		DungeonId = 0;
		IsRegroup = false;
		LocationEntityId = 0;
		TransitionOption = null;
		IsNeedSecondaryConfirmation = false;
		UseLocationEntityGravity = false;
		ContinueSave = false;
		IsBanMapSound = false;
		NullMask = 0;
	}
}
