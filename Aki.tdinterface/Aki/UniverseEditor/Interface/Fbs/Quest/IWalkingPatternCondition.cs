using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWalkingPatternCondition : IFlatbufferObject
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

	public int SplineEntityId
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

	public int EndEntityId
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

	public TVarRef ScoreVarType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWalkingPatternCondition GetRootAsIWalkingPatternCondition(ByteBuffer _bb)
	{
		return GetRootAsIWalkingPatternCondition(_bb, default);
	}

	public static IWalkingPatternCondition GetRootAsIWalkingPatternCondition(ByteBuffer _bb, IWalkingPatternCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWalkingPatternCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ScoreVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ScoreVarAsIConstVarRef()
	{
		return this.ScoreVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef ScoreVarAsIGlobalVarRef()
	{
		return this.ScoreVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ScoreVarAsIOtherVarRef()
	{
		return this.ScoreVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef ScoreVarAsISelfVarRef()
	{
		return this.ScoreVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef ScoreVarAsISystemVarRef()
	{
		return this.ScoreVar<ISystemVarRef>().Value;
	}

	public static Offset<IWalkingPatternCondition> CreateIWalkingPatternCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int SplineEntityId = 0, int EndEntityId = 0, TVarRef ScoreVar_type = TVarRef.NONE, int ScoreVarOffset = 0)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddScoreVar(builder, ScoreVarOffset);
		AddEndEntityId(builder, EndEntityId);
		AddSplineEntityId(builder, SplineEntityId);
		AddPreConditions(builder, PreConditionsOffset);
		AddScoreVarType(builder, ScoreVar_type);
		AddType(builder, Type);
		return EndIWalkingPatternCondition(builder);
	}

	public static void StartIWalkingPatternCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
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

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(2, splineEntityId, 0);
	}

	public static void AddEndEntityId(FlatBufferBuilder builder, int endEntityId)
	{
		builder.AddInt(3, endEntityId, 0);
	}

	public static void AddScoreVarType(FlatBufferBuilder builder, TVarRef scoreVarType)
	{
		builder.AddByte(4, (byte)scoreVarType, (byte)0);
	}

	public static void AddScoreVar(FlatBufferBuilder builder, int scoreVarOffset)
	{
		builder.AddOffset(5, scoreVarOffset, 0);
	}

	public static Offset<IWalkingPatternCondition> EndIWalkingPatternCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWalkingPatternCondition>(builder.EndTable());
	}

	public IWalkingPatternConditionT UnPack()
	{
		IWalkingPatternConditionT walkingPatternConditionT = new IWalkingPatternConditionT();
		UnPackTo(walkingPatternConditionT);
		return walkingPatternConditionT;
	}

	public void UnPackTo(IWalkingPatternConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.SplineEntityId = SplineEntityId;
		_o.EndEntityId = EndEntityId;
		_o.ScoreVar = new TVarRefUnion();
		_o.ScoreVar.Type = ScoreVarType;
		switch (ScoreVarType)
		{
		case TVarRef.IConstVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<IConstVarRef>().HasValue ? this.ScoreVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<IGlobalVarRef>().HasValue ? this.ScoreVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<IOtherVarRef>().HasValue ? this.ScoreVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<ISelfVarRef>().HasValue ? this.ScoreVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.ScoreVar.Value = (this.ScoreVar<ISystemVarRef>().HasValue ? this.ScoreVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IWalkingPatternCondition> Pack(FlatBufferBuilder builder, IWalkingPatternConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TVarRef scoreVar_type = ((_o.ScoreVar != null) ? _o.ScoreVar.Type : TVarRef.NONE);
		int scoreVarOffset = ((_o.ScoreVar != null) ? TVarRefUnion.Pack(builder, _o.ScoreVar) : 0);
		return CreateIWalkingPatternCondition(builder, _o.Type, preConditionsOffset, _o.SplineEntityId, _o.EndEntityId, scoreVar_type, scoreVarOffset);
	}
}
