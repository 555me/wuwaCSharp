using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILongPressInteractStyleConfig_UnionUnion
{
	public ILongPressInteractStyleConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ILongPressInteractStyleConfig_UnionUnion()
	{
		Type = ILongPressInteractStyleConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILongPressInteractStyleConfigT AsILongPressInteractStyleConfig()
	{
		return As<ILongPressInteractStyleConfigT>();
	}

	public static ILongPressInteractStyleConfig_UnionUnion FromILongPressInteractStyleConfig(ILongPressInteractStyleConfigT _ilongpressinteractstyleconfig)
	{
		return new ILongPressInteractStyleConfig_UnionUnion
		{
			Type = ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfig,
			Value = _ilongpressinteractstyleconfig
		};
	}

	public ILongPressInteractStyleConfigDefaultT AsILongPressInteractStyleConfigDefault()
	{
		return As<ILongPressInteractStyleConfigDefaultT>();
	}

	public static ILongPressInteractStyleConfig_UnionUnion FromILongPressInteractStyleConfigDefault(ILongPressInteractStyleConfigDefaultT _ilongpressinteractstyleconfigdefault)
	{
		return new ILongPressInteractStyleConfig_UnionUnion
		{
			Type = ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfigDefault,
			Value = _ilongpressinteractstyleconfigdefault
		};
	}

	public ILongPressInteractStyleConfigTimeBackInteractT AsILongPressInteractStyleConfigTimeBackInteract()
	{
		return As<ILongPressInteractStyleConfigTimeBackInteractT>();
	}

	public static ILongPressInteractStyleConfig_UnionUnion FromILongPressInteractStyleConfigTimeBackInteract(ILongPressInteractStyleConfigTimeBackInteractT _ilongpressinteractstyleconfigtimebackinteract)
	{
		return new ILongPressInteractStyleConfig_UnionUnion
		{
			Type = ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfigTimeBackInteract,
			Value = _ilongpressinteractstyleconfigtimebackinteract
		};
	}

	public ILongPressInteractStyleSwordRiderT AsILongPressInteractStyleSwordRider()
	{
		return As<ILongPressInteractStyleSwordRiderT>();
	}

	public static ILongPressInteractStyleConfig_UnionUnion FromILongPressInteractStyleSwordRider(ILongPressInteractStyleSwordRiderT _ilongpressinteractstyleswordrider)
	{
		return new ILongPressInteractStyleConfig_UnionUnion
		{
			Type = ILongPressInteractStyleConfig_Union.ILongPressInteractStyleSwordRider,
			Value = _ilongpressinteractstyleswordrider
		};
	}

	public ILongPressInteractStyleCoreFixT AsILongPressInteractStyleCoreFix()
	{
		return As<ILongPressInteractStyleCoreFixT>();
	}

	public static ILongPressInteractStyleConfig_UnionUnion FromILongPressInteractStyleCoreFix(ILongPressInteractStyleCoreFixT _ilongpressinteractstylecorefix)
	{
		return new ILongPressInteractStyleConfig_UnionUnion
		{
			Type = ILongPressInteractStyleConfig_Union.ILongPressInteractStyleCoreFix,
			Value = _ilongpressinteractstylecorefix
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILongPressInteractStyleConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfig => ILongPressInteractStyleConfig.Pack(builder, _o.AsILongPressInteractStyleConfig()).Value, 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfigDefault => ILongPressInteractStyleConfigDefault.Pack(builder, _o.AsILongPressInteractStyleConfigDefault()).Value, 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfigTimeBackInteract => ILongPressInteractStyleConfigTimeBackInteract.Pack(builder, _o.AsILongPressInteractStyleConfigTimeBackInteract()).Value, 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleSwordRider => ILongPressInteractStyleSwordRider.Pack(builder, _o.AsILongPressInteractStyleSwordRider()).Value, 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleCoreFix => ILongPressInteractStyleCoreFix.Pack(builder, _o.AsILongPressInteractStyleCoreFix()).Value, 
			_ => 0, 
		};
	}
}
