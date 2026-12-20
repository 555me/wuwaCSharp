using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAttachTargetComponent : IFlatbufferObject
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

	public TAttachTarget AttachTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAttachTarget.NONE;
			}
			return (TAttachTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAttachRuleType PosRule
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAttachRuleType.Relatively;
			}
			return (EAttachRuleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAttachRuleType RotRule
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EAttachRuleType.Relatively;
			}
			return (EAttachRuleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAttachTiming AttachTimingType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TAttachTiming.NONE;
			}
			return (TAttachTiming)__p.bb.Get(num + __p.bb_pos);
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

	public static IAttachTargetComponent GetRootAsIAttachTargetComponent(ByteBuffer _bb)
	{
		return GetRootAsIAttachTargetComponent(_bb, default);
	}

	public static IAttachTargetComponent GetRootAsIAttachTargetComponent(ByteBuffer _bb, IAttachTargetComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttachTargetComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AttachTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorAttachTarget AttachTargetAsIActorAttachTarget()
	{
		return this.AttachTarget<IActorAttachTarget>().Value;
	}

	public IDynamicAttachTarget AttachTargetAsIDynamicAttachTarget()
	{
		return this.AttachTarget<IDynamicAttachTarget>().Value;
	}

	public IEntityAttachTarget AttachTargetAsIEntityAttachTarget()
	{
		return this.AttachTarget<IEntityAttachTarget>().Value;
	}

	public IPlayerAttachTarget AttachTargetAsIPlayerAttachTarget()
	{
		return this.AttachTarget<IPlayerAttachTarget>().Value;
	}

	public IPointAttachTarget AttachTargetAsIPointAttachTarget()
	{
		return this.AttachTarget<IPointAttachTarget>().Value;
	}

	public TTable? AttachTiming<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDefaultAttachTiming AttachTimingAsIDefaultAttachTiming()
	{
		return this.AttachTiming<IDefaultAttachTiming>().Value;
	}

	public IOnEntityStateChangeAttachTiming AttachTimingAsIOnEntityStateChangeAttachTiming()
	{
		return this.AttachTiming<IOnEntityStateChangeAttachTiming>().Value;
	}

	public IOnMoveWithSplineEndAttachTiming AttachTimingAsIOnMoveWithSplineEndAttachTiming()
	{
		return this.AttachTiming<IOnMoveWithSplineEndAttachTiming>().Value;
	}
}
