using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPlayScreenEffectConfigBase_UnionUnion
{
	public IVisualNovelPlayScreenEffectConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelPlayScreenEffectConfigBase_UnionUnion()
	{
		Type = IVisualNovelPlayScreenEffectConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelPlayScreenEffectConfigBaseT AsIVisualNovelPlayScreenEffectConfigBase()
	{
		return As<IVisualNovelPlayScreenEffectConfigBaseT>();
	}

	public static IVisualNovelPlayScreenEffectConfigBase_UnionUnion FromIVisualNovelPlayScreenEffectConfigBase(IVisualNovelPlayScreenEffectConfigBaseT _ivisualnovelplayscreeneffectconfigbase)
	{
		return new IVisualNovelPlayScreenEffectConfigBase_UnionUnion
		{
			Type = IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectConfigBase,
			Value = _ivisualnovelplayscreeneffectconfigbase
		};
	}

	public IVisualNovelPlayScreenEffectOneShotT AsIVisualNovelPlayScreenEffectOneShot()
	{
		return As<IVisualNovelPlayScreenEffectOneShotT>();
	}

	public static IVisualNovelPlayScreenEffectConfigBase_UnionUnion FromIVisualNovelPlayScreenEffectOneShot(IVisualNovelPlayScreenEffectOneShotT _ivisualnovelplayscreeneffectoneshot)
	{
		return new IVisualNovelPlayScreenEffectConfigBase_UnionUnion
		{
			Type = IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectOneShot,
			Value = _ivisualnovelplayscreeneffectoneshot
		};
	}

	public IVisualNovelPlayScreenEffectPersistentT AsIVisualNovelPlayScreenEffectPersistent()
	{
		return As<IVisualNovelPlayScreenEffectPersistentT>();
	}

	public static IVisualNovelPlayScreenEffectConfigBase_UnionUnion FromIVisualNovelPlayScreenEffectPersistent(IVisualNovelPlayScreenEffectPersistentT _ivisualnovelplayscreeneffectpersistent)
	{
		return new IVisualNovelPlayScreenEffectConfigBase_UnionUnion
		{
			Type = IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectPersistent,
			Value = _ivisualnovelplayscreeneffectpersistent
		};
	}

	public IVisualNovelPlayScreenEffectCustomT AsIVisualNovelPlayScreenEffectCustom()
	{
		return As<IVisualNovelPlayScreenEffectCustomT>();
	}

	public static IVisualNovelPlayScreenEffectConfigBase_UnionUnion FromIVisualNovelPlayScreenEffectCustom(IVisualNovelPlayScreenEffectCustomT _ivisualnovelplayscreeneffectcustom)
	{
		return new IVisualNovelPlayScreenEffectConfigBase_UnionUnion
		{
			Type = IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectCustom,
			Value = _ivisualnovelplayscreeneffectcustom
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelPlayScreenEffectConfigBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectConfigBase => IVisualNovelPlayScreenEffectConfigBase.Pack(builder, _o.AsIVisualNovelPlayScreenEffectConfigBase()).Value, 
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectOneShot => IVisualNovelPlayScreenEffectOneShot.Pack(builder, _o.AsIVisualNovelPlayScreenEffectOneShot()).Value, 
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectPersistent => IVisualNovelPlayScreenEffectPersistent.Pack(builder, _o.AsIVisualNovelPlayScreenEffectPersistent()).Value, 
			IVisualNovelPlayScreenEffectConfigBase_Union.IVisualNovelPlayScreenEffectCustom => IVisualNovelPlayScreenEffectCustom.Pack(builder, _o.AsIVisualNovelPlayScreenEffectCustom()).Value, 
			_ => 0, 
		};
	}
}
