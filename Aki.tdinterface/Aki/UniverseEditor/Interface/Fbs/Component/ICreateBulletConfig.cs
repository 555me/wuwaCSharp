using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICreateBulletConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long BulletId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public float Delay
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

	public static ICreateBulletConfig GetRootAsICreateBulletConfig(ByteBuffer _bb)
	{
		return GetRootAsICreateBulletConfig(_bb, default);
	}

	public static ICreateBulletConfig GetRootAsICreateBulletConfig(ByteBuffer _bb, ICreateBulletConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICreateBulletConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICreateBulletConfig> CreateICreateBulletConfig(FlatBufferBuilder builder, long BulletId = 0L, float Delay = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBulletId(builder, BulletId);
		AddDelay(builder, Delay);
		return EndICreateBulletConfig(builder);
	}

	public static void StartICreateBulletConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(0, bulletId, 0L);
	}

	public static void AddDelay(FlatBufferBuilder builder, float delay)
	{
		builder.AddFloat(1, delay, 0.0);
	}

	public static Offset<ICreateBulletConfig> EndICreateBulletConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICreateBulletConfig>(builder.EndTable());
	}

	public ICreateBulletConfigT UnPack()
	{
		ICreateBulletConfigT createBulletConfigT = new ICreateBulletConfigT();
		UnPackTo(createBulletConfigT);
		return createBulletConfigT;
	}

	public void UnPackTo(ICreateBulletConfigT _o)
	{
		_o.BulletId = BulletId;
		_o.Delay = Delay;
	}

	public static Offset<ICreateBulletConfig> Pack(FlatBufferBuilder builder, ICreateBulletConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICreateBulletConfig(builder, _o.BulletId, _o.Delay);
	}
}
