using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IZaxisViewRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Up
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

	public int Down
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

	public static IZaxisViewRange GetRootAsIZaxisViewRange(ByteBuffer _bb)
	{
		return GetRootAsIZaxisViewRange(_bb, default);
	}

	public static IZaxisViewRange GetRootAsIZaxisViewRange(ByteBuffer _bb, IZaxisViewRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IZaxisViewRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IZaxisViewRange> CreateIZaxisViewRange(FlatBufferBuilder builder, int Up = 0, int Down = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDown(builder, Down);
		AddUp(builder, Up);
		AddNullMask(builder, NullMask);
		return EndIZaxisViewRange(builder);
	}

	public static void StartIZaxisViewRange(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddUp(FlatBufferBuilder builder, int up)
	{
		builder.AddInt(0, up, 0);
	}

	public static void AddDown(FlatBufferBuilder builder, int down)
	{
		builder.AddInt(1, down, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IZaxisViewRange> EndIZaxisViewRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IZaxisViewRange>(builder.EndTable());
	}

	public IZaxisViewRangeT UnPack()
	{
		IZaxisViewRangeT zaxisViewRangeT = new IZaxisViewRangeT();
		UnPackTo(zaxisViewRangeT);
		return zaxisViewRangeT;
	}

	public void UnPackTo(IZaxisViewRangeT _o)
	{
		_o.Up = Up;
		_o.Down = Down;
		_o.NullMask = NullMask;
	}

	public static Offset<IZaxisViewRange> Pack(FlatBufferBuilder builder, IZaxisViewRangeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIZaxisViewRange(builder, _o.Up, _o.Down, _o.NullMask);
	}
}
