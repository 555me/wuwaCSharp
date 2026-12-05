using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustFixedLookAtTargetRangeEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFixedLookAtTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFixedLookAtTargetType.RangeEntity;
			}
			return (EFixedLookAtTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public IMovingCameraTimeParams? MovingTimeParams
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMovingCameraTimeParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? MovingFlow
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICutCameraConfig? CutCameraConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ICutCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAdjustFixedLookAtTargetRangeEntity GetRootAsIAdjustFixedLookAtTargetRangeEntity(ByteBuffer _bb)
	{
		return GetRootAsIAdjustFixedLookAtTargetRangeEntity(_bb, default);
	}

	public static IAdjustFixedLookAtTargetRangeEntity GetRootAsIAdjustFixedLookAtTargetRangeEntity(ByteBuffer _bb, IAdjustFixedLookAtTargetRangeEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustFixedLookAtTargetRangeEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAdjustFixedLookAtTargetRangeEntity> CreateIAdjustFixedLookAtTargetRangeEntity(FlatBufferBuilder builder, EFixedLookAtTargetType Type = EFixedLookAtTargetType.RangeEntity, int EntityId = 0, Offset<IMovingCameraTimeParams> MovingTimeParamsOffset = default(Offset<IMovingCameraTimeParams>), Offset<IPlayFlow> MovingFlowOffset = default(Offset<IPlayFlow>), Offset<ICutCameraConfig> CutCameraConfigOffset = default(Offset<ICutCameraConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCutCameraConfig(builder, CutCameraConfigOffset);
		AddMovingFlow(builder, MovingFlowOffset);
		AddMovingTimeParams(builder, MovingTimeParamsOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIAdjustFixedLookAtTargetRangeEntity(builder);
	}

	public static void StartIAdjustFixedLookAtTargetRangeEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EFixedLookAtTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddMovingTimeParams(FlatBufferBuilder builder, Offset<IMovingCameraTimeParams> movingTimeParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, movingTimeParamsOffset.Value, 0);
	}

	public static void AddMovingFlow(FlatBufferBuilder builder, Offset<IPlayFlow> movingFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, movingFlowOffset.Value, 0);
	}

	public static void AddCutCameraConfig(FlatBufferBuilder builder, Offset<ICutCameraConfig> cutCameraConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, cutCameraConfigOffset.Value, 0);
	}

	public static Offset<IAdjustFixedLookAtTargetRangeEntity> EndIAdjustFixedLookAtTargetRangeEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustFixedLookAtTargetRangeEntity>(builder.EndTable());
	}

	public IAdjustFixedLookAtTargetRangeEntityT UnPack()
	{
		IAdjustFixedLookAtTargetRangeEntityT adjustFixedLookAtTargetRangeEntityT = new IAdjustFixedLookAtTargetRangeEntityT();
		UnPackTo(adjustFixedLookAtTargetRangeEntityT);
		return adjustFixedLookAtTargetRangeEntityT;
	}

	public void UnPackTo(IAdjustFixedLookAtTargetRangeEntityT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.MovingTimeParams = (MovingTimeParams.HasValue ? MovingTimeParams.Value.UnPack() : null);
		_o.MovingFlow = (MovingFlow.HasValue ? MovingFlow.Value.UnPack() : null);
		_o.CutCameraConfig = (CutCameraConfig.HasValue ? CutCameraConfig.Value.UnPack() : null);
	}

	public static Offset<IAdjustFixedLookAtTargetRangeEntity> Pack(FlatBufferBuilder builder, IAdjustFixedLookAtTargetRangeEntityT _o)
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
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMovingCameraTimeParams> movingTimeParamsOffset = ((_o.MovingTimeParams == null) ? default(Offset<IMovingCameraTimeParams>) : IMovingCameraTimeParams.Pack(builder, _o.MovingTimeParams));
		Offset<IPlayFlow> movingFlowOffset = ((_o.MovingFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.MovingFlow));
		Offset<ICutCameraConfig> cutCameraConfigOffset = ((_o.CutCameraConfig == null) ? default(Offset<ICutCameraConfig>) : ICutCameraConfig.Pack(builder, _o.CutCameraConfig));
		return CreateIAdjustFixedLookAtTargetRangeEntity(builder, _o.Type, _o.EntityId, movingTimeParamsOffset, movingFlowOffset, cutCameraConfigOffset);
	}
}
