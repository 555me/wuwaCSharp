using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleDungeonGuideButton : BattleEntranceButton
{
	private LevelSequencePlayer? LevelSequencePlayer;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		if (param != null)
		{
			AddEvents();
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
	}

	public override void Reset()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		RemoveEvents();
		base.Reset();
	}

	protected void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.RoleIntroductionViewHide, (Action)OnRoleIntroductionViewHide);
	}

	protected void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.RoleIntroductionViewHide, (Action)OnRoleIntroductionViewHide);
	}

	private void OnRoleIntroductionViewHide()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Shouqi");
	}
}
