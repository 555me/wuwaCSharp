using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVisualNovelTransitionConfigUnion
{
	public TVisualNovelTransitionConfig Type { get; set; }

	public object Value { get; set; }

	public TVisualNovelTransitionConfigUnion()
	{
		Type = TVisualNovelTransitionConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelTransitionLocationT AsIVisualNovelTransitionLocation()
	{
		return As<IVisualNovelTransitionLocationT>();
	}

	public static TVisualNovelTransitionConfigUnion FromIVisualNovelTransitionLocation(IVisualNovelTransitionLocationT _ivisualnoveltransitionlocation)
	{
		return new TVisualNovelTransitionConfigUnion
		{
			Type = TVisualNovelTransitionConfig.IVisualNovelTransitionLocation,
			Value = _ivisualnoveltransitionlocation
		};
	}

	public IVisualNovelTransitionTimeT AsIVisualNovelTransitionTime()
	{
		return As<IVisualNovelTransitionTimeT>();
	}

	public static TVisualNovelTransitionConfigUnion FromIVisualNovelTransitionTime(IVisualNovelTransitionTimeT _ivisualnoveltransitiontime)
	{
		return new TVisualNovelTransitionConfigUnion
		{
			Type = TVisualNovelTransitionConfig.IVisualNovelTransitionTime,
			Value = _ivisualnoveltransitiontime
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisualNovelTransitionConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisualNovelTransitionConfig.IVisualNovelTransitionLocation => IVisualNovelTransitionLocation.Pack(builder, _o.AsIVisualNovelTransitionLocation()).Value, 
			TVisualNovelTransitionConfig.IVisualNovelTransitionTime => IVisualNovelTransitionTime.Pack(builder, _o.AsIVisualNovelTransitionTime()).Value, 
			_ => 0, 
		};
	}
}
