using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TEnableFunctionRestrictionUnion
{
	public TEnableFunctionRestriction Type { get; set; }

	public object Value { get; set; }

	public TEnableFunctionRestrictionUnion()
	{
		Type = TEnableFunctionRestriction.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractiveItemsFunctionT AsIInteractiveItemsFunction()
	{
		return As<IInteractiveItemsFunctionT>();
	}

	public static TEnableFunctionRestrictionUnion FromIInteractiveItemsFunction(IInteractiveItemsFunctionT _iinteractiveitemsfunction)
	{
		return new TEnableFunctionRestrictionUnion
		{
			Type = TEnableFunctionRestriction.IInteractiveItemsFunction,
			Value = _iinteractiveitemsfunction
		};
	}

	public IMotorRadioUiFunctionT AsIMotorRadioUiFunction()
	{
		return As<IMotorRadioUiFunctionT>();
	}

	public static TEnableFunctionRestrictionUnion FromIMotorRadioUiFunction(IMotorRadioUiFunctionT _imotorradiouifunction)
	{
		return new TEnableFunctionRestrictionUnion
		{
			Type = TEnableFunctionRestriction.IMotorRadioUiFunction,
			Value = _imotorradiouifunction
		};
	}

	public ITeleportDungeonFunctionT AsITeleportDungeonFunction()
	{
		return As<ITeleportDungeonFunctionT>();
	}

	public static TEnableFunctionRestrictionUnion FromITeleportDungeonFunction(ITeleportDungeonFunctionT _iteleportdungeonfunction)
	{
		return new TEnableFunctionRestrictionUnion
		{
			Type = TEnableFunctionRestriction.ITeleportDungeonFunction,
			Value = _iteleportdungeonfunction
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEnableFunctionRestrictionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEnableFunctionRestriction.IInteractiveItemsFunction => IInteractiveItemsFunction.Pack(builder, _o.AsIInteractiveItemsFunction()).Value, 
			TEnableFunctionRestriction.IMotorRadioUiFunction => IMotorRadioUiFunction.Pack(builder, _o.AsIMotorRadioUiFunction()).Value, 
			TEnableFunctionRestriction.ITeleportDungeonFunction => ITeleportDungeonFunction.Pack(builder, _o.AsITeleportDungeonFunction()).Value, 
			_ => 0, 
		};
	}
}
