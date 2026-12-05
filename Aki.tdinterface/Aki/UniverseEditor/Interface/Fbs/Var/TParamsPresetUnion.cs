using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TParamsPresetUnion
{
	public TParamsPreset Type { get; set; }

	public object Value { get; set; }

	public TParamsPresetUnion()
	{
		Type = TParamsPreset.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDecalParamsT AsIDecalParams()
	{
		return As<IDecalParamsT>();
	}

	public static TParamsPresetUnion FromIDecalParams(IDecalParamsT _idecalparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.IDecalParams,
			Value = _idecalparams
		};
	}

	public IEnergyFishParamsT AsIEnergyFishParams()
	{
		return As<IEnergyFishParamsT>();
	}

	public static TParamsPresetUnion FromIEnergyFishParams(IEnergyFishParamsT _ienergyfishparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.IEnergyFishParams,
			Value = _ienergyfishparams
		};
	}

	public IFireBoxLampParamsT AsIFireBoxLampParams()
	{
		return As<IFireBoxLampParamsT>();
	}

	public static TParamsPresetUnion FromIFireBoxLampParams(IFireBoxLampParamsT _ifireboxlampparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.IFireBoxLampParams,
			Value = _ifireboxlampparams
		};
	}

	public IFishParamsT AsIFishParams()
	{
		return As<IFishParamsT>();
	}

	public static TParamsPresetUnion FromIFishParams(IFishParamsT _ifishparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.IFishParams,
			Value = _ifishparams
		};
	}

	public ILightPlateParamsT AsILightPlateParams()
	{
		return As<ILightPlateParamsT>();
	}

	public static TParamsPresetUnion FromILightPlateParams(ILightPlateParamsT _ilightplateparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.ILightPlateParams,
			Value = _ilightplateparams
		};
	}

	public IRushWarningEffectParamsT AsIRushWarningEffectParams()
	{
		return As<IRushWarningEffectParamsT>();
	}

	public static TParamsPresetUnion FromIRushWarningEffectParams(IRushWarningEffectParamsT _irushwarningeffectparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.IRushWarningEffectParams,
			Value = _irushwarningeffectparams
		};
	}

	public IScoreDisplayMaterialParamsT AsIScoreDisplayMaterialParams()
	{
		return As<IScoreDisplayMaterialParamsT>();
	}

	public static TParamsPresetUnion FromIScoreDisplayMaterialParams(IScoreDisplayMaterialParamsT _iscoredisplaymaterialparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.IScoreDisplayMaterialParams,
			Value = _iscoredisplaymaterialparams
		};
	}

	public ITimeDisplayMaterialParamsT AsITimeDisplayMaterialParams()
	{
		return As<ITimeDisplayMaterialParamsT>();
	}

	public static TParamsPresetUnion FromITimeDisplayMaterialParams(ITimeDisplayMaterialParamsT _itimedisplaymaterialparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.ITimeDisplayMaterialParams,
			Value = _itimedisplaymaterialparams
		};
	}

	public IWoodenBoxProliferateParamsT AsIWoodenBoxProliferateParams()
	{
		return As<IWoodenBoxProliferateParamsT>();
	}

	public static TParamsPresetUnion FromIWoodenBoxProliferateParams(IWoodenBoxProliferateParamsT _iwoodenboxproliferateparams)
	{
		return new TParamsPresetUnion
		{
			Type = TParamsPreset.IWoodenBoxProliferateParams,
			Value = _iwoodenboxproliferateparams
		};
	}

	public static int Pack(FlatBufferBuilder builder, TParamsPresetUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TParamsPreset.IDecalParams => IDecalParams.Pack(builder, _o.AsIDecalParams()).Value, 
			TParamsPreset.IEnergyFishParams => IEnergyFishParams.Pack(builder, _o.AsIEnergyFishParams()).Value, 
			TParamsPreset.IFireBoxLampParams => IFireBoxLampParams.Pack(builder, _o.AsIFireBoxLampParams()).Value, 
			TParamsPreset.IFishParams => IFishParams.Pack(builder, _o.AsIFishParams()).Value, 
			TParamsPreset.ILightPlateParams => ILightPlateParams.Pack(builder, _o.AsILightPlateParams()).Value, 
			TParamsPreset.IRushWarningEffectParams => IRushWarningEffectParams.Pack(builder, _o.AsIRushWarningEffectParams()).Value, 
			TParamsPreset.IScoreDisplayMaterialParams => IScoreDisplayMaterialParams.Pack(builder, _o.AsIScoreDisplayMaterialParams()).Value, 
			TParamsPreset.ITimeDisplayMaterialParams => ITimeDisplayMaterialParams.Pack(builder, _o.AsITimeDisplayMaterialParams()).Value, 
			TParamsPreset.IWoodenBoxProliferateParams => IWoodenBoxProliferateParams.Pack(builder, _o.AsIWoodenBoxProliferateParams()).Value, 
			_ => 0, 
		};
	}
}
