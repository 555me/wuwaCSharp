using System;
using UnrealEngine;

public sealed class Formation3DOrnamentPreparation : IDisposable
{
	private readonly UiModelBase Model;

	private readonly Func<bool> IsCurrent;

	private readonly Func<bool> IsOwnerVisible;

	private readonly Func<float>? GetOwnerDither;

	private readonly Formation3DEffectFade Fade;

	private readonly long StartedAt = Environment.TickCount64;

	private int TaskId;

	private bool Requested;

	private bool Ready;

	private bool Revealed;

	private bool DesiredVisible;

	private bool Disposed;

	public bool IsDisposed => Disposed;

	public bool IsFading
	{
		get
		{
			if (!Disposed)
			{
				return Fade.IsFading;
			}
			return false;
		}
	}

	public bool NeedsTick
	{
		get
		{
			if (!Disposed)
			{
				if (Ready && Revealed)
				{
					return !Fade.IsFinished;
				}
				return true;
			}
			return false;
		}
	}

	public Formation3DOrnamentPreparation(UiModelBase model, Func<bool> isCurrent, Func<bool> isOwnerVisible, Func<float>? getOwnerDither = null)
	{
		Model = model;
		IsCurrent = isCurrent;
		IsOwnerVisible = isOwnerVisible;
		GetOwnerDither = getOwnerDither;
		Fade = new Formation3DEffectFade(() => Model.CheckGetComponent<UiModelActorComponent>()?.Actor);
		Model.CheckGetComponent<UiModelDataComponent>()?.SetVisible(visible: false);
	}

	public void SetVisible(bool visible)
	{
		DesiredVisible = visible;
		Tick(0f);
	}

	public void Tick(float deltaTime)
	{
		if (Disposed)
		{
			return;
		}
		if (!IsCurrent() || ((!Ready || !Fade.IsPrepared) && Environment.TickCount64 - StartedAt > 30000))
		{
			Dispose();
			return;
		}
		UiModelDataComponent uiModelDataComponent = Model.CheckGetComponent<UiModelDataComponent>();
		UiModelActorComponent uiModelActorComponent = Model.CheckGetComponent<UiModelActorComponent>();
		if (!Revealed && DesiredVisible && uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
		{
			if (uiModelActorComponent == null)
			{
				return;
			}
			AActor? actor = uiModelActorComponent.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) != true)
			{
				return;
			}
		}
		if (!Requested && uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete && uiModelActorComponent != null)
		{
			USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
			bool? flag;
			if (mainMeshComponent == null)
			{
				flag = null;
			}
			else
			{
				USkeletalMesh skeletalMesh = ((USkinnedMeshComponent)mainMeshComponent).SkeletalMesh;
				flag = ((skeletalMesh != null) ? new bool?(((UnrealObject)skeletalMesh).IsValid()) : ((bool?)null));
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				Requested = true;
				TArray<USkeletalMeshComponent> val = new TArray<USkeletalMeshComponent>();
				val.Add(uiModelActorComponent.MainMeshComponent);
				TArray<USkeletalMesh> val2 = new TArray<USkeletalMesh>();
				val2.Add(((USkinnedMeshComponent)uiModelActorComponent.MainMeshComponent).SkeletalMesh);
				Formation3DMipRequest request = new Formation3DMipRequest(val, val2, $"Ornament={uiModelDataComponent.ModelConfigId};Formation3D=1");
				TaskId = MeshStreamController.Instance.AddMeshStreamTask(new MeshStreamTaskContext
				{
					IsFormation3DRequest = true,
					SkeletalMeshes = val2,
					PollMipRequest = () => (!Disposed && IsCurrent()) ? request.Poll() : 0,
					ReleaseMipRequest = request.Release,
					OnTaskFinish = () =>
					{
						if (!Disposed && IsCurrent())
						{
							Ready = true;
						}
					}
				});
			}
		}
		bool flag3 = DesiredVisible && IsOwnerVisible() && Ready;
		if (flag3 && !Revealed)
		{
			if (!Fade.TryStart())
			{
				flag3 = false;
			}
			else
			{
				Revealed = true;
			}
		}
		if (flag3 && Revealed && Fade.IsFinished)
		{
			SyncOwnerDither(uiModelDataComponent);
		}
		uiModelDataComponent?.SetVisible(flag3 && Revealed);
		if (flag3 && Revealed)
		{
			bool isFading = Fade.IsFading;
			Fade.Tick(deltaTime);
			if (isFading && !Fade.IsFading)
			{
				SyncOwnerDither(uiModelDataComponent, force: true);
			}
		}
	}

	private void SyncOwnerDither(UiModelDataComponent? data, bool force = false)
	{
		if (data != null && GetOwnerDither != null)
		{
			float num = GetOwnerDither();
			if (force || data.GetDitherEffectValue() != num)
			{
				data.SetDitherEffect(num);
			}
		}
	}

	public void Dispose()
	{
		if (!Disposed)
		{
			Disposed = true;
			Model.CheckGetComponent<UiModelDataComponent>()?.SetVisible(visible: false);
			if (TaskId != 0)
			{
				MeshStreamController.Instance.RemoveMeshStreamTask(TaskId);
			}
			Fade.Dispose();
		}
	}
}
