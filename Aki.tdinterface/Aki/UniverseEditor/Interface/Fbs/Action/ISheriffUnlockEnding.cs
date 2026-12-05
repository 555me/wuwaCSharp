using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffUnlockEnding : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EndingId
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

	public static ISheriffUnlockEnding GetRootAsISheriffUnlockEnding(ByteBuffer _bb)
	{
		return GetRootAsISheriffUnlockEnding(_bb, default);
	}

	public static ISheriffUnlockEnding GetRootAsISheriffUnlockEnding(ByteBuffer _bb, ISheriffUnlockEnding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffUnlockEnding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffUnlockEnding> CreateISheriffUnlockEnding(FlatBufferBuilder builder, int EndingId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEndingId(builder, EndingId);
		return EndISheriffUnlockEnding(builder);
	}

	public static void StartISheriffUnlockEnding(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEndingId(FlatBufferBuilder builder, int endingId)
	{
		builder.AddInt(0, endingId, 0);
	}

	public static Offset<ISheriffUnlockEnding> EndISheriffUnlockEnding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffUnlockEnding>(builder.EndTable());
	}

	public ISheriffUnlockEndingT UnPack()
	{
		ISheriffUnlockEndingT sheriffUnlockEndingT = new ISheriffUnlockEndingT();
		UnPackTo(sheriffUnlockEndingT);
		return sheriffUnlockEndingT;
	}

	public void UnPackTo(ISheriffUnlockEndingT _o)
	{
		_o.EndingId = EndingId;
	}

	public static Offset<ISheriffUnlockEnding> Pack(FlatBufferBuilder builder, ISheriffUnlockEndingT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffUnlockEnding(builder, _o.EndingId);
	}
}
