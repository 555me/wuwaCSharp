using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStartSlidePerformType_UnionUnion
{
	public IStartSlidePerformType_Union Type { get; set; }

	public object Value { get; set; }

	public IStartSlidePerformType_UnionUnion()
	{
		Type = IStartSlidePerformType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStartSlidePerformTypeT AsIStartSlidePerformType()
	{
		return As<IStartSlidePerformTypeT>();
	}

	public static IStartSlidePerformType_UnionUnion FromIStartSlidePerformType(IStartSlidePerformTypeT _istartslideperformtype)
	{
		return new IStartSlidePerformType_UnionUnion
		{
			Type = IStartSlidePerformType_Union.IStartSlidePerformType,
			Value = _istartslideperformtype
		};
	}

	public ISlopeSlidePerformStartT AsISlopeSlidePerformStart()
	{
		return As<ISlopeSlidePerformStartT>();
	}

	public static IStartSlidePerformType_UnionUnion FromISlopeSlidePerformStart(ISlopeSlidePerformStartT _islopeslideperformstart)
	{
		return new IStartSlidePerformType_UnionUnion
		{
			Type = IStartSlidePerformType_Union.ISlopeSlidePerformStart,
			Value = _islopeslideperformstart
		};
	}

	public static int Pack(FlatBufferBuilder builder, IStartSlidePerformType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IStartSlidePerformType_Union.IStartSlidePerformType => IStartSlidePerformType.Pack(builder, _o.AsIStartSlidePerformType()).Value, 
			IStartSlidePerformType_Union.ISlopeSlidePerformStart => ISlopeSlidePerformStart.Pack(builder, _o.AsISlopeSlidePerformStart()).Value, 
			_ => 0, 
		};
	}
}
