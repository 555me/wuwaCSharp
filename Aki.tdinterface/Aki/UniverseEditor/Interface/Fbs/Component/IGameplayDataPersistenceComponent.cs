using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGameplayDataPersistenceComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IGameplayDataPersistenceTetrisBoardGame? DataPersistenceGameplay
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGameplayDataPersistenceTetrisBoardGame).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGameplayDataPersistenceComponent GetRootAsIGameplayDataPersistenceComponent(ByteBuffer _bb)
	{
		return GetRootAsIGameplayDataPersistenceComponent(_bb, default);
	}

	public static IGameplayDataPersistenceComponent GetRootAsIGameplayDataPersistenceComponent(ByteBuffer _bb, IGameplayDataPersistenceComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameplayDataPersistenceComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGameplayDataPersistenceComponent> CreateIGameplayDataPersistenceComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IGameplayDataPersistenceTetrisBoardGame> DataPersistenceGameplayOffset = default(Offset<IGameplayDataPersistenceTetrisBoardGame>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDataPersistenceGameplay(builder, DataPersistenceGameplayOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIGameplayDataPersistenceComponent(builder);
	}

	public static void StartIGameplayDataPersistenceComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDataPersistenceGameplay(FlatBufferBuilder builder, Offset<IGameplayDataPersistenceTetrisBoardGame> dataPersistenceGameplayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dataPersistenceGameplayOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IGameplayDataPersistenceComponent> EndIGameplayDataPersistenceComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameplayDataPersistenceComponent>(builder.EndTable());
	}

	public IGameplayDataPersistenceComponentT UnPack()
	{
		IGameplayDataPersistenceComponentT gameplayDataPersistenceComponentT = new IGameplayDataPersistenceComponentT();
		UnPackTo(gameplayDataPersistenceComponentT);
		return gameplayDataPersistenceComponentT;
	}

	public void UnPackTo(IGameplayDataPersistenceComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DataPersistenceGameplay = (DataPersistenceGameplay.HasValue ? DataPersistenceGameplay.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IGameplayDataPersistenceComponent> Pack(FlatBufferBuilder builder, IGameplayDataPersistenceComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGameplayDataPersistenceTetrisBoardGame> dataPersistenceGameplayOffset = ((_o.DataPersistenceGameplay == null) ? default(Offset<IGameplayDataPersistenceTetrisBoardGame>) : IGameplayDataPersistenceTetrisBoardGame.Pack(builder, _o.DataPersistenceGameplay));
		return CreateIGameplayDataPersistenceComponent(builder, _o.Disabled, dataPersistenceGameplayOffset, _o.NullMask);
	}
}
