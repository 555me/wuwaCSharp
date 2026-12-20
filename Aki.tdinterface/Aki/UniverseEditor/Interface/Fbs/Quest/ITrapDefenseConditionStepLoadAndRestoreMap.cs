using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrapDefenseConditionStepLoadAndRestoreMap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrapDefenseConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrapDefenseConditionStep.Reward;
			}
			return (ETrapDefenseConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITrapDefenseConditionStepLoadAndRestoreMap GetRootAsITrapDefenseConditionStepLoadAndRestoreMap(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseConditionStepLoadAndRestoreMap(_bb, default);
	}

	public static ITrapDefenseConditionStepLoadAndRestoreMap GetRootAsITrapDefenseConditionStepLoadAndRestoreMap(ByteBuffer _bb, ITrapDefenseConditionStepLoadAndRestoreMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseConditionStepLoadAndRestoreMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
