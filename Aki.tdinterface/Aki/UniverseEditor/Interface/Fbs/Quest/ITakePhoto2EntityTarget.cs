using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2EntityTarget : IFlatbufferObject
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

	public ITakePhoto2TargetPlayMontageCondition? TargetPlayMontageCondition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetPlayMontageCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2TargetAnsTagCondition? TargetAnsTagCondition
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetAnsTagCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2TargetPartCondition? TargetPartCondition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetPartCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ITakePhoto2EntityTarget GetRootAsITakePhoto2EntityTarget(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2EntityTarget(_bb, default);
	}

	public static ITakePhoto2EntityTarget GetRootAsITakePhoto2EntityTarget(ByteBuffer _bb, ITakePhoto2EntityTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2EntityTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2EntityTarget> CreateITakePhoto2EntityTarget(FlatBufferBuilder builder, ETakePhoto2TargetType Type = ETakePhoto2TargetType.Entity, bool IsOptionalTarget = false, Offset<ITakePhoto2TargetCameraDistanceCondition> TargetCameraDistanceConditionOffset = default(Offset<ITakePhoto2TargetCameraDistanceCondition>), int EntityId = 0, Offset<ITakePhoto2TargetPosByRangeCondition> TargetPosConditionOffset = default(Offset<ITakePhoto2TargetPosByRangeCondition>), Offset<ITakePhoto2TargetPlayMontageCondition> TargetPlayMontageConditionOffset = default(Offset<ITakePhoto2TargetPlayMontageCondition>), Offset<ITakePhoto2TargetAnsTagCondition> TargetAnsTagConditionOffset = default(Offset<ITakePhoto2TargetAnsTagCondition>), Offset<ITakePhoto2TargetPartCondition> TargetPartConditionOffset = default(Offset<ITakePhoto2TargetPartCondition>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddTargetPartCondition(builder, TargetPartConditionOffset);
		AddTargetAnsTagCondition(builder, TargetAnsTagConditionOffset);
		AddTargetPlayMontageCondition(builder, TargetPlayMontageConditionOffset);
		AddTargetPosCondition(builder, TargetPosConditionOffset);
		AddEntityId(builder, EntityId);
		AddTargetCameraDistanceCondition(builder, TargetCameraDistanceConditionOffset);
		AddNullMask(builder, NullMask);
		AddIsOptionalTarget(builder, IsOptionalTarget);
		AddType(builder, Type);
		return EndITakePhoto2EntityTarget(builder);
	}

	public static void StartITakePhoto2EntityTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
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

	public static void AddTargetPlayMontageCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TargetPlayMontageCondition> targetPlayMontageConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, targetPlayMontageConditionOffset.Value, 0);
	}

	public static void AddTargetAnsTagCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TargetAnsTagCondition> targetAnsTagConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, targetAnsTagConditionOffset.Value, 0);
	}

	public static void AddTargetPartCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TargetPartCondition> targetPartConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, targetPartConditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITakePhoto2EntityTarget> EndITakePhoto2EntityTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2EntityTarget>(builder.EndTable());
	}

	public ITakePhoto2EntityTargetT UnPack()
	{
		ITakePhoto2EntityTargetT takePhoto2EntityTargetT = new ITakePhoto2EntityTargetT();
		UnPackTo(takePhoto2EntityTargetT);
		return takePhoto2EntityTargetT;
	}

	public void UnPackTo(ITakePhoto2EntityTargetT _o)
	{
		_o.Type = Type;
		_o.IsOptionalTarget = IsOptionalTarget;
		_o.TargetCameraDistanceCondition = (TargetCameraDistanceCondition.HasValue ? TargetCameraDistanceCondition.Value.UnPack() : null);
		_o.EntityId = EntityId;
		_o.TargetPosCondition = (TargetPosCondition.HasValue ? TargetPosCondition.Value.UnPack() : null);
		_o.TargetPlayMontageCondition = (TargetPlayMontageCondition.HasValue ? TargetPlayMontageCondition.Value.UnPack() : null);
		_o.TargetAnsTagCondition = (TargetAnsTagCondition.HasValue ? TargetAnsTagCondition.Value.UnPack() : null);
		_o.TargetPartCondition = (TargetPartCondition.HasValue ? TargetPartCondition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITakePhoto2EntityTarget> Pack(FlatBufferBuilder builder, ITakePhoto2EntityTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITakePhoto2TargetCameraDistanceCondition> targetCameraDistanceConditionOffset = ((_o.TargetCameraDistanceCondition == null) ? default(Offset<ITakePhoto2TargetCameraDistanceCondition>) : ITakePhoto2TargetCameraDistanceCondition.Pack(builder, _o.TargetCameraDistanceCondition));
		Offset<ITakePhoto2TargetPosByRangeCondition> targetPosConditionOffset = ((_o.TargetPosCondition == null) ? default(Offset<ITakePhoto2TargetPosByRangeCondition>) : ITakePhoto2TargetPosByRangeCondition.Pack(builder, _o.TargetPosCondition));
		Offset<ITakePhoto2TargetPlayMontageCondition> targetPlayMontageConditionOffset = ((_o.TargetPlayMontageCondition == null) ? default(Offset<ITakePhoto2TargetPlayMontageCondition>) : ITakePhoto2TargetPlayMontageCondition.Pack(builder, _o.TargetPlayMontageCondition));
		Offset<ITakePhoto2TargetAnsTagCondition> targetAnsTagConditionOffset = ((_o.TargetAnsTagCondition == null) ? default(Offset<ITakePhoto2TargetAnsTagCondition>) : ITakePhoto2TargetAnsTagCondition.Pack(builder, _o.TargetAnsTagCondition));
		Offset<ITakePhoto2TargetPartCondition> targetPartConditionOffset = ((_o.TargetPartCondition == null) ? default(Offset<ITakePhoto2TargetPartCondition>) : ITakePhoto2TargetPartCondition.Pack(builder, _o.TargetPartCondition));
		return CreateITakePhoto2EntityTarget(builder, _o.Type, _o.IsOptionalTarget, targetCameraDistanceConditionOffset, _o.EntityId, targetPosConditionOffset, targetPlayMontageConditionOffset, targetAnsTagConditionOffset, targetPartConditionOffset, _o.NullMask);
	}
}
