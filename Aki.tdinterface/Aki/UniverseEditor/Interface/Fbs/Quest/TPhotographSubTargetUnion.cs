using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TPhotographSubTargetUnion
{
	public TPhotographSubTarget Type { get; set; }

	public object Value { get; set; }

	public TPhotographSubTargetUnion()
	{
		Type = TPhotographSubTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotographSubTargetAnyRoleT AsIPhotographSubTargetAnyRole()
	{
		return As<IPhotographSubTargetAnyRoleT>();
	}

	public static TPhotographSubTargetUnion FromIPhotographSubTargetAnyRole(IPhotographSubTargetAnyRoleT _iphotographsubtargetanyrole)
	{
		return new TPhotographSubTargetUnion
		{
			Type = TPhotographSubTarget.IPhotographSubTargetAnyRole,
			Value = _iphotographsubtargetanyrole
		};
	}

	public IPhotographSubTargetSpecificRoleT AsIPhotographSubTargetSpecificRole()
	{
		return As<IPhotographSubTargetSpecificRoleT>();
	}

	public static TPhotographSubTargetUnion FromIPhotographSubTargetSpecificRole(IPhotographSubTargetSpecificRoleT _iphotographsubtargetspecificrole)
	{
		return new TPhotographSubTargetUnion
		{
			Type = TPhotographSubTarget.IPhotographSubTargetSpecificRole,
			Value = _iphotographsubtargetspecificrole
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPhotographSubTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPhotographSubTarget.IPhotographSubTargetAnyRole => IPhotographSubTargetAnyRole.Pack(builder, _o.AsIPhotographSubTargetAnyRole()).Value, 
			TPhotographSubTarget.IPhotographSubTargetSpecificRole => IPhotographSubTargetSpecificRole.Pack(builder, _o.AsIPhotographSubTargetSpecificRole()).Value, 
			_ => 0, 
		};
	}
}
