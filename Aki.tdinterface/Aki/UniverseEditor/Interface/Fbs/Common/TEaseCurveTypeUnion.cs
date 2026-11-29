using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TEaseCurveTypeUnion
{
	public TEaseCurveType Type { get; set; }

	public object Value { get; set; }

	public TEaseCurveTypeUnion()
	{
		Type = TEaseCurveType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEaseCurveCustomT AsIEaseCurveCustom()
	{
		return As<IEaseCurveCustomT>();
	}

	public static TEaseCurveTypeUnion FromIEaseCurveCustom(IEaseCurveCustomT _ieasecurvecustom)
	{
		return new TEaseCurveTypeUnion
		{
			Type = TEaseCurveType.IEaseCurveCustom,
			Value = _ieasecurvecustom
		};
	}

	public IEaseCurvePresetT AsIEaseCurvePreset()
	{
		return As<IEaseCurvePresetT>();
	}

	public static TEaseCurveTypeUnion FromIEaseCurvePreset(IEaseCurvePresetT _ieasecurvepreset)
	{
		return new TEaseCurveTypeUnion
		{
			Type = TEaseCurveType.IEaseCurvePreset,
			Value = _ieasecurvepreset
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEaseCurveTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEaseCurveType.IEaseCurveCustom => IEaseCurveCustom.Pack(builder, _o.AsIEaseCurveCustom()).Value, 
			TEaseCurveType.IEaseCurvePreset => IEaseCurvePreset.Pack(builder, _o.AsIEaseCurvePreset()).Value, 
			_ => 0, 
		};
	}
}
