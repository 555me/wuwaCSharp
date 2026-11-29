using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintStrokeLine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFrequencyPaintLineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFrequencyPaintLineType.Straight;
			}
			return (EFrequencyPaintLineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFrequencyPaintStrokeLine GetRootAsIFrequencyPaintStrokeLine(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintStrokeLine(_bb, default);
	}

	public static IFrequencyPaintStrokeLine GetRootAsIFrequencyPaintStrokeLine(ByteBuffer _bb, IFrequencyPaintStrokeLine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintStrokeLine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFrequencyPaintStrokeLine> CreateIFrequencyPaintStrokeLine(FlatBufferBuilder builder, EFrequencyPaintLineType Type = EFrequencyPaintLineType.Straight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFrequencyPaintStrokeLine(builder);
	}

	public static void StartIFrequencyPaintStrokeLine(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFrequencyPaintLineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFrequencyPaintStrokeLine> EndIFrequencyPaintStrokeLine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyPaintStrokeLine>(builder.EndTable());
	}

	public IFrequencyPaintStrokeLineT UnPack()
	{
		IFrequencyPaintStrokeLineT frequencyPaintStrokeLineT = new IFrequencyPaintStrokeLineT();
		UnPackTo(frequencyPaintStrokeLineT);
		return frequencyPaintStrokeLineT;
	}

	public void UnPackTo(IFrequencyPaintStrokeLineT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFrequencyPaintStrokeLine> Pack(FlatBufferBuilder builder, IFrequencyPaintStrokeLineT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFrequencyPaintStrokeLine(builder, _o.Type);
	}
}
