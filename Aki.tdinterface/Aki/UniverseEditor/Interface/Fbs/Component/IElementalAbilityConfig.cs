using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalAbilityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalType ElementalType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsInitialActive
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

	public TTriggerShape RangeType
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

	public bool IsEnableEnvEffect
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int StateEnableConfigsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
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

	public static IElementalAbilityConfig GetRootAsIElementalAbilityConfig(ByteBuffer _bb)
	{
		return GetRootAsIElementalAbilityConfig(_bb, default);
	}

	public static IElementalAbilityConfig GetRootAsIElementalAbilityConfig(ByteBuffer _bb, IElementalAbilityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalAbilityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape RangeAsIActorCollisionTriggerShape()
	{
		return this.Range<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume RangeAsIActorRefVolume()
	{
		return this.Range<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape RangeAsIBoxTriggerShape()
	{
		return this.Range<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape RangeAsICombinationTriggerShape()
	{
		return this.Range<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape RangeAsIConeTriggerShape()
	{
		return this.Range<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape RangeAsICylinderTriggerShape()
	{
		return this.Range<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape RangeAsIHollowCylinderTriggerShape()
	{
		return this.Range<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape RangeAsIHollowSphereTriggerShape()
	{
		return this.Range<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape RangeAsISphereTriggerShape()
	{
		return this.Range<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape RangeAsISpotlightTriggerShape()
	{
		return this.Range<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape RangeAsIVolumeTriggerShape()
	{
		return this.Range<IVolumeTriggerShape>().Value;
	}

	public IStateElementalEnableConfig? StateEnableConfigs(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IStateElementalEnableConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
