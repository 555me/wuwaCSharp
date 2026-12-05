using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectGraphicsConfig_Canvas : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Width
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Height
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFrequencyDetectGraphicsConfig_Canvas GetRootAsIFrequencyDetectGraphicsConfig_Canvas(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectGraphicsConfig_Canvas(_bb, default);
	}

	public static IFrequencyDetectGraphicsConfig_Canvas GetRootAsIFrequencyDetectGraphicsConfig_Canvas(ByteBuffer _bb, IFrequencyDetectGraphicsConfig_Canvas obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectGraphicsConfig_Canvas __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFrequencyDetectGraphicsConfig_Canvas> CreateIFrequencyDetectGraphicsConfig_Canvas(FlatBufferBuilder builder, float Width = 0f, float Height = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHeight(builder, Height);
		AddWidth(builder, Width);
		return EndIFrequencyDetectGraphicsConfig_Canvas(builder);
	}

	public static void StartIFrequencyDetectGraphicsConfig_Canvas(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWidth(FlatBufferBuilder builder, float width)
	{
		builder.AddFloat(0, width, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(1, height, 0.0);
	}

	public static Offset<IFrequencyDetectGraphicsConfig_Canvas> EndIFrequencyDetectGraphicsConfig_Canvas(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyDetectGraphicsConfig_Canvas>(builder.EndTable());
	}

	public IFrequencyDetectGraphicsConfig_CanvasT UnPack()
	{
		IFrequencyDetectGraphicsConfig_CanvasT frequencyDetectGraphicsConfig_CanvasT = new IFrequencyDetectGraphicsConfig_CanvasT();
		UnPackTo(frequencyDetectGraphicsConfig_CanvasT);
		return frequencyDetectGraphicsConfig_CanvasT;
	}

	public void UnPackTo(IFrequencyDetectGraphicsConfig_CanvasT _o)
	{
		_o.Width = Width;
		_o.Height = Height;
	}

	public static Offset<IFrequencyDetectGraphicsConfig_Canvas> Pack(FlatBufferBuilder builder, IFrequencyDetectGraphicsConfig_CanvasT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFrequencyDetectGraphicsConfig_Canvas(builder, _o.Width, _o.Height);
	}
}
