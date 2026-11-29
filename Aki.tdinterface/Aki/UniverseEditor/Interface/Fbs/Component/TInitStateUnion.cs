using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TInitStateUnion
{
	public TInitState Type { get; set; }

	public object Value { get; set; }

	public TInitStateUnion()
	{
		Type = TInitState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInitStateBarrierLockT AsIInitStateBarrierLock()
	{
		return As<IInitStateBarrierLockT>();
	}

	public static TInitStateUnion FromIInitStateBarrierLock(IInitStateBarrierLockT _iinitstatebarrierlock)
	{
		return new TInitStateUnion
		{
			Type = TInitState.IInitStateBarrierLock,
			Value = _iinitstatebarrierlock
		};
	}

	public IInitStateBirthT AsIInitStateBirth()
	{
		return As<IInitStateBirthT>();
	}

	public static TInitStateUnion FromIInitStateBirth(IInitStateBirthT _iinitstatebirth)
	{
		return new TInitStateUnion
		{
			Type = TInitState.IInitStateBirth,
			Value = _iinitstatebirth
		};
	}

	public IInitStateDigitalT AsIInitStateDigital()
	{
		return As<IInitStateDigitalT>();
	}

	public static TInitStateUnion FromIInitStateDigital(IInitStateDigitalT _iinitstatedigital)
	{
		return new TInitStateUnion
		{
			Type = TInitState.IInitStateDigital,
			Value = _iinitstatedigital
		};
	}

	public IInitStateMagneticStormT AsIInitStateMagneticStorm()
	{
		return As<IInitStateMagneticStormT>();
	}

	public static TInitStateUnion FromIInitStateMagneticStorm(IInitStateMagneticStormT _iinitstatemagneticstorm)
	{
		return new TInitStateUnion
		{
			Type = TInitState.IInitStateMagneticStorm,
			Value = _iinitstatemagneticstorm
		};
	}

	public IInitStateStandbyT AsIInitStateStandby()
	{
		return As<IInitStateStandbyT>();
	}

	public static TInitStateUnion FromIInitStateStandby(IInitStateStandbyT _iinitstatestandby)
	{
		return new TInitStateUnion
		{
			Type = TInitState.IInitStateStandby,
			Value = _iinitstatestandby
		};
	}

	public IInitStateWuYinQuT AsIInitStateWuYinQu()
	{
		return As<IInitStateWuYinQuT>();
	}

	public static TInitStateUnion FromIInitStateWuYinQu(IInitStateWuYinQuT _iinitstatewuyinqu)
	{
		return new TInitStateUnion
		{
			Type = TInitState.IInitStateWuYinQu,
			Value = _iinitstatewuyinqu
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInitStateUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInitState.IInitStateBarrierLock => IInitStateBarrierLock.Pack(builder, _o.AsIInitStateBarrierLock()).Value, 
			TInitState.IInitStateBirth => IInitStateBirth.Pack(builder, _o.AsIInitStateBirth()).Value, 
			TInitState.IInitStateDigital => IInitStateDigital.Pack(builder, _o.AsIInitStateDigital()).Value, 
			TInitState.IInitStateMagneticStorm => IInitStateMagneticStorm.Pack(builder, _o.AsIInitStateMagneticStorm()).Value, 
			TInitState.IInitStateStandby => IInitStateStandby.Pack(builder, _o.AsIInitStateStandby()).Value, 
			TInitState.IInitStateWuYinQu => IInitStateWuYinQu.Pack(builder, _o.AsIInitStateWuYinQu()).Value, 
			_ => 0, 
		};
	}
}
