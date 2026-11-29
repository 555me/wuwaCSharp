using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreePieceAdditionView : UiPanelBase
{
	protected Piece? Piece;

	protected IPieceComponent? Component;

	protected UiSequencePlayer? SequencePlayer;

	public void Refresh(Piece piece, IPieceComponent comp)
	{
		Piece = piece;
		Component = comp;
		RefreshAppearance();
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		RefreshAppearance();
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	protected virtual void RefreshAppearance()
	{
	}

	public UniTask PlayAnimAsync(string sequence)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return SequencePlayer?.PlaySequenceAsync(sequence, new CustomPromise<bool>()) ?? UniTask.CompletedTask;
	}
}
