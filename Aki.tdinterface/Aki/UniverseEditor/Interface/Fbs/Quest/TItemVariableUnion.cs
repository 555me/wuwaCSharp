using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TItemVariableUnion
{
	public TItemVariable Type { get; set; }

	public object Value { get; set; }

	public TItemVariableUnion()
	{
		Type = TItemVariable.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IItemIdVariableT AsIItemIdVariable()
	{
		return As<IItemIdVariableT>();
	}

	public static TItemVariableUnion FromIItemIdVariable(IItemIdVariableT _iitemidvariable)
	{
		return new TItemVariableUnion
		{
			Type = TItemVariable.IItemIdVariable,
			Value = _iitemidvariable
		};
	}

	public IItemTypeVariableT AsIItemTypeVariable()
	{
		return As<IItemTypeVariableT>();
	}

	public static TItemVariableUnion FromIItemTypeVariable(IItemTypeVariableT _iitemtypevariable)
	{
		return new TItemVariableUnion
		{
			Type = TItemVariable.IItemTypeVariable,
			Value = _iitemtypevariable
		};
	}

	public static int Pack(FlatBufferBuilder builder, TItemVariableUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TItemVariable.IItemIdVariable => IItemIdVariable.Pack(builder, _o.AsIItemIdVariable()).Value, 
			TItemVariable.IItemTypeVariable => IItemTypeVariable.Pack(builder, _o.AsIItemTypeVariable()).Value, 
			_ => 0, 
		};
	}
}
