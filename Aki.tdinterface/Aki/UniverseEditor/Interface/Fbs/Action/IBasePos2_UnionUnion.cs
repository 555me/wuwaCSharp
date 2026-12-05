using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBasePos2_UnionUnion
{
	public IBasePos2_Union Type { get; set; }

	public object Value { get; set; }

	public IBasePos2_UnionUnion()
	{
		Type = IBasePos2_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBasePos2T AsIBasePos2()
	{
		return As<IBasePos2T>();
	}

	public static IBasePos2_UnionUnion FromIBasePos2(IBasePos2T _ibasepos2)
	{
		return new IBasePos2_UnionUnion
		{
			Type = IBasePos2_Union.IBasePos2,
			Value = _ibasepos2
		};
	}

	public IPlayerPos2T AsIPlayerPos2()
	{
		return As<IPlayerPos2T>();
	}

	public static IBasePos2_UnionUnion FromIPlayerPos2(IPlayerPos2T _iplayerpos2)
	{
		return new IBasePos2_UnionUnion
		{
			Type = IBasePos2_Union.IPlayerPos2,
			Value = _iplayerpos2
		};
	}

	public IEffectPlayerPos2T AsIEffectPlayerPos2()
	{
		return As<IEffectPlayerPos2T>();
	}

	public static IBasePos2_UnionUnion FromIEffectPlayerPos2(IEffectPlayerPos2T _ieffectplayerpos2)
	{
		return new IBasePos2_UnionUnion
		{
			Type = IBasePos2_Union.IEffectPlayerPos2,
			Value = _ieffectplayerpos2
		};
	}

	public IEntityPos2T AsIEntityPos2()
	{
		return As<IEntityPos2T>();
	}

	public static IBasePos2_UnionUnion FromIEntityPos2(IEntityPos2T _ientitypos2)
	{
		return new IBasePos2_UnionUnion
		{
			Type = IBasePos2_Union.IEntityPos2,
			Value = _ientitypos2
		};
	}

	public IEffectEntityPos2T AsIEffectEntityPos2()
	{
		return As<IEffectEntityPos2T>();
	}

	public static IBasePos2_UnionUnion FromIEffectEntityPos2(IEffectEntityPos2T _ieffectentitypos2)
	{
		return new IBasePos2_UnionUnion
		{
			Type = IBasePos2_Union.IEffectEntityPos2,
			Value = _ieffectentitypos2
		};
	}

	public IAbsolutePos2T AsIAbsolutePos2()
	{
		return As<IAbsolutePos2T>();
	}

	public static IBasePos2_UnionUnion FromIAbsolutePos2(IAbsolutePos2T _iabsolutepos2)
	{
		return new IBasePos2_UnionUnion
		{
			Type = IBasePos2_Union.IAbsolutePos2,
			Value = _iabsolutepos2
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBasePos2_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBasePos2_Union.IBasePos2 => IBasePos2.Pack(builder, _o.AsIBasePos2()).Value, 
			IBasePos2_Union.IPlayerPos2 => IPlayerPos2.Pack(builder, _o.AsIPlayerPos2()).Value, 
			IBasePos2_Union.IEffectPlayerPos2 => IEffectPlayerPos2.Pack(builder, _o.AsIEffectPlayerPos2()).Value, 
			IBasePos2_Union.IEntityPos2 => IEntityPos2.Pack(builder, _o.AsIEntityPos2()).Value, 
			IBasePos2_Union.IEffectEntityPos2 => IEffectEntityPos2.Pack(builder, _o.AsIEffectEntityPos2()).Value, 
			IBasePos2_Union.IAbsolutePos2 => IAbsolutePos2.Pack(builder, _o.AsIAbsolutePos2()).Value, 
			_ => 0, 
		};
	}
}
