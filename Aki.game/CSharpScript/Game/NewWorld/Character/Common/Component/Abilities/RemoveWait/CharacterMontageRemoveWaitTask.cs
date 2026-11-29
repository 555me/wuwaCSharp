using System;
using CSharpScript.Game.World.RemoveWait;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.RemoveWait;

public sealed class CharacterMontageRemoveWaitTask : EntityRemoveWaitTaskBase
{
	private readonly string MontagePath;

	private readonly bool PlayOnActivate;

	private readonly Action<UAnimMontage?, bool> OnMontageEnded;

	private UAnimInstance? BoundAnimInstance;

	private bool IsMontageCompleted;

	private MontageManager? ActiveMontageManager;

	private int ActiveMontageHandle = -1;

	public CharacterMontageRemoveWaitTask(string montagePath, int? timeoutMs = null, bool playOnActivate = false, EntityRemoveWaitTaskActivationCallback? activationCallback = null)
		: base("CharacterMontageRemoveWait:" + montagePath, timeoutMs, activationCallback)
	{
		MontagePath = montagePath;
		PlayOnActivate = playOnActivate;
		OnMontageEnded = OnMontageEndedHandler;
	}

	protected override bool IsWaitingCompleted(IEntityRemoveWaitContext context)
	{
		return IsMontageCompleted;
	}

	protected override void OnActivate(IEntityRemoveWaitContext context)
	{
		UnbindMontageEnded();
		int id = context.EntityHandle.Id;
		WorldEntity entity = context.EntityHandle.Entity;
		if (entity == null)
		{
			MarkCompletedWithMessage(id, "实体缺失，跳过蒙太奇等待");
			return;
		}
		BaseAnimationComponent component = ((Entity)entity).GetComponent<BaseAnimationComponent>();
		if (component == null)
		{
			MarkCompletedWithMessage(id, "BaseAnimationComponent 缺失，跳过蒙太奇等待");
			return;
		}
		if (PlayOnActivate)
		{
			PlayMontage(component, id);
			return;
		}
		UAnimInstance mainAnimInstance = component.MainAnimInstance;
		if (mainAnimInstance == null || !((UnrealObject)mainAnimInstance).IsValid())
		{
			MarkCompletedWithMessage(id, "MainAnimInstance 缺失，跳过蒙太奇等待");
			return;
		}
		BoundAnimInstance = mainAnimInstance;
		BoundAnimInstance.OnMontageEnded.Add(OnMontageEnded);
	}

	protected override void OnCompleted(IEntityRemoveWaitContext context)
	{
		ClearMontageData();
	}

	protected override void OnCancel(EEntityRemoveWaitCancelReason reason, IEntityRemoveWaitContext? context)
	{
		MontageManager activeMontageManager = ActiveMontageManager;
		int activeMontageHandle = ActiveMontageHandle;
		ClearMontageData();
		if (PlayOnActivate && activeMontageManager != null && activeMontageHandle >= 0)
		{
			activeMontageManager.StopMontage(new IStopMontageParam
			{
				HandleId = activeMontageHandle,
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0.2f,
				ImmediatelyCallback = true
			});
		}
	}

	private void PlayMontage(BaseAnimationComponent animationComponent, int entityId)
	{
		ActiveMontageManager = animationComponent.MontageManager;
		ActiveMontageHandle = ActiveMontageManager.PlayMontage(new IPlayMontageParam
		{
			MontagePath = MontagePath,
			OnPlayCallback = (UAnimMontage? montage) =>
			{
				if (montage == null)
				{
					MarkCompletedWithMessage(entityId, "蒙太奇加载或播放失败");
				}
			},
			OnEndCallback = (UAnimMontage? _, bool _) =>
			{
				IsMontageCompleted = true;
			}
		});
		if (ActiveMontageHandle < 0)
		{
			MarkCompletedWithMessage(entityId, "蒙太奇播放请求失败");
		}
	}

	private void OnMontageEndedHandler(UAnimMontage? montage, bool interrupted)
	{
		if (montage != null && ((UnrealObject)montage).IsValid() && !(((UnrealUObject)montage).GetPathName() != MontagePath))
		{
			IsMontageCompleted = true;
			UnbindMontageEnded();
		}
	}

	private void ClearMontageData()
	{
		UnbindMontageEnded();
		ActiveMontageManager = null;
		ActiveMontageHandle = -1;
	}

	private void UnbindMontageEnded()
	{
		if (BoundAnimInstance != null)
		{
			BoundAnimInstance.OnMontageEnded.Remove(OnMontageEnded);
			BoundAnimInstance = null;
		}
	}

	private void MarkCompletedWithMessage(int entityId, string reason)
	{
		Log instance = Log.Instance;
		string text = "[CharacterMontageRemoveWaitTask] " + reason;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", entityId);
		buffer[1] = ("MontageName", MontagePath);
		instance.Error((ELogModule)9, (ELogAuthor)10, text, (ReadOnlySpan<(string, object)>)buffer);
		IsMontageCompleted = true;
	}
}
