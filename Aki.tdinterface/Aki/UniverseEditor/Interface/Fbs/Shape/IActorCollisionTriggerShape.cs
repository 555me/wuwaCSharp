using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IActorCollisionTriggerShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActorRef? ActorRef
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorCollisionTriggerShape GetRootAsIActorCollisionTriggerShape(ByteBuffer _bb)
	{
		return GetRootAsIActorCollisionTriggerShape(_bb, default);
	}

	public static IActorCollisionTriggerShape GetRootAsIActorCollisionTriggerShape(ByteBuffer _bb, IActorCollisionTriggerShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorCollisionTriggerShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorCollisionTriggerShape> CreateIActorCollisionTriggerShape(FlatBufferBuilder builder, ETriggerShape Type = ETriggerShape.Box, Offset<IActorRef> ActorRefOffset = default(Offset<IActorRef>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActorRef(builder, ActorRefOffset);
		AddType(builder, Type);
		return EndIActorCollisionTriggerShape(builder);
	}

	public static void StartIActorCollisionTriggerShape(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActorRef(FlatBufferBuilder builder, Offset<IActorRef> actorRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actorRefOffset.Value, 0);
	}

	public static Offset<IActorCollisionTriggerShape> EndIActorCollisionTriggerShape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorCollisionTriggerShape>(builder.EndTable());
	}

	public IActorCollisionTriggerShapeT UnPack()
	{
		IActorCollisionTriggerShapeT actorCollisionTriggerShapeT = new IActorCollisionTriggerShapeT();
		UnPackTo(actorCollisionTriggerShapeT);
		return actorCollisionTriggerShapeT;
	}

	public void UnPackTo(IActorCollisionTriggerShapeT _o)
	{
		_o.Type = Type;
		_o.ActorRef = (ActorRef.HasValue ? ActorRef.Value.UnPack() : null);
	}

	public static Offset<IActorCollisionTriggerShape> Pack(FlatBufferBuilder builder, IActorCollisionTriggerShapeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorRef> actorRefOffset = ((_o.ActorRef == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.ActorRef));
		return CreateIActorCollisionTriggerShape(builder, _o.Type, actorRefOffset);
	}
}
