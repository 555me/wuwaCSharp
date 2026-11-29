using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcSource Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcSource.Template;
			}
			return (EPasserbyNpcSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcSource GetRootAsIPasserbyNpcSource(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcSource(_bb, default);
	}

	public static IPasserbyNpcSource GetRootAsIPasserbyNpcSource(ByteBuffer _bb, IPasserbyNpcSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcSource> CreateIPasserbyNpcSource(FlatBufferBuilder builder, EPasserbyNpcSource Type = EPasserbyNpcSource.Template)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPasserbyNpcSource(builder);
	}

	public static void StartIPasserbyNpcSource(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcSource type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPasserbyNpcSource> EndIPasserbyNpcSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcSource>(builder.EndTable());
	}

	public IPasserbyNpcSourceT UnPack()
	{
		IPasserbyNpcSourceT passerbyNpcSourceT = new IPasserbyNpcSourceT();
		UnPackTo(passerbyNpcSourceT);
		return passerbyNpcSourceT;
	}

	public void UnPackTo(IPasserbyNpcSourceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPasserbyNpcSource> Pack(FlatBufferBuilder builder, IPasserbyNpcSourceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcSource(builder, _o.Type);
	}
}
