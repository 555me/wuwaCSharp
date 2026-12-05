using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class PianoQteBtnItem
{
	private readonly string KeyNameInternal = "";

	private UUIItem? UiItemInternal;

	private bool VisibilityInternal;

	private LevelSequencePlayer? LevelSequence;

	public string KeyName => KeyNameInternal;

	public UUIItem? UiItem => UiItemInternal;

	public bool Visibility => VisibilityInternal;

	public PianoQteBtnItem(string keyName, UUIItem uiItem, bool visibility)
	{
		KeyNameInternal = keyName;
		UiItemInternal = uiItem;
		VisibilityInternal = visibility;
		if (UiItemInternal != null)
		{
			UiItemInternal.SetUIActive(visibility);
		}
		LevelSequence = new LevelSequencePlayer(UiItemInternal);
		LevelSequence.BindSequenceCloseEvent(OnSequenceClose);
	}

	public void Dispose()
	{
		LevelSequence?.Clear();
		LevelSequence = null;
		UiItemInternal = null;
	}

	public void SetVisibility(bool visibility, EPianoQteResult? qteResult = null)
	{
		VisibilityInternal = visibility;
		if (UiItem != null)
		{
			if (visibility)
			{
				LevelSequence?.PlayLevelSequenceByName("Start");
				UiItem.SetUIActive(visibility);
			}
			else if (!qteResult.HasValue)
			{
				UiItem.SetUIActive(visibility);
			}
			else if (qteResult == EPianoQteResult.Success)
			{
				LevelSequence?.PlayLevelSequenceByName("Success");
				AudioSystem.Instance.PostEvent("play_sfx_gp_pianist_qte");
			}
			else
			{
				LevelSequence?.PlayLevelSequenceByName("Fail");
			}
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Success" || sequenceName == "Fail")
		{
			UiItem.SetUIActive(VisibilityInternal);
		}
	}
}
