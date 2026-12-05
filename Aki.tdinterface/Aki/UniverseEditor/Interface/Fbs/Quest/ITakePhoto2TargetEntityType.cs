using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TargetEntityType : IFlatbufferObject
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

	public IEntityCategory? EntityCategory
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityCategory).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public int TargetSatisfiedCount
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static ITakePhoto2TargetEntityType GetRootAsITakePhoto2TargetEntityType(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TargetEntityType(_bb, default);
	}

	public static ITakePhoto2TargetEntityType GetRootAsITakePhoto2TargetEntityType(ByteBuffer _bb, ITakePhoto2TargetEntityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TargetEntityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2TargetEntityType> CreateITakePhoto2TargetEntityType(FlatBufferBuilder builder, ETakePhoto2TargetType Type = ETakePhoto2TargetType.Entity, bool IsOptionalTarget = false, Offset<ITakePhoto2TargetCameraDistanceCondition> TargetCameraDistanceConditionOffset = default(Offset<ITakePhoto2TargetCameraDistanceCondition>), Offset<IEntityCategory> EntityCategoryOffset = default(Offset<IEntityCategory>), Offset<ITakePhoto2TargetPosByRangeCondition> TargetPosConditionOffset = default(Offset<ITakePhoto2TargetPosByRangeCondition>), Offset<ITakePhoto2TargetPlayMontageCondition> TargetPlayMontageConditionOffset = default(Offset<ITakePhoto2TargetPlayMontageCondition>), Offset<ITakePhoto2TargetAnsTagCondition> TargetAnsTagConditionOffset = default(Offset<ITakePhoto2TargetAnsTagCondition>), int TargetSatisfiedCount = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddTargetSatisfiedCount(builder, TargetSatisfiedCount);
		AddTargetAnsTagCondition(builder, TargetAnsTagConditionOffset);
		AddTargetPlayMontageCondition(builder, TargetPlayMontageConditionOffset);
		AddTargetPosCondition(builder, TargetPosConditionOffset);
		AddEntityCategory(builder, EntityCategoryOffset);
		AddTargetCameraDistanceCondition(builder, TargetCameraDistanceConditionOffset);
		AddNullMask(builder, NullMask);
		AddIsOptionalTarget(builder, IsOptionalTarget);
		AddType(builder, Type);
		return EndITakePhoto2TargetEntityType(builder);
	}

	public static void StartITakePhoto2TargetEntityType(FlatBufferBuilder builder)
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

	public static void AddEntityCategory(FlatBufferBuilder builder, Offset<IEntityCategory> entityCategoryOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entityCategoryOffset.Value, 0);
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

	public static void AddTargetSatisfiedCount(FlatBufferBuilder builder, int targetSatisfiedCount)
	{
		builder.AddInt(7, targetSatisfiedCount, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITakePhoto2TargetEntityType> EndITakePhoto2TargetEntityType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2TargetEntityType>(builder.EndTable());
	}

	public ITakePhoto2TargetEntityTypeT UnPack()
	{
		ITakePhoto2TargetEntityTypeT takePhoto2TargetEntityTypeT = new ITakePhoto2TargetEntityTypeT();
		UnPackTo(takePhoto2TargetEntityTypeT);
		return takePhoto2TargetEntityTypeT;
	}

	public void UnPackTo(ITakePhoto2TargetEntityTypeT _o)
	{
		_o.Type = Type;
		_o.IsOptionalTarget = IsOptionalTarget;
		_o.TargetCameraDistanceCondition = (TargetCameraDistanceCondition.HasValue ? TargetCameraDistanceCondition.Value.UnPack() : null);
		_o.EntityCategory = (EntityCategory.HasValue ? EntityCategory.Value.UnPack() : null);
		_o.TargetPosCondition = (TargetPosCondition.HasValue ? TargetPosCondition.Value.UnPack() : null);
		_o.TargetPlayMontageCondition = (TargetPlayMontageCondition.HasValue ? TargetPlayMontageCondition.Value.UnPack() : null);
		_o.TargetAnsTagCondition = (TargetAnsTagCondition.HasValue ? TargetAnsTagCondition.Value.UnPack() : null);
		_o.TargetSatisfiedCount = TargetSatisfiedCount;
		_o.NullMask = NullMask;
	}

	public static Offset<ITakePhoto2TargetEntityType> Pack(FlatBufferBuilder builder, ITakePhoto2TargetEntityTypeT _o)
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
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITakePhoto2TargetCameraDistanceCondition> targetCameraDistanceConditionOffset = ((_o.TargetCameraDistanceCondition == null) ? default(Offset<ITakePhoto2TargetCameraDistanceCondition>) : ITakePhoto2TargetCameraDistanceCondition.Pack(builder, _o.TargetCameraDistanceCondition));
		Offset<IEntityCategory> entityCategoryOffset = ((_o.EntityCategory == null) ? default(Offset<IEntityCategory>) : IEntityCategory.Pack(builder, _o.EntityCategory));
		Offset<ITakePhoto2TargetPosByRangeCondition> targetPosConditionOffset = ((_o.TargetPosCondition == null) ? default(Offset<ITakePhoto2TargetPosByRangeCondition>) : ITakePhoto2TargetPosByRangeCondition.Pack(builder, _o.TargetPosCondition));
		Offset<ITakePhoto2TargetPlayMontageCondition> targetPlayMontageConditionOffset = ((_o.TargetPlayMontageCondition == null) ? default(Offset<ITakePhoto2TargetPlayMontageCondition>) : ITakePhoto2TargetPlayMontageCondition.Pack(builder, _o.TargetPlayMontageCondition));
		Offset<ITakePhoto2TargetAnsTagCondition> targetAnsTagConditionOffset = ((_o.TargetAnsTagCondition == null) ? default(Offset<ITakePhoto2TargetAnsTagCondition>) : ITakePhoto2TargetAnsTagCondition.Pack(builder, _o.TargetAnsTagCondition));
		return CreateITakePhoto2TargetEntityType(builder, _o.Type, _o.IsOptionalTarget, targetCameraDistanceConditionOffset, entityCategoryOffset, targetPosConditionOffset, targetPlayMontageConditionOffset, targetAnsTagConditionOffset, _o.TargetSatisfiedCount, _o.NullMask);
	}
}
