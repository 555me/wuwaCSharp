using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IItemVariableBase_UnionUnion
{
	public IItemVariableBase_Union Type { get; set; }

	public object Value { get; set; }

	public IItemVariableBase_UnionUnion()
	{
		Type = IItemVariableBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IItemVariableBaseT AsIItemVariableBase()
	{
		return As<IItemVariableBaseT>();
	}

	public static IItemVariableBase_UnionUnion FromIItemVariableBase(IItemVariableBaseT _iitemvariablebase)
	{
		return new IItemVariableBase_UnionUnion
		{
			Type = IItemVariableBase_Union.IItemVariableBase,
			Value = _iitemvariablebase
		};
	}

	public IItemIdVariableT AsIItemIdVariable()
	{
		return As<IItemIdVariableT>();
	}

	public static IItemVariableBase_UnionUnion FromIItemIdVariable(IItemIdVariableT _iitemidvariable)
	{
		return new IItemVariableBase_UnionUnion
		{
			Type = IItemVariableBase_Union.IItemIdVariable,
			Value = _iitemidvariable
		};
	}

	public IItemTypeVariableT AsIItemTypeVariable()
	{
		return As<IItemTypeVariableT>();
	}

	public static IItemVariableBase_UnionUnion FromIItemTypeVariable(IItemTypeVariableT _iitemtypevariable)
	{
		return new IItemVariableBase_UnionUnion
		{
			Type = IItemVariableBase_Union.IItemTypeVariable,
			Value = _iitemtypevariable
		};
	}

	public static int Pack(FlatBufferBuilder builder, IItemVariableBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IItemVariableBase_Union.IItemVariableBase => IItemVariableBase.Pack(builder, _o.AsIItemVariableBase()).Value, 
			IItemVariableBase_Union.IItemIdVariable => IItemIdVariable.Pack(builder, _o.AsIItemIdVariable()).Value, 
			IItemVariableBase_Union.IItemTypeVariable => IItemTypeVariable.Pack(builder, _o.AsIItemTypeVariable()).Value, 
			_ => 0, 
		};
	}
}
