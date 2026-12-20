using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleUiType UiType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleUiType.Task;
			}
			return (EQuestScheduleUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IQuestScheduleMainTitle? MainTitle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestScheduleMainTitle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SubTitlesLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ITrackTarget? TrackTarget
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayTrackRadius? TrackRadius
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayTrackRadius).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IQuestScheduleConfig GetRootAsIQuestScheduleConfig(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleConfig(_bb, default);
	}

	public static IQuestScheduleConfig GetRootAsIQuestScheduleConfig(ByteBuffer _bb, IQuestScheduleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IQuestScheduleSubTitle? SubTitles(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IQuestScheduleSubTitle).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
