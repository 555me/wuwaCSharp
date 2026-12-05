using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IWuWaGoGame : IFlatbufferObject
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

	public int LevelCenterId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoGame GetRootAsIWuWaGoGame(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoGame(_bb, default);
	}

	public static IWuWaGoGame GetRootAsIWuWaGoGame(ByteBuffer _bb, IWuWaGoGame obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoGame __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoGame> CreateIWuWaGoGame(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int LevelCenterId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelCenterId(builder, LevelCenterId);
		AddType(builder, Type);
		return EndIWuWaGoGame(builder);
	}

	public static void StartIWuWaGoGame(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelCenterId(FlatBufferBuilder builder, int levelCenterId)
	{
		builder.AddInt(1, levelCenterId, 0);
	}

	public static Offset<IWuWaGoGame> EndIWuWaGoGame(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoGame>(builder.EndTable());
	}

	public IWuWaGoGameT UnPack()
	{
		IWuWaGoGameT wuWaGoGameT = new IWuWaGoGameT();
		UnPackTo(wuWaGoGameT);
		return wuWaGoGameT;
	}

	public void UnPackTo(IWuWaGoGameT _o)
	{
		_o.Type = Type;
		_o.LevelCenterId = LevelCenterId;
	}

	public static Offset<IWuWaGoGame> Pack(FlatBufferBuilder builder, IWuWaGoGameT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWuWaGoGame(builder, _o.Type, _o.LevelCenterId);
	}
}
