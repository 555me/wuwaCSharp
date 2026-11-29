using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGravityFlipConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGravityFlipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGravityFlipType.None;
			}
			return (EGravityFlipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LocationEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGravityFlipConfig GetRootAsIGravityFlipConfig(ByteBuffer _bb)
	{
		return GetRootAsIGravityFlipConfig(_bb, default);
	}

	public static IGravityFlipConfig GetRootAsIGravityFlipConfig(ByteBuffer _bb, IGravityFlipConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGravityFlipConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGravityFlipConfig> CreateIGravityFlipConfig(FlatBufferBuilder builder, EGravityFlipType Type = EGravityFlipType.None, int LocationEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLocationEntityId(builder, LocationEntityId);
		AddType(builder, Type);
		return EndIGravityFlipConfig(builder);
	}

	public static void StartIGravityFlipConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGravityFlipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLocationEntityId(FlatBufferBuilder builder, int locationEntityId)
	{
		builder.AddInt(1, locationEntityId, 0);
	}

	public static Offset<IGravityFlipConfig> EndIGravityFlipConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGravityFlipConfig>(builder.EndTable());
	}

	public IGravityFlipConfigT UnPack()
	{
		IGravityFlipConfigT gravityFlipConfigT = new IGravityFlipConfigT();
		UnPackTo(gravityFlipConfigT);
		return gravityFlipConfigT;
	}

	public void UnPackTo(IGravityFlipConfigT _o)
	{
		_o.Type = Type;
		_o.LocationEntityId = LocationEntityId;
	}

	public static Offset<IGravityFlipConfig> Pack(FlatBufferBuilder builder, IGravityFlipConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGravityFlipConfig(builder, _o.Type, _o.LocationEntityId);
	}
}
