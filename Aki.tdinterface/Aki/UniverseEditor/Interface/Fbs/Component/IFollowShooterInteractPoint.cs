using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterInteractPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IThrowFollowShooterInteractConfig? ThrowInteractConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IThrowFollowShooterInteractConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterInteractPoint GetRootAsIFollowShooterInteractPoint(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterInteractPoint(_bb, default);
	}

	public static IFollowShooterInteractPoint GetRootAsIFollowShooterInteractPoint(ByteBuffer _bb, IFollowShooterInteractPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterInteractPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowShooterInteractPoint> CreateIFollowShooterInteractPoint(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant, Offset<IThrowFollowShooterInteractConfig> ThrowInteractConfigOffset = default(Offset<IThrowFollowShooterInteractConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddThrowInteractConfig(builder, ThrowInteractConfigOffset);
		AddType(builder, Type);
		return EndIFollowShooterInteractPoint(builder);
	}

	public static void StartIFollowShooterInteractPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddThrowInteractConfig(FlatBufferBuilder builder, Offset<IThrowFollowShooterInteractConfig> throwInteractConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, throwInteractConfigOffset.Value, 0);
	}

	public static Offset<IFollowShooterInteractPoint> EndIFollowShooterInteractPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterInteractPoint>(builder.EndTable());
	}

	public IFollowShooterInteractPointT UnPack()
	{
		IFollowShooterInteractPointT followShooterInteractPointT = new IFollowShooterInteractPointT();
		UnPackTo(followShooterInteractPointT);
		return followShooterInteractPointT;
	}

	public void UnPackTo(IFollowShooterInteractPointT _o)
	{
		_o.Type = Type;
		_o.ThrowInteractConfig = (ThrowInteractConfig.HasValue ? ThrowInteractConfig.Value.UnPack() : null);
	}

	public static Offset<IFollowShooterInteractPoint> Pack(FlatBufferBuilder builder, IFollowShooterInteractPointT _o)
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
		Offset<IThrowFollowShooterInteractConfig> throwInteractConfigOffset = ((_o.ThrowInteractConfig == null) ? default(Offset<IThrowFollowShooterInteractConfig>) : IThrowFollowShooterInteractConfig.Pack(builder, _o.ThrowInteractConfig));
		return CreateIFollowShooterInteractPoint(builder, _o.Type, throwInteractConfigOffset);
	}
}
