using System;
using System.Collections.Generic;
using UnrealEngine;

public class NpcSightController
{
	private enum EBlendSpacePendingState
	{
		On,
		Off,
		None
	}

	protected Entity? Entity;

	protected BaseCharacterComponent? ActorComp;

	protected BaseAnimationComponent? AnimComp;

	protected CharacterAnimationComponent? CharacterAnimComp;

	protected CommonNpcPerformComponent? PerformComp;

	protected Dictionary<EStareActionType, StareActionInfo> StareActionStackMap = new Dictionary<EStareActionType, StareActionInfo>();

	protected int TarActionType = -1;

	protected int CurActionType = -1;

	protected HashSet<EStareActionType> LockedStareActionTypeSet = new HashSet<EStareActionType>();

	protected int LockActionType = -1;

	private HashSet<EEnableNpcSightChangeReason>? DisableSightReasonSet;

	private EBlendSpacePendingState PendingBlendSpaceLookAt = EBlendSpacePendingState.None;

	private Nullable BlendSpaceLookAtDelayTarget;

	protected bool DisableSightTarget
	{
		get
		{
			HashSet<EEnableNpcSightChangeReason> disableSightReasonSet = DisableSightReasonSet;
			if (disableSightReasonSet != null)
			{
				return disableSightReasonSet.Count > 0;
			}
			return false;
		}
	}

	public NpcSightController(Entity entity)
	{
		Entity = entity;
		ActorComp = Entity.GetComponent<BaseCharacterComponent>();
		AnimComp = Entity.GetComponent<BaseAnimationComponent>();
		CharacterAnimComp = Entity.GetComponent<CharacterAnimationComponent>();
		PerformComp = Entity.GetComponent<CommonNpcPerformComponent>();
	}

	public void Init()
	{
		DisableSightReasonSet?.Clear();
		PerformComp?.HandleCachedStareAction();
	}

	public void Clear()
	{
		DisableSightReasonSet?.Clear();
		DisableSightReasonSet = null;
		StareActionStackMap.Clear();
		LockedStareActionTypeSet.Clear();
		ClearDelayedBlendSpaceLookAt();
		TarActionType = -1;
		CurActionType = -1;
		LockActionType = -1;
		Entity = null;
		ActorComp = null;
		AnimComp = null;
		CharacterAnimComp = null;
		PerformComp = null;
	}

	public void ChangeSightTarget(Nullable target, EStareActionType context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		if (!target.HasValue || !target.Value.HasValue)
		{
			if (StareActionStackMap.TryGetValue(context, out StareActionInfo value) && value.IsValid())
			{
				value.ClearInfo();
				RefreshTargetType();
				RefreshSight();
			}
			return;
		}
		if (!StareActionStackMap.TryGetValue(context, out StareActionInfo value2))
		{
			value2 = new StareActionInfo();
			StareActionStackMap[context] = value2;
		}
		if (target.Value.IsT1)
		{
			BaseActorComponent asT = target.Value.AsT1;
			if (value2.TargetItem == asT)
			{
				return;
			}
			value2.TargetItem = asT;
			value2.TargetActor = null;
			value2.TargetLocation.Reset();
			value2.IsDirty = true;
		}
		else if (target.Value.IsT2)
		{
			Vector asT2 = target.Value.AsT2;
			if (value2.TargetLocation.Equals(asT2, 9.999999747378752E-05))
			{
				return;
			}
			value2.TargetLocation = asT2;
			value2.TargetItem = null;
			value2.TargetActor = null;
			value2.IsDirty = true;
		}
		else if (target.Value.IsT3)
		{
			AActor asT3 = target.Value.AsT3;
			if (value2.TargetActor == asT3)
			{
				return;
			}
			value2.TargetActor = asT3;
			value2.TargetLocation.Reset();
			value2.TargetItem = null;
			value2.IsDirty = true;
		}
		TarActionType = Math.Max(TarActionType, (int)context);
		RefreshTargetType();
		RefreshSight();
		value2.IsDirty = false;
	}

	public void DelaySetBlendSpaceLookAt(bool enable)
	{
		if (CharacterAnimComp == null || CharacterAnimComp.EnableBlendSpaceLookAt == enable)
		{
			ClearDelayedBlendSpaceLookAt();
			return;
		}
		PendingBlendSpaceLookAt = ((!enable) ? EBlendSpacePendingState.Off : EBlendSpacePendingState.On);
		BlendSpaceLookAtDelayTarget = GetCurrentSightTarget();
	}

	public void EnableSightChange(bool enable, EEnableNpcSightChangeReason reason)
	{
		if (DisableSightReasonSet == null)
		{
			DisableSightReasonSet = new HashSet<EEnableNpcSightChangeReason>();
		}
		HashSet<EEnableNpcSightChangeReason> disableSightReasonSet = DisableSightReasonSet;
		bool flag = disableSightReasonSet.Count == 0;
		if (!(enable ? disableSightReasonSet.Remove(reason) : disableSightReasonSet.Add(reason)))
		{
			return;
		}
		bool flag2 = disableSightReasonSet.Count == 0;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		buffer[1] = ("Enable", flag2);
		buffer[2] = ("Reason", reason);
		buffer[3] = ("DisableReasonCount", disableSightReasonSet.Count);
		instance.Info((ELogModule)189, (ELogAuthor)51, "[NpcSightController] 设置启用视线目标", (ReadOnlySpan<(string, object)>)buffer);
		if (flag != flag2)
		{
			if (!flag2)
			{
				TryApplyDelayedBlendSpaceLookAt(null);
				AnimComp?.SetSightTargetItem(null);
			}
			else
			{
				RefreshTargetType();
				RefreshSight(bForce: true);
			}
		}
	}

