using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDoubleViewBossStateViewStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBossStateViewStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBossStateViewStyle.DoubleView;
			}
			return (EBossStateViewStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDoubleViewSlot Slot
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDoubleViewSlot.Left;
			}
			return (EDoubleViewSlot)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMarkMainStateTextTarget? MainStateTextTarget
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMarkMainStateTextTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BindMonsterEntityId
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

	public static IDoubleViewBossStateViewStyle GetRootAsIDoubleViewBossStateViewStyle(ByteBuffer _bb)
	{
		return GetRootAsIDoubleViewBossStateViewStyle(_bb, default);
	}

	public static IDoubleViewBossStateViewStyle GetRootAsIDoubleViewBossStateViewStyle(ByteBuffer _bb, IDoubleViewBossStateViewStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDoubleViewBossStateViewStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
