using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IExploreLevelCondtion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ExploreLevel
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

	public static IExploreLevelCondtion GetRootAsIExploreLevelCondtion(ByteBuffer _bb)
	{
		return GetRootAsIExploreLevelCondtion(_bb, default);
	}

	public static IExploreLevelCondtion GetRootAsIExploreLevelCondtion(ByteBuffer _bb, IExploreLevelCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreLevelCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
