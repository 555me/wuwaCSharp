using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableAlertArea : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAlertSystemOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAlertSystemOption.EnableAlertArea;
			}
			return (EAlertSystemOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AreaId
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

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TDisableAlertCondition AutoDisableConditionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TDisableAlertCondition.NONE;
			}
			return (TDisableAlertCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnableAlertArea GetRootAsIEnableAlertArea(ByteBuffer _bb)
	{
		return GetRootAsIEnableAlertArea(_bb, default);
	}

	public static IEnableAlertArea GetRootAsIEnableAlertArea(ByteBuffer _bb, IEnableAlertArea obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableAlertArea __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AutoDisableCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableAlertAreaDungeonCondition AutoDisableConditionAsIDisableAlertAreaDungeonCondition()
	{
		return this.AutoDisableCondition<IDisableAlertAreaDungeonCondition>().Value;
	}

	public IDisableAlertAreaQuestCondition AutoDisableConditionAsIDisableAlertAreaQuestCondition()
	{
		return this.AutoDisableCondition<IDisableAlertAreaQuestCondition>().Value;
	}
}
