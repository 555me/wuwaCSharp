using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TMonsterNpcInteractionConfigUnion
{
	public TMonsterNpcInteractionConfig Type { get; set; }

	public object Value { get; set; }

	public TMonsterNpcInteractionConfigUnion()
	{
		Type = TMonsterNpcInteractionConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMonsterNpcInteractionGazePerformT AsIMonsterNpcInteractionGazePerform()
	{
		return As<IMonsterNpcInteractionGazePerformT>();
	}

	public static TMonsterNpcInteractionConfigUnion FromIMonsterNpcInteractionGazePerform(IMonsterNpcInteractionGazePerformT _imonsternpcinteractiongazeperform)
	{
		return new TMonsterNpcInteractionConfigUnion
		{
			Type = TMonsterNpcInteractionConfig.IMonsterNpcInteractionGazePerform,
			Value = _imonsternpcinteractiongazeperform
		};
	}

	public IMonsterNpcInteractionHookT AsIMonsterNpcInteractionHook()
	{
		return As<IMonsterNpcInteractionHookT>();
	}

	public static TMonsterNpcInteractionConfigUnion FromIMonsterNpcInteractionHook(IMonsterNpcInteractionHookT _imonsternpcinteractionhook)
	{
		return new TMonsterNpcInteractionConfigUnion
		{
			Type = TMonsterNpcInteractionConfig.IMonsterNpcInteractionHook,
			Value = _imonsternpcinteractionhook
		};
	}

	public IMonsterNpcInteractionSwordRidingT AsIMonsterNpcInteractionSwordRiding()
	{
		return As<IMonsterNpcInteractionSwordRidingT>();
	}

	public static TMonsterNpcInteractionConfigUnion FromIMonsterNpcInteractionSwordRiding(IMonsterNpcInteractionSwordRidingT _imonsternpcinteractionswordriding)
	{
		return new TMonsterNpcInteractionConfigUnion
		{
			Type = TMonsterNpcInteractionConfig.IMonsterNpcInteractionSwordRiding,
			Value = _imonsternpcinteractionswordriding
		};
	}

	public IMonsterNpcInteractionWallRunT AsIMonsterNpcInteractionWallRun()
	{
		return As<IMonsterNpcInteractionWallRunT>();
	}

	public static TMonsterNpcInteractionConfigUnion FromIMonsterNpcInteractionWallRun(IMonsterNpcInteractionWallRunT _imonsternpcinteractionwallrun)
	{
		return new TMonsterNpcInteractionConfigUnion
		{
			Type = TMonsterNpcInteractionConfig.IMonsterNpcInteractionWallRun,
			Value = _imonsternpcinteractionwallrun
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMonsterNpcInteractionConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionGazePerform => IMonsterNpcInteractionGazePerform.Pack(builder, _o.AsIMonsterNpcInteractionGazePerform()).Value, 
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionHook => IMonsterNpcInteractionHook.Pack(builder, _o.AsIMonsterNpcInteractionHook()).Value, 
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionSwordRiding => IMonsterNpcInteractionSwordRiding.Pack(builder, _o.AsIMonsterNpcInteractionSwordRiding()).Value, 
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionWallRun => IMonsterNpcInteractionWallRun.Pack(builder, _o.AsIMonsterNpcInteractionWallRun()).Value, 
			_ => 0, 
		};
	}
}
