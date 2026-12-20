using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhaledItemComponent : IFlatbufferObject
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

	public int InhaledStrength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InhaledInterruptionRecoveryTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IInhaledPerformance? InhaledPerformance
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IInhaledPerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInhaledPerResultType InhaledPerResultType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TInhaledPerResultType.NONE;
			}
			return (TInhaledPerResultType)__p.bb.Get(num + __p.bb_pos);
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

	public static IInhaledItemComponent GetRootAsIInhaledItemComponent(ByteBuffer _bb)
	{
		return GetRootAsIInhaledItemComponent(_bb, default);
	}

	public static IInhaledItemComponent GetRootAsIInhaledItemComponent(ByteBuffer _bb, IInhaledItemComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhaledItemComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InhaledPerResult<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInhaledChangeSelfState InhaledPerResultAsIInhaledChangeSelfState()
	{
		return this.InhaledPerResult<IInhaledChangeSelfState>().Value;
	}

	public IInhaledDestroySelf InhaledPerResultAsIInhaledDestroySelf()
	{
		return this.InhaledPerResult<IInhaledDestroySelf>().Value;
	}
}
