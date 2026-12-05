using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBaseShapeElementalRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalRangeType.BaseShape;
			}
			return (EElementalRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTriggerShape ShapeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTriggerShape.NONE;
			}
			return (TTriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBaseShapeElementalRange GetRootAsIBaseShapeElementalRange(ByteBuffer _bb)
	{
		return GetRootAsIBaseShapeElementalRange(_bb, default);
	}

	public static IBaseShapeElementalRange GetRootAsIBaseShapeElementalRange(ByteBuffer _bb, IBaseShapeElementalRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseShapeElementalRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Shape<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape ShapeAsIActorCollisionTriggerShape()
	{
		return this.Shape<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume ShapeAsIActorRefVolume()
	{
		return this.Shape<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape ShapeAsIBoxTriggerShape()
	{
		return this.Shape<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape ShapeAsICombinationTriggerShape()
	{
		return this.Shape<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape ShapeAsIConeTriggerShape()
	{
		return this.Shape<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape ShapeAsICylinderTriggerShape()
	{
		return this.Shape<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape ShapeAsIHollowCylinderTriggerShape()
	{
		return this.Shape<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape ShapeAsIHollowSphereTriggerShape()
	{
		return this.Shape<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape ShapeAsISphereTriggerShape()
	{
		return this.Shape<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape ShapeAsISpotlightTriggerShape()
	{
		return this.Shape<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape ShapeAsIVolumeTriggerShape()
	{
		return this.Shape<IVolumeTriggerShape>().Value;
	}

	public static Offset<IBaseShapeElementalRange> CreateIBaseShapeElementalRange(FlatBufferBuilder builder, EElementalRangeType Type = EElementalRangeType.BaseShape, TTriggerShape Shape_type = TTriggerShape.NONE, int ShapeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddShape(builder, ShapeOffset);
		AddShapeType(builder, Shape_type);
		AddType(builder, Type);
		return EndIBaseShapeElementalRange(builder);
	}

	public static void StartIBaseShapeElementalRange(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShapeType(FlatBufferBuilder builder, TTriggerShape shapeType)
	{
		builder.AddByte(1, (byte)shapeType, (byte)0);
	}

	public static void AddShape(FlatBufferBuilder builder, int shapeOffset)
	{
		builder.AddOffset(2, shapeOffset, 0);
	}

	public static Offset<IBaseShapeElementalRange> EndIBaseShapeElementalRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBaseShapeElementalRange>(builder.EndTable());
	}

	public IBaseShapeElementalRangeT UnPack()
	{
		IBaseShapeElementalRangeT baseShapeElementalRangeT = new IBaseShapeElementalRangeT();
		UnPackTo(baseShapeElementalRangeT);
		return baseShapeElementalRangeT;
	}

	public void UnPackTo(IBaseShapeElementalRangeT _o)
	{
		_o.Type = Type;
		_o.Shape = new TTriggerShapeUnion();
		_o.Shape.Type = ShapeType;
		switch (ShapeType)
		{
		case TTriggerShape.IActorCollisionTriggerShape:
			_o.Shape.Value = (this.Shape<IActorCollisionTriggerShape>().HasValue ? this.Shape<IActorCollisionTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IActorRefVolume:
			_o.Shape.Value = (this.Shape<IActorRefVolume>().HasValue ? this.Shape<IActorRefVolume>().Value.UnPack() : null);
			break;
		case TTriggerShape.IBoxTriggerShape:
			_o.Shape.Value = (this.Shape<IBoxTriggerShape>().HasValue ? this.Shape<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICombinationTriggerShape:
			_o.Shape.Value = (this.Shape<ICombinationTriggerShape>().HasValue ? this.Shape<ICombinationTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IConeTriggerShape:
			_o.Shape.Value = (this.Shape<IConeTriggerShape>().HasValue ? this.Shape<IConeTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICylinderTriggerShape:
			_o.Shape.Value = (this.Shape<ICylinderTriggerShape>().HasValue ? this.Shape<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowCylinderTriggerShape:
			_o.Shape.Value = (this.Shape<IHollowCylinderTriggerShape>().HasValue ? this.Shape<IHollowCylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowSphereTriggerShape:
			_o.Shape.Value = (this.Shape<IHollowSphereTriggerShape>().HasValue ? this.Shape<IHollowSphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISphereTriggerShape:
			_o.Shape.Value = (this.Shape<ISphereTriggerShape>().HasValue ? this.Shape<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISpotlightTriggerShape:
			_o.Shape.Value = (this.Shape<ISpotlightTriggerShape>().HasValue ? this.Shape<ISpotlightTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IVolumeTriggerShape:
			_o.Shape.Value = (this.Shape<IVolumeTriggerShape>().HasValue ? this.Shape<IVolumeTriggerShape>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBaseShapeElementalRange> Pack(FlatBufferBuilder builder, IBaseShapeElementalRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTriggerShape shape_type = ((_o.Shape != null) ? _o.Shape.Type : TTriggerShape.NONE);
		int shapeOffset = ((_o.Shape != null) ? TTriggerShapeUnion.Pack(builder, _o.Shape) : 0);
		return CreateIBaseShapeElementalRange(builder, _o.Type, shape_type, shapeOffset);
	}
}
