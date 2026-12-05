using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckClientEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EventName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ISelfClientEvent? ListenerTarget
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISelfClientEvent).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckClientEvent GetRootAsICheckClientEvent(ByteBuffer _bb)
	{
		return GetRootAsICheckClientEvent(_bb, default);
	}

	public static ICheckClientEvent GetRootAsICheckClientEvent(ByteBuffer _bb, ICheckClientEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckClientEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEventNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEventNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICheckClientEvent> CreateICheckClientEvent(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, StringOffset EventNameOffset = default(StringOffset), Offset<ISelfClientEvent> ListenerTargetOffset = default(Offset<ISelfClientEvent>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddListenerTarget(builder, ListenerTargetOffset);
		AddEventName(builder, EventNameOffset);
		AddType(builder, Type);
		return EndICheckClientEvent(builder);
	}

	public static void StartICheckClientEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventName(FlatBufferBuilder builder, StringOffset eventNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventNameOffset.Value, 0);
	}

	public static void AddListenerTarget(FlatBufferBuilder builder, Offset<ISelfClientEvent> listenerTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, listenerTargetOffset.Value, 0);
	}

	public static Offset<ICheckClientEvent> EndICheckClientEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckClientEvent>(builder.EndTable());
	}

	public ICheckClientEventT UnPack()
	{
		ICheckClientEventT checkClientEventT = new ICheckClientEventT();
		UnPackTo(checkClientEventT);
		return checkClientEventT;
	}

	public void UnPackTo(ICheckClientEventT _o)
	{
		_o.Type = Type;
		_o.EventName = EventName;
		_o.ListenerTarget = (ListenerTarget.HasValue ? ListenerTarget.Value.UnPack() : null);
	}

	public static Offset<ICheckClientEvent> Pack(FlatBufferBuilder builder, ICheckClientEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset eventNameOffset = ((_o.EventName == null) ? default(StringOffset) : builder.CreateString(_o.EventName));
		Offset<ISelfClientEvent> listenerTargetOffset = ((_o.ListenerTarget == null) ? default(Offset<ISelfClientEvent>) : ISelfClientEvent.Pack(builder, _o.ListenerTarget));
		return CreateICheckClientEvent(builder, _o.Type, eventNameOffset, listenerTargetOffset);
	}
}
