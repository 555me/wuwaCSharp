using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TShowTalkCameraMotionUnion
{
	public TShowTalkCameraMotion Type { get; set; }

	public object Value { get; set; }

	public TShowTalkCameraMotionUnion()
	{
		Type = TShowTalkCameraMotion.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IShowTalkCameraMotionPresetT AsIShowTalkCameraMotionPreset()
	{
		return As<IShowTalkCameraMotionPresetT>();
	}

	public static TShowTalkCameraMotionUnion FromIShowTalkCameraMotionPreset(IShowTalkCameraMotionPresetT _ishowtalkcameramotionpreset)
	{
		return new TShowTalkCameraMotionUnion
		{
			Type = TShowTalkCameraMotion.IShowTalkCameraMotionPreset,
			Value = _ishowtalkcameramotionpreset
		};
	}

	public IShowTalkCameraMotionTweenT AsIShowTalkCameraMotionTween()
	{
		return As<IShowTalkCameraMotionTweenT>();
	}

	public static TShowTalkCameraMotionUnion FromIShowTalkCameraMotionTween(IShowTalkCameraMotionTweenT _ishowtalkcameramotiontween)
	{
		return new TShowTalkCameraMotionUnion
		{
			Type = TShowTalkCameraMotion.IShowTalkCameraMotionTween,
			Value = _ishowtalkcameramotiontween
		};
	}

	public static int Pack(FlatBufferBuilder builder, TShowTalkCameraMotionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TShowTalkCameraMotion.IShowTalkCameraMotionPreset => IShowTalkCameraMotionPreset.Pack(builder, _o.AsIShowTalkCameraMotionPreset()).Value, 
			TShowTalkCameraMotion.IShowTalkCameraMotionTween => IShowTalkCameraMotionTween.Pack(builder, _o.AsIShowTalkCameraMotionTween()).Value, 
			_ => 0, 
		};
	}
}
