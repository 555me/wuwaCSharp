using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVarRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarRefSource Source
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarRefSource.Constant;
			}
			return (EVarRefSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVarRef GetRootAsIVarRef(ByteBuffer _bb)
	{
		return GetRootAsIVarRef(_bb, default);
	}

	public static IVarRef GetRootAsIVarRef(ByteBuffer _bb, IVarRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVarRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVarRef> CreateIVarRef(FlatBufferBuilder builder, EVar Type = EVar.Boolean, EVarRefSource Source = EVarRefSource.Constant)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSource(builder, Source);
		AddType(builder, Type);
		return EndIVarRef(builder);
	}

	public static void StartIVarRef(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSource(FlatBufferBuilder builder, EVarRefSource source)
	{
		builder.AddByte(1, (byte)source, (byte)0);
	}

	public static Offset<IVarRef> EndIVarRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVarRef>(builder.EndTable());
	}

	public IVarRefT UnPack()
	{
		IVarRefT varRefT = new IVarRefT();
		UnPackTo(varRefT);
		return varRefT;
	}

	public void UnPackTo(IVarRefT _o)
	{
		_o.Type = Type;
		_o.Source = Source;
	}

	public static Offset<IVarRef> Pack(FlatBufferBuilder builder, IVarRefT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVarRef(builder, _o.Type, _o.Source);
	}
}
