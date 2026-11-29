using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographSubTarget_UnionUnion
{
	public IPhotographSubTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IPhotographSubTarget_UnionUnion()
	{
		Type = IPhotographSubTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotographSubTargetT AsIPhotographSubTarget()
	{
		return As<IPhotographSubTargetT>();
	}

	public static IPhotographSubTarget_UnionUnion FromIPhotographSubTarget(IPhotographSubTargetT _iphotographsubtarget)
	{
		return new IPhotographSubTarget_UnionUnion
		{
			Type = IPhotographSubTarget_Union.IPhotographSubTarget,
			Value = _iphotographsubtarget
		};
	}

	public IPhotographSubTargetSpecificRoleT AsIPhotographSubTargetSpecificRole()
	{
		return As<IPhotographSubTargetSpecificRoleT>();
	}

	public static IPhotographSubTarget_UnionUnion FromIPhotographSubTargetSpecificRole(IPhotographSubTargetSpecificRoleT _iphotographsubtargetspecificrole)
	{
		return new IPhotographSubTarget_UnionUnion
		{
			Type = IPhotographSubTarget_Union.IPhotographSubTargetSpecificRole,
			Value = _iphotographsubtargetspecificrole
		};
	}

	public IPhotographSubTargetAnyRoleT AsIPhotographSubTargetAnyRole()
	{
		return As<IPhotographSubTargetAnyRoleT>();
	}

	public static IPhotographSubTarget_UnionUnion FromIPhotographSubTargetAnyRole(IPhotographSubTargetAnyRoleT _iphotographsubtargetanyrole)
	{
		return new IPhotographSubTarget_UnionUnion
		{
			Type = IPhotographSubTarget_Union.IPhotographSubTargetAnyRole,
			Value = _iphotographsubtargetanyrole
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhotographSubTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhotographSubTarget_Union.IPhotographSubTarget => IPhotographSubTarget.Pack(builder, _o.AsIPhotographSubTarget()).Value, 
			IPhotographSubTarget_Union.IPhotographSubTargetSpecificRole => IPhotographSubTargetSpecificRole.Pack(builder, _o.AsIPhotographSubTargetSpecificRole()).Value, 
			IPhotographSubTarget_Union.IPhotographSubTargetAnyRole => IPhotographSubTargetAnyRole.Pack(builder, _o.AsIPhotographSubTargetAnyRole()).Value, 
			_ => 0, 
		};
	}
}
