using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionConditionSolarSchool : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionConditionSystem Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionConditionSystem.SolarSchool;
			}
			return (ETalkOptionConditionSystem)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionGroupId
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

	public static ITalkOptionConditionSolarSchool GetRootAsITalkOptionConditionSolarSchool(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionConditionSolarSchool(_bb, default);
	}

	public static ITalkOptionConditionSolarSchool GetRootAsITalkOptionConditionSolarSchool(ByteBuffer _bb, ITalkOptionConditionSolarSchool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionConditionSolarSchool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
