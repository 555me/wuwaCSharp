using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetJigsawItemType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetJigsawItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetJigsawItemType.MoveJigsawItem;
			}
			return (ESetJigsawItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetJigsawItemType GetRootAsISetJigsawItemType(ByteBuffer _bb)
	{
		return GetRootAsISetJigsawItemType(_bb, default);
	}

	public static ISetJigsawItemType GetRootAsISetJigsawItemType(ByteBuffer _bb, ISetJigsawItemType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetJigsawItemType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetJigsawItemType> CreateISetJigsawItemType(FlatBufferBuilder builder, ESetJigsawItemType Type = ESetJigsawItemType.MoveJigsawItem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetJigsawItemType(builder);
	}

	public static void StartISetJigsawItemType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESetJigsawItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetJigsawItemType> EndISetJigsawItemType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetJigsawItemType>(builder.EndTable());
	}

	public ISetJigsawItemTypeT UnPack()
	{
		ISetJigsawItemTypeT setJigsawItemTypeT = new ISetJigsawItemTypeT();
		UnPackTo(setJigsawItemTypeT);
		return setJigsawItemTypeT;
	}

	public void UnPackTo(ISetJigsawItemTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetJigsawItemType> Pack(FlatBufferBuilder builder, ISetJigsawItemTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetJigsawItemType(builder, _o.Type);
	}
}
