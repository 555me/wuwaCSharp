using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishDungeonQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TDungeonConditionType ConditionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TDungeonConditionType.NONE;
			}
			return (TDungeonConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFinishDungeonQuestCondition GetRootAsIFinishDungeonQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIFinishDungeonQuestCondition(_bb, default);
	}

	public static IFinishDungeonQuestCondition GetRootAsIFinishDungeonQuestCondition(ByteBuffer _bb, IFinishDungeonQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishDungeonQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Condition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDungeonIdCondition ConditionAsIDungeonIdCondition()
	{
		return this.Condition<IDungeonIdCondition>().Value;
	}

	public IDungeonSubTypeCondition ConditionAsIDungeonSubTypeCondition()
	{
		return this.Condition<IDungeonSubTypeCondition>().Value;
	}
}
