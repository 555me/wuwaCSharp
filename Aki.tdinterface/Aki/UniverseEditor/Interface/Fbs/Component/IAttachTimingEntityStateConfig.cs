using System;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAttachTimingEntityStateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IAttachTimingLinkEffect? LinkEffect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IAttachTimingLinkEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Entity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IActorRef? ActorRef
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IAttachTimingEntityStateConfig GetRootAsIAttachTimingEntityStateConfig(ByteBuffer _bb)
	{
		return GetRootAsIAttachTimingEntityStateConfig(_bb, default);
	}

	public static IAttachTimingEntityStateConfig GetRootAsIAttachTimingEntityStateConfig(ByteBuffer _bb, IAttachTimingEntityStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttachTimingEntityStateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IAttachTimingEntityStateConfig> CreateIAttachTimingEntityStateConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), Offset<IAttachTimingLinkEffect> LinkEffectOffset = default(Offset<IAttachTimingLinkEffect>), int Entity = 0, Offset<IActorRef> ActorRefOffset = default(Offset<IActorRef>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddActorRef(builder, ActorRefOffset);
		AddEntity(builder, Entity);
		AddLinkEffect(builder, LinkEffectOffset);
		AddState(builder, StateOffset);
		AddNullMask(builder, NullMask);
		return EndIAttachTimingEntityStateConfig(builder);
	}

	public static void StartIAttachTimingEntityStateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddLinkEffect(FlatBufferBuilder builder, Offset<IAttachTimingLinkEffect> linkEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, linkEffectOffset.Value, 0);
	}

	public static void AddEntity(FlatBufferBuilder builder, int entity)
	{
		builder.AddInt(2, entity, 0);
	}

	public static void AddActorRef(FlatBufferBuilder builder, Offset<IActorRef> actorRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, actorRefOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IAttachTimingEntityStateConfig> EndIAttachTimingEntityStateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAttachTimingEntityStateConfig>(builder.EndTable());
	}

	public IAttachTimingEntityStateConfigT UnPack()
	{
		IAttachTimingEntityStateConfigT attachTimingEntityStateConfigT = new IAttachTimingEntityStateConfigT();
		UnPackTo(attachTimingEntityStateConfigT);
		return attachTimingEntityStateConfigT;
	}

	public void UnPackTo(IAttachTimingEntityStateConfigT _o)
	{
		_o.State = State;
		_o.LinkEffect = (LinkEffect.HasValue ? LinkEffect.Value.UnPack() : null);
		_o.Entity = Entity;
		_o.ActorRef = (ActorRef.HasValue ? ActorRef.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IAttachTimingEntityStateConfig> Pack(FlatBufferBuilder builder, IAttachTimingEntityStateConfigT _o)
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		Offset<IAttachTimingLinkEffect> linkEffectOffset = ((_o.LinkEffect == null) ? default(Offset<IAttachTimingLinkEffect>) : IAttachTimingLinkEffect.Pack(builder, _o.LinkEffect));
		Offset<IActorRef> actorRefOffset = ((_o.ActorRef == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.ActorRef));
		return CreateIAttachTimingEntityStateConfig(builder, stateOffset, linkEffectOffset, _o.Entity, actorRefOffset, _o.NullMask);
	}
}
