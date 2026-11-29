using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetGlobalTimeScaleType_UnionUnion
{
	public ISetGlobalTimeScaleType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetGlobalTimeScaleType_UnionUnion()
	{
		Type = ISetGlobalTimeScaleType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetGlobalTimeScaleTypeT AsISetGlobalTimeScaleType()
	{
		return As<ISetGlobalTimeScaleTypeT>();
	}

	public static ISetGlobalTimeScaleType_UnionUnion FromISetGlobalTimeScaleType(ISetGlobalTimeScaleTypeT _isetglobaltimescaletype)
	{
		return new ISetGlobalTimeScaleType_UnionUnion
		{
			Type = ISetGlobalTimeScaleType_Union.ISetGlobalTimeScaleType,
			Value = _isetglobaltimescaletype
		};
	}

	public IOpenGlobalTimeScaleT AsIOpenGlobalTimeScale()
	{
		return As<IOpenGlobalTimeScaleT>();
	}

	public static ISetGlobalTimeScaleType_UnionUnion FromIOpenGlobalTimeScale(IOpenGlobalTimeScaleT _iopenglobaltimescale)
	{
		return new ISetGlobalTimeScaleType_UnionUnion
		{
			Type = ISetGlobalTimeScaleType_Union.IOpenGlobalTimeScale,
			Value = _iopenglobaltimescale
		};
	}

	public ICloseGlobalTimeScaleT AsICloseGlobalTimeScale()
	{
		return As<ICloseGlobalTimeScaleT>();
	}

	public static ISetGlobalTimeScaleType_UnionUnion FromICloseGlobalTimeScale(ICloseGlobalTimeScaleT _icloseglobaltimescale)
	{
		return new ISetGlobalTimeScaleType_UnionUnion
		{
			Type = ISetGlobalTimeScaleType_Union.ICloseGlobalTimeScale,
			Value = _icloseglobaltimescale
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetGlobalTimeScaleType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetGlobalTimeScaleType_Union.ISetGlobalTimeScaleType => ISetGlobalTimeScaleType.Pack(builder, _o.AsISetGlobalTimeScaleType()).Value, 
			ISetGlobalTimeScaleType_Union.IOpenGlobalTimeScale => IOpenGlobalTimeScale.Pack(builder, _o.AsIOpenGlobalTimeScale()).Value, 
			ISetGlobalTimeScaleType_Union.ICloseGlobalTimeScale => ICloseGlobalTimeScale.Pack(builder, _o.AsICloseGlobalTimeScale()).Value, 
			_ => 0, 
		};
	}
}
