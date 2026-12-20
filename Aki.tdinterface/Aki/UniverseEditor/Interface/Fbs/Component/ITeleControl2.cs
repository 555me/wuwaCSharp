using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITeleControl2 : IFlatbufferObject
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

	public ITeleControlBaseCfg? BaseCfg
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITeleControlBaseCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISearchTargetCfg? SearchTargetCfg
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISearchTargetCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBulletCfg? BulletCfg
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IBulletCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDestroyCfg? DestroyCfg
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IDestroyCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHoldCfg? HoldCfg
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IHoldCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IThrowCfg? ThrowCfg
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IThrowCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PlayerStateRestritionId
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

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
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

	public TTeleCtrlTriggerConfig TriggerCfgType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return TTeleCtrlTriggerConfig.NONE;
			}
			return (TTeleCtrlTriggerConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITeleControl2 GetRootAsITeleControl2(ByteBuffer _bb)
	{
		return GetRootAsITeleControl2(_bb, default);
	}

	public static ITeleControl2 GetRootAsITeleControl2(ByteBuffer _bb, ITeleControl2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleControl2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? TriggerCfg<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechascoutExplosiveBarrelTriggerConfig TriggerCfgAsIMechascoutExplosiveBarrelTriggerConfig()
	{
		return this.TriggerCfg<IMechascoutExplosiveBarrelTriggerConfig>().Value;
	}

	public IMechascoutJavelinTriggerConfig TriggerCfgAsIMechascoutJavelinTriggerConfig()
	{
		return this.TriggerCfg<IMechascoutJavelinTriggerConfig>().Value;
	}

	public ISpecialItemProjectileTriggerConfig TriggerCfgAsISpecialItemProjectileTriggerConfig()
	{
		return this.TriggerCfg<ISpecialItemProjectileTriggerConfig>().Value;
	}
}
