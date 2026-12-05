namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeInScreenT
{
	public EFadeUiOverride TypeOverride { get; set; }

	public IEaseDataT Ease { get; set; }

	public EFadeInScreenShowType ScreenType { get; set; }

	public bool KeepFadeAfterTreeEnd { get; set; }

	public bool KeepFadeAfterTreeRollBack { get; set; }

	public TFadeBackgroundUnion FadeBackground { get; set; }

	public bool OnlyLowMemoryDeviceExecute { get; set; }

	public byte NullMask { get; set; }

	public IFadeInScreenT()
	{
		TypeOverride = EFadeUiOverride.ShowTalkDialog;
		Ease = null;
		ScreenType = EFadeInScreenShowType.White;
		KeepFadeAfterTreeEnd = false;
		KeepFadeAfterTreeRollBack = false;
		FadeBackground = null;
		OnlyLowMemoryDeviceExecute = false;
		NullMask = 0;
	}
}
