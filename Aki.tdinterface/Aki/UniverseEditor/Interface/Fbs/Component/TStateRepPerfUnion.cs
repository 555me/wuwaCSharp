using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TStateRepPerfUnion
{
	public TStateRepPerf Type { get; set; }

	public object Value { get; set; }

	public TStateRepPerfUnion()
	{
		Type = TStateRepPerf.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStateRepPerfEffectsT AsIStateRepPerfEffects()
	{
		return As<IStateRepPerfEffectsT>();
	}

	public static TStateRepPerfUnion FromIStateRepPerfEffects(IStateRepPerfEffectsT _istaterepperfeffects)
	{
		return new TStateRepPerfUnion
		{
			Type = TStateRepPerf.IStateRepPerfEffects,
			Value = _istaterepperfeffects
		};
	}

	public IStateRepPerfMontagePathT AsIStateRepPerfMontagePath()
	{
		return As<IStateRepPerfMontagePathT>();
	}

	public static TStateRepPerfUnion FromIStateRepPerfMontagePath(IStateRepPerfMontagePathT _istaterepperfmontagepath)
	{
		return new TStateRepPerfUnion
		{
			Type = TStateRepPerf.IStateRepPerfMontagePath,
			Value = _istaterepperfmontagepath
		};
	}

	public IStateRepPerfSkillIdT AsIStateRepPerfSkillId()
	{
		return As<IStateRepPerfSkillIdT>();
	}

	public static TStateRepPerfUnion FromIStateRepPerfSkillId(IStateRepPerfSkillIdT _istaterepperfskillid)
	{
		return new TStateRepPerfUnion
		{
			Type = TStateRepPerf.IStateRepPerfSkillId,
			Value = _istaterepperfskillid
		};
	}

	public static int Pack(FlatBufferBuilder builder, TStateRepPerfUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TStateRepPerf.IStateRepPerfEffects => IStateRepPerfEffects.Pack(builder, _o.AsIStateRepPerfEffects()).Value, 
			TStateRepPerf.IStateRepPerfMontagePath => IStateRepPerfMontagePath.Pack(builder, _o.AsIStateRepPerfMontagePath()).Value, 
			TStateRepPerf.IStateRepPerfSkillId => IStateRepPerfSkillId.Pack(builder, _o.AsIStateRepPerfSkillId()).Value, 
			_ => 0, 
		};
	}
}
