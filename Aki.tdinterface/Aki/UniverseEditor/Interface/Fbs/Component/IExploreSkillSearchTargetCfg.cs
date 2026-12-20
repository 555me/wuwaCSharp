using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillSearchTargetCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillSearchTargetCfg Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillSearchTargetCfg.AngleWeight;
			}
			return (EExploreSkillSearchTargetCfg)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExploreSkillSearchTargetCfg GetRootAsIExploreSkillSearchTargetCfg(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillSearchTargetCfg(_bb, default);
	}

	public static IExploreSkillSearchTargetCfg GetRootAsIExploreSkillSearchTargetCfg(ByteBuffer _bb, IExploreSkillSearchTargetCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillSearchTargetCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
