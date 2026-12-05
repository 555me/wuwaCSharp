using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityState_UnionUnion
{
	public IChangeEntityState_Union Type { get; set; }

	public object Value { get; set; }

	public IChangeEntityState_UnionUnion()
	{
		Type = IChangeEntityState_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeEntityStateT AsIChangeEntityState()
	{
		return As<IChangeEntityStateT>();
	}

	public static IChangeEntityState_UnionUnion FromIChangeEntityState(IChangeEntityStateT _ichangeentitystate)
	{
		return new IChangeEntityState_UnionUnion
		{
			Type = IChangeEntityState_Union.IChangeEntityState,
			Value = _ichangeentitystate
		};
	}

	public IChangeEntityStateDirectlyT AsIChangeEntityStateDirectly()
	{
		return As<IChangeEntityStateDirectlyT>();
	}

	public static IChangeEntityState_UnionUnion FromIChangeEntityStateDirectly(IChangeEntityStateDirectlyT _ichangeentitystatedirectly)
	{
		return new IChangeEntityState_UnionUnion
		{
			Type = IChangeEntityState_Union.IChangeEntityStateDirectly,
			Value = _ichangeentitystatedirectly
		};
	}

	public IChangeEntityStateBatchDirectlyT AsIChangeEntityStateBatchDirectly()
	{
		return As<IChangeEntityStateBatchDirectlyT>();
	}

	public static IChangeEntityState_UnionUnion FromIChangeEntityStateBatchDirectly(IChangeEntityStateBatchDirectlyT _ichangeentitystatebatchdirectly)
	{
		return new IChangeEntityState_UnionUnion
		{
			Type = IChangeEntityState_Union.IChangeEntityStateBatchDirectly,
			Value = _ichangeentitystatebatchdirectly
		};
	}

	public IChangeEntityStateLoopT AsIChangeEntityStateLoop()
	{
		return As<IChangeEntityStateLoopT>();
	}

	public static IChangeEntityState_UnionUnion FromIChangeEntityStateLoop(IChangeEntityStateLoopT _ichangeentitystateloop)
	{
		return new IChangeEntityState_UnionUnion
		{
			Type = IChangeEntityState_Union.IChangeEntityStateLoop,
			Value = _ichangeentitystateloop
		};
	}

	public static int Pack(FlatBufferBuilder builder, IChangeEntityState_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IChangeEntityState_Union.IChangeEntityState => IChangeEntityState.Pack(builder, _o.AsIChangeEntityState()).Value, 
			IChangeEntityState_Union.IChangeEntityStateDirectly => IChangeEntityStateDirectly.Pack(builder, _o.AsIChangeEntityStateDirectly()).Value, 
			IChangeEntityState_Union.IChangeEntityStateBatchDirectly => IChangeEntityStateBatchDirectly.Pack(builder, _o.AsIChangeEntityStateBatchDirectly()).Value, 
			IChangeEntityState_Union.IChangeEntityStateLoop => IChangeEntityStateLoop.Pack(builder, _o.AsIChangeEntityStateLoop()).Value, 
			_ => 0, 
		};
	}
}
