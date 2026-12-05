using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class PianoSubtitlesLogic
{
	private SceneItemTextComponent? CurrentPlayTextComp;

	public void StartGameplay()
	{
		EventSystem.Instance.Add<int>(EEventName.OnSceneTextOpen, OnSceneTextOpen);
		EventSystem.Instance.Add<int>(EEventName.OnSceneTextClose, OnSceneTextClose);
	}

	public void ExitGameplay()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnSceneTextOpen, OnSceneTextOpen);
		EventSystem.Instance.Remove<int>(EEventName.OnSceneTextClose, OnSceneTextClose);
		CurrentPlayTextComp = null;
	}

	private void OnSceneTextOpen(int pbDataId)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
		if (entityByPbDataId?.Entity == null)
		{
			return;
		}
		SceneItemTextComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemTextComponent>();
		if (component != null)
		{
			if (CurrentPlayTextComp != null)
			{
				CurrentPlayTextComp.StopTextVoice();
			}
			CurrentPlayTextComp = component;
		}
	}

	private void OnSceneTextClose(int pbDataId)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
		if (entityByPbDataId?.Entity != null)
		{
			SceneItemTextComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemTextComponent>();
			if (component != null && CurrentPlayTextComp == component)
			{
				CurrentPlayTextComp = null;
			}
		}
	}
}
