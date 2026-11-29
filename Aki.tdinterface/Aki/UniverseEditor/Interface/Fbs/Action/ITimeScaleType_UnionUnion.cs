using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITimeScaleType_UnionUnion
{
	public ITimeScaleType_Union Type { get; set; }

	public object Value { get; set; }

	public ITimeScaleType_UnionUnion()
	{
		Type = ITimeScaleType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimeScaleTypeT AsITimeScaleType()
	{
		return As<ITimeScaleTypeT>();
	}

	public static ITimeScaleType_UnionUnion FromITimeScaleType(ITimeScaleTypeT _itimescaletype)
	{
		return new ITimeScaleType_UnionUnion
		{
			Type = ITimeScaleType_Union.ITimeScaleType,
			Value = _itimescaletype
		};
	}

	public ISetGlobalTimeScaleT AsISetGlobalTimeScale()
	{
		return As<ISetGlobalTimeScaleT>();
	}

	public static ITimeScaleType_UnionUnion FromISetGlobalTimeScale(ISetGlobalTimeScaleT _isetglobaltimescale)
	{
		return new ITimeScaleType_UnionUnion
		{
			Type = ITimeScaleType_Union.ISetGlobalTimeScale,
			Value = _isetglobaltimescale
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITimeScaleType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITimeScaleType_Union.ITimeScaleType => ITimeScaleType.Pack(builder, _o.AsITimeScaleType()).Value, 
			ITimeScaleType_Union.ISetGlobalTimeScale => ISetGlobalTimeScale.Pack(builder, _o.AsISetGlobalTimeScale()).Value, 
			_ => 0, 
		};
	}
}
