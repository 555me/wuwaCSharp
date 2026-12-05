using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2Target_UnionUnion
{
	public ITakePhoto2Target_Union Type { get; set; }

	public object Value { get; set; }

	public ITakePhoto2Target_UnionUnion()
	{
		Type = ITakePhoto2Target_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITakePhoto2TargetT AsITakePhoto2Target()
	{
		return As<ITakePhoto2TargetT>();
	}

	public static ITakePhoto2Target_UnionUnion FromITakePhoto2Target(ITakePhoto2TargetT _itakephoto2target)
	{
		return new ITakePhoto2Target_UnionUnion
		{
			Type = ITakePhoto2Target_Union.ITakePhoto2Target,
			Value = _itakephoto2target
		};
	}

	public ITakePhoto2EntityTargetT AsITakePhoto2EntityTarget()
	{
		return As<ITakePhoto2EntityTargetT>();
	}

	public static ITakePhoto2Target_UnionUnion FromITakePhoto2EntityTarget(ITakePhoto2EntityTargetT _itakephoto2entitytarget)
	{
		return new ITakePhoto2Target_UnionUnion
		{
			Type = ITakePhoto2Target_Union.ITakePhoto2EntityTarget,
			Value = _itakephoto2entitytarget
		};
	}

	public ITakePhoto2PhotoTargetEntityTargetT AsITakePhoto2PhotoTargetEntityTarget()
	{
		return As<ITakePhoto2PhotoTargetEntityTargetT>();
	}

	public static ITakePhoto2Target_UnionUnion FromITakePhoto2PhotoTargetEntityTarget(ITakePhoto2PhotoTargetEntityTargetT _itakephoto2phototargetentitytarget)
	{
		return new ITakePhoto2Target_UnionUnion
		{
			Type = ITakePhoto2Target_Union.ITakePhoto2PhotoTargetEntityTarget,
			Value = _itakephoto2phototargetentitytarget
		};
	}

	public ITakePhoto2TargetEntityTypeT AsITakePhoto2TargetEntityType()
	{
		return As<ITakePhoto2TargetEntityTypeT>();
	}

	public static ITakePhoto2Target_UnionUnion FromITakePhoto2TargetEntityType(ITakePhoto2TargetEntityTypeT _itakephoto2targetentitytype)
	{
		return new ITakePhoto2Target_UnionUnion
		{
			Type = ITakePhoto2Target_Union.ITakePhoto2TargetEntityType,
			Value = _itakephoto2targetentitytype
		};
	}

	public ITakePhoto2TaggedActorTargetT AsITakePhoto2TaggedActorTarget()
	{
		return As<ITakePhoto2TaggedActorTargetT>();
	}

	public static ITakePhoto2Target_UnionUnion FromITakePhoto2TaggedActorTarget(ITakePhoto2TaggedActorTargetT _itakephoto2taggedactortarget)
	{
		return new ITakePhoto2Target_UnionUnion
		{
			Type = ITakePhoto2Target_Union.ITakePhoto2TaggedActorTarget,
			Value = _itakephoto2taggedactortarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITakePhoto2Target_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITakePhoto2Target_Union.ITakePhoto2Target => ITakePhoto2Target.Pack(builder, _o.AsITakePhoto2Target()).Value, 
			ITakePhoto2Target_Union.ITakePhoto2EntityTarget => ITakePhoto2EntityTarget.Pack(builder, _o.AsITakePhoto2EntityTarget()).Value, 
			ITakePhoto2Target_Union.ITakePhoto2PhotoTargetEntityTarget => ITakePhoto2PhotoTargetEntityTarget.Pack(builder, _o.AsITakePhoto2PhotoTargetEntityTarget()).Value, 
			ITakePhoto2Target_Union.ITakePhoto2TargetEntityType => ITakePhoto2TargetEntityType.Pack(builder, _o.AsITakePhoto2TargetEntityType()).Value, 
			ITakePhoto2Target_Union.ITakePhoto2TaggedActorTarget => ITakePhoto2TaggedActorTarget.Pack(builder, _o.AsITakePhoto2TaggedActorTarget()).Value, 
			_ => 0, 
		};
	}
}
