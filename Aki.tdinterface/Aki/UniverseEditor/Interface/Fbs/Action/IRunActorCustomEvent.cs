using System;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRunActorCustomEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IActorRef? ActorRef
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRunActorCustomEvent GetRootAsIRunActorCustomEvent(ByteBuffer _bb)
	{
		return GetRootAsIRunActorCustomEvent(_bb, default);
	}

	public static IRunActorCustomEvent GetRootAsIRunActorCustomEvent(ByteBuffer _bb, IRunActorCustomEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunActorCustomEvent __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IRunActorCustomEvent> CreateIRunActorCustomEvent(FlatBufferBuilder builder, Offset<IActorRef> ActorRefOffset = default(Offset<IActorRef>), StringOffset EventNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEventName(builder, EventNameOffset);
		AddActorRef(builder, ActorRefOffset);
		return EndIRunActorCustomEvent(builder);
	}

	public static void StartIRunActorCustomEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddActorRef(FlatBufferBuilder builder, Offset<IActorRef> actorRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actorRefOffset.Value, 0);
	}

	public static void AddEventName(FlatBufferBuilder builder, StringOffset eventNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventNameOffset.Value, 0);
	}

	public static Offset<IRunActorCustomEvent> EndIRunActorCustomEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunActorCustomEvent>(builder.EndTable());
	}

	public IRunActorCustomEventT UnPack()
	{
		IRunActorCustomEventT runActorCustomEventT = new IRunActorCustomEventT();
		UnPackTo(runActorCustomEventT);
		return runActorCustomEventT;
	}

	public void UnPackTo(IRunActorCustomEventT _o)
	{
		_o.ActorRef = (ActorRef.HasValue ? ActorRef.Value.UnPack() : null);
		_o.EventName = EventName;
	}

	public static Offset<IRunActorCustomEvent> Pack(FlatBufferBuilder builder, IRunActorCustomEventT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorRef> actorRefOffset = ((_o.ActorRef == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.ActorRef));
		StringOffset eventNameOffset = ((_o.EventName == null) ? default(StringOffset) : builder.CreateString(_o.EventName));
		return CreateIRunActorCustomEvent(builder, actorRefOffset, eventNameOffset);
	}
}
