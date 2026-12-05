using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TOnlinePlayerConditionTargetUnion
{
	public TOnlinePlayerConditionTarget Type { get; set; }

	public object Value { get; set; }

	public TOnlinePlayerConditionTargetUnion()
	{
		Type = TOnlinePlayerConditionTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOnlinePlayerConditionTargetHostT AsIOnlinePlayerConditionTargetHost()
	{
		return As<IOnlinePlayerConditionTargetHostT>();
	}

	public static TOnlinePlayerConditionTargetUnion FromIOnlinePlayerConditionTargetHost(IOnlinePlayerConditionTargetHostT _ionlineplayerconditiontargethost)
	{
		return new TOnlinePlayerConditionTargetUnion
		{
			Type = TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetHost,
			Value = _ionlineplayerconditiontargethost
		};
	}

	public IOnlinePlayerConditionTargetParticipatorT AsIOnlinePlayerConditionTargetParticipator()
	{
		return As<IOnlinePlayerConditionTargetParticipatorT>();
	}

	public static TOnlinePlayerConditionTargetUnion FromIOnlinePlayerConditionTargetParticipator(IOnlinePlayerConditionTargetParticipatorT _ionlineplayerconditiontargetparticipator)
	{
		return new TOnlinePlayerConditionTargetUnion
		{
			Type = TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetParticipator,
			Value = _ionlineplayerconditiontargetparticipator
		};
	}

	public static int Pack(FlatBufferBuilder builder, TOnlinePlayerConditionTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetHost => IOnlinePlayerConditionTargetHost.Pack(builder, _o.AsIOnlinePlayerConditionTargetHost()).Value, 
			TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetParticipator => IOnlinePlayerConditionTargetParticipator.Pack(builder, _o.AsIOnlinePlayerConditionTargetParticipator()).Value, 
			_ => 0, 
		};
	}
}
