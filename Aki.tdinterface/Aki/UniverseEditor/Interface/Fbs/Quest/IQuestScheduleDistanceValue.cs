using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleDistanceValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public Aki.UniverseEditor.Interface.Fbs.Action.IPosA? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(Aki.UniverseEditor.Interface.Fbs.Action.IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EDistanceMeasureMode DistanceMeasureMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EDistanceMeasureMode.Horizontal;
			}
			return (EDistanceMeasureMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IQuestScheduleDistanceValue GetRootAsIQuestScheduleDistanceValue(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleDistanceValue(_bb, default);
	}

	public static IQuestScheduleDistanceValue GetRootAsIQuestScheduleDistanceValue(ByteBuffer _bb, IQuestScheduleDistanceValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleDistanceValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
