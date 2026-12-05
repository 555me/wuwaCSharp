using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelKeepMovementMode
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EKeepMovementState, (EMovementMode, int)> configStateToMovementMode = new Dictionary<EKeepMovementState, (EMovementMode, int)>
	{
		[(EKeepMovementState)0] = ((EMovementMode)6, 10),
		[(EKeepMovementState)1] = ((EMovementMode)6, 7)
	};

	private CharacterActorComponent? ActorComp;

	private SeamlessTravelContext? Context;

	private Nullable TargetMovementModeInternal;

	private byte? TargetCustomModeInternal;

	private bool IsInitInternal;

	private bool IsActiveInternal;

	public bool IsInit => IsInitInternal;

	public bool IsActive => IsActiveInternal;

	public Nullable TargetMovementMode => TargetMovementModeInternal;

	public byte? TargetCustomMode => TargetCustomModeInternal;

	public void SetInitDataWithTargetMode(EMovementMode targetMovementMode, byte? targetCustomMode = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TargetMovementModeInternal = targetMovementMode;
		TargetCustomModeInternal = targetCustomMode;
	}

	public static (EMovementMode, byte)? GetCurrentKeepableMovementMode(SeamlessTravelContext context)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent? obj = Global.BaseCharacter?.CharacterActorComponent?.MoveComp?.CharacterMovement;
		Nullable val = ((obj != null) ? new Nullable(obj.MovementMode) : ((Nullable)null));
		byte? b = ((obj != null) ? new byte?(obj.CustomMovementMode) : ((byte?)null));
		if (!val.HasValue || !b.HasValue)
		{
			return null;
		}
		KeepMovementStateFeatures? keepMovementStateFeatures = context.KeepMovementStateFeatures;
		if (keepMovementStateFeatures != null && keepMovementStateFeatures.KeepSoar)
		{
			(EMovementMode, int)? movementModeByConfigState = GetMovementModeByConfigState((EKeepMovementState)1);
			if (movementModeByConfigState.HasValue)
			{
				Nullable val2 = val;
				TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit(movementModeByConfigState.Value.Item1);
				if (val2.HasValue && val2.GetValueOrDefault() == val3 && b == movementModeByConfigState.Value.Item2)
				{
					return (TEnumAsByte<EMovementMode>.op_Implicit(val.Value), b.Value);
				}
			}
		}
		KeepMovementStateFeatures? keepMovementStateFeatures2 = context.KeepMovementStateFeatures;
		if (keepMovementStateFeatures2 != null && keepMovementStateFeatures2.KeepKite)
		{
			(EMovementMode, int)? movementModeByConfigState2 = GetMovementModeByConfigState((EKeepMovementState)0);
			if (movementModeByConfigState2.HasValue)
			{
				Nullable val2 = val;
				TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit(movementModeByConfigState2.Value.Item1);
				if (val2.HasValue && val2.GetValueOrDefault() == val3 && b == movementModeByConfigState2.Value.Item2)
				{
					return (TEnumAsByte<EMovementMode>.op_Implicit(val.Value), b.Value);
				}
			}
		}
		return null;
	}

	public static (EMovementMode, int)? GetMovementModeByConfigState(EKeepMovementState keepMovementState)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return configStateToMovementMode[keepMovementState];
	}

	public void Init(SeamlessTravelContext context, Action<bool>? callback = null)
	{
		Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepMovementMode] 初始化(开始)", default(ReadOnlySpan<(string, object)>));
		ActorComp = Global.BaseCharacter?.CharacterActorComponent;
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepMovementMode] 初始化失败，无效的ActorComp", new ReadOnlySpan<(string, object)>(("ActorName", (object)Global.BaseCharacter)));
			callback?.Invoke(obj: false);
			return;
		}
		if (IsInit)
		{
			callback?.Invoke(obj: true);
			return;
		}
		Context = context;
		if (Context == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		IsInitInternal = true;
		callback?.Invoke(obj: true);
	}

	public void Tick(float delta)
	{
		CheckAndKeepMoveState();
	}

	public void CheckAndKeepMoveState()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInit || !IsActive || !TargetMovementMode.HasValue)
		{
			return;
		}
		UCharacterMovementComponent val = ActorComp?.MoveComp?.CharacterMovement;
		if (val != null)
		{
			TEnumAsByte<EMovementMode> movementMode = val.MovementMode;
			byte customMovementMode = val.CustomMovementMode;
			TEnumAsByte<EMovementMode> val2 = movementMode;
			Nullable targetMovementMode = TargetMovementMode;
			Nullable val3 = (targetMovementMode.HasValue ? new Nullable(TEnumAsByte<EMovementMode>.op_Implicit(targetMovementMode.GetValueOrDefault())) : ((Nullable)null));
			if (!val3.HasValue || val2 != val3.GetValueOrDefault() || (TargetCustomMode.HasValue && customMovementMode != TargetCustomMode))
			{
				ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = TargetMovementMode.Value,
					CustomMode = TargetCustomMode.GetValueOrDefault(),
					Context = "[SeamlessTravelKeepMovementMode.CheckAndKeepMoveState]"
				});
			}
		}
	}

	public void Destroy()
	{
		Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepMovementMode] 清理", default(ReadOnlySpan<(string, object)>));
		IsInitInternal = false;
		ActorComp = null;
		Context = null;
	}

	public void AppearEffect(Action<bool>? callback = null)
	{
		if (!IsInit)
		{
			callback?.Invoke(obj: false);
			return;
		}
		if (IsActive)
		{
			callback?.Invoke(obj: true);
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((UnrealObject)actorComp.Actor).IsValid())
		{
			callback?.Invoke(obj: false);
			return;
		}
		Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepMovementMode] 开启效果", default(ReadOnlySpan<(string, object)>));
		IsActiveInternal = true;
		callback?.Invoke(obj: true);
	}

	public void DisappearEffect(Action<bool>? callback = null)
	{
		if (!IsInit)
		{
			callback?.Invoke(obj: false);
			return;
		}
		if (!IsActive)
		{
			callback?.Invoke(obj: true);
			return;
		}
		Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepMovementMode] 关闭效果", default(ReadOnlySpan<(string, object)>));
		IsActiveInternal = false;
		callback?.Invoke(obj: true);
	}
}
