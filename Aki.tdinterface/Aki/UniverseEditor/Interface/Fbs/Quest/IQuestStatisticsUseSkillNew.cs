using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestStatisticsUseSkillNew : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStatisticsEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStatisticsEventType.Collect;
			}
			return (EStatisticsEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUseSkillCheck SkillCheckType
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static IQuestStatisticsUseSkillNew GetRootAsIQuestStatisticsUseSkillNew(ByteBuffer _bb)
	{
		return GetRootAsIQuestStatisticsUseSkillNew(_bb, default);
	}

	public static IQuestStatisticsUseSkillNew GetRootAsIQuestStatisticsUseSkillNew(ByteBuffer _bb, IQuestStatisticsUseSkillNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestStatisticsUseSkillNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarAsIConstVarRef()
	{
		return this.Var<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarAsIGlobalVarRef()
	{
		return this.Var<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarAsIOtherVarRef()
	{
		return this.Var<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarAsISelfVarRef()
	{
		return this.Var<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarAsISystemVarRef()
	{
		return this.Var<ISystemVarRef>().Value;
	}

	public TTable? SkillCheck<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUseSkillCheckByFollowShooterSkillId SkillCheckAsIUseSkillCheckByFollowShooterSkillId()
	{
		return this.SkillCheck<IUseSkillCheckByFollowShooterSkillId>().Value;
	}

	public IUseSkillCheckBySkillGenre SkillCheckAsIUseSkillCheckBySkillGenre()
	{
		return this.SkillCheck<IUseSkillCheckBySkillGenre>().Value;
	}

	public IUseSkillCheckBySkillId SkillCheckAsIUseSkillCheckBySkillId()
	{
		return this.SkillCheck<IUseSkillCheckBySkillId>().Value;
	}

	public IUseSkillCheckByVisionShowId SkillCheckAsIUseSkillCheckByVisionShowId()
	{
		return this.SkillCheck<IUseSkillCheckByVisionShowId>().Value;
	}

	public IUseSkillCheckByVisionSummonId SkillCheckAsIUseSkillCheckByVisionSummonId()
	{
		return this.SkillCheck<IUseSkillCheckByVisionSummonId>().Value;
	}

	public static Offset<IQuestStatisticsUseSkillNew> CreateIQuestStatisticsUseSkillNew(FlatBufferBuilder builder, EStatisticsEventType Type = EStatisticsEventType.Collect, TVarRef Var_type = TVarRef.NONE, int VarOffset = 0, TUseSkillCheck SkillCheck_type = TUseSkillCheck.NONE, int SkillCheckOffset = 0, bool IsWaitFinish = false, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddSkillCheck(builder, SkillCheckOffset);
		AddVar(builder, VarOffset);
		AddNullMask(builder, NullMask);
		AddIsWaitFinish(builder, IsWaitFinish);
		AddSkillCheckType(builder, SkillCheck_type);
		AddVarType(builder, Var_type);
		AddType(builder, Type);
		return EndIQuestStatisticsUseSkillNew(builder);
	}

	public static void StartIQuestStatisticsUseSkillNew(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EStatisticsEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVarType(FlatBufferBuilder builder, TVarRef varType)
	{
		builder.AddByte(1, (byte)varType, (byte)0);
	}

	public static void AddVar(FlatBufferBuilder builder, int varOffset)
	{
		builder.AddOffset(2, varOffset, 0);
	}

	public static void AddSkillCheckType(FlatBufferBuilder builder, TUseSkillCheck skillCheckType)
	{
		builder.AddByte(3, (byte)skillCheckType, (byte)0);
	}

	public static void AddSkillCheck(FlatBufferBuilder builder, int skillCheckOffset)
	{
		builder.AddOffset(4, skillCheckOffset, 0);
	}

	public static void AddIsWaitFinish(FlatBufferBuilder builder, bool isWaitFinish)
	{
		builder.AddBool(5, isWaitFinish, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IQuestStatisticsUseSkillNew> EndIQuestStatisticsUseSkillNew(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestStatisticsUseSkillNew>(builder.EndTable());
	}

	public IQuestStatisticsUseSkillNewT UnPack()
	{
		IQuestStatisticsUseSkillNewT questStatisticsUseSkillNewT = new IQuestStatisticsUseSkillNewT();
		UnPackTo(questStatisticsUseSkillNewT);
		return questStatisticsUseSkillNewT;
	}

	public void UnPackTo(IQuestStatisticsUseSkillNewT _o)
	{
		_o.Type = Type;
		_o.Var = new TVarRefUnion();
		_o.Var.Type = VarType;
		switch (VarType)
		{
		case TVarRef.IConstVarRef:
			_o.Var.Value = (this.Var<IConstVarRef>().HasValue ? this.Var<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Var.Value = (this.Var<IGlobalVarRef>().HasValue ? this.Var<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Var.Value = (this.Var<IOtherVarRef>().HasValue ? this.Var<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Var.Value = (this.Var<ISelfVarRef>().HasValue ? this.Var<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Var.Value = (this.Var<ISystemVarRef>().HasValue ? this.Var<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.SkillCheck = new TUseSkillCheckUnion();
		_o.SkillCheck.Type = SkillCheckType;
		switch (SkillCheckType)
		{
		case TUseSkillCheck.IUseSkillCheckByFollowShooterSkillId:
			_o.SkillCheck.Value = (this.SkillCheck<IUseSkillCheckByFollowShooterSkillId>().HasValue ? this.SkillCheck<IUseSkillCheckByFollowShooterSkillId>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckBySkillGenre:
			_o.SkillCheck.Value = (this.SkillCheck<IUseSkillCheckBySkillGenre>().HasValue ? this.SkillCheck<IUseSkillCheckBySkillGenre>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckBySkillId:
			_o.SkillCheck.Value = (this.SkillCheck<IUseSkillCheckBySkillId>().HasValue ? this.SkillCheck<IUseSkillCheckBySkillId>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckByVisionShowId:
			_o.SkillCheck.Value = (this.SkillCheck<IUseSkillCheckByVisionShowId>().HasValue ? this.SkillCheck<IUseSkillCheckByVisionShowId>().Value.UnPack() : null);
			break;
		case TUseSkillCheck.IUseSkillCheckByVisionSummonId:
			_o.SkillCheck.Value = (this.SkillCheck<IUseSkillCheckByVisionSummonId>().HasValue ? this.SkillCheck<IUseSkillCheckByVisionSummonId>().Value.UnPack() : null);
			break;
		}
		_o.IsWaitFinish = IsWaitFinish;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestStatisticsUseSkillNew> Pack(FlatBufferBuilder builder, IQuestStatisticsUseSkillNewT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var_type = ((_o.Var != null) ? _o.Var.Type : TVarRef.NONE);
		int varOffset = ((_o.Var != null) ? TVarRefUnion.Pack(builder, _o.Var) : 0);
		TUseSkillCheck skillCheck_type = ((_o.SkillCheck != null) ? _o.SkillCheck.Type : TUseSkillCheck.NONE);
		int skillCheckOffset = ((_o.SkillCheck != null) ? TUseSkillCheckUnion.Pack(builder, _o.SkillCheck) : 0);
		return CreateIQuestStatisticsUseSkillNew(builder, _o.Type, var_type, varOffset, skillCheck_type, skillCheckOffset, _o.IsWaitFinish, _o.NullMask);
	}
}
