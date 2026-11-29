using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalRangeTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalRangeType.BaseShape;
			}
			return (EElementalRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IElementalRangeTypeBase GetRootAsIElementalRangeTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIElementalRangeTypeBase(_bb, default);
	}

	public static IElementalRangeTypeBase GetRootAsIElementalRangeTypeBase(ByteBuffer _bb, IElementalRangeTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalRangeTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IElementalRangeTypeBase> CreateIElementalRangeTypeBase(FlatBufferBuilder builder, EElementalRangeType Type = EElementalRangeType.BaseShape)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIElementalRangeTypeBase(builder);
	}

	public static void StartIElementalRangeTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IElementalRangeTypeBase> EndIElementalRangeTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalRangeTypeBase>(builder.EndTable());
	}

	public IElementalRangeTypeBaseT UnPack()
	{
		IElementalRangeTypeBaseT elementalRangeTypeBaseT = new IElementalRangeTypeBaseT();
		UnPackTo(elementalRangeTypeBaseT);
		return elementalRangeTypeBaseT;
	}

	public void UnPackTo(IElementalRangeTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IElementalRangeTypeBase> Pack(FlatBufferBuilder builder, IElementalRangeTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIElementalRangeTypeBase(builder, _o.Type);
	}
}
