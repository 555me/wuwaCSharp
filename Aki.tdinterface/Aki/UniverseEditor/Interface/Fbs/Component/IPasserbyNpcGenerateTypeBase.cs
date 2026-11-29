using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcGenerateTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcGenerateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcGenerateType.RandomStand;
			}
			return (EPasserbyNpcGenerateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcGenerateTypeBase GetRootAsIPasserbyNpcGenerateTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcGenerateTypeBase(_bb, default);
	}

	public static IPasserbyNpcGenerateTypeBase GetRootAsIPasserbyNpcGenerateTypeBase(ByteBuffer _bb, IPasserbyNpcGenerateTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcGenerateTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcGenerateTypeBase> CreateIPasserbyNpcGenerateTypeBase(FlatBufferBuilder builder, EPasserbyNpcGenerateType Type = EPasserbyNpcGenerateType.RandomStand)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPasserbyNpcGenerateTypeBase(builder);
	}

	public static void StartIPasserbyNpcGenerateTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcGenerateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPasserbyNpcGenerateTypeBase> EndIPasserbyNpcGenerateTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcGenerateTypeBase>(builder.EndTable());
	}

	public IPasserbyNpcGenerateTypeBaseT UnPack()
	{
		IPasserbyNpcGenerateTypeBaseT passerbyNpcGenerateTypeBaseT = new IPasserbyNpcGenerateTypeBaseT();
		UnPackTo(passerbyNpcGenerateTypeBaseT);
		return passerbyNpcGenerateTypeBaseT;
	}

	public void UnPackTo(IPasserbyNpcGenerateTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPasserbyNpcGenerateTypeBase> Pack(FlatBufferBuilder builder, IPasserbyNpcGenerateTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcGenerateTypeBase(builder, _o.Type);
	}
}
