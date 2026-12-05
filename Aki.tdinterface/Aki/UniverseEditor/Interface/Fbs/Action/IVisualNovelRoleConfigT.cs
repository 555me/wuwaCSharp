namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelRoleConfigT
{
	public int Expression { get; set; }

	public EAvgVisualEffect VisualEffect { get; set; }

	public bool HideAvatar { get; set; }

	public bool HidePortrait { get; set; }

	public int CustomLayer { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelRoleConfigT()
	{
		Expression = 0;
		VisualEffect = EAvgVisualEffect.Default;
		HideAvatar = false;
		HidePortrait = false;
		CustomLayer = 0;
		NullMask = 0;
	}
}
