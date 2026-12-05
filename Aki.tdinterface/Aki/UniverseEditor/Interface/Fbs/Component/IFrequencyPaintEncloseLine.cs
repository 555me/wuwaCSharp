using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintEncloseLine : IFlatbufferObject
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

	public static IFrequencyPaintEncloseLine GetRootAsIFrequencyPaintEncloseLine(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintEncloseLine(_bb, default);
	}

	public static IFrequencyPaintEncloseLine GetRootAsIFrequencyPaintEncloseLine(ByteBuffer _bb, IFrequencyPaintEncloseLine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintEncloseLine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFrequencyPaintEncloseLine> CreateIFrequencyPaintEncloseLine(FlatBufferBuilder builder, EFrequencyPaintLineType Type = EFrequencyPaintLineType.Straight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFrequencyPaintEncloseLine(builder);
	}

	public static void StartIFrequencyPaintEncloseLine(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFrequencyPaintLineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFrequencyPaintEncloseLine> EndIFrequencyPaintEncloseLine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyPaintEncloseLine>(builder.EndTable());
	}

	public IFrequencyPaintEncloseLineT UnPack()
	{
		IFrequencyPaintEncloseLineT frequencyPaintEncloseLineT = new IFrequencyPaintEncloseLineT();
		UnPackTo(frequencyPaintEncloseLineT);
		return frequencyPaintEncloseLineT;
	}

	public void UnPackTo(IFrequencyPaintEncloseLineT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFrequencyPaintEncloseLine> Pack(FlatBufferBuilder builder, IFrequencyPaintEncloseLineT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFrequencyPaintEncloseLine(builder, _o.Type);
	}
}
