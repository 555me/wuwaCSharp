using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class TShowTimelineUnion
{
	public TShowTimeline Type { get; set; }

	public object Value { get; set; }

	public TShowTimelineUnion()
	{
		Type = TShowTimeline.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IShowTimelineActionT AsIShowTimelineAction()
	{
		return As<IShowTimelineActionT>();
	}

	public static TShowTimelineUnion FromIShowTimelineAction(IShowTimelineActionT _ishowtimelineaction)
	{
		return new TShowTimelineUnion
		{
			Type = TShowTimeline.IShowTimelineAction,
			Value = _ishowtimelineaction
		};
	}

	public IShowTimelineBuffT AsIShowTimelineBuff()
	{
		return As<IShowTimelineBuffT>();
	}

	public static TShowTimelineUnion FromIShowTimelineBuff(IShowTimelineBuffT _ishowtimelinebuff)
	{
		return new TShowTimelineUnion
		{
			Type = TShowTimeline.IShowTimelineBuff,
			Value = _ishowtimelinebuff
		};
	}

	public IShowTimelineCheckpointT AsIShowTimelineCheckpoint()
	{
		return As<IShowTimelineCheckpointT>();
	}

	public static TShowTimelineUnion FromIShowTimelineCheckpoint(IShowTimelineCheckpointT _ishowtimelinecheckpoint)
	{
		return new TShowTimelineUnion
		{
			Type = TShowTimeline.IShowTimelineCheckpoint,
			Value = _ishowtimelinecheckpoint
		};
	}

	public IShowTimelineGuideT AsIShowTimelineGuide()
	{
		return As<IShowTimelineGuideT>();
	}

	public static TShowTimelineUnion FromIShowTimelineGuide(IShowTimelineGuideT _ishowtimelineguide)
	{
		return new TShowTimelineUnion
		{
			Type = TShowTimeline.IShowTimelineGuide,
			Value = _ishowtimelineguide
		};
	}

	public IShowTimelineInputT AsIShowTimelineInput()
	{
		return As<IShowTimelineInputT>();
	}

	public static TShowTimelineUnion FromIShowTimelineInput(IShowTimelineInputT _ishowtimelineinput)
	{
		return new TShowTimelineUnion
		{
			Type = TShowTimeline.IShowTimelineInput,
			Value = _ishowtimelineinput
		};
	}

	public static int Pack(FlatBufferBuilder builder, TShowTimelineUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TShowTimeline.IShowTimelineAction => IShowTimelineAction.Pack(builder, _o.AsIShowTimelineAction()).Value, 
			TShowTimeline.IShowTimelineBuff => IShowTimelineBuff.Pack(builder, _o.AsIShowTimelineBuff()).Value, 
			TShowTimeline.IShowTimelineCheckpoint => IShowTimelineCheckpoint.Pack(builder, _o.AsIShowTimelineCheckpoint()).Value, 
			TShowTimeline.IShowTimelineGuide => IShowTimelineGuide.Pack(builder, _o.AsIShowTimelineGuide()).Value, 
			TShowTimeline.IShowTimelineInput => IShowTimelineInput.Pack(builder, _o.AsIShowTimelineInput()).Value, 
			_ => 0, 
		};
	}
}
