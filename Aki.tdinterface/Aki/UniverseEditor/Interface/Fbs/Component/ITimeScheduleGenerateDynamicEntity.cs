using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleGenerateDynamicEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITimeScheduleFixedIntervalRefresh? GenerateParams
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScheduleFixedIntervalRefresh).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITimeScheduleEntityTemplateNpcSource? NpcSource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScheduleEntityTemplateNpcSource).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ITimeScheduleGenerateDynamicEntity GetRootAsITimeScheduleGenerateDynamicEntity(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleGenerateDynamicEntity(_bb, default);
	}

	public static ITimeScheduleGenerateDynamicEntity GetRootAsITimeScheduleGenerateDynamicEntity(ByteBuffer _bb, ITimeScheduleGenerateDynamicEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleGenerateDynamicEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
