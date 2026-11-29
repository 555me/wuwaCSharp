using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelDate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Month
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

	public int Day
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

	public static IVisualNovelDate GetRootAsIVisualNovelDate(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelDate(_bb, default);
	}

	public static IVisualNovelDate GetRootAsIVisualNovelDate(ByteBuffer _bb, IVisualNovelDate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelDate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelDate> CreateIVisualNovelDate(FlatBufferBuilder builder, int Month = 0, int Day = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDay(builder, Day);
		AddMonth(builder, Month);
		return EndIVisualNovelDate(builder);
	}

	public static void StartIVisualNovelDate(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMonth(FlatBufferBuilder builder, int month)
	{
		builder.AddInt(0, month, 0);
	}

	public static void AddDay(FlatBufferBuilder builder, int day)
	{
		builder.AddInt(1, day, 0);
	}

	public static Offset<IVisualNovelDate> EndIVisualNovelDate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelDate>(builder.EndTable());
	}

	public IVisualNovelDateT UnPack()
	{
		IVisualNovelDateT visualNovelDateT = new IVisualNovelDateT();
		UnPackTo(visualNovelDateT);
		return visualNovelDateT;
	}

	public void UnPackTo(IVisualNovelDateT _o)
	{
		_o.Month = Month;
		_o.Day = Day;
	}

	public static Offset<IVisualNovelDate> Pack(FlatBufferBuilder builder, IVisualNovelDateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelDate(builder, _o.Month, _o.Day);
	}
}
