using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableFunction_UnionUnion
{
	public IEnableFunction_Union Type { get; set; }

	public object Value { get; set; }

	public IEnableFunction_UnionUnion()
	{
		Type = IEnableFunction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnableFunctionT AsIEnableFunction()
	{
		return As<IEnableFunctionT>();
	}

	public static IEnableFunction_UnionUnion FromIEnableFunction(IEnableFunctionT _ienablefunction)
	{
		return new IEnableFunction_UnionUnion
		{
			Type = IEnableFunction_Union.IEnableFunction,
			Value = _ienablefunction
		};
	}

	public ITeleportDungeonFunctionT AsITeleportDungeonFunction()
	{
		return As<ITeleportDungeonFunctionT>();
	}

	public static IEnableFunction_UnionUnion FromITeleportDungeonFunction(ITeleportDungeonFunctionT _iteleportdungeonfunction)
	{
		return new IEnableFunction_UnionUnion
		{
			Type = IEnableFunction_Union.ITeleportDungeonFunction,
			Value = _iteleportdungeonfunction
		};
	}

	public IMotorRadioUiFunctionT AsIMotorRadioUiFunction()
	{
		return As<IMotorRadioUiFunctionT>();
	}

	public static IEnableFunction_UnionUnion FromIMotorRadioUiFunction(IMotorRadioUiFunctionT _imotorradiouifunction)
	{
		return new IEnableFunction_UnionUnion
		{
			Type = IEnableFunction_Union.IMotorRadioUiFunction,
			Value = _imotorradiouifunction
		};
	}

	public IInteractiveItemsFunctionT AsIInteractiveItemsFunction()
	{
		return As<IInteractiveItemsFunctionT>();
	}

	public static IEnableFunction_UnionUnion FromIInteractiveItemsFunction(IInteractiveItemsFunctionT _iinteractiveitemsfunction)
	{
		return new IEnableFunction_UnionUnion
		{
			Type = IEnableFunction_Union.IInteractiveItemsFunction,
			Value = _iinteractiveitemsfunction
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnableFunction_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnableFunction_Union.IEnableFunction => IEnableFunction.Pack(builder, _o.AsIEnableFunction()).Value, 
			IEnableFunction_Union.ITeleportDungeonFunction => ITeleportDungeonFunction.Pack(builder, _o.AsITeleportDungeonFunction()).Value, 
			IEnableFunction_Union.IMotorRadioUiFunction => IMotorRadioUiFunction.Pack(builder, _o.AsIMotorRadioUiFunction()).Value, 
			IEnableFunction_Union.IInteractiveItemsFunction => IInteractiveItemsFunction.Pack(builder, _o.AsIInteractiveItemsFunction()).Value, 
			_ => 0, 
		};
	}
}
