using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

public class MatchThreeRoleSelectViewParams
{
	public EMatchThreeRolePopupMode Mode;

	public MatchThreeLevelDetailViewModel? ViewModel;

	public Action? OnRoleSelected;

	public int FocusRoleId;

	public Action? OnClosed;
}
