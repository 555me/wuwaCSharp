using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISkyboxTrigger_UnionUnion
{
	public ISkyboxTrigger_Union Type { get; set; }

	public object Value { get; set; }

	public ISkyboxTrigger_UnionUnion()
	{
		Type = ISkyboxTrigger_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISkyboxTriggerT AsISkyboxTrigger()
	{
		return As<ISkyboxTriggerT>();
	}

	public static ISkyboxTrigger_UnionUnion FromISkyboxTrigger(ISkyboxTriggerT _iskyboxtrigger)
	{
		return new ISkyboxTrigger_UnionUnion
		{
			Type = ISkyboxTrigger_Union.ISkyboxTrigger,
			Value = _iskyboxtrigger
		};
	}

	public ISkyboxDistanceTriggerT AsISkyboxDistanceTrigger()
	{
		return As<ISkyboxDistanceTriggerT>();
	}

	public static ISkyboxTrigger_UnionUnion FromISkyboxDistanceTrigger(ISkyboxDistanceTriggerT _iskyboxdistancetrigger)
	{
		return new ISkyboxTrigger_UnionUnion
		{
			Type = ISkyboxTrigger_Union.ISkyboxDistanceTrigger,
			Value = _iskyboxdistancetrigger
		};
	}

	public ISkyboxGlobalTriggerT AsISkyboxGlobalTrigger()
	{
		return As<ISkyboxGlobalTriggerT>();
	}

	public static ISkyboxTrigger_UnionUnion FromISkyboxGlobalTrigger(ISkyboxGlobalTriggerT _iskyboxglobaltrigger)
	{
		return new ISkyboxTrigger_UnionUnion
		{
			Type = ISkyboxTrigger_Union.ISkyboxGlobalTrigger,
			Value = _iskyboxglobaltrigger
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISkyboxTrigger_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISkyboxTrigger_Union.ISkyboxTrigger => ISkyboxTrigger.Pack(builder, _o.AsISkyboxTrigger()).Value, 
			ISkyboxTrigger_Union.ISkyboxDistanceTrigger => ISkyboxDistanceTrigger.Pack(builder, _o.AsISkyboxDistanceTrigger()).Value, 
			ISkyboxTrigger_Union.ISkyboxGlobalTrigger => ISkyboxGlobalTrigger.Pack(builder, _o.AsISkyboxGlobalTrigger()).Value, 
			_ => 0, 
		};
	}
}
