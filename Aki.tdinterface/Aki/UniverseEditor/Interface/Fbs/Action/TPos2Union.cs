using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPos2Union
{
	public TPos2 Type { get; set; }

	public object Value { get; set; }

	public TPos2Union()
	{
		Type = TPos2.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAbsolutePos2T AsIAbsolutePos2()
	{
		return As<IAbsolutePos2T>();
	}

	public static TPos2Union FromIAbsolutePos2(IAbsolutePos2T _iabsolutepos2)
	{
		return new TPos2Union
		{
			Type = TPos2.IAbsolutePos2,
			Value = _iabsolutepos2
		};
	}

	public IEntityPos2T AsIEntityPos2()
	{
		return As<IEntityPos2T>();
	}

	public static TPos2Union FromIEntityPos2(IEntityPos2T _ientitypos2)
	{
		return new TPos2Union
		{
			Type = TPos2.IEntityPos2,
			Value = _ientitypos2
		};
	}

	public IPlayerPos2T AsIPlayerPos2()
	{
		return As<IPlayerPos2T>();
	}

	public static TPos2Union FromIPlayerPos2(IPlayerPos2T _iplayerpos2)
	{
		return new TPos2Union
		{
			Type = TPos2.IPlayerPos2,
			Value = _iplayerpos2
		};
	}

	public IEffectPlayerPos2T AsIEffectPlayerPos2()
	{
		return As<IEffectPlayerPos2T>();
	}

	public static TPos2Union FromIEffectPlayerPos2(IEffectPlayerPos2T _ieffectplayerpos2)
	{
		return new TPos2Union
		{
			Type = TPos2.IEffectPlayerPos2,
			Value = _ieffectplayerpos2
		};
	}

	public IEffectEntityPos2T AsIEffectEntityPos2()
	{
		return As<IEffectEntityPos2T>();
	}

	public static TPos2Union FromIEffectEntityPos2(IEffectEntityPos2T _ieffectentitypos2)
	{
		return new TPos2Union
		{
			Type = TPos2.IEffectEntityPos2,
			Value = _ieffectentitypos2
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPos2Union _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPos2.IAbsolutePos2 => IAbsolutePos2.Pack(builder, _o.AsIAbsolutePos2()).Value, 
			TPos2.IEntityPos2 => IEntityPos2.Pack(builder, _o.AsIEntityPos2()).Value, 
			TPos2.IPlayerPos2 => IPlayerPos2.Pack(builder, _o.AsIPlayerPos2()).Value, 
			TPos2.IEffectPlayerPos2 => IEffectPlayerPos2.Pack(builder, _o.AsIEffectPlayerPos2()).Value, 
			TPos2.IEffectEntityPos2 => IEffectEntityPos2.Pack(builder, _o.AsIEffectEntityPos2()).Value, 
			_ => 0, 
		};
	}
}
