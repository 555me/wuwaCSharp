using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableAlertAreaQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDisableAlertAreaCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDisableAlertAreaCondition.DungeonCondition;
			}
			return (EDisableAlertAreaCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RelatedQuestId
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

	public static IDisableAlertAreaQuestCondition GetRootAsIDisableAlertAreaQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIDisableAlertAreaQuestCondition(_bb, default);
	}

	public static IDisableAlertAreaQuestCondition GetRootAsIDisableAlertAreaQuestCondition(ByteBuffer _bb, IDisableAlertAreaQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableAlertAreaQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
