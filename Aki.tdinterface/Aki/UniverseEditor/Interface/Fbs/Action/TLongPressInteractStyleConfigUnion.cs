using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLongPressInteractStyleConfigUnion
{
	public TLongPressInteractStyleConfig Type { get; set; }

	public object Value { get; set; }

	public TLongPressInteractStyleConfigUnion()
	{
		Type = TLongPressInteractStyleConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILongPressInteractStyleConfigDefaultT AsILongPressInteractStyleConfigDefault()
	{
		return As<ILongPressInteractStyleConfigDefaultT>();
	}

	public static TLongPressInteractStyleConfigUnion FromILongPressInteractStyleConfigDefault(ILongPressInteractStyleConfigDefaultT _ilongpressinteractstyleconfigdefault)
	{
		return new TLongPressInteractStyleConfigUnion
		{
			Type = TLongPressInteractStyleConfig.ILongPressInteractStyleConfigDefault,
			Value = _ilongpressinteractstyleconfigdefault
		};
	}

	public ILongPressInteractStyleConfigTimeBackInteractT AsILongPressInteractStyleConfigTimeBackInteract()
	{
		return As<ILongPressInteractStyleConfigTimeBackInteractT>();
	}

	public static TLongPressInteractStyleConfigUnion FromILongPressInteractStyleConfigTimeBackInteract(ILongPressInteractStyleConfigTimeBackInteractT _ilongpressinteractstyleconfigtimebackinteract)
	{
		return new TLongPressInteractStyleConfigUnion
		{
			Type = TLongPressInteractStyleConfig.ILongPressInteractStyleConfigTimeBackInteract,
			Value = _ilongpressinteractstyleconfigtimebackinteract
		};
	}

	public ILongPressInteractStyleCoreFixT AsILongPressInteractStyleCoreFix()
	{
		return As<ILongPressInteractStyleCoreFixT>();
	}

	public static TLongPressInteractStyleConfigUnion FromILongPressInteractStyleCoreFix(ILongPressInteractStyleCoreFixT _ilongpressinteractstylecorefix)
	{
		return new TLongPressInteractStyleConfigUnion
		{
			Type = TLongPressInteractStyleConfig.ILongPressInteractStyleCoreFix,
			Value = _ilongpressinteractstylecorefix
		};
	}

	public ILongPressInteractStyleSwordRiderT AsILongPressInteractStyleSwordRider()
	{
		return As<ILongPressInteractStyleSwordRiderT>();
	}

	public static TLongPressInteractStyleConfigUnion FromILongPressInteractStyleSwordRider(ILongPressInteractStyleSwordRiderT _ilongpressinteractstyleswordrider)
	{
		return new TLongPressInteractStyleConfigUnion
		{
			Type = TLongPressInteractStyleConfig.ILongPressInteractStyleSwordRider,
			Value = _ilongpressinteractstyleswordrider
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLongPressInteractStyleConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLongPressInteractStyleConfig.ILongPressInteractStyleConfigDefault => ILongPressInteractStyleConfigDefault.Pack(builder, _o.AsILongPressInteractStyleConfigDefault()).Value, 
			TLongPressInteractStyleConfig.ILongPressInteractStyleConfigTimeBackInteract => ILongPressInteractStyleConfigTimeBackInteract.Pack(builder, _o.AsILongPressInteractStyleConfigTimeBackInteract()).Value, 
			TLongPressInteractStyleConfig.ILongPressInteractStyleCoreFix => ILongPressInteractStyleCoreFix.Pack(builder, _o.AsILongPressInteractStyleCoreFix()).Value, 
			TLongPressInteractStyleConfig.ILongPressInteractStyleSwordRider => ILongPressInteractStyleSwordRider.Pack(builder, _o.AsILongPressInteractStyleSwordRider()).Value, 
			_ => 0, 
		};
	}
}
