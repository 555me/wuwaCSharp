using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IListenToEvent : IFlatbufferObject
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

	public TCommonEventType EventTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TCommonEventType.NONE;
			}
			return (TCommonEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IListenToEvent GetRootAsIListenToEvent(ByteBuffer _bb)
	{
		return GetRootAsIListenToEvent(_bb, default);
	}

	public static IListenToEvent GetRootAsIListenToEvent(ByteBuffer _bb, IListenToEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IListenToEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICommonEventEntityStateChange EventTypeAsICommonEventEntityStateChange()
	{
		return this.EventType<ICommonEventEntityStateChange>().Value;
	}

	public ICommonEventVarValueChange EventTypeAsICommonEventVarValueChange()
	{
		return this.EventType<ICommonEventVarValueChange>().Value;
	}
}
