using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionType_UnionUnion
{
	public ITeleportTransitionType_Union Type { get; set; }

	public object Value { get; set; }

	public ITeleportTransitionType_UnionUnion()
	{
		Type = ITeleportTransitionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeleportTransitionTypeT AsITeleportTransitionType()
	{
		return As<ITeleportTransitionTypeT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionType(ITeleportTransitionTypeT _iteleporttransitiontype)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionType,
			Value = _iteleporttransitiontype
		};
	}

	public ITeleportTransitionWithMp4T AsITeleportTransitionWithMp4()
	{
		return As<ITeleportTransitionWithMp4T>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithMp4(ITeleportTransitionWithMp4T _iteleporttransitionwithmp4)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithMp4,
			Value = _iteleporttransitionwithmp4
		};
	}

	public ITeleportTransitionWithEffectT AsITeleportTransitionWithEffect()
	{
		return As<ITeleportTransitionWithEffectT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithEffect(ITeleportTransitionWithEffectT _iteleporttransitionwitheffect)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithEffect,
			Value = _iteleporttransitionwitheffect
		};
	}

	public ITeleportTransitionWithCenterTextT AsITeleportTransitionWithCenterText()
	{
		return As<ITeleportTransitionWithCenterTextT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithCenterText(ITeleportTransitionWithCenterTextT _iteleporttransitionwithcentertext)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithCenterText,
			Value = _iteleporttransitionwithcentertext
		};
	}

	public ITeleportTransitionWithFadeInScreenT AsITeleportTransitionWithFadeInScreen()
	{
		return As<ITeleportTransitionWithFadeInScreenT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithFadeInScreen(ITeleportTransitionWithFadeInScreenT _iteleporttransitionwithfadeinscreen)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithFadeInScreen,
			Value = _iteleporttransitionwithfadeinscreen
		};
	}

	public ITeleportTransitionInDigitalScreenT AsITeleportTransitionInDigitalScreen()
	{
		return As<ITeleportTransitionInDigitalScreenT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionInDigitalScreen(ITeleportTransitionInDigitalScreenT _iteleporttransitionindigitalscreen)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionInDigitalScreen,
			Value = _iteleporttransitionindigitalscreen
		};
	}

	public ITeleportTransitionWithCustomLoadingT AsITeleportTransitionWithCustomLoading()
	{
		return As<ITeleportTransitionWithCustomLoadingT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithCustomLoading(ITeleportTransitionWithCustomLoadingT _iteleporttransitionwithcustomloading)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithCustomLoading,
			Value = _iteleporttransitionwithcustomloading
		};
	}

	public ITeleportTransitionWithSpecialCustomLoadingT AsITeleportTransitionWithSpecialCustomLoading()
	{
		return As<ITeleportTransitionWithSpecialCustomLoadingT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithSpecialCustomLoading(ITeleportTransitionWithSpecialCustomLoadingT _iteleporttransitionwithspecialcustomloading)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithSpecialCustomLoading,
			Value = _iteleporttransitionwithspecialcustomloading
		};
	}

	public ITeleportTransitionWithPlayFlowT AsITeleportTransitionWithPlayFlow()
	{
		return As<ITeleportTransitionWithPlayFlowT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithPlayFlow(ITeleportTransitionWithPlayFlowT _iteleporttransitionwithplayflow)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithPlayFlow,
			Value = _iteleporttransitionwithplayflow
		};
	}

	public ITeleportTransitionWithCustomScreenT AsITeleportTransitionWithCustomScreen()
	{
		return As<ITeleportTransitionWithCustomScreenT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithCustomScreen(ITeleportTransitionWithCustomScreenT _iteleporttransitionwithcustomscreen)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithCustomScreen,
			Value = _iteleporttransitionwithcustomscreen
		};
	}

	public ITeleportTransitionInSeamlessTypeT AsITeleportTransitionInSeamlessType()
	{
		return As<ITeleportTransitionInSeamlessTypeT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionInSeamlessType(ITeleportTransitionInSeamlessTypeT _iteleporttransitioninseamlesstype)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionInSeamlessType,
			Value = _iteleporttransitioninseamlesstype
		};
	}

	public ITeleportTransitionWithCharacterDisplayT AsITeleportTransitionWithCharacterDisplay()
	{
		return As<ITeleportTransitionWithCharacterDisplayT>();
	}

	public static ITeleportTransitionType_UnionUnion FromITeleportTransitionWithCharacterDisplay(ITeleportTransitionWithCharacterDisplayT _iteleporttransitionwithcharacterdisplay)
	{
		return new ITeleportTransitionType_UnionUnion
		{
			Type = ITeleportTransitionType_Union.ITeleportTransitionWithCharacterDisplay,
			Value = _iteleporttransitionwithcharacterdisplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeleportTransitionType_UnionUnion _o)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeleportTransitionType_Union.ITeleportTransitionType => ITeleportTransitionType.Pack(builder, _o.AsITeleportTransitionType()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithMp4 => ITeleportTransitionWithMp4.Pack(builder, _o.AsITeleportTransitionWithMp4()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithEffect => ITeleportTransitionWithEffect.Pack(builder, _o.AsITeleportTransitionWithEffect()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithCenterText => ITeleportTransitionWithCenterText.Pack(builder, _o.AsITeleportTransitionWithCenterText()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithFadeInScreen => ITeleportTransitionWithFadeInScreen.Pack(builder, _o.AsITeleportTransitionWithFadeInScreen()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionInDigitalScreen => ITeleportTransitionInDigitalScreen.Pack(builder, _o.AsITeleportTransitionInDigitalScreen()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithCustomLoading => ITeleportTransitionWithCustomLoading.Pack(builder, _o.AsITeleportTransitionWithCustomLoading()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithSpecialCustomLoading => ITeleportTransitionWithSpecialCustomLoading.Pack(builder, _o.AsITeleportTransitionWithSpecialCustomLoading()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithPlayFlow => ITeleportTransitionWithPlayFlow.Pack(builder, _o.AsITeleportTransitionWithPlayFlow()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithCustomScreen => ITeleportTransitionWithCustomScreen.Pack(builder, _o.AsITeleportTransitionWithCustomScreen()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionInSeamlessType => ITeleportTransitionInSeamlessType.Pack(builder, _o.AsITeleportTransitionInSeamlessType()).Value, 
			ITeleportTransitionType_Union.ITeleportTransitionWithCharacterDisplay => ITeleportTransitionWithCharacterDisplay.Pack(builder, _o.AsITeleportTransitionWithCharacterDisplay()).Value, 
			_ => 0, 
		};
	}
}
