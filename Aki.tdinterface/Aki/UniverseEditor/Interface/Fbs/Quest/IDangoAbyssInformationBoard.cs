using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDangoAbyssInformationBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInformationBoardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInformationBoardType.DangoAbyss;
			}
			return (EInformationBoardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDangoAbyssInformationBoard GetRootAsIDangoAbyssInformationBoard(ByteBuffer _bb)
	{
		return GetRootAsIDangoAbyssInformationBoard(_bb, default);
	}

	public static IDangoAbyssInformationBoard GetRootAsIDangoAbyssInformationBoard(ByteBuffer _bb, IDangoAbyssInformationBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoAbyssInformationBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDangoAbyssInformationBoard> CreateIDangoAbyssInformationBoard(FlatBufferBuilder builder, EInformationBoardType Type = EInformationBoardType.DangoAbyss)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDangoAbyssInformationBoard(builder);
	}

	public static void StartIDangoAbyssInformationBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInformationBoardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDangoAbyssInformationBoard> EndIDangoAbyssInformationBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoAbyssInformationBoard>(builder.EndTable());
	}

	public IDangoAbyssInformationBoardT UnPack()
	{
		IDangoAbyssInformationBoardT dangoAbyssInformationBoardT = new IDangoAbyssInformationBoardT();
		UnPackTo(dangoAbyssInformationBoardT);
		return dangoAbyssInformationBoardT;
	}

	public void UnPackTo(IDangoAbyssInformationBoardT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDangoAbyssInformationBoard> Pack(FlatBufferBuilder builder, IDangoAbyssInformationBoardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDangoAbyssInformationBoard(builder, _o.Type);
	}
}
