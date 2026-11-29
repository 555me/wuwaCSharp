using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelTransitionConfigBase_UnionUnion
{
	public IVisualNovelTransitionConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelTransitionConfigBase_UnionUnion()
	{
		Type = IVisualNovelTransitionConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelTransitionConfigBaseT AsIVisualNovelTransitionConfigBase()
	{
		return As<IVisualNovelTransitionConfigBaseT>();
	}

	public static IVisualNovelTransitionConfigBase_UnionUnion FromIVisualNovelTransitionConfigBase(IVisualNovelTransitionConfigBaseT _ivisualnoveltransitionconfigbase)
	{
		return new IVisualNovelTransitionConfigBase_UnionUnion
		{
			Type = IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionConfigBase,
			Value = _ivisualnoveltransitionconfigbase
		};
	}

	public IVisualNovelTransitionLocationT AsIVisualNovelTransitionLocation()
	{
		return As<IVisualNovelTransitionLocationT>();
	}

	public static IVisualNovelTransitionConfigBase_UnionUnion FromIVisualNovelTransitionLocation(IVisualNovelTransitionLocationT _ivisualnoveltransitionlocation)
	{
		return new IVisualNovelTransitionConfigBase_UnionUnion
		{
			Type = IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionLocation,
			Value = _ivisualnoveltransitionlocation
		};
	}

	public IVisualNovelTransitionTimeT AsIVisualNovelTransitionTime()
	{
		return As<IVisualNovelTransitionTimeT>();
	}

	public static IVisualNovelTransitionConfigBase_UnionUnion FromIVisualNovelTransitionTime(IVisualNovelTransitionTimeT _ivisualnoveltransitiontime)
	{
		return new IVisualNovelTransitionConfigBase_UnionUnion
		{
			Type = IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionTime,
			Value = _ivisualnoveltransitiontime
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelTransitionConfigBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionConfigBase => IVisualNovelTransitionConfigBase.Pack(builder, _o.AsIVisualNovelTransitionConfigBase()).Value, 
			IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionLocation => IVisualNovelTransitionLocation.Pack(builder, _o.AsIVisualNovelTransitionLocation()).Value, 
			IVisualNovelTransitionConfigBase_Union.IVisualNovelTransitionTime => IVisualNovelTransitionTime.Pack(builder, _o.AsIVisualNovelTransitionTime()).Value, 
			_ => 0, 
		};
	}
}
