using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelStopScreenEffectConfigBase_UnionUnion
{
	public IVisualNovelStopScreenEffectConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelStopScreenEffectConfigBase_UnionUnion()
	{
		Type = IVisualNovelStopScreenEffectConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelStopScreenEffectConfigBaseT AsIVisualNovelStopScreenEffectConfigBase()
	{
		return As<IVisualNovelStopScreenEffectConfigBaseT>();
	}

	public static IVisualNovelStopScreenEffectConfigBase_UnionUnion FromIVisualNovelStopScreenEffectConfigBase(IVisualNovelStopScreenEffectConfigBaseT _ivisualnovelstopscreeneffectconfigbase)
	{
		return new IVisualNovelStopScreenEffectConfigBase_UnionUnion
		{
			Type = IVisualNovelStopScreenEffectConfigBase_Union.IVisualNovelStopScreenEffectConfigBase,
			Value = _ivisualnovelstopscreeneffectconfigbase
		};
	}

	public IVisualNovelStopScreenEffectPersistentT AsIVisualNovelStopScreenEffectPersistent()
	{
		return As<IVisualNovelStopScreenEffectPersistentT>();
	}

	public static IVisualNovelStopScreenEffectConfigBase_UnionUnion FromIVisualNovelStopScreenEffectPersistent(IVisualNovelStopScreenEffectPersistentT _ivisualnovelstopscreeneffectpersistent)
	{
		return new IVisualNovelStopScreenEffectConfigBase_UnionUnion
		{
			Type = IVisualNovelStopScreenEffectConfigBase_Union.IVisualNovelStopScreenEffectPersistent,
			Value = _ivisualnovelstopscreeneffectpersistent
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelStopScreenEffectConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelStopScreenEffectConfigBase_Union.IVisualNovelStopScreenEffectConfigBase => IVisualNovelStopScreenEffectConfigBase.Pack(builder, _o.AsIVisualNovelStopScreenEffectConfigBase()).Value, 
			IVisualNovelStopScreenEffectConfigBase_Union.IVisualNovelStopScreenEffectPersistent => IVisualNovelStopScreenEffectPersistent.Pack(builder, _o.AsIVisualNovelStopScreenEffectPersistent()).Value, 
			_ => 0, 
		};
	}
}
