using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSceneInteractionOperationUnion
{
	public TSceneInteractionOperation Type { get; set; }

	public object Value { get; set; }

	public TSceneInteractionOperationUnion()
	{
		Type = TSceneInteractionOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableSceneInteractionOperationT AsIDisableSceneInteractionOperation()
	{
		return As<IDisableSceneInteractionOperationT>();
	}

	public static TSceneInteractionOperationUnion FromIDisableSceneInteractionOperation(IDisableSceneInteractionOperationT _idisablesceneinteractionoperation)
	{
		return new TSceneInteractionOperationUnion
		{
			Type = TSceneInteractionOperation.IDisableSceneInteractionOperation,
			Value = _idisablesceneinteractionoperation
		};
	}

	public IEnableSceneInteractionOperationT AsIEnableSceneInteractionOperation()
	{
		return As<IEnableSceneInteractionOperationT>();
	}

	public static TSceneInteractionOperationUnion FromIEnableSceneInteractionOperation(IEnableSceneInteractionOperationT _ienablesceneinteractionoperation)
	{
		return new TSceneInteractionOperationUnion
		{
			Type = TSceneInteractionOperation.IEnableSceneInteractionOperation,
			Value = _ienablesceneinteractionoperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneInteractionOperationUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneInteractionOperation.IDisableSceneInteractionOperation => IDisableSceneInteractionOperation.Pack(builder, _o.AsIDisableSceneInteractionOperation()).Value, 
			TSceneInteractionOperation.IEnableSceneInteractionOperation => IEnableSceneInteractionOperation.Pack(builder, _o.AsIEnableSceneInteractionOperation()).Value, 
			_ => 0, 
		};
	}
}
