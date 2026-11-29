using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineBase_UnionUnion
{
	public IShowTimelineBase_Union Type { get; set; }

	public object Value { get; set; }

	public IShowTimelineBase_UnionUnion()
	{
		Type = IShowTimelineBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IShowTimelineBaseT AsIShowTimelineBase()
	{
		return As<IShowTimelineBaseT>();
	}

	public static IShowTimelineBase_UnionUnion FromIShowTimelineBase(IShowTimelineBaseT _ishowtimelinebase)
	{
		return new IShowTimelineBase_UnionUnion
		{
			Type = IShowTimelineBase_Union.IShowTimelineBase,
			Value = _ishowtimelinebase
		};
	}

	public IShowTimelineCheckpointT AsIShowTimelineCheckpoint()
	{
		return As<IShowTimelineCheckpointT>();
	}

	public static IShowTimelineBase_UnionUnion FromIShowTimelineCheckpoint(IShowTimelineCheckpointT _ishowtimelinecheckpoint)
	{
		return new IShowTimelineBase_UnionUnion
		{
			Type = IShowTimelineBase_Union.IShowTimelineCheckpoint,
			Value = _ishowtimelinecheckpoint
		};
	}

	public IShowTimelineInputT AsIShowTimelineInput()
	{
		return As<IShowTimelineInputT>();
	}

	public static IShowTimelineBase_UnionUnion FromIShowTimelineInput(IShowTimelineInputT _ishowtimelineinput)
	{
		return new IShowTimelineBase_UnionUnion
		{
			Type = IShowTimelineBase_Union.IShowTimelineInput,
			Value = _ishowtimelineinput
		};
	}

	public IShowTimelineActionT AsIShowTimelineAction()
	{
		return As<IShowTimelineActionT>();
	}

	public static IShowTimelineBase_UnionUnion FromIShowTimelineAction(IShowTimelineActionT _ishowtimelineaction)
	{
		return new IShowTimelineBase_UnionUnion
		{
			Type = IShowTimelineBase_Union.IShowTimelineAction,
			Value = _ishowtimelineaction
		};
	}

	public IShowTimelineBuffT AsIShowTimelineBuff()
	{
		return As<IShowTimelineBuffT>();
	}

	public static IShowTimelineBase_UnionUnion FromIShowTimelineBuff(IShowTimelineBuffT _ishowtimelinebuff)
	{
		return new IShowTimelineBase_UnionUnion
		{
			Type = IShowTimelineBase_Union.IShowTimelineBuff,
			Value = _ishowtimelinebuff
		};
	}

	public IShowTimelineGuideT AsIShowTimelineGuide()
	{
		return As<IShowTimelineGuideT>();
	}

	public static IShowTimelineBase_UnionUnion FromIShowTimelineGuide(IShowTimelineGuideT _ishowtimelineguide)
	{
		return new IShowTimelineBase_UnionUnion
		{
			Type = IShowTimelineBase_Union.IShowTimelineGuide,
			Value = _ishowtimelineguide
		};
	}

	public static int Pack(FlatBufferBuilder builder, IShowTimelineBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IShowTimelineBase_Union.IShowTimelineBase => IShowTimelineBase.Pack(builder, _o.AsIShowTimelineBase()).Value, 
			IShowTimelineBase_Union.IShowTimelineCheckpoint => IShowTimelineCheckpoint.Pack(builder, _o.AsIShowTimelineCheckpoint()).Value, 
			IShowTimelineBase_Union.IShowTimelineInput => IShowTimelineInput.Pack(builder, _o.AsIShowTimelineInput()).Value, 
			IShowTimelineBase_Union.IShowTimelineAction => IShowTimelineAction.Pack(builder, _o.AsIShowTimelineAction()).Value, 
			IShowTimelineBase_Union.IShowTimelineBuff => IShowTimelineBuff.Pack(builder, _o.AsIShowTimelineBuff()).Value, 
			IShowTimelineBase_Union.IShowTimelineGuide => IShowTimelineGuide.Pack(builder, _o.AsIShowTimelineGuide()).Value, 
			_ => 0, 
		};
	}
}
