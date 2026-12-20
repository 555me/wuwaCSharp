using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterComponent : IFlatbufferObject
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

	public int FightConfigId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IBossStateViewConfig? BossViewConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IBossStateViewConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int InitGasTagLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialHateAndSenseConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IMonsterPerformConfig? PerformConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ShareLifeSubMonsterIdsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LifeMaxCustomizationId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IMonsterNpcInteractionEnableConfig? EnableMonsterNpcInteraction
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterNpcInteractionEnableConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EnableMonsterCombatInteractionTypeLength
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

	public int EnableMonsterCombatInteractionLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IMonsterCommunicationGroupConfig? MonsterCommunicationGroup
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterCommunicationGroupConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ExtraMovementAbilitiesLength
	{
		get
		{
			int num = __p.__offset(28);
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
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMonsterComponent GetRootAsIMonsterComponent(ByteBuffer _bb)
	{
		return GetRootAsIMonsterComponent(_bb, default);
	}

	public static IMonsterComponent GetRootAsIMonsterComponent(ByteBuffer _bb, IMonsterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string InitGasTag(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int ShareLifeSubMonsterIds(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TMonsterCombatInteractionConfig EnableMonsterCombatInteractionType(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return TMonsterCombatInteractionConfig.NONE;
		}
		return (TMonsterCombatInteractionConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? EnableMonsterCombatInteraction<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public EExtraMovementAbility ExtraMovementAbilities(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return EExtraMovementAbility.Diving;
		}
		return (EExtraMovementAbility)__p.bb.Get(__p.__vector(num) + j);
	}
}
