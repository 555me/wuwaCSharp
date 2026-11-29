using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISundialPuzzleGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISundialPuzzleGameplay GetRootAsISundialPuzzleGameplay(ByteBuffer _bb)
	{
		return GetRootAsISundialPuzzleGameplay(_bb, default);
	}

	public static ISundialPuzzleGameplay GetRootAsISundialPuzzleGameplay(ByteBuffer _bb, ISundialPuzzleGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISundialPuzzleGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISundialPuzzleGameplay> CreateISundialPuzzleGameplay(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISundialPuzzleGameplay(builder);
	}

	public static void StartISundialPuzzleGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISundialPuzzleGameplay> EndISundialPuzzleGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISundialPuzzleGameplay>(builder.EndTable());
	}

	public ISundialPuzzleGameplayT UnPack()
	{
		ISundialPuzzleGameplayT sundialPuzzleGameplayT = new ISundialPuzzleGameplayT();
		UnPackTo(sundialPuzzleGameplayT);
		return sundialPuzzleGameplayT;
	}

	public void UnPackTo(ISundialPuzzleGameplayT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISundialPuzzleGameplay> Pack(FlatBufferBuilder builder, ISundialPuzzleGameplayT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISundialPuzzleGameplay(builder, _o.Type);
	}
}
