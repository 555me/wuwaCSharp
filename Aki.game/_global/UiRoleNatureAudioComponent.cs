using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using UnrealEngine;

public sealed class UiRoleNatureAudioComponent : UiModelComponentBase
{
	private TsUiSceneRoleActor? Actor;

	private UiRoleDataComponent? RoleDataComponent;

	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	private UiRoleStateMachineComponent? StateMachineComponent;

	private UAnimInstance? StartedAnimInstance;

	private TimerHandle? DelayTimer;

	private int? AudioHandle;

	private int RequestVersion;

	private int RoleDataId;

	private int RoleConfigId;

	private int SkinId;

	private string? Source;

	private string? EventName;

	private float DelaySeconds;

	private bool HasRequest;

	private bool AwaitingStart;

	protected override void OnInit()
	{
		RoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		StateMachineComponent = Owner.CheckGetComponent<UiRoleStateMachineComponent>();
		Actor = ActorComponent.Actor as TsUiSceneRoleActor;
	}

	protected override void OnStart()
	{
		Actor.NatureStarted += ScheduleNatureAudioPlayback;
		StateMachineComponent.OnAnimationStateApplied += CancelNatureAudioIfOpeningSkipped;
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, CancelNatureAudioForModelReload);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelRoleConfigIdChange, CancelNatureAudioIfRoleOrSkinChanged);
	}

	protected override void OnEnd()
	{
		Stop("ModelEnd");
		Actor.NatureStarted -= ScheduleNatureAudioPlayback;
		StateMachineComponent.OnAnimationStateApplied -= CancelNatureAudioIfOpeningSkipped;
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, CancelNatureAudioForModelReload);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelRoleConfigIdChange, CancelNatureAudioIfRoleOrSkinChanged);
	}

	public UiRoleNatureAudioRequest? Request(string source)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Stop("NewRequest");
		int roleSkinId = RoleDataComponent.RoleSkinId;
		Nullable roleConfig = AudioConfig.Instance.GetRoleConfig(roleSkinId);
		if (roleConfig.HasValue)
		{
			RoleSkinAudio value = roleConfig.Value;
			if (!string.IsNullOrEmpty(value.NatureEvent))
			{
				value = roleConfig.Value;
				if (!string.Equals(value.NatureEvent, "None", StringComparison.OrdinalIgnoreCase))
				{
					value = roleConfig.Value;
					if (float.IsFinite(value.NatureDelay))
					{
						value = roleConfig.Value;
						if (!(value.NatureDelay < 0f))
						{
							RoleDataId = RoleDataComponent.RoleDataId;
							RoleConfigId = RoleDataComponent.RoleConfigId;
							SkinId = roleSkinId;
							Source = source;
							value = roleConfig.Value;
							EventName = value.NatureEvent;
							value = roleConfig.Value;
							DelaySeconds = value.NatureDelay;
							HasRequest = true;
							AwaitingStart = true;
							return new UiRoleNatureAudioRequest(this, RequestVersion);
						}
					}
				}
			}
		}
		return null;
	}

	internal void Cancel(int version, string reason)
	{
		if (HasRequest && version == RequestVersion)
		{
			Stop(reason);
		}
	}

	private void CancelNatureAudioIfOpeningSkipped(EPerformanceRoleState state, bool directEnterLoop, bool reLoop, bool reLoopFromLoopToStart)
	{
		if (((AwaitingStart && state == EPerformanceRoleState.Attribute_Perform) & directEnterLoop) && !reLoop && !reLoopFromLoopToStart)
		{
			Stop("DirectEnterLoop");
		}
	}

	private ABP_PerformanceRole_C? GetPerformanceAnimInstance()
	{
		USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
		if (mainMeshComponent == null || !((UnrealObject)mainMeshComponent).IsValid())
		{
			return null;
		}
		return ActorComponent.GetAnimInstanceFromSkeletalMesh(mainMeshComponent);
	}

	private void ScheduleNatureAudioPlayback(UAnimInstance sourceAnimInstance)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		if (!AwaitingStart || !IsCurrentRequest(RequestVersion) || !((UnrealObject)sourceAnimInstance).IsValid() || (object)GetPerformanceAnimInstance() != sourceAnimInstance)
		{
			return;
		}
		AwaitingStart = false;
		StartedAnimInstance = sourceAnimInstance;
		int version = RequestVersion;
		if (DelaySeconds * 1000f < 20f)
		{
			PostAudio(version);
			return;
		}
		DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (version == RequestVersion)
			{
				DelayTimer = null;
				PostAudio(version);
			}
		}), DelaySeconds * 1000f, (Stat)null, "UiRoleNatureAudioComponent", false, 1f);
	}

	private bool IsCurrentRequest(int version)
	{
		if (HasRequest && version == RequestVersion)
		{
			TsUiSceneRoleActor? actor = Actor;
			if (actor != null && ((UnrealObject)actor).IsValid() && Actor.Model == Owner && RoleDataComponent.RoleDataId == RoleDataId && RoleDataComponent.RoleConfigId == RoleConfigId && RoleDataComponent.RoleSkinId == SkinId && ModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
			{
				if (StartedAnimInstance != null)
				{
					if (((UnrealObject)StartedAnimInstance).IsValid())
					{
						return (object)GetPerformanceAnimInstance() == StartedAnimInstance;
					}
					return false;
				}
				return true;
			}
		}
		return false;
	}

	private void PostAudio(int version)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (version != RequestVersion)
		{
			return;
		}
		if (!IsCurrentRequest(version))
		{
			Stop("RequestExpired");
			return;
		}
		_ = Source;
		_ = RoleDataId;
		_ = SkinId;
		string eventName = EventName;
		int? callbackHandle = null;
		int num = AudioSystem.Instance.PostEvent(eventName, (AActor)null, (Nullable)new PostEventArgs
		{
			CanPost = () => IsCurrentRequest(version),
			OnPostResult = (int audioHandle, EAudioPostResult result) =>
			{
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				callbackHandle = audioHandle;
				ApplyAudioPostResult(version, audioHandle, result);
			},
			CallbackHandler = (EAkCallbackType type, UAkCallbackInfo? _) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)type == 0 && version == RequestVersion)
				{
					AudioHandle = null;
					Stop("AudioEnded");
				}
			}
		});
		callbackHandle = num;
		if (version == RequestVersion && num != 0)
		{
			AudioHandle = num;
		}
	}

	private void ApplyAudioPostResult(int version, int handle, EAudioPostResult result)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (version != RequestVersion)
		{
			if ((int)result == 0)
			{
				AudioSystem.Instance.ExecuteAction(handle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs((int?)0, (Nullable)null, (AActor)null));
			}
		}
		else if ((int)result != 0)
		{
			AudioHandle = null;
			Stop(((object)result/*cast due to constrained. prefix*/).ToString());
		}
		else
		{
			AudioHandle = handle;
		}
	}

	private void CancelNatureAudioForModelReload()
	{
		if (HasRequest && !AwaitingStart)
		{
			Stop("ModelReload");
		}
	}

	private void CancelNatureAudioIfRoleOrSkinChanged()
	{
		if (HasRequest && (RoleDataComponent.RoleDataId != RoleDataId || RoleDataComponent.RoleConfigId != RoleConfigId || RoleDataComponent.RoleSkinId != SkinId))
		{
			Stop("RoleOrSkinChanged");
		}
	}

	private void Stop(string reason)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		_ = HasRequest;
		RequestVersion++;
		HasRequest = false;
		AwaitingStart = false;
		TimerHandle? delayTimer = DelayTimer;
		if (delayTimer != null)
		{
			delayTimer.Remove();
		}
		DelayTimer = null;
		StartedAnimInstance = null;
		Source = null;
		EventName = null;
		int? audioHandle = AudioHandle;
		AudioHandle = null;
		if (audioHandle.HasValue)
		{
			AudioSystem.Instance.ExecuteAction(audioHandle.Value, (EAudioActionType)0, (Nullable)new ExecuteActionArgs((int?)0, (Nullable)null, (AActor)null));
		}
	}
}
