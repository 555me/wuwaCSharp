using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IOnlinePlayerConditionTarget_UnionUnion
{
	public IOnlinePlayerConditionTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IOnlinePlayerConditionTarget_UnionUnion()
	{
		Type = IOnlinePlayerConditionTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOnlinePlayerConditionTargetT AsIOnlinePlayerConditionTarget()
	{
		return As<IOnlinePlayerConditionTargetT>();
	}

	public static IOnlinePlayerConditionTarget_UnionUnion FromIOnlinePlayerConditionTarget(IOnlinePlayerConditionTargetT _ionlineplayerconditiontarget)
	{
		return new IOnlinePlayerConditionTarget_UnionUnion
		{
			Type = IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTarget,
			Value = _ionlineplayerconditiontarget
		};
	}

	public IOnlinePlayerConditionTargetHostT AsIOnlinePlayerConditionTargetHost()
	{
		return As<IOnlinePlayerConditionTargetHostT>();
	}

	public static IOnlinePlayerConditionTarget_UnionUnion FromIOnlinePlayerConditionTargetHost(IOnlinePlayerConditionTargetHostT _ionlineplayerconditiontargethost)
	{
		return new IOnlinePlayerConditionTarget_UnionUnion
		{
			Type = IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTargetHost,
			Value = _ionlineplayerconditiontargethost
		};
	}

	public IOnlinePlayerConditionTargetParticipatorT AsIOnlinePlayerConditionTargetParticipator()
	{
		return As<IOnlinePlayerConditionTargetParticipatorT>();
	}

	public static IOnlinePlayerConditionTarget_UnionUnion FromIOnlinePlayerConditionTargetParticipator(IOnlinePlayerConditionTargetParticipatorT _ionlineplayerconditiontargetparticipator)
	{
		return new IOnlinePlayerConditionTarget_UnionUnion
		{
			Type = IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTargetParticipator,
			Value = _ionlineplayerconditiontargetparticipator
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOnlinePlayerConditionTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTarget => IOnlinePlayerConditionTarget.Pack(builder, _o.AsIOnlinePlayerConditionTarget()).Value, 
			IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTargetHost => IOnlinePlayerConditionTargetHost.Pack(builder, _o.AsIOnlinePlayerConditionTargetHost()).Value, 
			IOnlinePlayerConditionTarget_Union.IOnlinePlayerConditionTargetParticipator => IOnlinePlayerConditionTargetParticipator.Pack(builder, _o.AsIOnlinePlayerConditionTargetParticipator()).Value, 
			_ => 0, 
		};
	}
}
