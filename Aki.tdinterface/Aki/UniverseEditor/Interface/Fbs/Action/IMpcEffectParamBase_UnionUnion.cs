using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMpcEffectParamBase_UnionUnion
{
	public IMpcEffectParamBase_Union Type { get; set; }

	public object Value { get; set; }

	public IMpcEffectParamBase_UnionUnion()
	{
		Type = IMpcEffectParamBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMpcEffectParamBaseT AsIMpcEffectParamBase()
	{
		return As<IMpcEffectParamBaseT>();
	}

	public static IMpcEffectParamBase_UnionUnion FromIMpcEffectParamBase(IMpcEffectParamBaseT _impceffectparambase)
	{
		return new IMpcEffectParamBase_UnionUnion
		{
			Type = IMpcEffectParamBase_Union.IMpcEffectParamBase,
			Value = _impceffectparambase
		};
	}

	public IPostProcessVolumeCenterPositionT AsIPostProcessVolumeCenterPosition()
	{
		return As<IPostProcessVolumeCenterPositionT>();
	}

	public static IMpcEffectParamBase_UnionUnion FromIPostProcessVolumeCenterPosition(IPostProcessVolumeCenterPositionT _ipostprocessvolumecenterposition)
	{
		return new IMpcEffectParamBase_UnionUnion
		{
			Type = IMpcEffectParamBase_Union.IPostProcessVolumeCenterPosition,
			Value = _ipostprocessvolumecenterposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMpcEffectParamBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMpcEffectParamBase_Union.IMpcEffectParamBase => IMpcEffectParamBase.Pack(builder, _o.AsIMpcEffectParamBase()).Value, 
			IMpcEffectParamBase_Union.IPostProcessVolumeCenterPosition => IPostProcessVolumeCenterPosition.Pack(builder, _o.AsIPostProcessVolumeCenterPosition()).Value, 
			_ => 0, 
		};
	}
}
