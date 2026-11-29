using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEventTypeConfig_UnionUnion
{
	public IEventTypeConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IEventTypeConfig_UnionUnion()
	{
		Type = IEventTypeConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEventTypeConfigT AsIEventTypeConfig()
	{
		return As<IEventTypeConfigT>();
	}

	public static IEventTypeConfig_UnionUnion FromIEventTypeConfig(IEventTypeConfigT _ieventtypeconfig)
	{
		return new IEventTypeConfig_UnionUnion
		{
			Type = IEventTypeConfig_Union.IEventTypeConfig,
			Value = _ieventtypeconfig
		};
	}

	public ICommonEventVarValueChangeT AsICommonEventVarValueChange()
	{
		return As<ICommonEventVarValueChangeT>();
	}

	public static IEventTypeConfig_UnionUnion FromICommonEventVarValueChange(ICommonEventVarValueChangeT _icommoneventvarvaluechange)
	{
		return new IEventTypeConfig_UnionUnion
		{
			Type = IEventTypeConfig_Union.ICommonEventVarValueChange,
			Value = _icommoneventvarvaluechange
		};
	}

	public ICommonEventEntityStateChangeT AsICommonEventEntityStateChange()
	{
		return As<ICommonEventEntityStateChangeT>();
	}

	public static IEventTypeConfig_UnionUnion FromICommonEventEntityStateChange(ICommonEventEntityStateChangeT _icommonevententitystatechange)
	{
		return new IEventTypeConfig_UnionUnion
		{
			Type = IEventTypeConfig_Union.ICommonEventEntityStateChange,
			Value = _icommonevententitystatechange
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEventTypeConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEventTypeConfig_Union.IEventTypeConfig => IEventTypeConfig.Pack(builder, _o.AsIEventTypeConfig()).Value, 
			IEventTypeConfig_Union.ICommonEventVarValueChange => ICommonEventVarValueChange.Pack(builder, _o.AsICommonEventVarValueChange()).Value, 
			IEventTypeConfig_Union.ICommonEventEntityStateChange => ICommonEventEntityStateChange.Pack(builder, _o.AsICommonEventEntityStateChange()).Value, 
			_ => 0, 
		};
	}
}
