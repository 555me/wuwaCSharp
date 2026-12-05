using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSceneUiSubtitleTextUnion
{
	public TSceneUiSubtitleText Type { get; set; }

	public object Value { get; set; }

	public TSceneUiSubtitleTextUnion()
	{
		Type = TSceneUiSubtitleText.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneUiSubtitleTextFlowT AsISceneUiSubtitleTextFlow()
	{
		return As<ISceneUiSubtitleTextFlowT>();
	}

	public static TSceneUiSubtitleTextUnion FromISceneUiSubtitleTextFlow(ISceneUiSubtitleTextFlowT _isceneuisubtitletextflow)
	{
		return new TSceneUiSubtitleTextUnion
		{
			Type = TSceneUiSubtitleText.ISceneUiSubtitleTextFlow,
			Value = _isceneuisubtitletextflow
		};
	}

	public ISceneUiSubtitleTextKeyT AsISceneUiSubtitleTextKey()
	{
		return As<ISceneUiSubtitleTextKeyT>();
	}

	public static TSceneUiSubtitleTextUnion FromISceneUiSubtitleTextKey(ISceneUiSubtitleTextKeyT _isceneuisubtitletextkey)
	{
		return new TSceneUiSubtitleTextUnion
		{
			Type = TSceneUiSubtitleText.ISceneUiSubtitleTextKey,
			Value = _isceneuisubtitletextkey
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneUiSubtitleTextUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneUiSubtitleText.ISceneUiSubtitleTextFlow => ISceneUiSubtitleTextFlow.Pack(builder, _o.AsISceneUiSubtitleTextFlow()).Value, 
			TSceneUiSubtitleText.ISceneUiSubtitleTextKey => ISceneUiSubtitleTextKey.Pack(builder, _o.AsISceneUiSubtitleTextKey()).Value, 
			_ => 0, 
		};
	}
}
