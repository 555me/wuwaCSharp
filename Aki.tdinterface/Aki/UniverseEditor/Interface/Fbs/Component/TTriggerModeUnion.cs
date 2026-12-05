using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTriggerModeUnion
{
	public TTriggerMode Type { get; set; }

	public object Value { get; set; }

	public TTriggerModeUnion()
	{
		Type = TTriggerMode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISkyboxDistanceTriggerT AsISkyboxDistanceTrigger()
	{
		return As<ISkyboxDistanceTriggerT>();
	}

	public static TTriggerModeUnion FromISkyboxDistanceTrigger(ISkyboxDistanceTriggerT _iskyboxdistancetrigger)
	{
		return new TTriggerModeUnion
		{
			Type = TTriggerMode.ISkyboxDistanceTrigger,
			Value = _iskyboxdistancetrigger
		};
	}

	public ISkyboxGlobalTriggerT AsISkyboxGlobalTrigger()
	{
		return As<ISkyboxGlobalTriggerT>();
	}

	public static TTriggerModeUnion FromISkyboxGlobalTrigger(ISkyboxGlobalTriggerT _iskyboxglobaltrigger)
	{
		return new TTriggerModeUnion
		{
			Type = TTriggerMode.ISkyboxGlobalTrigger,
			Value = _iskyboxglobaltrigger
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTriggerModeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTriggerMode.ISkyboxDistanceTrigger => ISkyboxDistanceTrigger.Pack(builder, _o.AsISkyboxDistanceTrigger()).Value, 
			TTriggerMode.ISkyboxGlobalTrigger => ISkyboxGlobalTrigger.Pack(builder, _o.AsISkyboxGlobalTrigger()).Value, 
			_ => 0, 
		};
	}
}
