using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCommonBtPlaceholderValueUnion
{
	public TCommonBtPlaceholderValue Type { get; set; }

	public object Value { get; set; }

	public TCommonBtPlaceholderValueUnion()
	{
		Type = TCommonBtPlaceholderValue.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonBtOverrideActionInfoT AsICommonBtOverrideActionInfo()
	{
		return As<ICommonBtOverrideActionInfoT>();
	}

	public static TCommonBtPlaceholderValueUnion FromICommonBtOverrideActionInfo(ICommonBtOverrideActionInfoT _icommonbtoverrideactioninfo)
	{
		return new TCommonBtPlaceholderValueUnion
		{
			Type = TCommonBtPlaceholderValue.ICommonBtOverrideActionInfo,
			Value = _icommonbtoverrideactioninfo
		};
	}

	public ICommonBtOverrideConditionInfoT AsICommonBtOverrideConditionInfo()
	{
		return As<ICommonBtOverrideConditionInfoT>();
	}

	public static TCommonBtPlaceholderValueUnion FromICommonBtOverrideConditionInfo(ICommonBtOverrideConditionInfoT _icommonbtoverrideconditioninfo)
	{
		return new TCommonBtPlaceholderValueUnion
		{
			Type = TCommonBtPlaceholderValue.ICommonBtOverrideConditionInfo,
			Value = _icommonbtoverrideconditioninfo
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCommonBtPlaceholderValueUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCommonBtPlaceholderValue.ICommonBtOverrideActionInfo => ICommonBtOverrideActionInfo.Pack(builder, _o.AsICommonBtOverrideActionInfo()).Value, 
			TCommonBtPlaceholderValue.ICommonBtOverrideConditionInfo => ICommonBtOverrideConditionInfo.Pack(builder, _o.AsICommonBtOverrideConditionInfo()).Value, 
			_ => 0, 
		};
	}
}
