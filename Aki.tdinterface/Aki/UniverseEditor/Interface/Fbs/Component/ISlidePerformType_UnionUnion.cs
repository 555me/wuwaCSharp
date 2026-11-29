using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISlidePerformType_UnionUnion
{
	public ISlidePerformType_Union Type { get; set; }

	public object Value { get; set; }

	public ISlidePerformType_UnionUnion()
	{
		Type = ISlidePerformType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISlidePerformTypeT AsISlidePerformType()
	{
		return As<ISlidePerformTypeT>();
	}

	public static ISlidePerformType_UnionUnion FromISlidePerformType(ISlidePerformTypeT _islideperformtype)
	{
		return new ISlidePerformType_UnionUnion
		{
			Type = ISlidePerformType_Union.ISlidePerformType,
			Value = _islideperformtype
		};
	}

	public ISlopeSlidePerformT AsISlopeSlidePerform()
	{
		return As<ISlopeSlidePerformT>();
	}

	public static ISlidePerformType_UnionUnion FromISlopeSlidePerform(ISlopeSlidePerformT _islopeslideperform)
	{
		return new ISlidePerformType_UnionUnion
		{
			Type = ISlidePerformType_Union.ISlopeSlidePerform,
			Value = _islopeslideperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISlidePerformType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISlidePerformType_Union.ISlidePerformType => ISlidePerformType.Pack(builder, _o.AsISlidePerformType()).Value, 
			ISlidePerformType_Union.ISlopeSlidePerform => ISlopeSlidePerform.Pack(builder, _o.AsISlopeSlidePerform()).Value, 
			_ => 0, 
		};
	}
}
