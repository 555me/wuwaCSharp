using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRangeComponent : IFlatbufferObject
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

	public int SetRangeActorCollisionResponseToChannelsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TTriggerShape ShapeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTriggerShape.NONE;
			}
			return (TTriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ExtraRange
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

	public static IRangeComponent GetRootAsIRangeComponent(ByteBuffer _bb)
	{
		return GetRootAsIRangeComponent(_bb, default);
	}

	public static IRangeComponent GetRootAsIRangeComponent(ByteBuffer _bb, IRangeComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangeComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISetRangeActorCollisionResponseToChannels? SetRangeActorCollisionResponseToChannels(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISetRangeActorCollisionResponseToChannels).__assign(__p.__vector(num) + j * 2, __p.bb);
	}

	public TTable? Shape<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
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

	public static Offset<IRangeComponent> CreateIRangeComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset SetRangeActorCollisionResponseToChannelsOffset = default(VectorOffset), TTriggerShape Shape_type = TTriggerShape.NONE, int ShapeOffset = 0, int ExtraRange = 0, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddExtraRange(builder, ExtraRange);
		AddShape(builder, ShapeOffset);
		AddSetRangeActorCollisionResponseToChannels(builder, SetRangeActorCollisionResponseToChannelsOffset);
		AddNullMask(builder, NullMask);
		AddShapeType(builder, Shape_type);
		AddDisabled(builder, Disabled);
		return EndIRangeComponent(builder);
	}

	public static void StartIRangeComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSetRangeActorCollisionResponseToChannels(FlatBufferBuilder builder, VectorOffset setRangeActorCollisionResponseToChannelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, setRangeActorCollisionResponseToChannelsOffset.Value, 0);
	}

	public static void StartSetRangeActorCollisionResponseToChannelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(2, numElems, 1);
	}

	public static void AddShapeType(FlatBufferBuilder builder, TTriggerShape shapeType)
	{
		builder.AddByte(2, (byte)shapeType, (byte)0);
	}

	public static void AddShape(FlatBufferBuilder builder, int shapeOffset)
	{
		builder.AddOffset(3, shapeOffset, 0);
	}

	public static void AddExtraRange(FlatBufferBuilder builder, int extraRange)
	{
		builder.AddInt(4, extraRange, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IRangeComponent> EndIRangeComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRangeComponent>(builder.EndTable());
	}

	public IRangeComponentT UnPack()
	{
		IRangeComponentT rangeComponentT = new IRangeComponentT();
		UnPackTo(rangeComponentT);
		return rangeComponentT;
	}

	public void UnPackTo(IRangeComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SetRangeActorCollisionResponseToChannels = new List<ISetRangeActorCollisionResponseToChannelsT>();
		for (int i = 0; i < SetRangeActorCollisionResponseToChannelsLength; i++)
		{
			_o.SetRangeActorCollisionResponseToChannels.Add(SetRangeActorCollisionResponseToChannels(i).HasValue ? SetRangeActorCollisionResponseToChannels(i).Value.UnPack() : null);
		}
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
		_o.ExtraRange = ExtraRange;
		_o.NullMask = NullMask;
	}

	public static Offset<IRangeComponent> Pack(FlatBufferBuilder builder, IRangeComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset setRangeActorCollisionResponseToChannelsOffset = default;
		if (_o.SetRangeActorCollisionResponseToChannels != null)
		{
			StartSetRangeActorCollisionResponseToChannelsVector(builder, _o.SetRangeActorCollisionResponseToChannels.Count);
			for (int num = _o.SetRangeActorCollisionResponseToChannels.Count - 1; num >= 0; num--)
			{
				ISetRangeActorCollisionResponseToChannels.Pack(builder, _o.SetRangeActorCollisionResponseToChannels[num]);
			}
			setRangeActorCollisionResponseToChannelsOffset = builder.EndVector();
		}
		TTriggerShape shape_type = ((_o.Shape != null) ? _o.Shape.Type : TTriggerShape.NONE);
		int shapeOffset = ((_o.Shape != null) ? TTriggerShapeUnion.Pack(builder, _o.Shape) : 0);
		return CreateIRangeComponent(builder, _o.Disabled, setRangeActorCollisionResponseToChannelsOffset, shape_type, shapeOffset, _o.ExtraRange, _o.NullMask);
	}
}
