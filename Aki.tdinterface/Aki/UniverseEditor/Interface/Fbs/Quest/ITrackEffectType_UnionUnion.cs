using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackEffectType_UnionUnion
{
	public ITrackEffectType_Union Type { get; set; }

	public object Value { get; set; }

	public ITrackEffectType_UnionUnion()
	{
		Type = ITrackEffectType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrackEffectTypeT AsITrackEffectType()
	{
		return As<ITrackEffectTypeT>();
	}

	public static ITrackEffectType_UnionUnion FromITrackEffectType(ITrackEffectTypeT _itrackeffecttype)
	{
		return new ITrackEffectType_UnionUnion
		{
			Type = ITrackEffectType_Union.ITrackEffectType,
			Value = _itrackeffecttype
		};
	}

	public ITrackEffectAutoChangeT AsITrackEffectAutoChange()
	{
		return As<ITrackEffectAutoChangeT>();
	}

	public static ITrackEffectType_UnionUnion FromITrackEffectAutoChange(ITrackEffectAutoChangeT _itrackeffectautochange)
	{
		return new ITrackEffectType_UnionUnion
		{
			Type = ITrackEffectType_Union.ITrackEffectAutoChange,
			Value = _itrackeffectautochange
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrackEffectType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrackEffectType_Union.ITrackEffectType => ITrackEffectType.Pack(builder, _o.AsITrackEffectType()).Value, 
			ITrackEffectType_Union.ITrackEffectAutoChange => ITrackEffectAutoChange.Pack(builder, _o.AsITrackEffectAutoChange()).Value, 
			_ => 0, 
		};
	}
}
