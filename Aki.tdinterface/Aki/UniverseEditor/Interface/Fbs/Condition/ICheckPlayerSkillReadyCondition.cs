using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerSkillReadyCondition : IFlatbufferObject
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

	public TSkillReadyOption SkillOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSkillReadyOption.NONE;
			}
			return (TSkillReadyOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckPlayerSkillReadyCondition GetRootAsICheckPlayerSkillReadyCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerSkillReadyCondition(_bb, default);
	}

	public static ICheckPlayerSkillReadyCondition GetRootAsICheckPlayerSkillReadyCondition(ByteBuffer _bb, ICheckPlayerSkillReadyCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerSkillReadyCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SkillOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IESkillReady SkillOptionAsIESkillReady()
	{
		return this.SkillOption<IESkillReady>().Value;
	}

	public IUltimateSkillReady SkillOptionAsIUltimateSkillReady()
	{
		return this.SkillOption<IUltimateSkillReady>().Value;
	}

	public IVisionSkillReady SkillOptionAsIVisionSkillReady()
	{
		return this.SkillOption<IVisionSkillReady>().Value;
	}
}
