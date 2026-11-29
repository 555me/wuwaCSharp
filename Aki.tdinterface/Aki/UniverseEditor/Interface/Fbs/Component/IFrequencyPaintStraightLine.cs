using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintStraightLine : IFlatbufferObject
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

	public static IFrequencyPaintStraightLine GetRootAsIFrequencyPaintStraightLine(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintStraightLine(_bb, default);
	}

	public static IFrequencyPaintStraightLine GetRootAsIFrequencyPaintStraightLine(ByteBuffer _bb, IFrequencyPaintStraightLine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintStraightLine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFrequencyPaintStraightLine> CreateIFrequencyPaintStraightLine(FlatBufferBuilder builder, EFrequencyPaintLineType Type = EFrequencyPaintLineType.Straight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFrequencyPaintStraightLine(builder);
	}

	public static void StartIFrequencyPaintStraightLine(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFrequencyPaintLineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFrequencyPaintStraightLine> EndIFrequencyPaintStraightLine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyPaintStraightLine>(builder.EndTable());
	}

	public IFrequencyPaintStraightLineT UnPack()
	{
		IFrequencyPaintStraightLineT frequencyPaintStraightLineT = new IFrequencyPaintStraightLineT();
		UnPackTo(frequencyPaintStraightLineT);
		return frequencyPaintStraightLineT;
	}

	public void UnPackTo(IFrequencyPaintStraightLineT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFrequencyPaintStraightLine> Pack(FlatBufferBuilder builder, IFrequencyPaintStraightLineT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFrequencyPaintStraightLine(builder, _o.Type);
	}
}
