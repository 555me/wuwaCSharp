using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBlackRockGunGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAbilityTransferGameplay Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAbilityTransferGameplay.BlackRockGun;
			}
			return (EAbilityTransferGameplay)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EBlackRockGunAbilitySource AbilitySource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EBlackRockGunAbilitySource.Entity;
			}
			return (EBlackRockGunAbilitySource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TBlackRockGunAbility AbilityType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TBlackRockGunAbility.NONE;
			}
			return (TBlackRockGunAbility)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AbilityResponsesLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IBlackRockGunGameplay GetRootAsIBlackRockGunGameplay(ByteBuffer _bb)
	{
		return GetRootAsIBlackRockGunGameplay(_bb, default);
	}

	public static IBlackRockGunGameplay GetRootAsIBlackRockGunGameplay(ByteBuffer _bb, IBlackRockGunGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlackRockGunGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Ability<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBlackRockGunBounceAbility AbilityAsIBlackRockGunBounceAbility()
	{
		return this.Ability<IBlackRockGunBounceAbility>().Value;
	}

	public IBlackRockGunMistAbility AbilityAsIBlackRockGunMistAbility()
	{
		return this.Ability<IBlackRockGunMistAbility>().Value;
	}

	public IBlackRockGunMoveAbility AbilityAsIBlackRockGunMoveAbility()
	{
		return this.Ability<IBlackRockGunMoveAbility>().Value;
	}

	public IBlackRockGunRotateAbility AbilityAsIBlackRockGunRotateAbility()
	{
		return this.Ability<IBlackRockGunRotateAbility>().Value;
	}

	public IBlackRockGunAbilityResponse? AbilityResponses(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IBlackRockGunAbilityResponse).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
