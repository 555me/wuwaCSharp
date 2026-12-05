using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISetRangeActorCollisionResponseToChannels : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECollisionChannelType CollisionChannelType => (ECollisionChannelType)__p.bb.Get(__p.bb_pos);

	public ECollisionResponseType CollisionResponseType => (ECollisionResponseType)__p.bb.Get(__p.bb_pos + 1);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public ISetRangeActorCollisionResponseToChannels __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetRangeActorCollisionResponseToChannels> CreateISetRangeActorCollisionResponseToChannels(FlatBufferBuilder builder, ECollisionChannelType CollisionChannelType, ECollisionResponseType CollisionResponseType)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 2);
		builder.PutByte((byte)CollisionResponseType);
		builder.PutByte((byte)CollisionChannelType);
		return new Offset<ISetRangeActorCollisionResponseToChannels>(builder.Offset);
	}

	public ISetRangeActorCollisionResponseToChannelsT UnPack()
	{
		ISetRangeActorCollisionResponseToChannelsT setRangeActorCollisionResponseToChannelsT = new ISetRangeActorCollisionResponseToChannelsT();
		UnPackTo(setRangeActorCollisionResponseToChannelsT);
		return setRangeActorCollisionResponseToChannelsT;
	}

	public void UnPackTo(ISetRangeActorCollisionResponseToChannelsT _o)
	{
		_o.CollisionChannelType = CollisionChannelType;
		_o.CollisionResponseType = CollisionResponseType;
	}

	public static Offset<ISetRangeActorCollisionResponseToChannels> Pack(FlatBufferBuilder builder, ISetRangeActorCollisionResponseToChannelsT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetRangeActorCollisionResponseToChannels(builder, _o.CollisionChannelType, _o.CollisionResponseType);
	}
}
