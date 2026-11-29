using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IInformationBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDangoAbyssInformationBoard? InformationBoard
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDangoAbyssInformationBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInformationBoardConfig GetRootAsIInformationBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsIInformationBoardConfig(_bb, default);
	}

	public static IInformationBoardConfig GetRootAsIInformationBoardConfig(ByteBuffer _bb, IInformationBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInformationBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInformationBoardConfig> CreateIInformationBoardConfig(FlatBufferBuilder builder, Offset<IDangoAbyssInformationBoard> InformationBoardOffset = default(Offset<IDangoAbyssInformationBoard>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddInformationBoard(builder, InformationBoardOffset);
		return EndIInformationBoardConfig(builder);
	}

	public static void StartIInformationBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddInformationBoard(FlatBufferBuilder builder, Offset<IDangoAbyssInformationBoard> informationBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, informationBoardOffset.Value, 0);
	}

	public static Offset<IInformationBoardConfig> EndIInformationBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInformationBoardConfig>(builder.EndTable());
	}

	public IInformationBoardConfigT UnPack()
	{
		IInformationBoardConfigT informationBoardConfigT = new IInformationBoardConfigT();
		UnPackTo(informationBoardConfigT);
		return informationBoardConfigT;
	}

	public void UnPackTo(IInformationBoardConfigT _o)
	{
		_o.InformationBoard = (InformationBoard.HasValue ? InformationBoard.Value.UnPack() : null);
	}

	public static Offset<IInformationBoardConfig> Pack(FlatBufferBuilder builder, IInformationBoardConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDangoAbyssInformationBoard> informationBoardOffset = ((_o.InformationBoard == null) ? default(Offset<IDangoAbyssInformationBoard>) : IDangoAbyssInformationBoard.Pack(builder, _o.InformationBoard));
		return CreateIInformationBoardConfig(builder, informationBoardOffset);
	}
}
