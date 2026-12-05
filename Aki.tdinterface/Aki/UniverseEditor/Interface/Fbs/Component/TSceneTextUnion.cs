using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TSceneTextUnion
{
	public TSceneText Type { get; set; }

	public object Value { get; set; }

	public TSceneTextUnion()
	{
		Type = TSceneText.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneTextGuideUiT AsISceneTextGuideUi()
	{
		return As<ISceneTextGuideUiT>();
	}

	public static TSceneTextUnion FromISceneTextGuideUi(ISceneTextGuideUiT _iscenetextguideui)
	{
		return new TSceneTextUnion
		{
			Type = TSceneText.ISceneTextGuideUi,
			Value = _iscenetextguideui
		};
	}

	public ISceneTextSubtitleWithVoiceT AsISceneTextSubtitleWithVoice()
	{
		return As<ISceneTextSubtitleWithVoiceT>();
	}

	public static TSceneTextUnion FromISceneTextSubtitleWithVoice(ISceneTextSubtitleWithVoiceT _iscenetextsubtitlewithvoice)
	{
		return new TSceneTextUnion
		{
			Type = TSceneText.ISceneTextSubtitleWithVoice,
			Value = _iscenetextsubtitlewithvoice
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneTextUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneText.ISceneTextGuideUi => ISceneTextGuideUi.Pack(builder, _o.AsISceneTextGuideUi()).Value, 
			TSceneText.ISceneTextSubtitleWithVoice => ISceneTextSubtitleWithVoice.Pack(builder, _o.AsISceneTextSubtitleWithVoice()).Value, 
			_ => 0, 
		};
	}
}
