using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IQuestAreaConflictSelector : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAreaConflictSelector Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAreaConflictSelector.Quest;
			}
			return (EAreaConflictSelector)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public static IQuestAreaConflictSelector GetRootAsIQuestAreaConflictSelector(ByteBuffer _bb)
	{
		return GetRootAsIQuestAreaConflictSelector(_bb, default);
	}

	public static IQuestAreaConflictSelector GetRootAsIQuestAreaConflictSelector(ByteBuffer _bb, IQuestAreaConflictSelector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestAreaConflictSelector __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
