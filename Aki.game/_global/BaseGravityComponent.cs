using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

public class BaseGravityComponent : EntityComponent
{
	private class GravitySlot
	{
		public bool Active;

		public readonly Vector Direction = Vector.Create();
	}

	[StaticVariableRuleIgnore]
	private static readonly int[] ForbidRotateTagIds = new int[1] { GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托"] };

	private readonly Dictionary<int, GravitySlot> GravitySlots = new Dictionary<int, GravitySlot>();

	private readonly Vector DefaultGravityDirect = Vector.Create(0.0, 0.0, -1.0);

	private int? ActivePriority;

	protected BaseMoveComponent? MoveComp;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		if (MoveComp == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)4, "[BaseGravityComponent] BaseMoveComponent not found", default(ReadOnlySpan<(string, object)>));
		}
		InitGravityDirect();
		return true;
	}

	protected override bool OnEnd()
	{
		GravitySlots.Clear();
		ActivePriority = null;
		return true;
	}

	protected void InitGravityDirect()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			Vector initGravityDirection = component.GetInitGravityDirection();
			if (initGravityDirection != null)
			{
				SetDefaultGravityDirect((IVector)(object)Vector.Create((IVector)(object)initGravityDirection));
			}
		}
	}

	public void SetDefaultGravityDirect(IVector v)
	{
		DefaultGravityDirect.Set(((IVector2D)v).X, ((IVector2D)v).Y, v.Z);
		if (!ActivePriority.HasValue)
		{
			ApplyGravityToMoveComp(DefaultGravityDirect, clearGround: true, -1f, withoutRotate: true);
		}
	}

	public void SetGravityByPriority(int priority, IVector direction, bool clearGround = true, float overrideSmoothTime = -1f, bool withoutRotate = false, bool clearInput = true)
	{
		if (!GravitySlots.TryGetValue(priority, out GravitySlot value))
		{
			value = new GravitySlot();
			GravitySlots[priority] = value;
		}
		value.Direction.Set(((IVector2D)direction).X, ((IVector2D)direction).Y, direction.Z);
		value.Active = true;
		EvaluateAndApply(clearGround, overrideSmoothTime, withoutRotate, clearInput);
	}

	public void StopGravityByPriority(int priority, bool clearGround = true, float overrideSmoothTime = -1f, bool withoutRotate = false)
	{
		if (GravitySlots.TryGetValue(priority, out GravitySlot value) && value.Active)
		{
			value.Active = false;
			EvaluateAndApply(clearGround, overrideSmoothTime, withoutRotate);
		}
	}

	public Vector GetDefaultGravityDirect()
	{
		return DefaultGravityDirect;
	}

	public Vector GetActiveGravityDirect()
	{
		if (ActivePriority.HasValue && GravitySlots.TryGetValue(ActivePriority.Value, out GravitySlot value) && value.Active)
		{
			return value.Direction;
		}
		return DefaultGravityDirect;
	}

	public int? GetActivePriority()
	{
		return ActivePriority;
	}

	public bool IsPriorityActive(int priority)
	{
		if (GravitySlots.TryGetValue(priority, out GravitySlot value))
		{
			return value.Active;
		}
		return false;
	}

	private void EvaluateAndApply(bool clearGround, float overrideSmoothTime, bool withoutRotate, bool clearInput = true)
	{
		int? num = null;
		foreach (var (num3, gravitySlot2) in GravitySlots)
		{
			if (gravitySlot2.Active && (!num.HasValue || num3 > num))
			{
				num = num3;
			}
		}
		ActivePriority = num;
		if (num.HasValue)
		{
			GravitySlot gravitySlot3 = GravitySlots[num.Value];
			ApplyGravityToMoveComp(gravitySlot3.Direction, clearGround, overrideSmoothTime, withoutRotate, clearInput);
		}
		else
		{
			ApplyGravityToMoveComp(DefaultGravityDirect, clearGround, overrideSmoothTime, withoutRotate, clearInput);
		}
	}

	protected virtual void ApplyGravityToMoveComp(Vector direction, bool clearGround = true, float overrideSmoothTime = -1f, bool withoutRotate = false, bool clearInput = true)
	{
		if (MoveComp != null)
		{
			if (withoutRotate || HasForbidRotateTag())
			{
				MoveComp.SetGravityDirectWithoutRotateByNumber(direction.X, direction.Y, direction.Z);
			}
			else
			{
				MoveComp.SetGravityDirectByNumber(direction.X, direction.Y, direction.Z, clearGround, overrideSmoothTime, clearInput);
			}
		}
	}

	private bool HasForbidRotateTag()
	{
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return false;
		}
		int[] forbidRotateTagIds = ForbidRotateTagIds;
		foreach (int tagId in forbidRotateTagIds)
		{
			if (component.HasTag(tagId))
			{
				return true;
			}
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseGravityComponent baseGravityComponent = (BaseGravityComponent)(object)componentTemplate;
		if (baseGravityComponent.GravitySlots != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravitySlots), "GravitySlots"))
		{
			return false;
		}
		if (baseGravityComponent.DefaultGravityDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultGravityDirect), "DefaultGravityDirect"))
		{
			return false;
		}
		ActivePriority = baseGravityComponent.ActivePriority;
		if (baseGravityComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		return true;
	}
}
