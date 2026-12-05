using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IPhotoTargetCaptureUiBase_UnionUnion
{
	public IPhotoTargetCaptureUiBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPhotoTargetCaptureUiBase_UnionUnion()
	{
		Type = IPhotoTargetCaptureUiBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotoTargetCaptureUiBaseT AsIPhotoTargetCaptureUiBase()
	{
		return As<IPhotoTargetCaptureUiBaseT>();
	}

	public static IPhotoTargetCaptureUiBase_UnionUnion FromIPhotoTargetCaptureUiBase(IPhotoTargetCaptureUiBaseT _iphototargetcaptureuibase)
	{
		return new IPhotoTargetCaptureUiBase_UnionUnion
		{
			Type = IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiBase,
			Value = _iphototargetcaptureuibase
		};
	}

	public IPhotoTargetCaptureUiRequiredPointsCenterT AsIPhotoTargetCaptureUiRequiredPointsCenter()
	{
		return As<IPhotoTargetCaptureUiRequiredPointsCenterT>();
	}

	public static IPhotoTargetCaptureUiBase_UnionUnion FromIPhotoTargetCaptureUiRequiredPointsCenter(IPhotoTargetCaptureUiRequiredPointsCenterT _iphototargetcaptureuirequiredpointscenter)
	{
		return new IPhotoTargetCaptureUiBase_UnionUnion
		{
			Type = IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiRequiredPointsCenter,
			Value = _iphototargetcaptureuirequiredpointscenter
		};
	}

	public IPhotoTargetCaptureUiEntityZeroT AsIPhotoTargetCaptureUiEntityZero()
	{
		return As<IPhotoTargetCaptureUiEntityZeroT>();
	}

	public static IPhotoTargetCaptureUiBase_UnionUnion FromIPhotoTargetCaptureUiEntityZero(IPhotoTargetCaptureUiEntityZeroT _iphototargetcaptureuientityzero)
	{
		return new IPhotoTargetCaptureUiBase_UnionUnion
		{
			Type = IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiEntityZero,
			Value = _iphototargetcaptureuientityzero
		};
	}

	public IPhotoTargetCaptureUiEachRequiredPointsT AsIPhotoTargetCaptureUiEachRequiredPoints()
	{
		return As<IPhotoTargetCaptureUiEachRequiredPointsT>();
	}

	public static IPhotoTargetCaptureUiBase_UnionUnion FromIPhotoTargetCaptureUiEachRequiredPoints(IPhotoTargetCaptureUiEachRequiredPointsT _iphototargetcaptureuieachrequiredpoints)
	{
		return new IPhotoTargetCaptureUiBase_UnionUnion
		{
			Type = IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiEachRequiredPoints,
			Value = _iphototargetcaptureuieachrequiredpoints
		};
	}

	public IPhotoTargetCaptureUiCustomPointsT AsIPhotoTargetCaptureUiCustomPoints()
	{
		return As<IPhotoTargetCaptureUiCustomPointsT>();
	}

	public static IPhotoTargetCaptureUiBase_UnionUnion FromIPhotoTargetCaptureUiCustomPoints(IPhotoTargetCaptureUiCustomPointsT _iphototargetcaptureuicustompoints)
	{
		return new IPhotoTargetCaptureUiBase_UnionUnion
		{
			Type = IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiCustomPoints,
			Value = _iphototargetcaptureuicustompoints
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhotoTargetCaptureUiBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiBase => IPhotoTargetCaptureUiBase.Pack(builder, _o.AsIPhotoTargetCaptureUiBase()).Value, 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiRequiredPointsCenter => IPhotoTargetCaptureUiRequiredPointsCenter.Pack(builder, _o.AsIPhotoTargetCaptureUiRequiredPointsCenter()).Value, 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiEntityZero => IPhotoTargetCaptureUiEntityZero.Pack(builder, _o.AsIPhotoTargetCaptureUiEntityZero()).Value, 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiEachRequiredPoints => IPhotoTargetCaptureUiEachRequiredPoints.Pack(builder, _o.AsIPhotoTargetCaptureUiEachRequiredPoints()).Value, 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiCustomPoints => IPhotoTargetCaptureUiCustomPoints.Pack(builder, _o.AsIPhotoTargetCaptureUiCustomPoints()).Value, 
			_ => 0, 
		};
	}
}
