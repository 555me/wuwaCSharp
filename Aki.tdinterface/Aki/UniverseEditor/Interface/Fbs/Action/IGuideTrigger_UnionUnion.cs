using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGuideTrigger_UnionUnion
{
	public IGuideTrigger_Union Type { get; set; }

	public object Value { get; set; }

	public IGuideTrigger_UnionUnion()
	{
		Type = IGuideTrigger_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGuideTriggerT AsIGuideTrigger()
	{
		return As<IGuideTriggerT>();
	}

	public static IGuideTrigger_UnionUnion FromIGuideTrigger(IGuideTriggerT _iguidetrigger)
	{
		return new IGuideTrigger_UnionUnion
		{
			Type = IGuideTrigger_Union.IGuideTrigger,
			Value = _iguidetrigger
		};
	}

	public ICompleteGuideT AsICompleteGuide()
	{
		return As<ICompleteGuideT>();
	}

	public static IGuideTrigger_UnionUnion FromICompleteGuide(ICompleteGuideT _icompleteguide)
	{
		return new IGuideTrigger_UnionUnion
		{
			Type = IGuideTrigger_Union.ICompleteGuide,
			Value = _icompleteguide
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGuideTrigger_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGuideTrigger_Union.IGuideTrigger => IGuideTrigger.Pack(builder, _o.AsIGuideTrigger()).Value, 
			IGuideTrigger_Union.ICompleteGuide => ICompleteGuide.Pack(builder, _o.AsICompleteGuide()).Value, 
			_ => 0, 
		};
	}
}
