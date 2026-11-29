using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFoxJumpPositionOnPathDrivenSpawnedActor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFoxJumpInteractPointRelationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFoxJumpInteractPointRelationType.ThisEntity;
			}
			return (EFoxJumpInteractPointRelationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? RaycastDestOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFoxJumpShapeAndPointsParams? BottomParams
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFoxJumpShapeAndPointsParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BottomRangeSplineEntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IFoxJumpShapeAndPointsParams? TopParams
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IFoxJumpShapeAndPointsParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBoxTriggerShape? HollowShape
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IBoxTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IFoxJumpPositionOnPathDrivenSpawnedActor GetRootAsIFoxJumpPositionOnPathDrivenSpawnedActor(ByteBuffer _bb)
	{
		return GetRootAsIFoxJumpPositionOnPathDrivenSpawnedActor(_bb, default);
	}

	public static IFoxJumpPositionOnPathDrivenSpawnedActor GetRootAsIFoxJumpPositionOnPathDrivenSpawnedActor(ByteBuffer _bb, IFoxJumpPositionOnPathDrivenSpawnedActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxJumpPositionOnPathDrivenSpawnedActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFoxJumpPositionOnPathDrivenSpawnedActor> CreateIFoxJumpPositionOnPathDrivenSpawnedActor(FlatBufferBuilder builder, EFoxJumpInteractPointRelationType Type = EFoxJumpInteractPointRelationType.ThisEntity, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RaycastDestOffsetOffset = default(Offset<IVectorInfo>), Offset<IFoxJumpShapeAndPointsParams> BottomParamsOffset = default(Offset<IFoxJumpShapeAndPointsParams>), int BottomRangeSplineEntityId = 0, Offset<IFoxJumpShapeAndPointsParams> TopParamsOffset = default(Offset<IFoxJumpShapeAndPointsParams>), Offset<IBoxTriggerShape> HollowShapeOffset = default(Offset<IBoxTriggerShape>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddHollowShape(builder, HollowShapeOffset);
		AddTopParams(builder, TopParamsOffset);
		AddBottomRangeSplineEntityId(builder, BottomRangeSplineEntityId);
		AddBottomParams(builder, BottomParamsOffset);
		AddRaycastDestOffset(builder, RaycastDestOffsetOffset);
		AddOffset(builder, OffsetOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIFoxJumpPositionOnPathDrivenSpawnedActor(builder);
	}

	public static void StartIFoxJumpPositionOnPathDrivenSpawnedActor(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EFoxJumpInteractPointRelationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, offsetOffset.Value, 0);
	}

	public static void AddRaycastDestOffset(FlatBufferBuilder builder, Offset<IVectorInfo> raycastDestOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, raycastDestOffsetOffset.Value, 0);
	}

	public static void AddBottomParams(FlatBufferBuilder builder, Offset<IFoxJumpShapeAndPointsParams> bottomParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, bottomParamsOffset.Value, 0);
	}

	public static void AddBottomRangeSplineEntityId(FlatBufferBuilder builder, int bottomRangeSplineEntityId)
	{
		builder.AddInt(4, bottomRangeSplineEntityId, 0);
	}

	public static void AddTopParams(FlatBufferBuilder builder, Offset<IFoxJumpShapeAndPointsParams> topParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, topParamsOffset.Value, 0);
	}

	public static void AddHollowShape(FlatBufferBuilder builder, Offset<IBoxTriggerShape> hollowShapeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, hollowShapeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IFoxJumpPositionOnPathDrivenSpawnedActor> EndIFoxJumpPositionOnPathDrivenSpawnedActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxJumpPositionOnPathDrivenSpawnedActor>(builder.EndTable());
	}

	public IFoxJumpPositionOnPathDrivenSpawnedActorT UnPack()
	{
		IFoxJumpPositionOnPathDrivenSpawnedActorT foxJumpPositionOnPathDrivenSpawnedActorT = new IFoxJumpPositionOnPathDrivenSpawnedActorT();
		UnPackTo(foxJumpPositionOnPathDrivenSpawnedActorT);
		return foxJumpPositionOnPathDrivenSpawnedActorT;
	}

	public void UnPackTo(IFoxJumpPositionOnPathDrivenSpawnedActorT _o)
	{
		_o.Type = Type;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.RaycastDestOffset = (RaycastDestOffset.HasValue ? RaycastDestOffset.Value.UnPack() : null);
		_o.BottomParams = (BottomParams.HasValue ? BottomParams.Value.UnPack() : null);
		_o.BottomRangeSplineEntityId = BottomRangeSplineEntityId;
		_o.TopParams = (TopParams.HasValue ? TopParams.Value.UnPack() : null);
		_o.HollowShape = (HollowShape.HasValue ? HollowShape.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IFoxJumpPositionOnPathDrivenSpawnedActor> Pack(FlatBufferBuilder builder, IFoxJumpPositionOnPathDrivenSpawnedActorT _o)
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
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		Offset<IVectorInfo> raycastDestOffsetOffset = ((_o.RaycastDestOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RaycastDestOffset));
		Offset<IFoxJumpShapeAndPointsParams> bottomParamsOffset = ((_o.BottomParams == null) ? default(Offset<IFoxJumpShapeAndPointsParams>) : IFoxJumpShapeAndPointsParams.Pack(builder, _o.BottomParams));
		Offset<IFoxJumpShapeAndPointsParams> topParamsOffset = ((_o.TopParams == null) ? default(Offset<IFoxJumpShapeAndPointsParams>) : IFoxJumpShapeAndPointsParams.Pack(builder, _o.TopParams));
		Offset<IBoxTriggerShape> hollowShapeOffset = ((_o.HollowShape == null) ? default(Offset<IBoxTriggerShape>) : IBoxTriggerShape.Pack(builder, _o.HollowShape));
		return CreateIFoxJumpPositionOnPathDrivenSpawnedActor(builder, _o.Type, offsetOffset, raycastDestOffsetOffset, bottomParamsOffset, _o.BottomRangeSplineEntityId, topParamsOffset, hollowShapeOffset, _o.NullMask);
	}
}
