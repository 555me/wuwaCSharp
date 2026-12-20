using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IBaseAccessQuestDebugData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConditionLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConditionLogicType.BaseAccessQuest;
			}
			return (EConditionLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IAccessQuestCondition? BaseAccessQuestConditionGroup
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IAccessQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IBaseAccessQuestDebugData GetRootAsIBaseAccessQuestDebugData(ByteBuffer _bb)
	{
		return GetRootAsIBaseAccessQuestDebugData(_bb, default);
	}

	public static IBaseAccessQuestDebugData GetRootAsIBaseAccessQuestDebugData(ByteBuffer _bb, IBaseAccessQuestDebugData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseAccessQuestDebugData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
