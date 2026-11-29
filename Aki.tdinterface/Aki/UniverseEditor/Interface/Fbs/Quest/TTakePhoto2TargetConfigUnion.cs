using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TTakePhoto2TargetConfigUnion
{
	public TTakePhoto2TargetConfig Type { get; set; }

	public object Value { get; set; }

	public TTakePhoto2TargetConfigUnion()
	{
		Type = TTakePhoto2TargetConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITakePhoto2EntityTargetT AsITakePhoto2EntityTarget()
	{
		return As<ITakePhoto2EntityTargetT>();
	}

	public static TTakePhoto2TargetConfigUnion FromITakePhoto2EntityTarget(ITakePhoto2EntityTargetT _itakephoto2entitytarget)
	{
		return new TTakePhoto2TargetConfigUnion
		{
			Type = TTakePhoto2TargetConfig.ITakePhoto2EntityTarget,
			Value = _itakephoto2entitytarget
		};
	}

	public ITakePhoto2PhotoTargetEntityTargetT AsITakePhoto2PhotoTargetEntityTarget()
	{
		return As<ITakePhoto2PhotoTargetEntityTargetT>();
	}

	public static TTakePhoto2TargetConfigUnion FromITakePhoto2PhotoTargetEntityTarget(ITakePhoto2PhotoTargetEntityTargetT _itakephoto2phototargetentitytarget)
	{
		return new TTakePhoto2TargetConfigUnion
		{
			Type = TTakePhoto2TargetConfig.ITakePhoto2PhotoTargetEntityTarget,
			Value = _itakephoto2phototargetentitytarget
		};
	}

	public ITakePhoto2TaggedActorTargetT AsITakePhoto2TaggedActorTarget()
	{
		return As<ITakePhoto2TaggedActorTargetT>();
	}

	public static TTakePhoto2TargetConfigUnion FromITakePhoto2TaggedActorTarget(ITakePhoto2TaggedActorTargetT _itakephoto2taggedactortarget)
	{
		return new TTakePhoto2TargetConfigUnion
		{
			Type = TTakePhoto2TargetConfig.ITakePhoto2TaggedActorTarget,
			Value = _itakephoto2taggedactortarget
		};
	}

	public ITakePhoto2TargetEntityTypeT AsITakePhoto2TargetEntityType()
	{
		return As<ITakePhoto2TargetEntityTypeT>();
	}

	public static TTakePhoto2TargetConfigUnion FromITakePhoto2TargetEntityType(ITakePhoto2TargetEntityTypeT _itakephoto2targetentitytype)
	{
		return new TTakePhoto2TargetConfigUnion
		{
			Type = TTakePhoto2TargetConfig.ITakePhoto2TargetEntityType,
			Value = _itakephoto2targetentitytype
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTakePhoto2TargetConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTakePhoto2TargetConfig.ITakePhoto2EntityTarget => ITakePhoto2EntityTarget.Pack(builder, _o.AsITakePhoto2EntityTarget()).Value, 
			TTakePhoto2TargetConfig.ITakePhoto2PhotoTargetEntityTarget => ITakePhoto2PhotoTargetEntityTarget.Pack(builder, _o.AsITakePhoto2PhotoTargetEntityTarget()).Value, 
			TTakePhoto2TargetConfig.ITakePhoto2TaggedActorTarget => ITakePhoto2TaggedActorTarget.Pack(builder, _o.AsITakePhoto2TaggedActorTarget()).Value, 
			TTakePhoto2TargetConfig.ITakePhoto2TargetEntityType => ITakePhoto2TargetEntityType.Pack(builder, _o.AsITakePhoto2TargetEntityType()).Value, 
			_ => 0, 
		};
	}
}
