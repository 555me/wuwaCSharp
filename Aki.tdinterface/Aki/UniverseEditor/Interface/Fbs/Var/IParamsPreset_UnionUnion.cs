using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IParamsPreset_UnionUnion
{
	public IParamsPreset_Union Type { get; set; }

	public object Value { get; set; }

	public IParamsPreset_UnionUnion()
	{
		Type = IParamsPreset_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IParamsPresetT AsIParamsPreset()
	{
		return As<IParamsPresetT>();
	}

	public static IParamsPreset_UnionUnion FromIParamsPreset(IParamsPresetT _iparamspreset)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IParamsPreset,
			Value = _iparamspreset
		};
	}

	public IDecalParamsT AsIDecalParams()
	{
		return As<IDecalParamsT>();
	}

	public static IParamsPreset_UnionUnion FromIDecalParams(IDecalParamsT _idecalparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IDecalParams,
			Value = _idecalparams
		};
	}

	public IRushWarningEffectParamsT AsIRushWarningEffectParams()
	{
		return As<IRushWarningEffectParamsT>();
	}

	public static IParamsPreset_UnionUnion FromIRushWarningEffectParams(IRushWarningEffectParamsT _irushwarningeffectparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IRushWarningEffectParams,
			Value = _irushwarningeffectparams
		};
	}

	public ITimeDisplayMaterialParamsT AsITimeDisplayMaterialParams()
	{
		return As<ITimeDisplayMaterialParamsT>();
	}

	public static IParamsPreset_UnionUnion FromITimeDisplayMaterialParams(ITimeDisplayMaterialParamsT _itimedisplaymaterialparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.ITimeDisplayMaterialParams,
			Value = _itimedisplaymaterialparams
		};
	}

	public IScoreDisplayMaterialParamsT AsIScoreDisplayMaterialParams()
	{
		return As<IScoreDisplayMaterialParamsT>();
	}

	public static IParamsPreset_UnionUnion FromIScoreDisplayMaterialParams(IScoreDisplayMaterialParamsT _iscoredisplaymaterialparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IScoreDisplayMaterialParams,
			Value = _iscoredisplaymaterialparams
		};
	}

	public ILightPlateParamsT AsILightPlateParams()
	{
		return As<ILightPlateParamsT>();
	}

	public static IParamsPreset_UnionUnion FromILightPlateParams(ILightPlateParamsT _ilightplateparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.ILightPlateParams,
			Value = _ilightplateparams
		};
	}

	public IFireBoxLampParamsT AsIFireBoxLampParams()
	{
		return As<IFireBoxLampParamsT>();
	}

	public static IParamsPreset_UnionUnion FromIFireBoxLampParams(IFireBoxLampParamsT _ifireboxlampparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IFireBoxLampParams,
			Value = _ifireboxlampparams
		};
	}

	public IWoodenBoxProliferateParamsT AsIWoodenBoxProliferateParams()
	{
		return As<IWoodenBoxProliferateParamsT>();
	}

	public static IParamsPreset_UnionUnion FromIWoodenBoxProliferateParams(IWoodenBoxProliferateParamsT _iwoodenboxproliferateparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IWoodenBoxProliferateParams,
			Value = _iwoodenboxproliferateparams
		};
	}

	public IFishParamsT AsIFishParams()
	{
		return As<IFishParamsT>();
	}

	public static IParamsPreset_UnionUnion FromIFishParams(IFishParamsT _ifishparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IFishParams,
			Value = _ifishparams
		};
	}

	public IEnergyFishParamsT AsIEnergyFishParams()
	{
		return As<IEnergyFishParamsT>();
	}

	public static IParamsPreset_UnionUnion FromIEnergyFishParams(IEnergyFishParamsT _ienergyfishparams)
	{
		return new IParamsPreset_UnionUnion
		{
			Type = IParamsPreset_Union.IEnergyFishParams,
			Value = _ienergyfishparams
		};
	}

	public static int Pack(FlatBufferBuilder builder, IParamsPreset_UnionUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IParamsPreset_Union.IParamsPreset => IParamsPreset.Pack(builder, _o.AsIParamsPreset()).Value, 
			IParamsPreset_Union.IDecalParams => IDecalParams.Pack(builder, _o.AsIDecalParams()).Value, 
			IParamsPreset_Union.IRushWarningEffectParams => IRushWarningEffectParams.Pack(builder, _o.AsIRushWarningEffectParams()).Value, 
			IParamsPreset_Union.ITimeDisplayMaterialParams => ITimeDisplayMaterialParams.Pack(builder, _o.AsITimeDisplayMaterialParams()).Value, 
			IParamsPreset_Union.IScoreDisplayMaterialParams => IScoreDisplayMaterialParams.Pack(builder, _o.AsIScoreDisplayMaterialParams()).Value, 
			IParamsPreset_Union.ILightPlateParams => ILightPlateParams.Pack(builder, _o.AsILightPlateParams()).Value, 
			IParamsPreset_Union.IFireBoxLampParams => IFireBoxLampParams.Pack(builder, _o.AsIFireBoxLampParams()).Value, 
			IParamsPreset_Union.IWoodenBoxProliferateParams => IWoodenBoxProliferateParams.Pack(builder, _o.AsIWoodenBoxProliferateParams()).Value, 
			IParamsPreset_Union.IFishParams => IFishParams.Pack(builder, _o.AsIFishParams()).Value, 
			IParamsPreset_Union.IEnergyFishParams => IEnergyFishParams.Pack(builder, _o.AsIEnergyFishParams()).Value, 
			_ => 0, 
		};
	}
}
