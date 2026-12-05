using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAudioControlType_UnionUnion
{
	public IAudioControlType_Union Type { get; set; }

	public object Value { get; set; }

	public IAudioControlType_UnionUnion()
	{
		Type = IAudioControlType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAudioControlTypeT AsIAudioControlType()
	{
		return As<IAudioControlTypeT>();
	}

	public static IAudioControlType_UnionUnion FromIAudioControlType(IAudioControlTypeT _iaudiocontroltype)
	{
		return new IAudioControlType_UnionUnion
		{
			Type = IAudioControlType_Union.IAudioControlType,
			Value = _iaudiocontroltype
		};
	}

	public IGramophoneAudioControlT AsIGramophoneAudioControl()
	{
		return As<IGramophoneAudioControlT>();
	}

	public static IAudioControlType_UnionUnion FromIGramophoneAudioControl(IGramophoneAudioControlT _igramophoneaudiocontrol)
	{
		return new IAudioControlType_UnionUnion
		{
			Type = IAudioControlType_Union.IGramophoneAudioControl,
			Value = _igramophoneaudiocontrol
		};
	}

	public ITrafficAudioControlT AsITrafficAudioControl()
	{
		return As<ITrafficAudioControlT>();
	}

	public static IAudioControlType_UnionUnion FromITrafficAudioControl(ITrafficAudioControlT _itrafficaudiocontrol)
	{
		return new IAudioControlType_UnionUnion
		{
			Type = IAudioControlType_Union.ITrafficAudioControl,
			Value = _itrafficaudiocontrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAudioControlType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAudioControlType_Union.IAudioControlType => IAudioControlType.Pack(builder, _o.AsIAudioControlType()).Value, 
			IAudioControlType_Union.IGramophoneAudioControl => IGramophoneAudioControl.Pack(builder, _o.AsIGramophoneAudioControl()).Value, 
			IAudioControlType_Union.ITrafficAudioControl => ITrafficAudioControl.Pack(builder, _o.AsITrafficAudioControl()).Value, 
			_ => 0, 
		};
	}
}
