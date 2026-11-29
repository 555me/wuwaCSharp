using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractEffect_UnionUnion
{
	public IInteractEffect_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractEffect_UnionUnion()
	{
		Type = IInteractEffect_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractEffectT AsIInteractEffect()
	{
		return As<IInteractEffectT>();
	}

	public static IInteractEffect_UnionUnion FromIInteractEffect(IInteractEffectT _iinteracteffect)
	{
		return new IInteractEffect_UnionUnion
		{
			Type = IInteractEffect_Union.IInteractEffect,
			Value = _iinteracteffect
		};
	}

	public IModifyTipTextT AsIModifyTipText()
	{
		return As<IModifyTipTextT>();
	}

	public static IInteractEffect_UnionUnion FromIModifyTipText(IModifyTipTextT _imodifytiptext)
	{
		return new IInteractEffect_UnionUnion
		{
			Type = IInteractEffect_Union.IModifyTipText,
			Value = _imodifytiptext
		};
	}

	public IExecuteTagT AsIExecuteTag()
	{
		return As<IExecuteTagT>();
	}

	public static IInteractEffect_UnionUnion FromIExecuteTag(IExecuteTagT _iexecutetag)
	{
		return new IInteractEffect_UnionUnion
		{
			Type = IInteractEffect_Union.IExecuteTag,
			Value = _iexecutetag
		};
	}

	public ITriggerDialoguesT AsITriggerDialogues()
	{
		return As<ITriggerDialoguesT>();
	}

	public static IInteractEffect_UnionUnion FromITriggerDialogues(ITriggerDialoguesT _itriggerdialogues)
	{
		return new IInteractEffect_UnionUnion
		{
			Type = IInteractEffect_Union.ITriggerDialogues,
			Value = _itriggerdialogues
		};
	}

	public ITriggerVoiceDialoguesT AsITriggerVoiceDialogues()
	{
		return As<ITriggerVoiceDialoguesT>();
	}

	public static IInteractEffect_UnionUnion FromITriggerVoiceDialogues(ITriggerVoiceDialoguesT _itriggervoicedialogues)
	{
		return new IInteractEffect_UnionUnion
		{
			Type = IInteractEffect_Union.ITriggerVoiceDialogues,
			Value = _itriggervoicedialogues
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractEffect_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractEffect_Union.IInteractEffect => IInteractEffect.Pack(builder, _o.AsIInteractEffect()).Value, 
			IInteractEffect_Union.IModifyTipText => IModifyTipText.Pack(builder, _o.AsIModifyTipText()).Value, 
			IInteractEffect_Union.IExecuteTag => IExecuteTag.Pack(builder, _o.AsIExecuteTag()).Value, 
			IInteractEffect_Union.ITriggerDialogues => ITriggerDialogues.Pack(builder, _o.AsITriggerDialogues()).Value, 
			IInteractEffect_Union.ITriggerVoiceDialogues => ITriggerVoiceDialogues.Pack(builder, _o.AsITriggerVoiceDialogues()).Value, 
			_ => 0, 
		};
	}
}
