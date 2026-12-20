using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillPullStatue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICategoryMatchingCondition? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int StatueInteractPointId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IExploreSkillPullStatue GetRootAsIExploreSkillPullStatue(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillPullStatue(_bb, default);
	}

	public static IExploreSkillPullStatue GetRootAsIExploreSkillPullStatue(ByteBuffer _bb, IExploreSkillPullStatue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillPullStatue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
