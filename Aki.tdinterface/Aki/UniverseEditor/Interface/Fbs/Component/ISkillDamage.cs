using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISkillDamage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DefaultValue
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int NormalAttack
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

	public int AccumulatorAttack
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SuperSkill
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int QteAttack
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

	public int NormalSkill
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FightVersion
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExploreVersion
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

	public int GearOrEnvironment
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

	public int DamageOverTime
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISkillDamage GetRootAsISkillDamage(ByteBuffer _bb)
	{
		return GetRootAsISkillDamage(_bb, default);
	}

	public static ISkillDamage GetRootAsISkillDamage(ByteBuffer _bb, ISkillDamage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkillDamage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkillDamage> CreateISkillDamage(FlatBufferBuilder builder, int DefaultValue = 0, int NormalAttack = 0, int AccumulatorAttack = 0, int SuperSkill = 0, int QteAttack = 0, int NormalSkill = 0, int FightVersion = 0, int ExploreVersion = 0, int GearOrEnvironment = 0, int DamageOverTime = 0, ushort NullMask = 0)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddDamageOverTime(builder, DamageOverTime);
		AddGearOrEnvironment(builder, GearOrEnvironment);
		AddExploreVersion(builder, ExploreVersion);
		AddFightVersion(builder, FightVersion);
		AddNormalSkill(builder, NormalSkill);
		AddQteAttack(builder, QteAttack);
		AddSuperSkill(builder, SuperSkill);
		AddAccumulatorAttack(builder, AccumulatorAttack);
		AddNormalAttack(builder, NormalAttack);
		AddDefaultValue(builder, DefaultValue);
		AddNullMask(builder, NullMask);
		return EndISkillDamage(builder);
	}

	public static void StartISkillDamage(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddDefaultValue(FlatBufferBuilder builder, int defaultValue)
	{
		builder.AddInt(0, defaultValue, 0);
	}

	public static void AddNormalAttack(FlatBufferBuilder builder, int normalAttack)
	{
		builder.AddInt(1, normalAttack, 0);
	}

	public static void AddAccumulatorAttack(FlatBufferBuilder builder, int accumulatorAttack)
	{
		builder.AddInt(2, accumulatorAttack, 0);
	}

	public static void AddSuperSkill(FlatBufferBuilder builder, int superSkill)
	{
		builder.AddInt(3, superSkill, 0);
	}

	public static void AddQteAttack(FlatBufferBuilder builder, int qteAttack)
	{
		builder.AddInt(4, qteAttack, 0);
	}

	public static void AddNormalSkill(FlatBufferBuilder builder, int normalSkill)
	{
		builder.AddInt(5, normalSkill, 0);
	}

	public static void AddFightVersion(FlatBufferBuilder builder, int fightVersion)
	{
		builder.AddInt(6, fightVersion, 0);
	}

	public static void AddExploreVersion(FlatBufferBuilder builder, int exploreVersion)
	{
		builder.AddInt(7, exploreVersion, 0);
	}

	public static void AddGearOrEnvironment(FlatBufferBuilder builder, int gearOrEnvironment)
	{
		builder.AddInt(8, gearOrEnvironment, 0);
	}

	public static void AddDamageOverTime(FlatBufferBuilder builder, int damageOverTime)
	{
		builder.AddInt(9, damageOverTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(10, nullMask, (ushort)0);
	}

	public static Offset<ISkillDamage> EndISkillDamage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkillDamage>(builder.EndTable());
	}

	public ISkillDamageT UnPack()
	{
		ISkillDamageT skillDamageT = new ISkillDamageT();
		UnPackTo(skillDamageT);
		return skillDamageT;
	}

	public void UnPackTo(ISkillDamageT _o)
	{
		_o.DefaultValue = DefaultValue;
		_o.NormalAttack = NormalAttack;
		_o.AccumulatorAttack = AccumulatorAttack;
		_o.SuperSkill = SuperSkill;
		_o.QteAttack = QteAttack;
		_o.NormalSkill = NormalSkill;
		_o.FightVersion = FightVersion;
		_o.ExploreVersion = ExploreVersion;
		_o.GearOrEnvironment = GearOrEnvironment;
		_o.DamageOverTime = DamageOverTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ISkillDamage> Pack(FlatBufferBuilder builder, ISkillDamageT _o)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISkillDamage(builder, _o.DefaultValue, _o.NormalAttack, _o.AccumulatorAttack, _o.SuperSkill, _o.QteAttack, _o.NormalSkill, _o.FightVersion, _o.ExploreVersion, _o.GearOrEnvironment, _o.DamageOverTime, _o.NullMask);
	}
}
