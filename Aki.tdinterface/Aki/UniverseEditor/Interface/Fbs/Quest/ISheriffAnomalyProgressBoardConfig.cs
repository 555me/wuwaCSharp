using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISheriffAnomalyProgressBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AnomalyId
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

	public static ISheriffAnomalyProgressBoardConfig GetRootAsISheriffAnomalyProgressBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsISheriffAnomalyProgressBoardConfig(_bb, default);
	}

	public static ISheriffAnomalyProgressBoardConfig GetRootAsISheriffAnomalyProgressBoardConfig(ByteBuffer _bb, ISheriffAnomalyProgressBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffAnomalyProgressBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffAnomalyProgressBoardConfig> CreateISheriffAnomalyProgressBoardConfig(FlatBufferBuilder builder, int AnomalyId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddAnomalyId(builder, AnomalyId);
		return EndISheriffAnomalyProgressBoardConfig(builder);
	}

	public static void StartISheriffAnomalyProgressBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddAnomalyId(FlatBufferBuilder builder, int anomalyId)
	{
		builder.AddInt(0, anomalyId, 0);
	}

	public static Offset<ISheriffAnomalyProgressBoardConfig> EndISheriffAnomalyProgressBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffAnomalyProgressBoardConfig>(builder.EndTable());
	}

	public ISheriffAnomalyProgressBoardConfigT UnPack()
	{
		ISheriffAnomalyProgressBoardConfigT sheriffAnomalyProgressBoardConfigT = new ISheriffAnomalyProgressBoardConfigT();
		UnPackTo(sheriffAnomalyProgressBoardConfigT);
		return sheriffAnomalyProgressBoardConfigT;
	}

	public void UnPackTo(ISheriffAnomalyProgressBoardConfigT _o)
	{
		_o.AnomalyId = AnomalyId;
	}

	public static Offset<ISheriffAnomalyProgressBoardConfig> Pack(FlatBufferBuilder builder, ISheriffAnomalyProgressBoardConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffAnomalyProgressBoardConfig(builder, _o.AnomalyId);
	}
}
