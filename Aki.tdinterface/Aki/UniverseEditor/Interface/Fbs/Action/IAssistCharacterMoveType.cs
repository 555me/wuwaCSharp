using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterMoveType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAssistCharacterMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAssistCharacterMoveType.Navigation;
			}
			return (EAssistCharacterMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAssistCharacterMoveType GetRootAsIAssistCharacterMoveType(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterMoveType(_bb, default);
	}

	public static IAssistCharacterMoveType GetRootAsIAssistCharacterMoveType(ByteBuffer _bb, IAssistCharacterMoveType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterMoveType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAssistCharacterMoveType> CreateIAssistCharacterMoveType(FlatBufferBuilder builder, EAssistCharacterMoveType Type = EAssistCharacterMoveType.Navigation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAssistCharacterMoveType(builder);
	}

	public static void StartIAssistCharacterMoveType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAssistCharacterMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAssistCharacterMoveType> EndIAssistCharacterMoveType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterMoveType>(builder.EndTable());
	}

	public IAssistCharacterMoveTypeT UnPack()
	{
		IAssistCharacterMoveTypeT assistCharacterMoveTypeT = new IAssistCharacterMoveTypeT();
		UnPackTo(assistCharacterMoveTypeT);
		return assistCharacterMoveTypeT;
	}

	public void UnPackTo(IAssistCharacterMoveTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAssistCharacterMoveType> Pack(FlatBufferBuilder builder, IAssistCharacterMoveTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAssistCharacterMoveType(builder, _o.Type);
	}
}
