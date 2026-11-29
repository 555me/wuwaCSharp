using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISheriffMainBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISheriffMainBoardConfig GetRootAsISheriffMainBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsISheriffMainBoardConfig(_bb, default);
	}

	public static ISheriffMainBoardConfig GetRootAsISheriffMainBoardConfig(ByteBuffer _bb, ISheriffMainBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffMainBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartISheriffMainBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ISheriffMainBoardConfig> EndISheriffMainBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffMainBoardConfig>(builder.EndTable());
	}

	public ISheriffMainBoardConfigT UnPack()
	{
		ISheriffMainBoardConfigT sheriffMainBoardConfigT = new ISheriffMainBoardConfigT();
		UnPackTo(sheriffMainBoardConfigT);
		return sheriffMainBoardConfigT;
	}

	public void UnPackTo(ISheriffMainBoardConfigT _o)
	{
	}

	public static Offset<ISheriffMainBoardConfig> Pack(FlatBufferBuilder builder, ISheriffMainBoardConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartISheriffMainBoardConfig(builder);
		return EndISheriffMainBoardConfig(builder);
	}
}
