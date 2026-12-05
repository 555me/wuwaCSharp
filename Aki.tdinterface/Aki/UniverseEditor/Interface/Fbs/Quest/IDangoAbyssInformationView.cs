using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDangoAbyssInformationView : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInformationViewType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInformationViewType.LevelPlay;
			}
			return (EInformationViewType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDangoAbyssInformationView GetRootAsIDangoAbyssInformationView(ByteBuffer _bb)
	{
		return GetRootAsIDangoAbyssInformationView(_bb, default);
	}

	public static IDangoAbyssInformationView GetRootAsIDangoAbyssInformationView(ByteBuffer _bb, IDangoAbyssInformationView obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoAbyssInformationView __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDangoAbyssInformationView> CreateIDangoAbyssInformationView(FlatBufferBuilder builder, EInformationViewType Type = EInformationViewType.LevelPlay)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDangoAbyssInformationView(builder);
	}

	public static void StartIDangoAbyssInformationView(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInformationViewType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDangoAbyssInformationView> EndIDangoAbyssInformationView(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoAbyssInformationView>(builder.EndTable());
	}

	public IDangoAbyssInformationViewT UnPack()
	{
		IDangoAbyssInformationViewT dangoAbyssInformationViewT = new IDangoAbyssInformationViewT();
		UnPackTo(dangoAbyssInformationViewT);
		return dangoAbyssInformationViewT;
	}

	public void UnPackTo(IDangoAbyssInformationViewT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDangoAbyssInformationView> Pack(FlatBufferBuilder builder, IDangoAbyssInformationViewT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDangoAbyssInformationView(builder, _o.Type);
	}
}
