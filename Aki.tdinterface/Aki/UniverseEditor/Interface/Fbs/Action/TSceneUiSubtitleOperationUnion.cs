using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSceneUiSubtitleOperationUnion
{
	public TSceneUiSubtitleOperation Type { get; set; }

	public object Value { get; set; }

	public TSceneUiSubtitleOperationUnion()
	{
		Type = TSceneUiSubtitleOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRemoveSceneUiSubtitleT AsIRemoveSceneUiSubtitle()
	{
		return As<IRemoveSceneUiSubtitleT>();
	}

	public static TSceneUiSubtitleOperationUnion FromIRemoveSceneUiSubtitle(IRemoveSceneUiSubtitleT _iremovesceneuisubtitle)
	{
		return new TSceneUiSubtitleOperationUnion
		{
			Type = TSceneUiSubtitleOperation.IRemoveSceneUiSubtitle,
			Value = _iremovesceneuisubtitle
		};
	}

	public ISpawnSceneUiSubtitleT AsISpawnSceneUiSubtitle()
	{
		return As<ISpawnSceneUiSubtitleT>();
	}

	public static TSceneUiSubtitleOperationUnion FromISpawnSceneUiSubtitle(ISpawnSceneUiSubtitleT _ispawnsceneuisubtitle)
	{
		return new TSceneUiSubtitleOperationUnion
		{
			Type = TSceneUiSubtitleOperation.ISpawnSceneUiSubtitle,
			Value = _ispawnsceneuisubtitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneUiSubtitleOperationUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneUiSubtitleOperation.IRemoveSceneUiSubtitle => IRemoveSceneUiSubtitle.Pack(builder, _o.AsIRemoveSceneUiSubtitle()).Value, 
			TSceneUiSubtitleOperation.ISpawnSceneUiSubtitle => ISpawnSceneUiSubtitle.Pack(builder, _o.AsISpawnSceneUiSubtitle()).Value, 
			_ => 0, 
		};
	}
}
