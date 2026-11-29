using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffUnlockClue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ClueId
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

	public static ISheriffUnlockClue GetRootAsISheriffUnlockClue(ByteBuffer _bb)
	{
		return GetRootAsISheriffUnlockClue(_bb, default);
	}

	public static ISheriffUnlockClue GetRootAsISheriffUnlockClue(ByteBuffer _bb, ISheriffUnlockClue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffUnlockClue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffUnlockClue> CreateISheriffUnlockClue(FlatBufferBuilder builder, int ClueId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddClueId(builder, ClueId);
		return EndISheriffUnlockClue(builder);
	}

	public static void StartISheriffUnlockClue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddClueId(FlatBufferBuilder builder, int clueId)
	{
		builder.AddInt(0, clueId, 0);
	}

	public static Offset<ISheriffUnlockClue> EndISheriffUnlockClue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffUnlockClue>(builder.EndTable());
	}

	public ISheriffUnlockClueT UnPack()
	{
		ISheriffUnlockClueT sheriffUnlockClueT = new ISheriffUnlockClueT();
		UnPackTo(sheriffUnlockClueT);
		return sheriffUnlockClueT;
	}

	public void UnPackTo(ISheriffUnlockClueT _o)
	{
		_o.ClueId = ClueId;
	}

	public static Offset<ISheriffUnlockClue> Pack(FlatBufferBuilder builder, ISheriffUnlockClueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffUnlockClue(builder, _o.ClueId);
	}
}
