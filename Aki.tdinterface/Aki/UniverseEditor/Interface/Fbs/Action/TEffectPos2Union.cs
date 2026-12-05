using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TEffectPos2Union
{
	public TEffectPos2 Type { get; set; }

	public object Value { get; set; }

	public TEffectPos2Union()
	{
		Type = TEffectPos2.NONE;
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

	public static TEffectPos2Union FromIAbsolutePos2(IAbsolutePos2T _iabsolutepos2)
	{
		return new TEffectPos2Union
		{
			Type = TEffectPos2.IAbsolutePos2,
			Value = _iabsolutepos2
		};
	}

	public IEffectEntityPos2T AsIEffectEntityPos2()
	{
		return As<IEffectEntityPos2T>();
	}

	public static TEffectPos2Union FromIEffectEntityPos2(IEffectEntityPos2T _ieffectentitypos2)
	{
		return new TEffectPos2Union
		{
			Type = TEffectPos2.IEffectEntityPos2,
			Value = _ieffectentitypos2
		};
	}

	public IEffectPlayerPos2T AsIEffectPlayerPos2()
	{
		return As<IEffectPlayerPos2T>();
	}

	public static TEffectPos2Union FromIEffectPlayerPos2(IEffectPlayerPos2T _ieffectplayerpos2)
	{
		return new TEffectPos2Union
		{
			Type = TEffectPos2.IEffectPlayerPos2,
			Value = _ieffectplayerpos2
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEffectPos2Union _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEffectPos2.IAbsolutePos2 => IAbsolutePos2.Pack(builder, _o.AsIAbsolutePos2()).Value, 
			TEffectPos2.IEffectEntityPos2 => IEffectEntityPos2.Pack(builder, _o.AsIEffectEntityPos2()).Value, 
			TEffectPos2.IEffectPlayerPos2 => IEffectPlayerPos2.Pack(builder, _o.AsIEffectPlayerPos2()).Value, 
			_ => 0, 
		};
	}
}
