namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayGuestUiAnimationT
{
	public EGuestOperateUiAnimation Type { get; set; }

	public IPlayGuestCartethyiaT PlayGuestUiAnimation { get; set; }

	public IPlayGuestUiAnimationT()
	{
		Type = EGuestOperateUiAnimation.Play;
		PlayGuestUiAnimation = null;
	}
}
