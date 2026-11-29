using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2PhotoTargetEntityTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETakePhoto2TargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETakePhoto2TargetType.Entity;
			}
			return (ETakePhoto2TargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsOptionalTarget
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

	public ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetCameraDistanceCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ITakePhoto2TargetPosByRangeCondition? TargetPosCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetPosByRangeCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ITakePhoto2PhotoTargetEntityTarget GetRootAsITakePhoto2PhotoTargetEntityTarget(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2PhotoTargetEntityTarget(_bb, default);
	}

	public static ITakePhoto2PhotoTargetEntityTarget GetRootAsITakePhoto2PhotoTargetEntityTarget(ByteBuffer _bb, ITakePhoto2PhotoTargetEntityTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2PhotoTargetEntityTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2PhotoTargetEntityTarget> CreateITakePhoto2PhotoTargetEntityTarget(FlatBufferBuilder builder, ETakePhoto2TargetType Type = ETakePhoto2TargetType.Entity, bool IsOptionalTarget = false, Offset<ITakePhoto2TargetCameraDistanceCondition> TargetCameraDistanceConditionOffset = default(Offset<ITakePhoto2TargetCameraDistanceCondition>), int EntityId = 0, Offset<ITakePhoto2TargetPosByRangeCondition> TargetPosConditionOffset = default(Offset<ITakePhoto2TargetPosByRangeCondition>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTargetPosCondition(builder, TargetPosConditionOffset);
		AddEntityId(builder, EntityId);
		AddTargetCameraDistanceCondition(builder, TargetCameraDistanceConditionOffset);
		AddNullMask(builder, NullMask);
		AddIsOptionalTarget(builder, IsOptionalTarget);
		AddType(builder, Type);
		return EndITakePhoto2PhotoTargetEntityTarget(builder);
	}

	public static void StartITakePhoto2PhotoTargetEntityTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ETakePhoto2TargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsOptionalTarget(FlatBufferBuilder builder, bool isOptionalTarget)
	{
		builder.AddBool(1, isOptionalTarget, false);
	}

	public static void AddTargetCameraDistanceCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TargetCameraDistanceCondition> targetCameraDistanceConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetCameraDistanceConditionOffset.Value, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(3, entityId, 0);
	}

	public static void AddTargetPosCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TargetPosByRangeCondition> targetPosConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, targetPosConditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ITakePhoto2PhotoTargetEntityTarget> EndITakePhoto2PhotoTargetEntityTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2PhotoTargetEntityTarget>(builder.EndTable());
	}

	public ITakePhoto2PhotoTargetEntityTargetT UnPack()
	{
		ITakePhoto2PhotoTargetEntityTargetT takePhoto2PhotoTargetEntityTargetT = new ITakePhoto2PhotoTargetEntityTargetT();
		UnPackTo(takePhoto2PhotoTargetEntityTargetT);
		return takePhoto2PhotoTargetEntityTargetT;
	}

	public void UnPackTo(ITakePhoto2PhotoTargetEntityTargetT _o)
	{
		_o.Type = Type;
		_o.IsOptionalTarget = IsOptionalTarget;
		_o.TargetCameraDistanceCondition = (TargetCameraDistanceCondition.HasValue ? TargetCameraDistanceCondition.Value.UnPack() : null);
		_o.EntityId = EntityId;
		_o.TargetPosCondition = (TargetPosCondition.HasValue ? TargetPosCondition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITakePhoto2PhotoTargetEntityTarget> Pack(FlatBufferBuilder builder, ITakePhoto2PhotoTargetEntityTargetT _o)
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
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITakePhoto2TargetCameraDistanceCondition> targetCameraDistanceConditionOffset = ((_o.TargetCameraDistanceCondition == null) ? default(Offset<ITakePhoto2TargetCameraDistanceCondition>) : ITakePhoto2TargetCameraDistanceCondition.Pack(builder, _o.TargetCameraDistanceCondition));
		Offset<ITakePhoto2TargetPosByRangeCondition> targetPosConditionOffset = ((_o.TargetPosCondition == null) ? default(Offset<ITakePhoto2TargetPosByRangeCondition>) : ITakePhoto2TargetPosByRangeCondition.Pack(builder, _o.TargetPosCondition));
		return CreateITakePhoto2PhotoTargetEntityTarget(builder, _o.Type, _o.IsOptionalTarget, targetCameraDistanceConditionOffset, _o.EntityId, targetPosConditionOffset, _o.NullMask);
	}
}
