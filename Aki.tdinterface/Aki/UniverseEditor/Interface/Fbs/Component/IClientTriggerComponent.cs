using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IClientTriggerComponent : IFlatbufferObject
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

	public ITriggerMatchConfig? TriggerMatch
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITriggerMatchConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITriggeredConfig? OnTriggerEnter
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITriggeredConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITriggeredConfig? OnTriggerExit
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITriggeredConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IClientTriggerComponent GetRootAsIClientTriggerComponent(ByteBuffer _bb)
	{
		return GetRootAsIClientTriggerComponent(_bb, default);
	}

	public static IClientTriggerComponent GetRootAsIClientTriggerComponent(ByteBuffer _bb, IClientTriggerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientTriggerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientTriggerComponent> CreateIClientTriggerComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ITriggerMatchConfig> TriggerMatchOffset = default(Offset<ITriggerMatchConfig>), Offset<ITriggeredConfig> OnTriggerEnterOffset = default(Offset<ITriggeredConfig>), Offset<ITriggeredConfig> OnTriggerExitOffset = default(Offset<ITriggeredConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOnTriggerExit(builder, OnTriggerExitOffset);
		AddOnTriggerEnter(builder, OnTriggerEnterOffset);
		AddTriggerMatch(builder, TriggerMatchOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIClientTriggerComponent(builder);
	}

	public static void StartIClientTriggerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTriggerMatch(FlatBufferBuilder builder, Offset<ITriggerMatchConfig> triggerMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, triggerMatchOffset.Value, 0);
	}

	public static void AddOnTriggerEnter(FlatBufferBuilder builder, Offset<ITriggeredConfig> onTriggerEnterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, onTriggerEnterOffset.Value, 0);
	}

	public static void AddOnTriggerExit(FlatBufferBuilder builder, Offset<ITriggeredConfig> onTriggerExitOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, onTriggerExitOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IClientTriggerComponent> EndIClientTriggerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientTriggerComponent>(builder.EndTable());
	}

	public IClientTriggerComponentT UnPack()
	{
		IClientTriggerComponentT clientTriggerComponentT = new IClientTriggerComponentT();
		UnPackTo(clientTriggerComponentT);
		return clientTriggerComponentT;
	}

	public void UnPackTo(IClientTriggerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.TriggerMatch = (TriggerMatch.HasValue ? TriggerMatch.Value.UnPack() : null);
		_o.OnTriggerEnter = (OnTriggerEnter.HasValue ? OnTriggerEnter.Value.UnPack() : null);
		_o.OnTriggerExit = (OnTriggerExit.HasValue ? OnTriggerExit.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IClientTriggerComponent> Pack(FlatBufferBuilder builder, IClientTriggerComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITriggerMatchConfig> triggerMatchOffset = ((_o.TriggerMatch == null) ? default(Offset<ITriggerMatchConfig>) : ITriggerMatchConfig.Pack(builder, _o.TriggerMatch));
		Offset<ITriggeredConfig> onTriggerEnterOffset = ((_o.OnTriggerEnter == null) ? default(Offset<ITriggeredConfig>) : ITriggeredConfig.Pack(builder, _o.OnTriggerEnter));
		Offset<ITriggeredConfig> onTriggerExitOffset = ((_o.OnTriggerExit == null) ? default(Offset<ITriggeredConfig>) : ITriggeredConfig.Pack(builder, _o.OnTriggerExit));
		return CreateIClientTriggerComponent(builder, _o.Disabled, triggerMatchOffset, onTriggerEnterOffset, onTriggerExitOffset, _o.NullMask);
	}
}
