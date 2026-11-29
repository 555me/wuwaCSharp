using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGameplayDataPersistence : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDataPersistenceGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDataPersistenceGameplayType.TetrisBoardGame;
			}
			return (EDataPersistenceGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGameplayDataPersistence GetRootAsIGameplayDataPersistence(ByteBuffer _bb)
	{
		return GetRootAsIGameplayDataPersistence(_bb, default);
	}

	public static IGameplayDataPersistence GetRootAsIGameplayDataPersistence(ByteBuffer _bb, IGameplayDataPersistence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameplayDataPersistence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGameplayDataPersistence> CreateIGameplayDataPersistence(FlatBufferBuilder builder, EDataPersistenceGameplayType Type = EDataPersistenceGameplayType.TetrisBoardGame)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGameplayDataPersistence(builder);
	}

	public static void StartIGameplayDataPersistence(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDataPersistenceGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGameplayDataPersistence> EndIGameplayDataPersistence(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameplayDataPersistence>(builder.EndTable());
	}

	public IGameplayDataPersistenceT UnPack()
	{
		IGameplayDataPersistenceT gameplayDataPersistenceT = new IGameplayDataPersistenceT();
		UnPackTo(gameplayDataPersistenceT);
		return gameplayDataPersistenceT;
	}

	public void UnPackTo(IGameplayDataPersistenceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGameplayDataPersistence> Pack(FlatBufferBuilder builder, IGameplayDataPersistenceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGameplayDataPersistence(builder, _o.Type);
	}
}
