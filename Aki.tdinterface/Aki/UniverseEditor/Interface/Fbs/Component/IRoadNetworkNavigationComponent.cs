using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRoadNetworkNavigationComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepSelf
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITrafficNavigationConfig? BasicConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITrafficNavigationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IObstacleDetectionConfig? ObstacleConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IObstacleDetectionConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IRoadNetworkNavigationComponent GetRootAsIRoadNetworkNavigationComponent(ByteBuffer _bb)
	{
		return GetRootAsIRoadNetworkNavigationComponent(_bb, default);
	}

	public static IRoadNetworkNavigationComponent GetRootAsIRoadNetworkNavigationComponent(ByteBuffer _bb, IRoadNetworkNavigationComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoadNetworkNavigationComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoadNetworkNavigationComponent> CreateIRoadNetworkNavigationComponent(FlatBufferBuilder builder, bool Disabled = false, bool KeepSelf = false, Offset<ITrafficNavigationConfig> BasicConfigOffset = default(Offset<ITrafficNavigationConfig>), Offset<IObstacleDetectionConfig> ObstacleConfigOffset = default(Offset<IObstacleDetectionConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddObstacleConfig(builder, ObstacleConfigOffset);
		AddBasicConfig(builder, BasicConfigOffset);
		AddNullMask(builder, NullMask);
		AddKeepSelf(builder, KeepSelf);
		AddDisabled(builder, Disabled);
		return EndIRoadNetworkNavigationComponent(builder);
	}

	public static void StartIRoadNetworkNavigationComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddKeepSelf(FlatBufferBuilder builder, bool keepSelf)
	{
		builder.AddBool(1, keepSelf, false);
	}

	public static void AddBasicConfig(FlatBufferBuilder builder, Offset<ITrafficNavigationConfig> basicConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, basicConfigOffset.Value, 0);
	}

	public static void AddObstacleConfig(FlatBufferBuilder builder, Offset<IObstacleDetectionConfig> obstacleConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, obstacleConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IRoadNetworkNavigationComponent> EndIRoadNetworkNavigationComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoadNetworkNavigationComponent>(builder.EndTable());
	}

	public IRoadNetworkNavigationComponentT UnPack()
	{
		IRoadNetworkNavigationComponentT roadNetworkNavigationComponentT = new IRoadNetworkNavigationComponentT();
		UnPackTo(roadNetworkNavigationComponentT);
		return roadNetworkNavigationComponentT;
	}

	public void UnPackTo(IRoadNetworkNavigationComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.KeepSelf = KeepSelf;
		_o.BasicConfig = (BasicConfig.HasValue ? BasicConfig.Value.UnPack() : null);
		_o.ObstacleConfig = (ObstacleConfig.HasValue ? ObstacleConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IRoadNetworkNavigationComponent> Pack(FlatBufferBuilder builder, IRoadNetworkNavigationComponentT _o)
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
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITrafficNavigationConfig> basicConfigOffset = ((_o.BasicConfig == null) ? default(Offset<ITrafficNavigationConfig>) : ITrafficNavigationConfig.Pack(builder, _o.BasicConfig));
		Offset<IObstacleDetectionConfig> obstacleConfigOffset = ((_o.ObstacleConfig == null) ? default(Offset<IObstacleDetectionConfig>) : IObstacleDetectionConfig.Pack(builder, _o.ObstacleConfig));
		return CreateIRoadNetworkNavigationComponent(builder, _o.Disabled, _o.KeepSelf, basicConfigOffset, obstacleConfigOffset, _o.NullMask);
	}
}
