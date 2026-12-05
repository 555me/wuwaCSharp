using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TInteractEffectUnion
{
	public TInteractEffect Type { get; set; }

	public object Value { get; set; }

	public TInteractEffectUnion()
	{
		Type = TInteractEffect.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExecuteTagT AsIExecuteTag()
	{
		return As<IExecuteTagT>();
	}

	public static TInteractEffectUnion FromIExecuteTag(IExecuteTagT _iexecutetag)
	{
		return new TInteractEffectUnion
		{
			Type = TInteractEffect.IExecuteTag,
			Value = _iexecutetag
		};
	}

	public IModifyTipTextT AsIModifyTipText()
	{
		return As<IModifyTipTextT>();
	}

	public static TInteractEffectUnion FromIModifyTipText(IModifyTipTextT _imodifytiptext)
	{
		return new TInteractEffectUnion
		{
			Type = TInteractEffect.IModifyTipText,
			Value = _imodifytiptext
		};
	}

	public ITriggerDialoguesT AsITriggerDialogues()
	{
		return As<ITriggerDialoguesT>();
	}

	public static TInteractEffectUnion FromITriggerDialogues(ITriggerDialoguesT _itriggerdialogues)
	{
		return new TInteractEffectUnion
		{
			Type = TInteractEffect.ITriggerDialogues,
			Value = _itriggerdialogues
		};
	}

	public ITriggerVoiceDialoguesT AsITriggerVoiceDialogues()
	{
		return As<ITriggerVoiceDialoguesT>();
	}

	public static TInteractEffectUnion FromITriggerVoiceDialogues(ITriggerVoiceDialoguesT _itriggervoicedialogues)
	{
		return new TInteractEffectUnion
		{
			Type = TInteractEffect.ITriggerVoiceDialogues,
			Value = _itriggervoicedialogues
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInteractEffectUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInteractEffect.IExecuteTag => IExecuteTag.Pack(builder, _o.AsIExecuteTag()).Value, 
			TInteractEffect.IModifyTipText => IModifyTipText.Pack(builder, _o.AsIModifyTipText()).Value, 
			TInteractEffect.ITriggerDialogues => ITriggerDialogues.Pack(builder, _o.AsITriggerDialogues()).Value, 
			TInteractEffect.ITriggerVoiceDialogues => ITriggerVoiceDialogues.Pack(builder, _o.AsITriggerVoiceDialogues()).Value, 
			_ => 0, 
		};
	}
}
