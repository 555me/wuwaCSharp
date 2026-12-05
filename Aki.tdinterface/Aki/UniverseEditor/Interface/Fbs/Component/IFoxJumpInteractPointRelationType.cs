using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFoxJumpInteractPointRelationType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFoxJumpInteractPointRelationType GetRootAsIFoxJumpInteractPointRelationType(ByteBuffer _bb)
	{
		return GetRootAsIFoxJumpInteractPointRelationType(_bb, default);
	}

	public static IFoxJumpInteractPointRelationType GetRootAsIFoxJumpInteractPointRelationType(ByteBuffer _bb, IFoxJumpInteractPointRelationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxJumpInteractPointRelationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFoxJumpInteractPointRelationType> CreateIFoxJumpInteractPointRelationType(FlatBufferBuilder builder, EFoxJumpInteractPointRelationType Type = EFoxJumpInteractPointRelationType.ThisEntity, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RaycastDestOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRaycastDestOffset(builder, RaycastDestOffsetOffset);
		AddOffset(builder, OffsetOffset);
		AddType(builder, Type);
		return EndIFoxJumpInteractPointRelationType(builder);
	}

	public static void StartIFoxJumpInteractPointRelationType(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static Offset<IFoxJumpInteractPointRelationType> EndIFoxJumpInteractPointRelationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxJumpInteractPointRelationType>(builder.EndTable());
	}

	public IFoxJumpInteractPointRelationTypeT UnPack()
	{
		IFoxJumpInteractPointRelationTypeT foxJumpInteractPointRelationTypeT = new IFoxJumpInteractPointRelationTypeT();
		UnPackTo(foxJumpInteractPointRelationTypeT);
		return foxJumpInteractPointRelationTypeT;
	}

	public void UnPackTo(IFoxJumpInteractPointRelationTypeT _o)
	{
		_o.Type = Type;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.RaycastDestOffset = (RaycastDestOffset.HasValue ? RaycastDestOffset.Value.UnPack() : null);
	}

	public static Offset<IFoxJumpInteractPointRelationType> Pack(FlatBufferBuilder builder, IFoxJumpInteractPointRelationTypeT _o)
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
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		Offset<IVectorInfo> raycastDestOffsetOffset = ((_o.RaycastDestOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RaycastDestOffset));
		return CreateIFoxJumpInteractPointRelationType(builder, _o.Type, offsetOffset, raycastDestOffsetOffset);
	}
}
