using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITargetGearComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public THitBulletType HitBulletType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return THitBulletType.NONE;
			}
			return (THitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHitTimeScaleRatio? AttackerHitTimeScaleRatio
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IHitTimeScaleRatio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHitTimeScaleRatio? VictimHitTimeScaleRatio
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IHitTimeScaleRatio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AimPartsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Type
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsCycle
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CycleInterval
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CycleStatesLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public THitLogicType HitLogicTypeType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return THitLogicType.NONE;
			}
			return (THitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISplineMove? Patrol
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float HitCd
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITargetGearComponent GetRootAsITargetGearComponent(ByteBuffer _bb)
	{
		return GetRootAsITargetGearComponent(_bb, default);
	}

	public static ITargetGearComponent GetRootAsITargetGearComponent(ByteBuffer _bb, ITargetGearComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetGearComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HitBullet<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitBulletTypeAllCharacterAttack HitBulletAsIHitBulletTypeAllCharacterAttack()
	{
		return this.HitBullet<IHitBulletTypeAllCharacterAttack>().Value;
	}

	public IHitBulletTypeCrystalAttack HitBulletAsIHitBulletTypeCrystalAttack()
	{
		return this.HitBullet<IHitBulletTypeCrystalAttack>().Value;
	}

	public IHitBulletTypeFixedBulletId HitBulletAsIHitBulletTypeFixedBulletId()
	{
		return this.HitBullet<IHitBulletTypeFixedBulletId>().Value;
	}

	public IHitBulletTypeMechaAttack HitBulletAsIHitBulletTypeMechaAttack()
	{
		return this.HitBullet<IHitBulletTypeMechaAttack>().Value;
	}

	public IHitBulletTypeOnlyDropAttack HitBulletAsIHitBulletTypeOnlyDropAttack()
	{
		return this.HitBullet<IHitBulletTypeOnlyDropAttack>().Value;
	}

	public IHitBulletTypePlayerAttack HitBulletAsIHitBulletTypePlayerAttack()
	{
		return this.HitBullet<IHitBulletTypePlayerAttack>().Value;
	}

	public IHitBulletTypePlayerOrThrenodianAttack HitBulletAsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return this.HitBullet<IHitBulletTypePlayerOrThrenodianAttack>().Value;
	}

	public IAimPart? AimParts(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IAimPart).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string CycleStates(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public TTable? HitLogicType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitLogicActionByHitType HitLogicTypeAsIHitLogicActionByHitType()
	{
		return this.HitLogicType<IHitLogicActionByHitType>().Value;
	}

	public IHitLogicChangeByPartHit HitLogicTypeAsIHitLogicChangeByPartHit()
	{
		return this.HitLogicType<IHitLogicChangeByPartHit>().Value;
	}

	public IHitLogicChangeCountDownState HitLogicTypeAsIHitLogicChangeCountDownState()
	{
		return this.HitLogicType<IHitLogicChangeCountDownState>().Value;
	}

	public IHitLogicChangeLockState HitLogicTypeAsIHitLogicChangeLockState()
	{
		return this.HitLogicType<IHitLogicChangeLockState>().Value;
	}

	public IHitLogicChangeNextAndLockTargetState HitLogicTypeAsIHitLogicChangeNextAndLockTargetState()
	{
		return this.HitLogicType<IHitLogicChangeNextAndLockTargetState>().Value;
	}

	public IHitLogicChangeNextState HitLogicTypeAsIHitLogicChangeNextState()
	{
		return this.HitLogicType<IHitLogicChangeNextState>().Value;
	}

	public IHitLogicChangeTargetState HitLogicTypeAsIHitLogicChangeTargetState()
	{
		return this.HitLogicType<IHitLogicChangeTargetState>().Value;
	}
}
