using CSharpScript.Game.Ui;

public static class HonamiStoryGamepadUtil
{
	public static void HideAllTips()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) is HonamiStoryBackpackView honamiStoryBackpackView)
		{
			honamiStoryBackpackView.HideAllTips();
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpBackpackView) is HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView)
		{
			honamiStoryPickUpBackpackView.HideAllTips();
		}
	}

	public static void EnterMask()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) is HonamiStoryBackpackView honamiStoryBackpackView)
		{
			honamiStoryBackpackView.OnEnterGamepadMask();
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpBackpackView) is HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView)
		{
			honamiStoryPickUpBackpackView.OnEnterGamepadMask();
		}
	}

	public static void ExitMask()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) is HonamiStoryBackpackView honamiStoryBackpackView)
		{
			honamiStoryBackpackView.OnExitGamepadMask();
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpBackpackView) is HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView)
		{
			honamiStoryPickUpBackpackView.OnExitGamepadMask();
		}
	}
}
