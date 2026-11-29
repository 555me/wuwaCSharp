namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGuestOperateUiAnimationTypeT
{
	public EGuestOperateUiAnimation Type { get; set; }

	public IGuestOperateUiAnimationTypeT()
	{
		Type = EGuestOperateUiAnimation.Play;
	}
}
