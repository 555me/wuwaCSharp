using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayRole : IRoleInstance
{
	protected Vector2D RolePos = Vector2D.Create();

	protected Vector2D RoleBoundCenter = Vector2D.Create();

	protected Vector2D BowlBoundCenter = Vector2D.Create();

	protected Vector2D RoleSize = Vector2D.Create();

	protected Vector2D BowlSize = Vector2D.Create();

	protected Vector2D RoleBoundsOffset = Vector2D.Create();

	protected Vector2D BowlBoundsOffset = Vector2D.Create();

	protected int RoleId;

	protected EDropCatchRoleAnimState AnimState = EDropCatchRoleAnimState.IdleBowlRight;

	protected EDropCatchRoleSkillState SkillState;

	protected DropCatchGameplayAttribute Speed;

	protected float EnergyInner;

	protected float MaxEnergy;

	protected float EnergyGetRate;

	protected float EnergySelfRecover;

	protected float SkillReduceEnergy;

	protected float SkillReduceEnergyRateInterval;

	protected float SkillReduceEnergyRate;

	protected float SkillStartTime;

	protected readonly IDropCatchBounds BowlBounds = new IDropCatchBounds
	{
		Left = 0.0,
		Right = 0.0,
		Top = 0.0,
		Bottom = 0.0
	};

	protected readonly IDropCatchBounds RoleBounds = new IDropCatchBounds
	{
		Left = 0.0,
		Right = 0.0,
		Top = 0.0,
		Bottom = 0.0
	};

	protected EDropCatchRoleDirection MoveDirection;

	protected EDropCatchRoleDirection FacingDirection = EDropCatchRoleDirection.Right;

	protected float MaxOffsetX;

	protected float ShieldTime;

	protected IGameplayLogicContext Context;

	protected Vector2D FloatEffPos = Vector2D.Create();

	protected float Energy
	{
		get
		{
			return EnergyInner;
		}
		set
		{
			if (EnergyInner != value)
			{
				if (value == 0f && SkillState == EDropCatchRoleSkillState.InSkill)
				{
					EndSkill();
				}
				EDropCatchRoleSkillState eDropCatchRoleSkillState = ComputeSkillStateByEnergy(value, MaxEnergy);
				if (eDropCatchRoleSkillState != SkillState)
				{
					SkillState = eDropCatchRoleSkillState;
					Context.GetProxy().GetGameplayView()?.UpdateRoleSkillState();
				}
				EnergyInner = value;
				Context.GetProxy().GetGameplayView()?.UpdateRoleEnergy();
			}
		}
	}

	private EDropCatchRoleSkillState ComputeSkillStateByEnergy(float energy, float maxEnergy)
	{
		if (energy == 0f)
		{
			return EDropCatchRoleSkillState.Disable;
		}
		if (energy.Equals(maxEnergy))
		{
			if (SkillState != EDropCatchRoleSkillState.InSkill)
			{
				return EDropCatchRoleSkillState.Enable;
			}
			return EDropCatchRoleSkillState.InSkill;
		}
		if (SkillState != EDropCatchRoleSkillState.InSkill)
		{
			return EDropCatchRoleSkillState.Disable;
		}
		return EDropCatchRoleSkillState.InSkill;
	}

	public void Init(IDropCatchRoleParams @params)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		Context = @params.Context;
		Nullable gameplayConfig = Context.GetProxy().GetGameplayConfig();
		if (!gameplayConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "GetGameplayConfig is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MoveDirection = EDropCatchRoleDirection.None;
		FacingDirection = EDropCatchRoleDirection.Right;
		SkillStartTime = 0f;
		SkillState = EDropCatchRoleSkillState.Disable;
		ShieldTime = 0f;
		AnimState = EDropCatchRoleAnimState.IdleBowlRight;
		RoleId = @params.RoleId;
		Nullable dropCatchRoleById = DropCatchConfig.Instance.GetDropCatchRoleById(RoleId);
		if (!dropCatchRoleById.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, $"DropCatchRoleById is null, RoleId: {RoleId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DropCatchRole value = dropCatchRoleById.Value;
		Speed = new DropCatchGameplayAttribute("RoleSpeed", value.MoveSpeed);
		Energy = 0f;
		value = dropCatchRoleById.Value;
		MaxEnergy = value.MaxEnergy;
		value = dropCatchRoleById.Value;
		EnergyGetRate = value.EnergyGetRate;
		value = dropCatchRoleById.Value;
		EnergySelfRecover = value.EnergySelfRecover;
		value = dropCatchRoleById.Value;
		SkillReduceEnergy = value.SkillReduceEnergy;
		value = dropCatchRoleById.Value;
		SkillReduceEnergyRateInterval = value.SkillReduceEnergyRateInterval * (float)TimeUtil.Instance.InverseMillisecond;
		value = dropCatchRoleById.Value;
		SkillReduceEnergyRate = value.SkillReduceEnergyRate;
		Vector2D rolePos = RolePos;
		DropCatchGameplay value2 = gameplayConfig.Value;
		double num = value2.RoleBornPos(0);
		value2 = gameplayConfig.Value;
		rolePos.Set(num, (double)value2.RoleBornPos(1));
		Vector2D roleSize = RoleSize;
		value = dropCatchRoleById.Value;
		double num2 = value.RoleSize(0);
		value = dropCatchRoleById.Value;
		roleSize.Set(num2, (double)value.RoleSize(1));
		Vector2D bowlSize = BowlSize;
		value = dropCatchRoleById.Value;
		double num3 = value.BowlSize(0);
		value = dropCatchRoleById.Value;
		bowlSize.Set(num3, (double)value.BowlSize(1));
		Vector2D roleBoundsOffset = RoleBoundsOffset;
		value = dropCatchRoleById.Value;
		double num4 = value.RoleSizeBiasNew(0);
		value = dropCatchRoleById.Value;
		roleBoundsOffset.Set(num4, (double)value.RoleSizeBiasNew(1));
		Vector2D bowlBoundsOffset = BowlBoundsOffset;
		value = dropCatchRoleById.Value;
		double num5 = value.BowlSizeBiasNew(0);
		value = dropCatchRoleById.Value;
		bowlBoundsOffset.Set(num5, (double)value.BowlSizeBiasNew(1));
		MaxOffsetX = (float)Math.Max(BowlSize.X, RoleSize.X) / 2f;
		UpdatePosition(0f);
		UpdateBounds();
	}

	public void OnReadyTick(float deltaTime)
	{
		UpdateDirection();
		UpdatePosition(deltaTime);
		UpdateAnimationState();
	}

	public void OnTick(float deltaTime)
	{
		UpdateDirection();
		UpdateEnergy(deltaTime);
		UpdateShieldTime(deltaTime);
		UpdatePosition(deltaTime);
		UpdateBounds();
		UpdateAnimationState();
	}

	protected void UpdateDirection()
	{
		MoveDirection = Context.GetGameplayInputMgr().Get(EDropCatchGameplayInputChannel.MoveDirection, EDropCatchRoleDirection.None);
		if (MoveDirection != EDropCatchRoleDirection.None)
		{
			FacingDirection = MoveDirection;
		}
	}

	protected void UpdatePosition(float deltaTime)
	{
		RolePos.X = MathUtils.Instance.Clamp(RolePos.X + (double)(Speed.GetFinalValue() * (float)MoveDirection * deltaTime), Context.GetGameplayArea().MinX + (double)MaxOffsetX, Context.GetGameplayArea().MaxX - (double)MaxOffsetX);
		Context.GetProxy().GetGameplayView()?.GetRoleView()?.UpdateRolePos(RolePos);
	}

	protected void UpdateAnimationState()
	{
		bool flag = MoveDirection != EDropCatchRoleDirection.None;
		EDropCatchRoleAnimState eDropCatchRoleAnimState = ((FacingDirection != EDropCatchRoleDirection.Left) ? ((!flag) ? EDropCatchRoleAnimState.IdleBowlRight : EDropCatchRoleAnimState.WalkBowlRight) : (flag ? EDropCatchRoleAnimState.WalkBowlLeft : EDropCatchRoleAnimState.IdleBowlLeft));
		if (AnimState != eDropCatchRoleAnimState)
		{
			AnimState = eDropCatchRoleAnimState;
			Context.GetProxy().GetGameplayView()?.GetRoleView()?.PlayAnimation(AnimState);
		}
	}

	protected void UpdateBounds()
	{
		RoleBoundCenter.Set(RolePos.X + RoleBoundsOffset.X, RolePos.Y + RoleBoundsOffset.Y);
		BowlBoundCenter.Set(RolePos.X + BowlBoundsOffset.X, RolePos.Y + BowlBoundsOffset.Y);
		DropCatchGameplayHelper.CalculateBounds(RoleBoundCenter, RoleSize, RoleBounds);
		DropCatchGameplayHelper.CalculateBounds(BowlBoundCenter, BowlSize, BowlBounds);
	}

	protected void UpdateEnergy(float deltaTime)
	{
		if (SkillState == EDropCatchRoleSkillState.InSkill)
		{
			ConsumeEnergy(deltaTime);
		}
		else
		{
			AddEnergy((float)((double)(EnergySelfRecover * deltaTime) * TimeUtil.Instance.Millisecond), calRate: false);
		}
	}

	public IDropCatchBounds GetBowlBounds()
	{
		return BowlBounds;
	}

	public IDropCatchBounds GetRoleBounds()
	{
		return RoleBounds;
	}

	public void AddEnergy(float energy, bool calRate)
	{
		float num = energy;
		if (num > 0f)
		{
			num = num * (calRate ? EnergyGetRate : 1f) * (Context.GetProxy().GetGameplayLogic()?.GetEnergyGetRate() ?? 1f);
		}
		Energy = MathUtils.Instance.Clamp(Energy + num, 0f, MaxEnergy);
	}

	public void FullEnergy()
	{
		Energy = MaxEnergy;
	}

	protected void ConsumeEnergy(float deltaTime)
	{
		if (SkillState == EDropCatchRoleSkillState.InSkill)
		{
			double y = Math.Floor((Context.GetGameplayTimeMgr().GetTime() - SkillStartTime) / SkillReduceEnergyRateInterval);
			double num = Math.Pow(SkillReduceEnergyRate, y);
			double num2 = (double)SkillReduceEnergy * num * (double)deltaTime * TimeUtil.Instance.Millisecond;
			Energy = Math.Max(0f, Energy - (float)num2);
		}
	}

	public void UseSkill()
	{
		SkillStartTime = Context.GetGameplayTimeMgr().GetTime();
		SkillState = EDropCatchRoleSkillState.InSkill;
		Context.GetProxy().GetGameplayView()?.UpdateRoleSkillState();
		OnSkillStart();
	}

	protected virtual void OnSkillStart()
	{
	}

	private void EndSkill()
	{
		if (SkillState == EDropCatchRoleSkillState.InSkill)
		{
			SkillStartTime = 0f;
			SkillState = EDropCatchRoleSkillState.Disable;
			Context.GetProxy().GetGameplayView()?.UpdateRoleSkillState();
			Context.GetGameplayModifierMgr().ClearAllSkillModifiers();
			OnSkillEnd();
		}
	}

	protected virtual void OnSkillEnd()
	{
	}

	public void AddShield(float time)
	{
		ShieldTime = time * (float)TimeUtil.Instance.InverseMillisecond;
		Context.GetProxy().GetGameplayView()?.GetRoleView()?.GetFxView()?.PlayShield();
		Log.Instance.Info((ELogModule)324, (ELogAuthor)88, "添加护盾", new ReadOnlySpan<(string, object)>(("time", (object)time)));
	}

	public void RemoveShield()
	{
		ShieldTime = 0f;
		Context.GetProxy().GetGameplayView()?.GetRoleView()?.GetFxView()?.PlayShieldEnd();
		Log.Instance.Info((ELogModule)324, (ELogAuthor)88, "移除护盾", default(ReadOnlySpan<(string, object)>));
	}

	public void UpdateShieldTime(float deltaTime)
	{
		if (!(ShieldTime <= 0f) && ShieldTime > 0f)
		{
			ShieldTime -= deltaTime;
			if (ShieldTime <= 0f)
			{
				RemoveShield();
			}
		}
	}

	public bool IsInShield()
	{
		return ShieldTime > 0f;
	}

	public EDropCatchRoleSkillState GetSkillState()
	{
		return SkillState;
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public float GetEnergy()
	{
		return Energy;
	}

	public float GetMaxEnergy()
	{
		return MaxEnergy;
	}

	public Vector2D GetRolePos()
	{
		return RolePos;
	}

	public DropCatchGameplayAttribute GetSpeedAttr()
	{
		return Speed;
	}

	public Vector2D GetFloatEffPos()
	{
		FloatEffPos.Set(RolePos.X, RolePos.Y + RoleSize.Y / 2.0 + BowlSize.Y);
		return FloatEffPos;
	}

	public float GetEnergyGetRate()
	{
		return EnergyGetRate;
	}

	public float GetEnergySelfRecover()
	{
		return EnergySelfRecover;
	}

	public float GetSkillReduceEnergy()
	{
		return SkillReduceEnergy;
	}

	public float GetSkillReduceEnergyRateInterval()
	{
		return SkillReduceEnergyRateInterval;
	}

	public float GetSkillReduceEnergyRate()
	{
		return SkillReduceEnergyRate;
	}

	public float GetShieldTime()
	{
		return ShieldTime;
	}

	public EDropCatchRoleAnimState GetAnimState()
	{
		return AnimState;
	}

	public Vector2D GetRoleSize()
	{
		return RoleSize;
	}

	public Vector2D GetBowlSize()
	{
		return BowlSize;
	}
}
