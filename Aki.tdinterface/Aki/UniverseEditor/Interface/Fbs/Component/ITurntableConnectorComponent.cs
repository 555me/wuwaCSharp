using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITurntableConnectorComponent : IFlatbufferObject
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

	public ICircuitConnect? Gameplay
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICircuitConnect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ITurntableConnectorComponent GetRootAsITurntableConnectorComponent(ByteBuffer _bb)
	{
		return GetRootAsITurntableConnectorComponent(_bb, default);
	}

	public static ITurntableConnectorComponent GetRootAsITurntableConnectorComponent(ByteBuffer _bb, ITurntableConnectorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableConnectorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITurntableConnectorComponent> CreateITurntableConnectorComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ICircuitConnect> GameplayOffset = default(Offset<ICircuitConnect>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGameplay(builder, GameplayOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndITurntableConnectorComponent(builder);
	}

	public static void StartITurntableConnectorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddGameplay(FlatBufferBuilder builder, Offset<ICircuitConnect> gameplayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gameplayOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITurntableConnectorComponent> EndITurntableConnectorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableConnectorComponent>(builder.EndTable());
	}

	public ITurntableConnectorComponentT UnPack()
	{
		ITurntableConnectorComponentT turntableConnectorComponentT = new ITurntableConnectorComponentT();
		UnPackTo(turntableConnectorComponentT);
		return turntableConnectorComponentT;
	}

	public void UnPackTo(ITurntableConnectorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Gameplay = (Gameplay.HasValue ? Gameplay.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITurntableConnectorComponent> Pack(FlatBufferBuilder builder, ITurntableConnectorComponentT _o)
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
		Offset<ICircuitConnect> gameplayOffset = ((_o.Gameplay == null) ? default(Offset<ICircuitConnect>) : ICircuitConnect.Pack(builder, _o.Gameplay));
		return CreateITurntableConnectorComponent(builder, _o.Disabled, gameplayOffset, _o.NullMask);
	}
}
