using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveMontageType_UnionUnion
{
	public ISplineMoveMontageType_Union Type { get; set; }

	public object Value { get; set; }

	public ISplineMoveMontageType_UnionUnion()
	{
		Type = ISplineMoveMontageType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISplineMoveMontageTypeT AsISplineMoveMontageType()
	{
		return As<ISplineMoveMontageTypeT>();
	}

	public static ISplineMoveMontageType_UnionUnion FromISplineMoveMontageType(ISplineMoveMontageTypeT _isplinemovemontagetype)
	{
		return new ISplineMoveMontageType_UnionUnion
		{
			Type = ISplineMoveMontageType_Union.ISplineMoveMontageType,
			Value = _isplinemovemontagetype
		};
	}

	public IThreeStageSplineMoveMontageT AsIThreeStageSplineMoveMontage()
	{
		return As<IThreeStageSplineMoveMontageT>();
	}

	public static ISplineMoveMontageType_UnionUnion FromIThreeStageSplineMoveMontage(IThreeStageSplineMoveMontageT _ithreestagesplinemovemontage)
	{
		return new ISplineMoveMontageType_UnionUnion
		{
			Type = ISplineMoveMontageType_Union.IThreeStageSplineMoveMontage,
			Value = _ithreestagesplinemovemontage
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISplineMoveMontageType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISplineMoveMontageType_Union.ISplineMoveMontageType => ISplineMoveMontageType.Pack(builder, _o.AsISplineMoveMontageType()).Value, 
			ISplineMoveMontageType_Union.IThreeStageSplineMoveMontage => IThreeStageSplineMoveMontage.Pack(builder, _o.AsIThreeStageSplineMoveMontage()).Value, 
			_ => 0, 
		};
	}
}
