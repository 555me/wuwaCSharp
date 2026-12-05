using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVisualNovelPlayScreenEffectConfigUnion
{
	public TVisualNovelPlayScreenEffectConfig Type { get; set; }

	public object Value { get; set; }

	public TVisualNovelPlayScreenEffectConfigUnion()
	{
		Type = TVisualNovelPlayScreenEffectConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelPlayScreenEffectCustomT AsIVisualNovelPlayScreenEffectCustom()
	{
		return As<IVisualNovelPlayScreenEffectCustomT>();
	}

	public static TVisualNovelPlayScreenEffectConfigUnion FromIVisualNovelPlayScreenEffectCustom(IVisualNovelPlayScreenEffectCustomT _ivisualnovelplayscreeneffectcustom)
	{
		return new TVisualNovelPlayScreenEffectConfigUnion
		{
			Type = TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectCustom,
			Value = _ivisualnovelplayscreeneffectcustom
		};
	}

	public IVisualNovelPlayScreenEffectOneShotT AsIVisualNovelPlayScreenEffectOneShot()
	{
		return As<IVisualNovelPlayScreenEffectOneShotT>();
	}

	public static TVisualNovelPlayScreenEffectConfigUnion FromIVisualNovelPlayScreenEffectOneShot(IVisualNovelPlayScreenEffectOneShotT _ivisualnovelplayscreeneffectoneshot)
	{
		return new TVisualNovelPlayScreenEffectConfigUnion
		{
			Type = TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectOneShot,
			Value = _ivisualnovelplayscreeneffectoneshot
		};
	}

	public IVisualNovelPlayScreenEffectPersistentT AsIVisualNovelPlayScreenEffectPersistent()
	{
		return As<IVisualNovelPlayScreenEffectPersistentT>();
	}

	public static TVisualNovelPlayScreenEffectConfigUnion FromIVisualNovelPlayScreenEffectPersistent(IVisualNovelPlayScreenEffectPersistentT _ivisualnovelplayscreeneffectpersistent)
	{
		return new TVisualNovelPlayScreenEffectConfigUnion
		{
			Type = TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectPersistent,
			Value = _ivisualnovelplayscreeneffectpersistent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisualNovelPlayScreenEffectConfigUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectCustom => IVisualNovelPlayScreenEffectCustom.Pack(builder, _o.AsIVisualNovelPlayScreenEffectCustom()).Value, 
			TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectOneShot => IVisualNovelPlayScreenEffectOneShot.Pack(builder, _o.AsIVisualNovelPlayScreenEffectOneShot()).Value, 
			TVisualNovelPlayScreenEffectConfig.IVisualNovelPlayScreenEffectPersistent => IVisualNovelPlayScreenEffectPersistent.Pack(builder, _o.AsIVisualNovelPlayScreenEffectPersistent()).Value, 
			_ => 0, 
		};
	}
}
