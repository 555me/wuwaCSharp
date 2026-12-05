using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseSkillQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ESkillType SkillType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ESkillType.NormalSkill;
			}
			return (ESkillType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SkillId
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

	public TUseSkillCheck CheckType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TUseSkillCheck.NONE;
			}
			return (TUseSkillCheck)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsWaitFinish
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUseSkillQuestCondition GetRootAsIUseSkillQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIUseSkillQuestCondition(_bb, default);
	}

	public static IUseSkillQuestCondition GetRootAsIUseSkillQuestCondition(ByteBuffer _bb, IUseSkillQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseSkillQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Check<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUseSkillCheckByFollowShooterSkillId CheckAsIUseSkillCheckByFollowShooterSkillId()
	{
		return this.Check<IUseSkillCheckByFollowShooterSkillId>().Value;
	}

	public IUseSkillCheckBySkillGenre CheckAsIUseSkillCheckBySkillGenre()
	{
		return this.Check<IUseSkillCheckBySkillGenre>().Value;
	}

	public IUseSkillCheckBySkillId CheckAsIUseSkillCheckBySkillId()
	{
		return this.Check<IUseSkillCheckBySkillId>().Value;
	}

	public IUseSkillCheckByVisionShowId CheckAsIUseSkillCheckByVisionShowId()
	{
		return this.Check<IUseSkillCheckByVisionShowId>().Value;
	}

	public IUseSkillCheckByVisionSummonId CheckAsIUseSkillCheckByVisionSummonId()
	{
		return this.Check<IUseSkillCheckByVisionSummonId>().Value;
	}

	public static Offset<IUseSkillQuestCondition> CreateIUseSkillQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), ESkillType SkillType = ESkillType.NormalSkill, int SkillId = 0, TUseSkillCheck Check_type = TUseSkillCheck.NONE, int CheckOffset = 0, bool IsWaitFinish = false, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddCheck(builder, CheckOffset);
		AddSkillId(builder, SkillId);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddIsWaitFinish(builder, IsWaitFinish);
		AddCheckType(builder, Check_type);
		AddSkillType(builder, SkillType);
		AddType(builder, Type);
		return EndIUseSkillQuestCondition(builder);
	}

	public static void StartIUseSkillQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddSkillType(FlatBufferBuilder builder, ESkillType skillType)
	{
		builder.AddByte(2, (byte)skillType, (byte)0);
	}

	public static void AddSkillId(FlatBufferBuilder builder, int skillId)
	{
		builder.AddInt(3, skillId, 0);
	}

	public static void AddCheckType(FlatBufferBuilder builder, TUseSkillCheck checkType)
	{
		builder.AddByte(4, (byte)checkType, (byte)0);
	}

	public static void AddCheck(FlatBufferBuilder builder, int checkOffset)
	{
		builder.AddOffset(5, checkOffset, 0);
	}

	public static void AddIsWaitFinish(FlatBufferBuilder builder, bool isWaitFinish)
	{
		builder.AddBool(6, isWaitFinish, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IUseSkillQuestCondition> EndIUseSkillQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseSkillQuestCondition>(builder.EndTable());
	}

	public IUseSkillQuestConditionT UnPack()
	{
		IUseSkillQuestConditionT useSkillQuestConditionT = new IUseSkillQuestConditionT();
		UnPackTo(useSkillQuestConditionT);
		return useSkillQuestConditionT;
	}

	public void UnPackTo(IUseSkillQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.SkillType = SkillType;
		_o.SkillId = SkillId;
		_o.Check = new TUseSkillCheckUnion();
		_o.Check.Type = CheckType;
		switch (CheckType)
		{
		case TUseSkillCheck.IUseSkillCheckByFollowShooterSkillId:
			_o.Check.Value = (this.Check<IUseSkillCheckByFollowShooterSkillId>().HasValue ? this.Check<IUseSkillCheckByFollowShooterSkillId>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckBySkillGenre:
			_o.Check.Value = (this.Check<IUseSkillCheckBySkillGenre>().HasValue ? this.Check<IUseSkillCheckBySkillGenre>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckBySkillId:
			_o.Check.Value = (this.Check<IUseSkillCheckBySkillId>().HasValue ? this.Check<IUseSkillCheckBySkillId>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckByVisionShowId:
			_o.Check.Value = (this.Check<IUseSkillCheckByVisionShowId>().HasValue ? this.Check<IUseSkillCheckByVisionShowId>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckByVisionSummonId:
			_o.Check.Value = (this.Check<IUseSkillCheckByVisionSummonId>().HasValue ? this.Check<IUseSkillCheckByVisionSummonId>().Value.UnPack() : null);
			break;
		}
		_o.IsWaitFinish = IsWaitFinish;
		_o.NullMask = NullMask;
	}

	public static Offset<IUseSkillQuestCondition> Pack(FlatBufferBuilder builder, IUseSkillQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TUseSkillCheck check_type = ((_o.Check != null) ? _o.Check.Type : TUseSkillCheck.NONE);
		int checkOffset = ((_o.Check != null) ? TUseSkillCheckUnion.Pack(builder, _o.Check) : 0);
		return CreateIUseSkillQuestCondition(builder, _o.Type, preConditionsOffset, _o.SkillType, _o.SkillId, check_type, checkOffset, _o.IsWaitFinish, _o.NullMask);
	}
}
