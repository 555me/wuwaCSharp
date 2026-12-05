using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITrafficBulletLogic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomBulletLogic Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomBulletLogic.TrafficBullet;
			}
			return (ECustomBulletLogic)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MinSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrafficBulletLogic GetRootAsITrafficBulletLogic(ByteBuffer _bb)
	{
		return GetRootAsITrafficBulletLogic(_bb, default);
	}

	public static ITrafficBulletLogic GetRootAsITrafficBulletLogic(ByteBuffer _bb, ITrafficBulletLogic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficBulletLogic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrafficBulletLogic> CreateITrafficBulletLogic(FlatBufferBuilder builder, ECustomBulletLogic Type = ECustomBulletLogic.TrafficBullet, float MinSpeed = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMinSpeed(builder, MinSpeed);
		AddType(builder, Type);
		return EndITrafficBulletLogic(builder);
	}

	public static void StartITrafficBulletLogic(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECustomBulletLogic type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinSpeed(FlatBufferBuilder builder, float minSpeed)
	{
		builder.AddFloat(1, minSpeed, 0.0);
	}

	public static Offset<ITrafficBulletLogic> EndITrafficBulletLogic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrafficBulletLogic>(builder.EndTable());
	}

	public ITrafficBulletLogicT UnPack()
	{
		ITrafficBulletLogicT trafficBulletLogicT = new ITrafficBulletLogicT();
		UnPackTo(trafficBulletLogicT);
		return trafficBulletLogicT;
	}

	public void UnPackTo(ITrafficBulletLogicT _o)
	{
		_o.Type = Type;
		_o.MinSpeed = MinSpeed;
	}

	public static Offset<ITrafficBulletLogic> Pack(FlatBufferBuilder builder, ITrafficBulletLogicT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrafficBulletLogic(builder, _o.Type, _o.MinSpeed);
	}
}
