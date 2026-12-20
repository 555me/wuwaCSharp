using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IVisionSystemQuestCondition : IFlatbufferObject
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

	public TVisionSystemQuest QuestType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVisionSystemQuest.NONE;
			}
			return (TVisionSystemQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVisionSystemQuestCondition GetRootAsIVisionSystemQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIVisionSystemQuestCondition(_bb, default);
	}

	public static IVisionSystemQuestCondition GetRootAsIVisionSystemQuestCondition(ByteBuffer _bb, IVisionSystemQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionSystemQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Quest<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisionSystemQuestDoIdentify QuestAsIVisionSystemQuestDoIdentify()
	{
		return this.Quest<IVisionSystemQuestDoIdentify>().Value;
	}

	public IVisionSystemQuestSetActivated QuestAsIVisionSystemQuestSetActivated()
	{
		return this.Quest<IVisionSystemQuestSetActivated>().Value;
	}

	public IVisionSystemQuestTargetLevel QuestAsIVisionSystemQuestTargetLevel()
	{
		return this.Quest<IVisionSystemQuestTargetLevel>().Value;
	}
}
