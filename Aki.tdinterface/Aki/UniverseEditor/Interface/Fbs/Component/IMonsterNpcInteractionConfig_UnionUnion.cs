using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterNpcInteractionConfig_UnionUnion
{
	public IMonsterNpcInteractionConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IMonsterNpcInteractionConfig_UnionUnion()
	{
		Type = IMonsterNpcInteractionConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMonsterNpcInteractionConfigT AsIMonsterNpcInteractionConfig()
	{
		return As<IMonsterNpcInteractionConfigT>();
	}

	public static IMonsterNpcInteractionConfig_UnionUnion FromIMonsterNpcInteractionConfig(IMonsterNpcInteractionConfigT _imonsternpcinteractionconfig)
	{
		return new IMonsterNpcInteractionConfig_UnionUnion
		{
			Type = IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionConfig,
			Value = _imonsternpcinteractionconfig
		};
	}

	public IMonsterNpcInteractionWallRunT AsIMonsterNpcInteractionWallRun()
	{
		return As<IMonsterNpcInteractionWallRunT>();
	}

	public static IMonsterNpcInteractionConfig_UnionUnion FromIMonsterNpcInteractionWallRun(IMonsterNpcInteractionWallRunT _imonsternpcinteractionwallrun)
	{
		return new IMonsterNpcInteractionConfig_UnionUnion
		{
			Type = IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionWallRun,
			Value = _imonsternpcinteractionwallrun
		};
	}

	public IMonsterNpcInteractionHookT AsIMonsterNpcInteractionHook()
	{
		return As<IMonsterNpcInteractionHookT>();
	}

	public static IMonsterNpcInteractionConfig_UnionUnion FromIMonsterNpcInteractionHook(IMonsterNpcInteractionHookT _imonsternpcinteractionhook)
	{
		return new IMonsterNpcInteractionConfig_UnionUnion
		{
			Type = IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionHook,
			Value = _imonsternpcinteractionhook
		};
	}

	public IMonsterNpcInteractionSwordRidingT AsIMonsterNpcInteractionSwordRiding()
	{
		return As<IMonsterNpcInteractionSwordRidingT>();
	}

	public static IMonsterNpcInteractionConfig_UnionUnion FromIMonsterNpcInteractionSwordRiding(IMonsterNpcInteractionSwordRidingT _imonsternpcinteractionswordriding)
	{
		return new IMonsterNpcInteractionConfig_UnionUnion
		{
			Type = IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionSwordRiding,
			Value = _imonsternpcinteractionswordriding
		};
	}

	public IMonsterNpcInteractionGazePerformT AsIMonsterNpcInteractionGazePerform()
	{
		return As<IMonsterNpcInteractionGazePerformT>();
	}

	public static IMonsterNpcInteractionConfig_UnionUnion FromIMonsterNpcInteractionGazePerform(IMonsterNpcInteractionGazePerformT _imonsternpcinteractiongazeperform)
	{
		return new IMonsterNpcInteractionConfig_UnionUnion
		{
			Type = IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionGazePerform,
			Value = _imonsternpcinteractiongazeperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMonsterNpcInteractionConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionConfig => IMonsterNpcInteractionConfig.Pack(builder, _o.AsIMonsterNpcInteractionConfig()).Value, 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionWallRun => IMonsterNpcInteractionWallRun.Pack(builder, _o.AsIMonsterNpcInteractionWallRun()).Value, 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionHook => IMonsterNpcInteractionHook.Pack(builder, _o.AsIMonsterNpcInteractionHook()).Value, 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionSwordRiding => IMonsterNpcInteractionSwordRiding.Pack(builder, _o.AsIMonsterNpcInteractionSwordRiding()).Value, 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionGazePerform => IMonsterNpcInteractionGazePerform.Pack(builder, _o.AsIMonsterNpcInteractionGazePerform()).Value, 
			_ => 0, 
		};
	}
}
