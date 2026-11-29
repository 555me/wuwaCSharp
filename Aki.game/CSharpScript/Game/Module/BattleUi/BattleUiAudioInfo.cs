using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiAudioInfo
{
	private const int DEFAULT_COOL_DOWN = 500;

	[StaticVariableRuleIgnore]
	private static readonly string[] AudioIds = new string[4] { "play_ui_fb_concerto_energy", "play_ui_fb_concerto_energy_rogue", "play_scene_ui_fight_focus_on", "play_scene_ui_fight_focus_switch" };

	public EBattleUiAudioType AudioType;

	public double CoolDownEndTime;

	public EBattleUiChild UiChildType;

	public void PlayAudio()
	{
		if (!(Time.Instance.Now < CoolDownEndTime) && BattleUiModel.Instance.ChildViewData.GetChildVisible(UiChildType))
		{
			PlayAudioImmediately();
		}
	}

	private void PlayAudioImmediately()
	{
		CoolDownEndTime = Time.Instance.Now + 500.0;
		EventSystem.Instance.Emit(EEventName.BattleUiPlayAudio, AudioIds[(int)AudioType]);
	}

	public void Reset()
	{
		CoolDownEndTime = 0.0;
	}
}
