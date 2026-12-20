using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckExploreSkillState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICheckPlayerAirBubbleEnabled? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckPlayerAirBubbleEnabled).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ICheckExploreSkillState GetRootAsICheckExploreSkillState(ByteBuffer _bb)
	{
		return GetRootAsICheckExploreSkillState(_bb, default);
	}

	public static ICheckExploreSkillState GetRootAsICheckExploreSkillState(ByteBuffer _bb, ICheckExploreSkillState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckExploreSkillState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
