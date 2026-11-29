using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillSearchTargetCfg_UnionUnion
{
	public IExploreSkillSearchTargetCfg_Union Type { get; set; }

	public object Value { get; set; }

	public IExploreSkillSearchTargetCfg_UnionUnion()
	{
		Type = IExploreSkillSearchTargetCfg_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExploreSkillSearchTargetCfgT AsIExploreSkillSearchTargetCfg()
	{
		return As<IExploreSkillSearchTargetCfgT>();
	}

	public static IExploreSkillSearchTargetCfg_UnionUnion FromIExploreSkillSearchTargetCfg(IExploreSkillSearchTargetCfgT _iexploreskillsearchtargetcfg)
	{
		return new IExploreSkillSearchTargetCfg_UnionUnion
		{
			Type = IExploreSkillSearchTargetCfg_Union.IExploreSkillSearchTargetCfg,
			Value = _iexploreskillsearchtargetcfg
		};
	}

	public IAngleWeightT AsIAngleWeight()
	{
		return As<IAngleWeightT>();
	}

	public static IExploreSkillSearchTargetCfg_UnionUnion FromIAngleWeight(IAngleWeightT _iangleweight)
	{
		return new IExploreSkillSearchTargetCfg_UnionUnion
		{
			Type = IExploreSkillSearchTargetCfg_Union.IAngleWeight,
			Value = _iangleweight
		};
	}

	public IEnterScreenWeightT AsIEnterScreenWeight()
	{
		return As<IEnterScreenWeightT>();
	}

	public static IExploreSkillSearchTargetCfg_UnionUnion FromIEnterScreenWeight(IEnterScreenWeightT _ienterscreenweight)
	{
		return new IExploreSkillSearchTargetCfg_UnionUnion
		{
			Type = IExploreSkillSearchTargetCfg_Union.IEnterScreenWeight,
			Value = _ienterscreenweight
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExploreSkillSearchTargetCfg_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExploreSkillSearchTargetCfg_Union.IExploreSkillSearchTargetCfg => IExploreSkillSearchTargetCfg.Pack(builder, _o.AsIExploreSkillSearchTargetCfg()).Value, 
			IExploreSkillSearchTargetCfg_Union.IAngleWeight => IAngleWeight.Pack(builder, _o.AsIAngleWeight()).Value, 
			IExploreSkillSearchTargetCfg_Union.IEnterScreenWeight => IEnterScreenWeight.Pack(builder, _o.AsIEnterScreenWeight()).Value, 
			_ => 0, 
		};
	}
}
