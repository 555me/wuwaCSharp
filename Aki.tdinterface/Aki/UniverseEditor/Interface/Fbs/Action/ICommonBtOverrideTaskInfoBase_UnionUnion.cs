using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtOverrideTaskInfoBase_UnionUnion
{
	public ICommonBtOverrideTaskInfoBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICommonBtOverrideTaskInfoBase_UnionUnion()
	{
		Type = ICommonBtOverrideTaskInfoBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonBtOverrideTaskInfoBaseT AsICommonBtOverrideTaskInfoBase()
	{
		return As<ICommonBtOverrideTaskInfoBaseT>();
	}

	public static ICommonBtOverrideTaskInfoBase_UnionUnion FromICommonBtOverrideTaskInfoBase(ICommonBtOverrideTaskInfoBaseT _icommonbtoverridetaskinfobase)
	{
		return new ICommonBtOverrideTaskInfoBase_UnionUnion
		{
			Type = ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideTaskInfoBase,
			Value = _icommonbtoverridetaskinfobase
		};
	}

	public ICommonBtOverrideActionInfoT AsICommonBtOverrideActionInfo()
	{
		return As<ICommonBtOverrideActionInfoT>();
	}

	public static ICommonBtOverrideTaskInfoBase_UnionUnion FromICommonBtOverrideActionInfo(ICommonBtOverrideActionInfoT _icommonbtoverrideactioninfo)
	{
		return new ICommonBtOverrideTaskInfoBase_UnionUnion
		{
			Type = ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideActionInfo,
			Value = _icommonbtoverrideactioninfo
		};
	}

	public ICommonBtOverrideConditionInfoT AsICommonBtOverrideConditionInfo()
	{
		return As<ICommonBtOverrideConditionInfoT>();
	}

	public static ICommonBtOverrideTaskInfoBase_UnionUnion FromICommonBtOverrideConditionInfo(ICommonBtOverrideConditionInfoT _icommonbtoverrideconditioninfo)
	{
		return new ICommonBtOverrideTaskInfoBase_UnionUnion
		{
			Type = ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideConditionInfo,
			Value = _icommonbtoverrideconditioninfo
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICommonBtOverrideTaskInfoBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideTaskInfoBase => ICommonBtOverrideTaskInfoBase.Pack(builder, _o.AsICommonBtOverrideTaskInfoBase()).Value, 
			ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideActionInfo => ICommonBtOverrideActionInfo.Pack(builder, _o.AsICommonBtOverrideActionInfo()).Value, 
			ICommonBtOverrideTaskInfoBase_Union.ICommonBtOverrideConditionInfo => ICommonBtOverrideConditionInfo.Pack(builder, _o.AsICommonBtOverrideConditionInfo()).Value, 
			_ => 0, 
		};
	}
}
