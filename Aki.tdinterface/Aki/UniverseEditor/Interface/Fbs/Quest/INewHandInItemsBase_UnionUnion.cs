using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class INewHandInItemsBase_UnionUnion
{
	public INewHandInItemsBase_Union Type { get; set; }

	public object Value { get; set; }

	public INewHandInItemsBase_UnionUnion()
	{
		Type = INewHandInItemsBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INewHandInItemsBaseT AsINewHandInItemsBase()
	{
		return As<INewHandInItemsBaseT>();
	}

	public static INewHandInItemsBase_UnionUnion FromINewHandInItemsBase(INewHandInItemsBaseT _inewhandinitemsbase)
	{
		return new INewHandInItemsBase_UnionUnion
		{
			Type = INewHandInItemsBase_Union.INewHandInItemsBase,
			Value = _inewhandinitemsbase
		};
	}

	public INewHandInItemsProjectionMachineT AsINewHandInItemsProjectionMachine()
	{
		return As<INewHandInItemsProjectionMachineT>();
	}

	public static INewHandInItemsBase_UnionUnion FromINewHandInItemsProjectionMachine(INewHandInItemsProjectionMachineT _inewhandinitemsprojectionmachine)
	{
		return new INewHandInItemsBase_UnionUnion
		{
			Type = INewHandInItemsBase_Union.INewHandInItemsProjectionMachine,
			Value = _inewhandinitemsprojectionmachine
		};
	}

	public static int Pack(FlatBufferBuilder builder, INewHandInItemsBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INewHandInItemsBase_Union.INewHandInItemsBase => INewHandInItemsBase.Pack(builder, _o.AsINewHandInItemsBase()).Value, 
			INewHandInItemsBase_Union.INewHandInItemsProjectionMachine => INewHandInItemsProjectionMachine.Pack(builder, _o.AsINewHandInItemsProjectionMachine()).Value, 
			_ => 0, 
		};
	}
}
