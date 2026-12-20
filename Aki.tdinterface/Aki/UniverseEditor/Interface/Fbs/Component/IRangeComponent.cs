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
}
