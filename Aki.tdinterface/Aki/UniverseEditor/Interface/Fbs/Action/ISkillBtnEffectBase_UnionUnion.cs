using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISkillBtnEffectBase_UnionUnion
{
	public ISkillBtnEffectBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISkillBtnEffectBase_UnionUnion()
	{
		Type = ISkillBtnEffectBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISkillBtnEffectBaseT AsISkillBtnEffectBase()
	{
		return As<ISkillBtnEffectBaseT>();
	}

	public static ISkillBtnEffectBase_UnionUnion FromISkillBtnEffectBase(ISkillBtnEffectBaseT _iskillbtneffectbase)
	{
		return new ISkillBtnEffectBase_UnionUnion
		{
			Type = ISkillBtnEffectBase_Union.ISkillBtnEffectBase,
			Value = _iskillbtneffectbase
		};
	}

	public IMusicBattleBtnEffectT AsIMusicBattleBtnEffect()
	{
		return As<IMusicBattleBtnEffectT>();
	}

	public static ISkillBtnEffectBase_UnionUnion FromIMusicBattleBtnEffect(IMusicBattleBtnEffectT _imusicbattlebtneffect)
	{
		return new ISkillBtnEffectBase_UnionUnion
		{
			Type = ISkillBtnEffectBase_Union.IMusicBattleBtnEffect,
			Value = _imusicbattlebtneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISkillBtnEffectBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISkillBtnEffectBase_Union.ISkillBtnEffectBase => ISkillBtnEffectBase.Pack(builder, _o.AsISkillBtnEffectBase()).Value, 
			ISkillBtnEffectBase_Union.IMusicBattleBtnEffect => IMusicBattleBtnEffect.Pack(builder, _o.AsIMusicBattleBtnEffect()).Value, 
			_ => 0, 
		};
	}
}
