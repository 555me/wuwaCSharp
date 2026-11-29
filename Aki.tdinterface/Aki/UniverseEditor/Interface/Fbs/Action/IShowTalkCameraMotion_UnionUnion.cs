using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkCameraMotion_UnionUnion
{
	public IShowTalkCameraMotion_Union Type { get; set; }

	public object Value { get; set; }

	public IShowTalkCameraMotion_UnionUnion()
	{
		Type = IShowTalkCameraMotion_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IShowTalkCameraMotionT AsIShowTalkCameraMotion()
	{
		return As<IShowTalkCameraMotionT>();
	}

	public static IShowTalkCameraMotion_UnionUnion FromIShowTalkCameraMotion(IShowTalkCameraMotionT _ishowtalkcameramotion)
	{
		return new IShowTalkCameraMotion_UnionUnion
		{
			Type = IShowTalkCameraMotion_Union.IShowTalkCameraMotion,
			Value = _ishowtalkcameramotion
		};
	}

	public IShowTalkCameraMotionPresetT AsIShowTalkCameraMotionPreset()
	{
		return As<IShowTalkCameraMotionPresetT>();
	}

	public static IShowTalkCameraMotion_UnionUnion FromIShowTalkCameraMotionPreset(IShowTalkCameraMotionPresetT _ishowtalkcameramotionpreset)
	{
		return new IShowTalkCameraMotion_UnionUnion
		{
			Type = IShowTalkCameraMotion_Union.IShowTalkCameraMotionPreset,
			Value = _ishowtalkcameramotionpreset
		};
	}

	public IShowTalkCameraMotionTweenT AsIShowTalkCameraMotionTween()
	{
		return As<IShowTalkCameraMotionTweenT>();
	}

	public static IShowTalkCameraMotion_UnionUnion FromIShowTalkCameraMotionTween(IShowTalkCameraMotionTweenT _ishowtalkcameramotiontween)
	{
		return new IShowTalkCameraMotion_UnionUnion
		{
			Type = IShowTalkCameraMotion_Union.IShowTalkCameraMotionTween,
			Value = _ishowtalkcameramotiontween
		};
	}

	public static int Pack(FlatBufferBuilder builder, IShowTalkCameraMotion_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IShowTalkCameraMotion_Union.IShowTalkCameraMotion => IShowTalkCameraMotion.Pack(builder, _o.AsIShowTalkCameraMotion()).Value, 
			IShowTalkCameraMotion_Union.IShowTalkCameraMotionPreset => IShowTalkCameraMotionPreset.Pack(builder, _o.AsIShowTalkCameraMotionPreset()).Value, 
			IShowTalkCameraMotion_Union.IShowTalkCameraMotionTween => IShowTalkCameraMotionTween.Pack(builder, _o.AsIShowTalkCameraMotionTween()).Value, 
			_ => 0, 
		};
	}
}
