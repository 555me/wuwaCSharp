using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTeleportTransitionOptionUnion
{
	public TTeleportTransitionOption Type { get; set; }

	public object Value { get; set; }

	public TTeleportTransitionOptionUnion()
	{
		Type = TTeleportTransitionOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeleportTransitionInDigitalScreenT AsITeleportTransitionInDigitalScreen()
	{
		return As<ITeleportTransitionInDigitalScreenT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionInDigitalScreen(ITeleportTransitionInDigitalScreenT _iteleporttransitionindigitalscreen)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionInDigitalScreen,
			Value = _iteleporttransitionindigitalscreen
		};
	}

	public ITeleportTransitionInSeamlessTypeT AsITeleportTransitionInSeamlessType()
	{
		return As<ITeleportTransitionInSeamlessTypeT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionInSeamlessType(ITeleportTransitionInSeamlessTypeT _iteleporttransitioninseamlesstype)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionInSeamlessType,
			Value = _iteleporttransitioninseamlesstype
		};
	}

	public ITeleportTransitionWithCenterTextT AsITeleportTransitionWithCenterText()
	{
		return As<ITeleportTransitionWithCenterTextT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithCenterText(ITeleportTransitionWithCenterTextT _iteleporttransitionwithcentertext)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithCenterText,
			Value = _iteleporttransitionwithcentertext
		};
	}

	public ITeleportTransitionWithCharacterDisplayT AsITeleportTransitionWithCharacterDisplay()
	{
		return As<ITeleportTransitionWithCharacterDisplayT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithCharacterDisplay(ITeleportTransitionWithCharacterDisplayT _iteleporttransitionwithcharacterdisplay)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithCharacterDisplay,
			Value = _iteleporttransitionwithcharacterdisplay
		};
	}

	public ITeleportTransitionWithCustomLoadingT AsITeleportTransitionWithCustomLoading()
	{
		return As<ITeleportTransitionWithCustomLoadingT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithCustomLoading(ITeleportTransitionWithCustomLoadingT _iteleporttransitionwithcustomloading)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithCustomLoading,
			Value = _iteleporttransitionwithcustomloading
		};
	}

	public ITeleportTransitionWithCustomScreenT AsITeleportTransitionWithCustomScreen()
	{
		return As<ITeleportTransitionWithCustomScreenT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithCustomScreen(ITeleportTransitionWithCustomScreenT _iteleporttransitionwithcustomscreen)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithCustomScreen,
			Value = _iteleporttransitionwithcustomscreen
		};
	}

	public ITeleportTransitionWithEffectT AsITeleportTransitionWithEffect()
	{
		return As<ITeleportTransitionWithEffectT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithEffect(ITeleportTransitionWithEffectT _iteleporttransitionwitheffect)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithEffect,
			Value = _iteleporttransitionwitheffect
		};
	}

	public ITeleportTransitionWithFadeInScreenT AsITeleportTransitionWithFadeInScreen()
	{
		return As<ITeleportTransitionWithFadeInScreenT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithFadeInScreen(ITeleportTransitionWithFadeInScreenT _iteleporttransitionwithfadeinscreen)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithFadeInScreen,
			Value = _iteleporttransitionwithfadeinscreen
		};
	}

	public ITeleportTransitionWithMp4T AsITeleportTransitionWithMp4()
	{
		return As<ITeleportTransitionWithMp4T>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithMp4(ITeleportTransitionWithMp4T _iteleporttransitionwithmp4)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithMp4,
			Value = _iteleporttransitionwithmp4
		};
	}

	public ITeleportTransitionWithPlayFlowT AsITeleportTransitionWithPlayFlow()
	{
		return As<ITeleportTransitionWithPlayFlowT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithPlayFlow(ITeleportTransitionWithPlayFlowT _iteleporttransitionwithplayflow)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithPlayFlow,
			Value = _iteleporttransitionwithplayflow
		};
	}

	public ITeleportTransitionWithSpecialCustomLoadingT AsITeleportTransitionWithSpecialCustomLoading()
	{
		return As<ITeleportTransitionWithSpecialCustomLoadingT>();
	}

	public static TTeleportTransitionOptionUnion FromITeleportTransitionWithSpecialCustomLoading(ITeleportTransitionWithSpecialCustomLoadingT _iteleporttransitionwithspecialcustomloading)
	{
		return new TTeleportTransitionOptionUnion
		{
			Type = TTeleportTransitionOption.ITeleportTransitionWithSpecialCustomLoading,
			Value = _iteleporttransitionwithspecialcustomloading
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTeleportTransitionOptionUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTeleportTransitionOption.ITeleportTransitionInDigitalScreen => ITeleportTransitionInDigitalScreen.Pack(builder, _o.AsITeleportTransitionInDigitalScreen()).Value, 
			TTeleportTransitionOption.ITeleportTransitionInSeamlessType => ITeleportTransitionInSeamlessType.Pack(builder, _o.AsITeleportTransitionInSeamlessType()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithCenterText => ITeleportTransitionWithCenterText.Pack(builder, _o.AsITeleportTransitionWithCenterText()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithCharacterDisplay => ITeleportTransitionWithCharacterDisplay.Pack(builder, _o.AsITeleportTransitionWithCharacterDisplay()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithCustomLoading => ITeleportTransitionWithCustomLoading.Pack(builder, _o.AsITeleportTransitionWithCustomLoading()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithCustomScreen => ITeleportTransitionWithCustomScreen.Pack(builder, _o.AsITeleportTransitionWithCustomScreen()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithEffect => ITeleportTransitionWithEffect.Pack(builder, _o.AsITeleportTransitionWithEffect()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithFadeInScreen => ITeleportTransitionWithFadeInScreen.Pack(builder, _o.AsITeleportTransitionWithFadeInScreen()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithMp4 => ITeleportTransitionWithMp4.Pack(builder, _o.AsITeleportTransitionWithMp4()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithPlayFlow => ITeleportTransitionWithPlayFlow.Pack(builder, _o.AsITeleportTransitionWithPlayFlow()).Value, 
			TTeleportTransitionOption.ITeleportTransitionWithSpecialCustomLoading => ITeleportTransitionWithSpecialCustomLoading.Pack(builder, _o.AsITeleportTransitionWithSpecialCustomLoading()).Value, 
			_ => 0, 
		};
	}
}
