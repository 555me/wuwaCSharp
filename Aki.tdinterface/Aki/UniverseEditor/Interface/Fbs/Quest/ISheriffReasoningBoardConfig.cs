using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISheriffReasoningBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public static ISheriffReasoningBoardConfig GetRootAsISheriffReasoningBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsISheriffReasoningBoardConfig(_bb, default);
	}

	public static ISheriffReasoningBoardConfig GetRootAsISheriffReasoningBoardConfig(ByteBuffer _bb, ISheriffReasoningBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffReasoningBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffReasoningBoardConfig> CreateISheriffReasoningBoardConfig(FlatBufferBuilder builder, int Id = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddId(builder, Id);
		return EndISheriffReasoningBoardConfig(builder);
	}

	public static void StartISheriffReasoningBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static Offset<ISheriffReasoningBoardConfig> EndISheriffReasoningBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffReasoningBoardConfig>(builder.EndTable());
	}

	public ISheriffReasoningBoardConfigT UnPack()
	{
		ISheriffReasoningBoardConfigT sheriffReasoningBoardConfigT = new ISheriffReasoningBoardConfigT();
		UnPackTo(sheriffReasoningBoardConfigT);
		return sheriffReasoningBoardConfigT;
	}

	public void UnPackTo(ISheriffReasoningBoardConfigT _o)
	{
		_o.Id = Id;
	}

	public static Offset<ISheriffReasoningBoardConfig> Pack(FlatBufferBuilder builder, ISheriffReasoningBoardConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffReasoningBoardConfig(builder, _o.Id);
	}
}
