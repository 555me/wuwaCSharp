using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFlowDefineNpcGroupPerformTypeUnion
{
	public TFlowDefineNpcGroupPerformType Type { get; set; }

	public object Value { get; set; }

	public TFlowDefineNpcGroupPerformTypeUnion()
	{
		Type = TFlowDefineNpcGroupPerformType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFlowDefineNpcCancelMotorcycleSharingPerformT AsIFlowDefineNpcCancelMotorcycleSharingPerform()
	{
		return As<IFlowDefineNpcCancelMotorcycleSharingPerformT>();
	}

	public static TFlowDefineNpcGroupPerformTypeUnion FromIFlowDefineNpcCancelMotorcycleSharingPerform(IFlowDefineNpcCancelMotorcycleSharingPerformT _iflowdefinenpccancelmotorcyclesharingperform)
	{
		return new TFlowDefineNpcGroupPerformTypeUnion
		{
			Type = TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelMotorcycleSharingPerform,
			Value = _iflowdefinenpccancelmotorcyclesharingperform
		};
	}

	public IFlowDefineNpcCancelSupportedWalkingPerformT AsIFlowDefineNpcCancelSupportedWalkingPerform()
	{
		return As<IFlowDefineNpcCancelSupportedWalkingPerformT>();
	}

	public static TFlowDefineNpcGroupPerformTypeUnion FromIFlowDefineNpcCancelSupportedWalkingPerform(IFlowDefineNpcCancelSupportedWalkingPerformT _iflowdefinenpccancelsupportedwalkingperform)
	{
		return new TFlowDefineNpcGroupPerformTypeUnion
		{
			Type = TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelSupportedWalkingPerform,
			Value = _iflowdefinenpccancelsupportedwalkingperform
		};
	}

	public IFlowDefineNpcHandInHandPerformT AsIFlowDefineNpcHandInHandPerform()
	{
		return As<IFlowDefineNpcHandInHandPerformT>();
	}

	public static TFlowDefineNpcGroupPerformTypeUnion FromIFlowDefineNpcHandInHandPerform(IFlowDefineNpcHandInHandPerformT _iflowdefinenpchandinhandperform)
	{
		return new TFlowDefineNpcGroupPerformTypeUnion
		{
			Type = TFlowDefineNpcGroupPerformType.IFlowDefineNpcHandInHandPerform,
			Value = _iflowdefinenpchandinhandperform
		};
	}

	public IFlowDefineNpcMotorcycleSharingPerformT AsIFlowDefineNpcMotorcycleSharingPerform()
	{
		return As<IFlowDefineNpcMotorcycleSharingPerformT>();
	}

	public static TFlowDefineNpcGroupPerformTypeUnion FromIFlowDefineNpcMotorcycleSharingPerform(IFlowDefineNpcMotorcycleSharingPerformT _iflowdefinenpcmotorcyclesharingperform)
	{
		return new TFlowDefineNpcGroupPerformTypeUnion
		{
			Type = TFlowDefineNpcGroupPerformType.IFlowDefineNpcMotorcycleSharingPerform,
			Value = _iflowdefinenpcmotorcyclesharingperform
		};
	}

	public IFlowDefineNpcSupportedWalkingPerformT AsIFlowDefineNpcSupportedWalkingPerform()
	{
		return As<IFlowDefineNpcSupportedWalkingPerformT>();
	}

	public static TFlowDefineNpcGroupPerformTypeUnion FromIFlowDefineNpcSupportedWalkingPerform(IFlowDefineNpcSupportedWalkingPerformT _iflowdefinenpcsupportedwalkingperform)
	{
		return new TFlowDefineNpcGroupPerformTypeUnion
		{
			Type = TFlowDefineNpcGroupPerformType.IFlowDefineNpcSupportedWalkingPerform,
			Value = _iflowdefinenpcsupportedwalkingperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFlowDefineNpcGroupPerformTypeUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelMotorcycleSharingPerform => IFlowDefineNpcCancelMotorcycleSharingPerform.Pack(builder, _o.AsIFlowDefineNpcCancelMotorcycleSharingPerform()).Value, 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcCancelSupportedWalkingPerform => IFlowDefineNpcCancelSupportedWalkingPerform.Pack(builder, _o.AsIFlowDefineNpcCancelSupportedWalkingPerform()).Value, 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcHandInHandPerform => IFlowDefineNpcHandInHandPerform.Pack(builder, _o.AsIFlowDefineNpcHandInHandPerform()).Value, 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcMotorcycleSharingPerform => IFlowDefineNpcMotorcycleSharingPerform.Pack(builder, _o.AsIFlowDefineNpcMotorcycleSharingPerform()).Value, 
			TFlowDefineNpcGroupPerformType.IFlowDefineNpcSupportedWalkingPerform => IFlowDefineNpcSupportedWalkingPerform.Pack(builder, _o.AsIFlowDefineNpcSupportedWalkingPerform()).Value, 
			_ => 0, 
		};
	}
}
