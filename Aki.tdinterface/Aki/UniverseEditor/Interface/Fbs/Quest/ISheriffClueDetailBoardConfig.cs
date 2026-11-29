using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISheriffClueDetailBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISheriffClueDetailBoardConfig GetRootAsISheriffClueDetailBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsISheriffClueDetailBoardConfig(_bb, default);
	}

	public static ISheriffClueDetailBoardConfig GetRootAsISheriffClueDetailBoardConfig(ByteBuffer _bb, ISheriffClueDetailBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffClueDetailBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartISheriffClueDetailBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ISheriffClueDetailBoardConfig> EndISheriffClueDetailBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffClueDetailBoardConfig>(builder.EndTable());
	}

	public ISheriffClueDetailBoardConfigT UnPack()
	{
		ISheriffClueDetailBoardConfigT sheriffClueDetailBoardConfigT = new ISheriffClueDetailBoardConfigT();
		UnPackTo(sheriffClueDetailBoardConfigT);
		return sheriffClueDetailBoardConfigT;
	}

	public void UnPackTo(ISheriffClueDetailBoardConfigT _o)
	{
	}

	public static Offset<ISheriffClueDetailBoardConfig> Pack(FlatBufferBuilder builder, ISheriffClueDetailBoardConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartISheriffClueDetailBoardConfig(builder);
		return EndISheriffClueDetailBoardConfig(builder);
	}
}
