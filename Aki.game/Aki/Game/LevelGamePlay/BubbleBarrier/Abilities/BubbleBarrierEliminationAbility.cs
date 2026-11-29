using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierEliminationAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierEffectAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly HashSet<int> _pendingHandles = new HashSet<int>();

	protected override void OnEffectActivated()
	{
		Component.BubbleEliminated += OnBubbleEliminated;
		Component.EliminationSettled += OnEliminationSettled;
	}

	protected override void OnEffectDeactivated()
	{
		Component.BubbleEliminated -= OnBubbleEliminated;
		Component.EliminationSettled -= OnEliminationSettled;
		foreach (int pendingHandle in _pendingHandles)
		{
			Renderer.ReleaseBubble(pendingHandle);
		}
		_pendingHandles.Clear();
	}

	private void OnBubbleEliminated(BubbleEliminationRequest request)
	{
		int renderHandle = request.RenderHandle;
		if (renderHandle != -1)
		{
			_pendingHandles.Add(renderHandle);
		}
	}

	private void OnEliminationSettled(bool enterCorePhase)
	{
		Schedule(Config.EliminateMeshHideDelay * 1000f, () =>
		{
			foreach (int pendingHandle in _pendingHandles)
			{
				Renderer.ReleaseBubble(pendingHandle);
			}
			_pendingHandles.Clear();
			if (enterCorePhase)
			{
				Component.ActivatePendingCorePhase();
			}
			else
			{
				Schedule(Config.EliminateRotationDelay * 1000f, () =>
				{
					Component.ActivatePendingRotation();
				});
			}
		});
	}
}
