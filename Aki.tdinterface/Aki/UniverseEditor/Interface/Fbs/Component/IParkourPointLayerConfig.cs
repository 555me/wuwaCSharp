using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IParkourPointLayerConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Width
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

	public int Length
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

	public static IParkourPointLayerConfig GetRootAsIParkourPointLayerConfig(ByteBuffer _bb)
	{
		return GetRootAsIParkourPointLayerConfig(_bb, default);
	}

	public static IParkourPointLayerConfig GetRootAsIParkourPointLayerConfig(ByteBuffer _bb, IParkourPointLayerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IParkourPointLayerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IParkourPointLayerConfig> CreateIParkourPointLayerConfig(FlatBufferBuilder builder, int Width = 0, int Length = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLength(builder, Length);
		AddWidth(builder, Width);
		return EndIParkourPointLayerConfig(builder);
	}

	public static void StartIParkourPointLayerConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWidth(FlatBufferBuilder builder, int width)
	{
		builder.AddInt(0, width, 0);
	}

	public static void AddLength(FlatBufferBuilder builder, int length)
	{
		builder.AddInt(1, length, 0);
	}

	public static Offset<IParkourPointLayerConfig> EndIParkourPointLayerConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IParkourPointLayerConfig>(builder.EndTable());
	}

	public IParkourPointLayerConfigT UnPack()
	{
		IParkourPointLayerConfigT parkourPointLayerConfigT = new IParkourPointLayerConfigT();
		UnPackTo(parkourPointLayerConfigT);
		return parkourPointLayerConfigT;
	}

	public void UnPackTo(IParkourPointLayerConfigT _o)
	{
		_o.Width = Width;
		_o.Length = Length;
	}

	public static Offset<IParkourPointLayerConfig> Pack(FlatBufferBuilder builder, IParkourPointLayerConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIParkourPointLayerConfig(builder, _o.Width, _o.Length);
	}
}
