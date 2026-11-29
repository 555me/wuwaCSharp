using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFastReturnPosBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFastReturnPosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFastReturnPosType.EntityPos;
			}
			return (EFastReturnPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFastReturnPosBase GetRootAsIFastReturnPosBase(ByteBuffer _bb)
	{
		return GetRootAsIFastReturnPosBase(_bb, default);
	}

	public static IFastReturnPosBase GetRootAsIFastReturnPosBase(ByteBuffer _bb, IFastReturnPosBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFastReturnPosBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFastReturnPosBase> CreateIFastReturnPosBase(FlatBufferBuilder builder, EFastReturnPosType Type = EFastReturnPosType.EntityPos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFastReturnPosBase(builder);
	}

	public static void StartIFastReturnPosBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFastReturnPosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFastReturnPosBase> EndIFastReturnPosBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFastReturnPosBase>(builder.EndTable());
	}

	public IFastReturnPosBaseT UnPack()
	{
		IFastReturnPosBaseT fastReturnPosBaseT = new IFastReturnPosBaseT();
		UnPackTo(fastReturnPosBaseT);
		return fastReturnPosBaseT;
	}

	public void UnPackTo(IFastReturnPosBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFastReturnPosBase> Pack(FlatBufferBuilder builder, IFastReturnPosBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFastReturnPosBase(builder, _o.Type);
	}
}
