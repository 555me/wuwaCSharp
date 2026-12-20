using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateRepPerfItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string StateTag
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TStateRepPerf ReplacePerformanceType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TStateRepPerf.NONE;
			}
			return (TStateRepPerf)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IStateRepPerfItem GetRootAsIStateRepPerfItem(ByteBuffer _bb)
	{
		return GetRootAsIStateRepPerfItem(_bb, default);
	}

	public static IStateRepPerfItem GetRootAsIStateRepPerfItem(ByteBuffer _bb, IStateRepPerfItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateRepPerfItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ReplacePerformance<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IStateRepPerfEffects ReplacePerformanceAsIStateRepPerfEffects()
	{
		return this.ReplacePerformance<IStateRepPerfEffects>().Value;
	}

	public IStateRepPerfMontagePath ReplacePerformanceAsIStateRepPerfMontagePath()
	{
		return this.ReplacePerformance<IStateRepPerfMontagePath>().Value;
	}

	public IStateRepPerfSkillId ReplacePerformanceAsIStateRepPerfSkillId()
	{
		return this.ReplacePerformance<IStateRepPerfSkillId>().Value;
	}
}
