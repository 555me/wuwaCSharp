using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAudioTypeBase_UnionUnion
{
	public IAudioTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IAudioTypeBase_UnionUnion()
	{
		Type = IAudioTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAudioTypeBaseT AsIAudioTypeBase()
	{
		return As<IAudioTypeBaseT>();
	}

	public static IAudioTypeBase_UnionUnion FromIAudioTypeBase(IAudioTypeBaseT _iaudiotypebase)
	{
		return new IAudioTypeBase_UnionUnion
		{
			Type = IAudioTypeBase_Union.IAudioTypeBase,
			Value = _iaudiotypebase
		};
	}

	public IRoleSceneVoiceT AsIRoleSceneVoice()
	{
		return As<IRoleSceneVoiceT>();
	}

	public static IAudioTypeBase_UnionUnion FromIRoleSceneVoice(IRoleSceneVoiceT _irolescenevoice)
	{
		return new IAudioTypeBase_UnionUnion
		{
			Type = IAudioTypeBase_Union.IRoleSceneVoice,
			Value = _irolescenevoice
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAudioTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAudioTypeBase_Union.IAudioTypeBase => IAudioTypeBase.Pack(builder, _o.AsIAudioTypeBase()).Value, 
			IAudioTypeBase_Union.IRoleSceneVoice => IRoleSceneVoice.Pack(builder, _o.AsIRoleSceneVoice()).Value, 
			_ => 0, 
		};
	}
}
