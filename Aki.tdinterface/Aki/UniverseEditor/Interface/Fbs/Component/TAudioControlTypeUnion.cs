using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TAudioControlTypeUnion
{
	public TAudioControlType Type { get; set; }

	public object Value { get; set; }

	public TAudioControlTypeUnion()
	{
		Type = TAudioControlType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGramophoneAudioControlT AsIGramophoneAudioControl()
	{
		return As<IGramophoneAudioControlT>();
	}

	public static TAudioControlTypeUnion FromIGramophoneAudioControl(IGramophoneAudioControlT _igramophoneaudiocontrol)
	{
		return new TAudioControlTypeUnion
		{
			Type = TAudioControlType.IGramophoneAudioControl,
			Value = _igramophoneaudiocontrol
		};
	}

	public ITrafficAudioControlT AsITrafficAudioControl()
	{
		return As<ITrafficAudioControlT>();
	}

	public static TAudioControlTypeUnion FromITrafficAudioControl(ITrafficAudioControlT _itrafficaudiocontrol)
	{
		return new TAudioControlTypeUnion
		{
			Type = TAudioControlType.ITrafficAudioControl,
			Value = _itrafficaudiocontrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAudioControlTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAudioControlType.IGramophoneAudioControl => IGramophoneAudioControl.Pack(builder, _o.AsIGramophoneAudioControl()).Value, 
			TAudioControlType.ITrafficAudioControl => ITrafficAudioControl.Pack(builder, _o.AsITrafficAudioControl()).Value, 
			_ => 0, 
		};
	}
}
