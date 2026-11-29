using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TPhotoTargetCaptureUiUnion
{
	public TPhotoTargetCaptureUi Type { get; set; }

	public object Value { get; set; }

	public TPhotoTargetCaptureUiUnion()
	{
		Type = TPhotoTargetCaptureUi.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotoTargetCaptureUiCustomPointsT AsIPhotoTargetCaptureUiCustomPoints()
	{
		return As<IPhotoTargetCaptureUiCustomPointsT>();
	}

	public static TPhotoTargetCaptureUiUnion FromIPhotoTargetCaptureUiCustomPoints(IPhotoTargetCaptureUiCustomPointsT _iphototargetcaptureuicustompoints)
	{
		return new TPhotoTargetCaptureUiUnion
		{
			Type = TPhotoTargetCaptureUi.IPhotoTargetCaptureUiCustomPoints,
			Value = _iphototargetcaptureuicustompoints
		};
	}

	public IPhotoTargetCaptureUiEachRequiredPointsT AsIPhotoTargetCaptureUiEachRequiredPoints()
	{
		return As<IPhotoTargetCaptureUiEachRequiredPointsT>();
	}

	public static TPhotoTargetCaptureUiUnion FromIPhotoTargetCaptureUiEachRequiredPoints(IPhotoTargetCaptureUiEachRequiredPointsT _iphototargetcaptureuieachrequiredpoints)
	{
		return new TPhotoTargetCaptureUiUnion
		{
			Type = TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEachRequiredPoints,
			Value = _iphototargetcaptureuieachrequiredpoints
		};
	}

	public IPhotoTargetCaptureUiEntityZeroT AsIPhotoTargetCaptureUiEntityZero()
	{
		return As<IPhotoTargetCaptureUiEntityZeroT>();
	}

	public static TPhotoTargetCaptureUiUnion FromIPhotoTargetCaptureUiEntityZero(IPhotoTargetCaptureUiEntityZeroT _iphototargetcaptureuientityzero)
	{
		return new TPhotoTargetCaptureUiUnion
		{
			Type = TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEntityZero,
			Value = _iphototargetcaptureuientityzero
		};
	}

	public IPhotoTargetCaptureUiRequiredPointsCenterT AsIPhotoTargetCaptureUiRequiredPointsCenter()
	{
		return As<IPhotoTargetCaptureUiRequiredPointsCenterT>();
	}

	public static TPhotoTargetCaptureUiUnion FromIPhotoTargetCaptureUiRequiredPointsCenter(IPhotoTargetCaptureUiRequiredPointsCenterT _iphototargetcaptureuirequiredpointscenter)
	{
		return new TPhotoTargetCaptureUiUnion
		{
			Type = TPhotoTargetCaptureUi.IPhotoTargetCaptureUiRequiredPointsCenter,
			Value = _iphototargetcaptureuirequiredpointscenter
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPhotoTargetCaptureUiUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiCustomPoints => IPhotoTargetCaptureUiCustomPoints.Pack(builder, _o.AsIPhotoTargetCaptureUiCustomPoints()).Value, 
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEachRequiredPoints => IPhotoTargetCaptureUiEachRequiredPoints.Pack(builder, _o.AsIPhotoTargetCaptureUiEachRequiredPoints()).Value, 
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEntityZero => IPhotoTargetCaptureUiEntityZero.Pack(builder, _o.AsIPhotoTargetCaptureUiEntityZero()).Value, 
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiRequiredPointsCenter => IPhotoTargetCaptureUiRequiredPointsCenter.Pack(builder, _o.AsIPhotoTargetCaptureUiRequiredPointsCenter()).Value, 
			_ => 0, 
		};
	}
}
