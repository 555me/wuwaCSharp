using System;
using System.Threading;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public abstract class DiceGameEntityViewComponent : ActivityGameplayComponentBase<DiceGameEntityCreateData>
{
	protected int ViewBindingVersion { get; private set; }

	internal abstract bool IsViewValid();

	internal abstract void RefreshData();

	internal virtual UniTask PlayLockAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] lock presentation unsupported View={GetType().Name} Entity={OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId}", default(ReadOnlySpan<(string, object)>));
		return UniTask.CompletedTask;
	}

	internal virtual UniTask PlayActivateAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		return UniTask.CompletedTask;
	}

	internal virtual void SetPreActivation(bool active)
	{
	}

	internal FVector2D GetAnimPerformPosition()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		CheckViewValid(CancellationToken.None);
		return GetAnimPerformPositionInternal();
	}

	internal FVector2D GetOwnerAnimPerformPosition()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		return ((OwnerEntity?.GetComponent<DiceGameEntityDataComponent>())?.OwnerPlayer?.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>() ?? throw new InvalidOperationException("Owner player view is unavailable.")).GetAnimPerformPosition();
	}

	internal virtual UniTask ClearTransientAnimAsync(CancellationToken cancellationToken)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		InvalidateViewBinding();
		return UniTask.CompletedTask;
	}

	internal abstract void Unbind();

	protected void InvalidateViewBinding()
	{
		ViewBindingVersion++;
	}

	protected void CheckViewValid(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!IsViewValid())
		{
			throw new InvalidOperationException(GetType().Name + " view is unavailable.");
		}
	}

	protected bool IsAnimCurrent(int bindingVersion, CancellationToken cancellationToken)
	{
		if (!cancellationToken.IsCancellationRequested && bindingVersion == ViewBindingVersion)
		{
			return IsViewValid();
		}
		return false;
	}

	protected void CheckAnimCurrent(int bindingVersion, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!IsAnimCurrent(bindingVersion, cancellationToken))
		{
			throw new OperationCanceledException("Entity view binding changed during animation.");
		}
	}

	protected abstract FVector2D GetAnimPerformPositionInternal();

	protected sealed override void OnEnd()
	{
		Unbind();
	}
}