	public void LockSightChange(EStareActionType type, bool bLock)
	{
		if (!bLock)
		{
			if (!LockedStareActionTypeSet.Contains(type))
			{
				return;
			}
			LockedStareActionTypeSet.Remove(type);
		}
		else
		{
			if (LockedStareActionTypeSet.Contains(type))
			{
				return;
			}
			LockedStareActionTypeSet.Add(type);
			LockActionType = Math.Max(LockActionType, (int)type);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		buffer[1] = ("LockType", StareActionTypeHelper.GetActionTypeName(type));
		buffer[2] = ("Lock", bLock);
		instance.Info((ELogModule)189, (ELogAuthor)51, "[NpcSightController] 锁定注视级别", (ReadOnlySpan<(string, object)>)buffer);
		RefreshTargetLockType();
		RefreshSight(bForce: true);
	}

	protected void RefreshSight(bool bForce = false)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (AnimComp == null || DisableSightTarget || (!bForce && CurActionType == TarActionType && (!StareActionStackMap.TryGetValue((EStareActionType)TarActionType, out StareActionInfo value) || !value.IsDirty)))
		{
			return;
		}
		CurActionType = TarActionType;
		if (TarActionType == -1 || TarActionType < LockActionType)
		{
			TryApplyDelayedBlendSpaceLookAt(null);
			AnimComp.SetSightTargetItem(null);
			return;
		}
		StareActionInfo stareActionInfo = StareActionStackMap[(EStareActionType)TarActionType];
		if (stareActionInfo.TargetItem != null)
		{
			TryApplyDelayedBlendSpaceLookAt(OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(stareActionInfo.TargetItem));
			AnimComp.SetSightTargetItem(stareActionInfo.TargetItem);
		}
		else if (stareActionInfo.TargetActor != null)
		{
			TryApplyDelayedBlendSpaceLookAt(OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(stareActionInfo.TargetActor));
			AnimComp.SetSightTargetActor(stareActionInfo.TargetActor);
		}
		else
		{
			TryApplyDelayedBlendSpaceLookAt(OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(stareActionInfo.TargetLocation));
			AnimComp.SetSightTargetPoint(stareActionInfo.TargetLocation);
		}
	}

	private Nullable GetCurrentSightTarget()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent baseActorComponent = AnimComp?.GetSightTargetItem();
		if (baseActorComponent != null)
		{
			return OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(baseActorComponent);
		}
		Vector val = AnimComp?.GetSightTargetPoint();
		if (val != null)
		{
			return OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(Vector.Create((IVector)(object)val));
		}
		return OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(AnimComp?.GetSightTargetActor());
	}

	private bool IsSightTargetEqual(Nullable left, Nullable right)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !left.HasValue || (left.Value.IsT1 && ((EntityComponent)left.Value.AsT1).Entity == null);
		bool flag2 = !right.HasValue || (right.Value.IsT1 && ((EntityComponent)right.Value.AsT1).Entity == null);
		if (flag | flag2)
		{
			return flag & flag2;
		}
		if (left.Value.IsT1 && right.Value.IsT1)
		{
			return ((ObjectBase)((EntityComponent)left.Value.AsT1).Entity).Id == ((ObjectBase)((EntityComponent)right.Value.AsT1).Entity).Id;
		}
		if (left.Value.IsT2 && right.Value.IsT2)
		{
			return left.Value.AsT2.Equals(right.Value.AsT2, 9.999999747378752E-05);
		}
		return left.Value.Equals(right.Value);
	}

	private void TryApplyDelayedBlendSpaceLookAt(Nullable target)
	{
		if (PendingBlendSpaceLookAt != EBlendSpacePendingState.None && CharacterAnimComp != null && !IsSightTargetEqual(BlendSpaceLookAtDelayTarget, target))
		{
			bool flag = PendingBlendSpaceLookAt == EBlendSpacePendingState.On;
			ClearDelayedBlendSpaceLookAt();
			if (CharacterAnimComp.EnableBlendSpaceLookAt != flag)
			{
				CharacterAnimComp.SetBlendSpaceLookAt(flag);
			}
		}
	}

	private void ClearDelayedBlendSpaceLookAt()
	{
		PendingBlendSpaceLookAt = EBlendSpacePendingState.None;
		BlendSpaceLookAtDelayTarget = null;
	}

	protected void RefreshTargetType()
	{
		StareActionInfo value;
		while (TarActionType >= 0 && (!StareActionStackMap.TryGetValue((EStareActionType)TarActionType, out value) || !value.IsValid()))
		{
			TarActionType--;
		}
	}

	protected void RefreshTargetLockType()
	{
		while (LockActionType >= 0 && !LockedStareActionTypeSet.Contains((EStareActionType)LockActionType))
		{
			LockActionType--;
		}
	}
}
