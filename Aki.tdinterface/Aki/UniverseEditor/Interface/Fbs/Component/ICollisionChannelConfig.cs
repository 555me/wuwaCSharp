using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICollisionChannelConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IOverrideCollisionChannel? OverrideCollisionChannel
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IOverrideCollisionChannel).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICollisionChannelConfig GetRootAsICollisionChannelConfig(ByteBuffer _bb)
	{
		return GetRootAsICollisionChannelConfig(_bb, default);
	}

	public static ICollisionChannelConfig GetRootAsICollisionChannelConfig(ByteBuffer _bb, ICollisionChannelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICollisionChannelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICollisionChannelConfig> CreateICollisionChannelConfig(FlatBufferBuilder builder, Offset<IOverrideCollisionChannel> OverrideCollisionChannelOffset = default(Offset<IOverrideCollisionChannel>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddOverrideCollisionChannel(builder, OverrideCollisionChannelOffset);
		return EndICollisionChannelConfig(builder);
	}

	public static void StartICollisionChannelConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddOverrideCollisionChannel(FlatBufferBuilder builder, Offset<IOverrideCollisionChannel> overrideCollisionChannelOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, overrideCollisionChannelOffset.Value, 0);
	}

	public static Offset<ICollisionChannelConfig> EndICollisionChannelConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICollisionChannelConfig>(builder.EndTable());
	}

	public ICollisionChannelConfigT UnPack()
	{
		ICollisionChannelConfigT collisionChannelConfigT = new ICollisionChannelConfigT();
		UnPackTo(collisionChannelConfigT);
		return collisionChannelConfigT;
	}

	public void UnPackTo(ICollisionChannelConfigT _o)
	{
		_o.OverrideCollisionChannel = (OverrideCollisionChannel.HasValue ? OverrideCollisionChannel.Value.UnPack() : null);
	}

	public static Offset<ICollisionChannelConfig> Pack(FlatBufferBuilder builder, ICollisionChannelConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IOverrideCollisionChannel> overrideCollisionChannelOffset = ((_o.OverrideCollisionChannel == null) ? default(Offset<IOverrideCollisionChannel>) : IOverrideCollisionChannel.Pack(builder, _o.OverrideCollisionChannel));
		return CreateICollisionChannelConfig(builder, overrideCollisionChannelOffset);
	}
}
