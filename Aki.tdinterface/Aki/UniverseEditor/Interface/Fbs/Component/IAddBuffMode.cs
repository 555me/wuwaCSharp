using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAddBuffMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBuffProducerMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBuffProducerMode.Immediate;
			}
			return (EBuffProducerMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAddBuffMode GetRootAsIAddBuffMode(ByteBuffer _bb)
	{
		return GetRootAsIAddBuffMode(_bb, default);
	}

	public static IAddBuffMode GetRootAsIAddBuffMode(ByteBuffer _bb, IAddBuffMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddBuffMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAddBuffMode> CreateIAddBuffMode(FlatBufferBuilder builder, EBuffProducerMode Type = EBuffProducerMode.Immediate)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAddBuffMode(builder);
	}

	public static void StartIAddBuffMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBuffProducerMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAddBuffMode> EndIAddBuffMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddBuffMode>(builder.EndTable());
	}

	public IAddBuffModeT UnPack()
	{
		IAddBuffModeT addBuffModeT = new IAddBuffModeT();
		UnPackTo(addBuffModeT);
		return addBuffModeT;
	}

	public void UnPackTo(IAddBuffModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAddBuffMode> Pack(FlatBufferBuilder builder, IAddBuffModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAddBuffMode(builder, _o.Type);
	}
}
