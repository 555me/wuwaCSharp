using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSpringFestivalGuessJokerFirstComplete : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSpringFestivalGuessJokerFirstComplete GetRootAsICheckSpringFestivalGuessJokerFirstComplete(ByteBuffer _bb)
	{
		return GetRootAsICheckSpringFestivalGuessJokerFirstComplete(_bb, default);
	}

	public static ICheckSpringFestivalGuessJokerFirstComplete GetRootAsICheckSpringFestivalGuessJokerFirstComplete(ByteBuffer _bb, ICheckSpringFestivalGuessJokerFirstComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSpringFestivalGuessJokerFirstComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSpringFestivalGuessJokerFirstComplete> CreateICheckSpringFestivalGuessJokerFirstComplete(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int LevelId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelId(builder, LevelId);
		AddType(builder, Type);
		return EndICheckSpringFestivalGuessJokerFirstComplete(builder);
	}

	public static void StartICheckSpringFestivalGuessJokerFirstComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(1, levelId, 0);
	}

	public static Offset<ICheckSpringFestivalGuessJokerFirstComplete> EndICheckSpringFestivalGuessJokerFirstComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSpringFestivalGuessJokerFirstComplete>(builder.EndTable());
	}

	public ICheckSpringFestivalGuessJokerFirstCompleteT UnPack()
	{
		ICheckSpringFestivalGuessJokerFirstCompleteT checkSpringFestivalGuessJokerFirstCompleteT = new ICheckSpringFestivalGuessJokerFirstCompleteT();
		UnPackTo(checkSpringFestivalGuessJokerFirstCompleteT);
		return checkSpringFestivalGuessJokerFirstCompleteT;
	}

	public void UnPackTo(ICheckSpringFestivalGuessJokerFirstCompleteT _o)
	{
		_o.Type = Type;
		_o.LevelId = LevelId;
	}

	public static Offset<ICheckSpringFestivalGuessJokerFirstComplete> Pack(FlatBufferBuilder builder, ICheckSpringFestivalGuessJokerFirstCompleteT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSpringFestivalGuessJokerFirstComplete(builder, _o.Type, _o.LevelId);
	}
}
