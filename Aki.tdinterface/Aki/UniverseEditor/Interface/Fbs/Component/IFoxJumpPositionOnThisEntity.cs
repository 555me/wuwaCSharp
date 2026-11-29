using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFoxJumpPositionOnThisEntity : IFlatbufferObject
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

	public int SplineEntityId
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

	public static IFoxJumpPositionOnThisEntity GetRootAsIFoxJumpPositionOnThisEntity(ByteBuffer _bb)
	{
		return GetRootAsIFoxJumpPositionOnThisEntity(_bb, default);
	}

	public static IFoxJumpPositionOnThisEntity GetRootAsIFoxJumpPositionOnThisEntity(ByteBuffer _bb, IFoxJumpPositionOnThisEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxJumpPositionOnThisEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFoxJumpPositionOnThisEntity> CreateIFoxJumpPositionOnThisEntity(FlatBufferBuilder builder, EFoxJumpInteractPointRelationType Type = EFoxJumpInteractPointRelationType.ThisEntity, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RaycastDestOffsetOffset = default(Offset<IVectorInfo>), int SplineEntityId = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSplineEntityId(builder, SplineEntityId);
		AddRaycastDestOffset(builder, RaycastDestOffsetOffset);
		AddOffset(builder, OffsetOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIFoxJumpPositionOnThisEntity(builder);
	}

	public static void StartIFoxJumpPositionOnThisEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(3, splineEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFoxJumpPositionOnThisEntity> EndIFoxJumpPositionOnThisEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxJumpPositionOnThisEntity>(builder.EndTable());
	}

	public IFoxJumpPositionOnThisEntityT UnPack()
	{
		IFoxJumpPositionOnThisEntityT foxJumpPositionOnThisEntityT = new IFoxJumpPositionOnThisEntityT();
		UnPackTo(foxJumpPositionOnThisEntityT);
		return foxJumpPositionOnThisEntityT;
	}

	public void UnPackTo(IFoxJumpPositionOnThisEntityT _o)
	{
		_o.Type = Type;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.RaycastDestOffset = (RaycastDestOffset.HasValue ? RaycastDestOffset.Value.UnPack() : null);
		_o.SplineEntityId = SplineEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IFoxJumpPositionOnThisEntity> Pack(FlatBufferBuilder builder, IFoxJumpPositionOnThisEntityT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		Offset<IVectorInfo> raycastDestOffsetOffset = ((_o.RaycastDestOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RaycastDestOffset));
		return CreateIFoxJumpPositionOnThisEntity(builder, _o.Type, offsetOffset, raycastDestOffsetOffset, _o.SplineEntityId, _o.NullMask);
	}
}
