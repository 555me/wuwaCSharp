using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISkipToQuestNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IChildQuestCondition? Quest
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IChildQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsTeleport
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

	public bool IsFastMode
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static ISkipToQuestNode GetRootAsISkipToQuestNode(ByteBuffer _bb)
	{
		return GetRootAsISkipToQuestNode(_bb, default);
	}

	public static ISkipToQuestNode GetRootAsISkipToQuestNode(ByteBuffer _bb, ISkipToQuestNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkipToQuestNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
