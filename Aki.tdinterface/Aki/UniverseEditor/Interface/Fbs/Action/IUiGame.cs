using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUiGame : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUiGame GetRootAsIUiGame(ByteBuffer _bb)
	{
		return GetRootAsIUiGame(_bb, default);
	}

	public static IUiGame GetRootAsIUiGame(ByteBuffer _bb, IUiGame obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUiGame __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUiGame> CreateIUiGame(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIUiGame(builder);
	}

	public static void StartIUiGame(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IUiGame> EndIUiGame(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUiGame>(builder.EndTable());
	}

	public IUiGameT UnPack()
	{
		IUiGameT uiGameT = new IUiGameT();
		UnPackTo(uiGameT);
		return uiGameT;
	}

	public void UnPackTo(IUiGameT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IUiGame> Pack(FlatBufferBuilder builder, IUiGameT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUiGame(builder, _o.Type);
	}
}
