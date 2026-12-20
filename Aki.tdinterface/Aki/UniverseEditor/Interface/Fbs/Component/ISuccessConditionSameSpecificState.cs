using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISuccessConditionSameSpecificState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetGearGroupSuccessCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetGearGroupSuccessCondition.SameSpecificState;
			}
			return (ETargetGearGroupSuccessCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static ISuccessConditionSameSpecificState GetRootAsISuccessConditionSameSpecificState(ByteBuffer _bb)
	{
		return GetRootAsISuccessConditionSameSpecificState(_bb, default);
	}

	public static ISuccessConditionSameSpecificState GetRootAsISuccessConditionSameSpecificState(ByteBuffer _bb, ISuccessConditionSameSpecificState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISuccessConditionSameSpecificState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
