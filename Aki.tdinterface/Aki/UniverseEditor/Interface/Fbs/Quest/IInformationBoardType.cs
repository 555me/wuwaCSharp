using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IInformationBoardType : IFlatbufferObject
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

	public static IInformationBoardType GetRootAsIInformationBoardType(ByteBuffer _bb)
	{
		return GetRootAsIInformationBoardType(_bb, default);
	}

	public static IInformationBoardType GetRootAsIInformationBoardType(ByteBuffer _bb, IInformationBoardType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInformationBoardType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInformationBoardType> CreateIInformationBoardType(FlatBufferBuilder builder, EInformationBoardType Type = EInformationBoardType.DangoAbyss)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInformationBoardType(builder);
	}

	public static void StartIInformationBoardType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInformationBoardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInformationBoardType> EndIInformationBoardType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInformationBoardType>(builder.EndTable());
	}

	public IInformationBoardTypeT UnPack()
	{
		IInformationBoardTypeT informationBoardTypeT = new IInformationBoardTypeT();
		UnPackTo(informationBoardTypeT);
		return informationBoardTypeT;
	}

	public void UnPackTo(IInformationBoardTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInformationBoardType> Pack(FlatBufferBuilder builder, IInformationBoardTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInformationBoardType(builder, _o.Type);
	}
}
