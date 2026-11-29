using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckSpringFestivalGuessJokerCompleted : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpringFestivalGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpringFestivalGameplayType.MixDrinks;
			}
			return (ESpringFestivalGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSpringFestivalGuessJokerCompleted GetRootAsICheckSpringFestivalGuessJokerCompleted(ByteBuffer _bb)
	{
		return GetRootAsICheckSpringFestivalGuessJokerCompleted(_bb, default);
	}

	public static ICheckSpringFestivalGuessJokerCompleted GetRootAsICheckSpringFestivalGuessJokerCompleted(ByteBuffer _bb, ICheckSpringFestivalGuessJokerCompleted obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSpringFestivalGuessJokerCompleted __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSpringFestivalGuessJokerCompleted> CreateICheckSpringFestivalGuessJokerCompleted(FlatBufferBuilder builder, ESpringFestivalGameplayType Type = ESpringFestivalGameplayType.MixDrinks, int Id = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICheckSpringFestivalGuessJokerCompleted(builder);
	}

	public static void StartICheckSpringFestivalGuessJokerCompleted(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESpringFestivalGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICheckSpringFestivalGuessJokerCompleted> EndICheckSpringFestivalGuessJokerCompleted(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSpringFestivalGuessJokerCompleted>(builder.EndTable());
	}

	public ICheckSpringFestivalGuessJokerCompletedT UnPack()
	{
		ICheckSpringFestivalGuessJokerCompletedT checkSpringFestivalGuessJokerCompletedT = new ICheckSpringFestivalGuessJokerCompletedT();
		UnPackTo(checkSpringFestivalGuessJokerCompletedT);
		return checkSpringFestivalGuessJokerCompletedT;
	}

	public void UnPackTo(ICheckSpringFestivalGuessJokerCompletedT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckSpringFestivalGuessJokerCompleted> Pack(FlatBufferBuilder builder, ICheckSpringFestivalGuessJokerCompletedT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSpringFestivalGuessJokerCompleted(builder, _o.Type, _o.Id, _o.NullMask);
	}
}
