using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideSwitchStage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StageId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideSwitchStage GetRootAsIDarkTideSwitchStage(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideSwitchStage(_bb, default);
	}

	public static IDarkTideSwitchStage GetRootAsIDarkTideSwitchStage(ByteBuffer _bb, IDarkTideSwitchStage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideSwitchStage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideSwitchStage> CreateIDarkTideSwitchStage(FlatBufferBuilder builder, int StageId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddStageId(builder, StageId);
		return EndIDarkTideSwitchStage(builder);
	}

	public static void StartIDarkTideSwitchStage(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddStageId(FlatBufferBuilder builder, int stageId)
	{
		builder.AddInt(0, stageId, 0);
	}

	public static Offset<IDarkTideSwitchStage> EndIDarkTideSwitchStage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideSwitchStage>(builder.EndTable());
	}

	public IDarkTideSwitchStageT UnPack()
	{
		IDarkTideSwitchStageT darkTideSwitchStageT = new IDarkTideSwitchStageT();
		UnPackTo(darkTideSwitchStageT);
		return darkTideSwitchStageT;
	}

	public void UnPackTo(IDarkTideSwitchStageT _o)
	{
		_o.StageId = StageId;
	}

	public static Offset<IDarkTideSwitchStage> Pack(FlatBufferBuilder builder, IDarkTideSwitchStageT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideSwitchStage(builder, _o.StageId);
	}
}
