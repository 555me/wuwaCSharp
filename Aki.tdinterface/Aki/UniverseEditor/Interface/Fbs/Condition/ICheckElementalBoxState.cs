using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckElementalBoxState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TElementalBoxStateTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TElementalBoxStateTarget.NONE;
			}
			return (TElementalBoxStateTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckElementalBoxState GetRootAsICheckElementalBoxState(ByteBuffer _bb)
	{
		return GetRootAsICheckElementalBoxState(_bb, default);
	}

	public static ICheckElementalBoxState GetRootAsICheckElementalBoxState(ByteBuffer _bb, ICheckElementalBoxState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckElementalBoxState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IElementalBoxStateFoundationSelfTarget TargetAsIElementalBoxStateFoundationSelfTarget()
	{
		return this.Target<IElementalBoxStateFoundationSelfTarget>().Value;
	}

	public IElementalBoxStateFoundationTarget TargetAsIElementalBoxStateFoundationTarget()
	{
		return this.Target<IElementalBoxStateFoundationTarget>().Value;
	}

	public IElementalBoxStatePlayerTarget TargetAsIElementalBoxStatePlayerTarget()
	{
		return this.Target<IElementalBoxStatePlayerTarget>().Value;
	}

	public IElementalBoxStateSpecifiedTarget TargetAsIElementalBoxStateSpecifiedTarget()
	{
		return this.Target<IElementalBoxStateSpecifiedTarget>().Value;
	}
}
