using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterProgressTipsViewData : UiViewData
{
	public int ActivityId;

	public string IconPath = string.Empty;

	public int FinishedCount;

	public int TotalCount;

	public float DurationSeconds = 3f;
}
