using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateRepPerfBase_UnionUnion
{
	public IStateRepPerfBase_Union Type { get; set; }

	public object Value { get; set; }

	public IStateRepPerfBase_UnionUnion()
	{
		Type = IStateRepPerfBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStateRepPerfBaseT AsIStateRepPerfBase()
	{
		return As<IStateRepPerfBaseT>();
	}

	public static IStateRepPerfBase_UnionUnion FromIStateRepPerfBase(IStateRepPerfBaseT _istaterepperfbase)
	{
		return new IStateRepPerfBase_UnionUnion
		{
			Type = IStateRepPerfBase_Union.IStateRepPerfBase,
			Value = _istaterepperfbase
		};
	}

	public IStateRepPerfSkillIdT AsIStateRepPerfSkillId()
	{
		return As<IStateRepPerfSkillIdT>();
	}

	public static IStateRepPerfBase_UnionUnion FromIStateRepPerfSkillId(IStateRepPerfSkillIdT _istaterepperfskillid)
	{
		return new IStateRepPerfBase_UnionUnion
		{
			Type = IStateRepPerfBase_Union.IStateRepPerfSkillId,
			Value = _istaterepperfskillid
		};
	}

	public IStateRepPerfMontagePathT AsIStateRepPerfMontagePath()
	{
		return As<IStateRepPerfMontagePathT>();
	}

	public static IStateRepPerfBase_UnionUnion FromIStateRepPerfMontagePath(IStateRepPerfMontagePathT _istaterepperfmontagepath)
	{
		return new IStateRepPerfBase_UnionUnion
		{
			Type = IStateRepPerfBase_Union.IStateRepPerfMontagePath,
			Value = _istaterepperfmontagepath
		};
	}

	public IStateRepPerfEffectsT AsIStateRepPerfEffects()
	{
		return As<IStateRepPerfEffectsT>();
	}

	public static IStateRepPerfBase_UnionUnion FromIStateRepPerfEffects(IStateRepPerfEffectsT _istaterepperfeffects)
	{
		return new IStateRepPerfBase_UnionUnion
		{
			Type = IStateRepPerfBase_Union.IStateRepPerfEffects,
			Value = _istaterepperfeffects
		};
	}

	public static int Pack(FlatBufferBuilder builder, IStateRepPerfBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IStateRepPerfBase_Union.IStateRepPerfBase => IStateRepPerfBase.Pack(builder, _o.AsIStateRepPerfBase()).Value, 
			IStateRepPerfBase_Union.IStateRepPerfSkillId => IStateRepPerfSkillId.Pack(builder, _o.AsIStateRepPerfSkillId()).Value, 
			IStateRepPerfBase_Union.IStateRepPerfMontagePath => IStateRepPerfMontagePath.Pack(builder, _o.AsIStateRepPerfMontagePath()).Value, 
			IStateRepPerfBase_Union.IStateRepPerfEffects => IStateRepPerfEffects.Pack(builder, _o.AsIStateRepPerfEffects()).Value, 
			_ => 0, 
		};
	}
}
