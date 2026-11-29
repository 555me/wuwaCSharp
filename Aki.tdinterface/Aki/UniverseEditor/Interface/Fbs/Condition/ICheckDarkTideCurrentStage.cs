using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDarkTideCurrentStage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StageId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDarkTideCurrentStage GetRootAsICheckDarkTideCurrentStage(ByteBuffer _bb)
	{
		return GetRootAsICheckDarkTideCurrentStage(_bb, default);
	}

	public static ICheckDarkTideCurrentStage GetRootAsICheckDarkTideCurrentStage(ByteBuffer _bb, ICheckDarkTideCurrentStage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDarkTideCurrentStage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDarkTideCurrentStage> CreateICheckDarkTideCurrentStage(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int StageId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStageId(builder, StageId);
		AddType(builder, Type);
		return EndICheckDarkTideCurrentStage(builder);
	}

	public static void StartICheckDarkTideCurrentStage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStageId(FlatBufferBuilder builder, int stageId)
	{
		builder.AddInt(1, stageId, 0);
	}

	public static Offset<ICheckDarkTideCurrentStage> EndICheckDarkTideCurrentStage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDarkTideCurrentStage>(builder.EndTable());
	}

	public ICheckDarkTideCurrentStageT UnPack()
	{
		ICheckDarkTideCurrentStageT checkDarkTideCurrentStageT = new ICheckDarkTideCurrentStageT();
		UnPackTo(checkDarkTideCurrentStageT);
		return checkDarkTideCurrentStageT;
	}

	public void UnPackTo(ICheckDarkTideCurrentStageT _o)
	{
		_o.Type = Type;
		_o.StageId = StageId;
	}

	public static Offset<ICheckDarkTideCurrentStage> Pack(FlatBufferBuilder builder, ICheckDarkTideCurrentStageT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDarkTideCurrentStage(builder, _o.Type, _o.StageId);
	}
}
