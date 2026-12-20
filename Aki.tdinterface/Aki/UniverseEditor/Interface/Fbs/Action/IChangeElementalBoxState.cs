using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeElementalBoxState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TChangeElementalBoxStateTarget TargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TChangeElementalBoxStateTarget.NONE;
			}
			return (TChangeElementalBoxStateTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string State
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IChangeElementalBoxState GetRootAsIChangeElementalBoxState(ByteBuffer _bb)
	{
		return GetRootAsIChangeElementalBoxState(_bb, default);
	}

	public static IChangeElementalBoxState GetRootAsIChangeElementalBoxState(ByteBuffer _bb, IChangeElementalBoxState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeElementalBoxState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChangeElementalBoxStatePlayerTarget TargetAsIChangeElementalBoxStatePlayerTarget()
	{
		return this.Target<IChangeElementalBoxStatePlayerTarget>().Value;
	}

	public IChangeElementalBoxStateTargetBoxId TargetAsIChangeElementalBoxStateTargetBoxId()
	{
		return this.Target<IChangeElementalBoxStateTargetBoxId>().Value;
	}
}
