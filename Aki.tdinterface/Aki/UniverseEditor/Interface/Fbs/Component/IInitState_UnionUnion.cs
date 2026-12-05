using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInitState_UnionUnion
{
	public IInitState_Union Type { get; set; }

	public object Value { get; set; }

	public IInitState_UnionUnion()
	{
		Type = IInitState_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInitStateT AsIInitState()
	{
		return As<IInitStateT>();
	}

	public static IInitState_UnionUnion FromIInitState(IInitStateT _iinitstate)
	{
		return new IInitState_UnionUnion
		{
			Type = IInitState_Union.IInitState,
			Value = _iinitstate
		};
	}

	public IInitStateBirthT AsIInitStateBirth()
	{
		return As<IInitStateBirthT>();
	}

	public static IInitState_UnionUnion FromIInitStateBirth(IInitStateBirthT _iinitstatebirth)
	{
		return new IInitState_UnionUnion
		{
			Type = IInitState_Union.IInitStateBirth,
			Value = _iinitstatebirth
		};
	}

	public IInitStateStandbyT AsIInitStateStandby()
	{
		return As<IInitStateStandbyT>();
	}

	public static IInitState_UnionUnion FromIInitStateStandby(IInitStateStandbyT _iinitstatestandby)
	{
		return new IInitState_UnionUnion
		{
			Type = IInitState_Union.IInitStateStandby,
			Value = _iinitstatestandby
		};
	}

	public IInitStateMagneticStormT AsIInitStateMagneticStorm()
	{
		return As<IInitStateMagneticStormT>();
	}

	public static IInitState_UnionUnion FromIInitStateMagneticStorm(IInitStateMagneticStormT _iinitstatemagneticstorm)
	{
		return new IInitState_UnionUnion
		{
			Type = IInitState_Union.IInitStateMagneticStorm,
			Value = _iinitstatemagneticstorm
		};
	}

	public IInitStateWuYinQuT AsIInitStateWuYinQu()
	{
		return As<IInitStateWuYinQuT>();
	}

	public static IInitState_UnionUnion FromIInitStateWuYinQu(IInitStateWuYinQuT _iinitstatewuyinqu)
	{
		return new IInitState_UnionUnion
		{
			Type = IInitState_Union.IInitStateWuYinQu,
			Value = _iinitstatewuyinqu
		};
	}

	public IInitStateBarrierLockT AsIInitStateBarrierLock()
	{
		return As<IInitStateBarrierLockT>();
	}

	public static IInitState_UnionUnion FromIInitStateBarrierLock(IInitStateBarrierLockT _iinitstatebarrierlock)
	{
		return new IInitState_UnionUnion
		{
			Type = IInitState_Union.IInitStateBarrierLock,
			Value = _iinitstatebarrierlock
		};
	}

	public IInitStateDigitalT AsIInitStateDigital()
	{
		return As<IInitStateDigitalT>();
	}

	public static IInitState_UnionUnion FromIInitStateDigital(IInitStateDigitalT _iinitstatedigital)
	{
		return new IInitState_UnionUnion
		{
			Type = IInitState_Union.IInitStateDigital,
			Value = _iinitstatedigital
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInitState_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInitState_Union.IInitState => IInitState.Pack(builder, _o.AsIInitState()).Value, 
			IInitState_Union.IInitStateBirth => IInitStateBirth.Pack(builder, _o.AsIInitStateBirth()).Value, 
			IInitState_Union.IInitStateStandby => IInitStateStandby.Pack(builder, _o.AsIInitStateStandby()).Value, 
			IInitState_Union.IInitStateMagneticStorm => IInitStateMagneticStorm.Pack(builder, _o.AsIInitStateMagneticStorm()).Value, 
			IInitState_Union.IInitStateWuYinQu => IInitStateWuYinQu.Pack(builder, _o.AsIInitStateWuYinQu()).Value, 
			IInitState_Union.IInitStateBarrierLock => IInitStateBarrierLock.Pack(builder, _o.AsIInitStateBarrierLock()).Value, 
			IInitState_Union.IInitStateDigital => IInitStateDigital.Pack(builder, _o.AsIInitStateDigital()).Value, 
			_ => 0, 
		};
	}
}
