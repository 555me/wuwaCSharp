using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRtSize : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Length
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

	public int Width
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

	public static IRtSize GetRootAsIRtSize(ByteBuffer _bb)
	{
		return GetRootAsIRtSize(_bb, default);
	}

	public static IRtSize GetRootAsIRtSize(ByteBuffer _bb, IRtSize obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRtSize __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRtSize> CreateIRtSize(FlatBufferBuilder builder, int Length = 0, int Width = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWidth(builder, Width);
		AddLength(builder, Length);
		return EndIRtSize(builder);
	}

	public static void StartIRtSize(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLength(FlatBufferBuilder builder, int length)
	{
		builder.AddInt(0, length, 0);
	}

	public static void AddWidth(FlatBufferBuilder builder, int width)
	{
		builder.AddInt(1, width, 0);
	}

	public static Offset<IRtSize> EndIRtSize(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRtSize>(builder.EndTable());
	}

	public IRtSizeT UnPack()
	{
		IRtSizeT rtSizeT = new IRtSizeT();
		UnPackTo(rtSizeT);
		return rtSizeT;
	}

	public void UnPackTo(IRtSizeT _o)
	{
		_o.Length = Length;
		_o.Width = Width;
	}

	public static Offset<IRtSize> Pack(FlatBufferBuilder builder, IRtSizeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRtSize(builder, _o.Length, _o.Width);
	}
}
