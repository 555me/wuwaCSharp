using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintLineBase : IFlatbufferObject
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

	public static IFrequencyPaintLineBase GetRootAsIFrequencyPaintLineBase(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintLineBase(_bb, default);
	}

	public static IFrequencyPaintLineBase GetRootAsIFrequencyPaintLineBase(ByteBuffer _bb, IFrequencyPaintLineBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintLineBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFrequencyPaintLineBase> CreateIFrequencyPaintLineBase(FlatBufferBuilder builder, EFrequencyPaintLineType Type = EFrequencyPaintLineType.Straight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFrequencyPaintLineBase(builder);
	}

	public static void StartIFrequencyPaintLineBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFrequencyPaintLineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFrequencyPaintLineBase> EndIFrequencyPaintLineBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyPaintLineBase>(builder.EndTable());
	}

	public IFrequencyPaintLineBaseT UnPack()
	{
		IFrequencyPaintLineBaseT frequencyPaintLineBaseT = new IFrequencyPaintLineBaseT();
		UnPackTo(frequencyPaintLineBaseT);
		return frequencyPaintLineBaseT;
	}

	public void UnPackTo(IFrequencyPaintLineBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFrequencyPaintLineBase> Pack(FlatBufferBuilder builder, IFrequencyPaintLineBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFrequencyPaintLineBase(builder, _o.Type);
	}
}
