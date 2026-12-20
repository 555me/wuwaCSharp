using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaDiyPanelSequence
{
	private UiSequencePlayer? SequencePlayer;

	private bool IsStartPlayed;

	public MechaDiyPanelSequence(UUIItem rootItem)
	{
		SequencePlayer = new UiSequencePlayer(rootItem);
	}

	public void PlayStart()
	{
		if (SequencePlayer != null)
		{
			IsStartPlayed = true;
			SequencePlayer.PlayOrReplaySequenceByName("Start");
		}
	}

	public UniTask PlayCloseAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStartPlayed || SequencePlayer == null)
		{
			return UniTask.CompletedTask;
		}
		IsStartPlayed = false;
		SequencePlayer.StopSequenceByKey("Start");
		return SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
	}

	public void PlaySequence(string sequenceName)
	{
		SequencePlayer?.PlayOrReplaySequenceByName(sequenceName);
	}

	public UniTask PlaySequenceAsync(string sequenceName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return SequencePlayer?.PlaySequenceAsync(sequenceName, new CustomPromise<bool>()) ?? UniTask.CompletedTask;
	}

	public void StopSequence(string sequenceName)
	{
		SequencePlayer?.StopSequenceByKey(sequenceName);
	}

	public void Clear()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		IsStartPlayed = false;
	}
}
