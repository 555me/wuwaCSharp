using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IWriteLetterConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LetterId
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

	public static IWriteLetterConfig GetRootAsIWriteLetterConfig(ByteBuffer _bb)
	{
		return GetRootAsIWriteLetterConfig(_bb, default);
	}

	public static IWriteLetterConfig GetRootAsIWriteLetterConfig(ByteBuffer _bb, IWriteLetterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWriteLetterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWriteLetterConfig> CreateIWriteLetterConfig(FlatBufferBuilder builder, int LetterId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddLetterId(builder, LetterId);
		return EndIWriteLetterConfig(builder);
	}

	public static void StartIWriteLetterConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddLetterId(FlatBufferBuilder builder, int letterId)
	{
		builder.AddInt(0, letterId, 0);
	}

	public static Offset<IWriteLetterConfig> EndIWriteLetterConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWriteLetterConfig>(builder.EndTable());
	}

	public IWriteLetterConfigT UnPack()
	{
		IWriteLetterConfigT writeLetterConfigT = new IWriteLetterConfigT();
		UnPackTo(writeLetterConfigT);
		return writeLetterConfigT;
	}

	public void UnPackTo(IWriteLetterConfigT _o)
	{
		_o.LetterId = LetterId;
	}

	public static Offset<IWriteLetterConfig> Pack(FlatBufferBuilder builder, IWriteLetterConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWriteLetterConfig(builder, _o.LetterId);
	}
}
