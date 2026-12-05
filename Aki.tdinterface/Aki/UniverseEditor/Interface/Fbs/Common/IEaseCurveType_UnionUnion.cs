using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IEaseCurveType_UnionUnion
{
	public IEaseCurveType_Union Type { get; set; }

	public object Value { get; set; }

	public IEaseCurveType_UnionUnion()
	{
		Type = IEaseCurveType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEaseCurveTypeT AsIEaseCurveType()
	{
		return As<IEaseCurveTypeT>();
	}

	public static IEaseCurveType_UnionUnion FromIEaseCurveType(IEaseCurveTypeT _ieasecurvetype)
	{
		return new IEaseCurveType_UnionUnion
		{
			Type = IEaseCurveType_Union.IEaseCurveType,
			Value = _ieasecurvetype
		};
	}

	public IEaseCurvePresetT AsIEaseCurvePreset()
	{
		return As<IEaseCurvePresetT>();
	}

	public static IEaseCurveType_UnionUnion FromIEaseCurvePreset(IEaseCurvePresetT _ieasecurvepreset)
	{
		return new IEaseCurveType_UnionUnion
		{
			Type = IEaseCurveType_Union.IEaseCurvePreset,
			Value = _ieasecurvepreset
		};
	}

	public IEaseCurveCustomT AsIEaseCurveCustom()
	{
		return As<IEaseCurveCustomT>();
	}

	public static IEaseCurveType_UnionUnion FromIEaseCurveCustom(IEaseCurveCustomT _ieasecurvecustom)
	{
		return new IEaseCurveType_UnionUnion
		{
			Type = IEaseCurveType_Union.IEaseCurveCustom,
			Value = _ieasecurvecustom
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEaseCurveType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEaseCurveType_Union.IEaseCurveType => IEaseCurveType.Pack(builder, _o.AsIEaseCurveType()).Value, 
			IEaseCurveType_Union.IEaseCurvePreset => IEaseCurvePreset.Pack(builder, _o.AsIEaseCurvePreset()).Value, 
			IEaseCurveType_Union.IEaseCurveCustom => IEaseCurveCustom.Pack(builder, _o.AsIEaseCurveCustom()).Value, 
			_ => 0, 
		};
	}
}
