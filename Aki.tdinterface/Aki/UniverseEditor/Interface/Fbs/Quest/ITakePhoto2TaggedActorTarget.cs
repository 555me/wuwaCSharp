using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TaggedActorTarget : IFlatbufferObject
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

	public string Tag
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public int TargetSatisfiedCount
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static ITakePhoto2TaggedActorTarget GetRootAsITakePhoto2TaggedActorTarget(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TaggedActorTarget(_bb, default);
	}

	public static ITakePhoto2TaggedActorTarget GetRootAsITakePhoto2TaggedActorTarget(ByteBuffer _bb, ITakePhoto2TaggedActorTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TaggedActorTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ITakePhoto2TaggedActorTarget> CreateITakePhoto2TaggedActorTarget(FlatBufferBuilder builder, ETakePhoto2TargetType Type = ETakePhoto2TargetType.Entity, bool IsOptionalTarget = false, Offset<ITakePhoto2TargetCameraDistanceCondition> TargetCameraDistanceConditionOffset = default(Offset<ITakePhoto2TargetCameraDistanceCondition>), StringOffset TagOffset = default(StringOffset), Offset<ITakePhoto2TargetPosByRangeCondition> TargetPosConditionOffset = default(Offset<ITakePhoto2TargetPosByRangeCondition>), int TargetSatisfiedCount = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTargetSatisfiedCount(builder, TargetSatisfiedCount);
		AddTargetPosCondition(builder, TargetPosConditionOffset);
		AddTag(builder, TagOffset);
		AddTargetCameraDistanceCondition(builder, TargetCameraDistanceConditionOffset);
		AddNullMask(builder, NullMask);
		AddIsOptionalTarget(builder, IsOptionalTarget);
		AddType(builder, Type);
		return EndITakePhoto2TaggedActorTarget(builder);
	}

	public static void StartITakePhoto2TaggedActorTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddTag(FlatBufferBuilder builder, StringOffset tagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tagOffset.Value, 0);
	}

	public static void AddTargetPosCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TargetPosByRangeCondition> targetPosConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, targetPosConditionOffset.Value, 0);
	}

	public static void AddTargetSatisfiedCount(FlatBufferBuilder builder, int targetSatisfiedCount)
	{
		builder.AddInt(5, targetSatisfiedCount, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ITakePhoto2TaggedActorTarget> EndITakePhoto2TaggedActorTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2TaggedActorTarget>(builder.EndTable());
	}

	public ITakePhoto2TaggedActorTargetT UnPack()
	{
		ITakePhoto2TaggedActorTargetT takePhoto2TaggedActorTargetT = new ITakePhoto2TaggedActorTargetT();
		UnPackTo(takePhoto2TaggedActorTargetT);
		return takePhoto2TaggedActorTargetT;
	}

	public void UnPackTo(ITakePhoto2TaggedActorTargetT _o)
	{
		_o.Type = Type;
		_o.IsOptionalTarget = IsOptionalTarget;
		_o.TargetCameraDistanceCondition = (TargetCameraDistanceCondition.HasValue ? TargetCameraDistanceCondition.Value.UnPack() : null);
		_o.Tag = Tag;
		_o.TargetPosCondition = (TargetPosCondition.HasValue ? TargetPosCondition.Value.UnPack() : null);
		_o.TargetSatisfiedCount = TargetSatisfiedCount;
		_o.NullMask = NullMask;
	}

	public static Offset<ITakePhoto2TaggedActorTarget> Pack(FlatBufferBuilder builder, ITakePhoto2TaggedActorTargetT _o)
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
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITakePhoto2TargetCameraDistanceCondition> targetCameraDistanceConditionOffset = ((_o.TargetCameraDistanceCondition == null) ? default(Offset<ITakePhoto2TargetCameraDistanceCondition>) : ITakePhoto2TargetCameraDistanceCondition.Pack(builder, _o.TargetCameraDistanceCondition));
		StringOffset tagOffset = ((_o.Tag == null) ? default(StringOffset) : builder.CreateString(_o.Tag));
		Offset<ITakePhoto2TargetPosByRangeCondition> targetPosConditionOffset = ((_o.TargetPosCondition == null) ? default(Offset<ITakePhoto2TargetPosByRangeCondition>) : ITakePhoto2TargetPosByRangeCondition.Pack(builder, _o.TargetPosCondition));
		return CreateITakePhoto2TaggedActorTarget(builder, _o.Type, _o.IsOptionalTarget, targetCameraDistanceConditionOffset, tagOffset, targetPosConditionOffset, _o.TargetSatisfiedCount, _o.NullMask);
	}
}
