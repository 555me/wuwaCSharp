using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcGroupPerformType_UnionUnion
{
	public IFlowDefineNpcGroupPerformType_Union Type { get; set; }

	public object Value { get; set; }

	public IFlowDefineNpcGroupPerformType_UnionUnion()
	{
		Type = IFlowDefineNpcGroupPerformType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFlowDefineNpcGroupPerformTypeT AsIFlowDefineNpcGroupPerformType()
	{
		return As<IFlowDefineNpcGroupPerformTypeT>();
	}

	public static IFlowDefineNpcGroupPerformType_UnionUnion FromIFlowDefineNpcGroupPerformType(IFlowDefineNpcGroupPerformTypeT _iflowdefinenpcgroupperformtype)
	{
		return new IFlowDefineNpcGroupPerformType_UnionUnion
		{
			Type = IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcGroupPerformType,
			Value = _iflowdefinenpcgroupperformtype
		};
	}

	public IFlowDefineNpcHandInHandPerformT AsIFlowDefineNpcHandInHandPerform()
	{
		return As<IFlowDefineNpcHandInHandPerformT>();
	}

	public static IFlowDefineNpcGroupPerformType_UnionUnion FromIFlowDefineNpcHandInHandPerform(IFlowDefineNpcHandInHandPerformT _iflowdefinenpchandinhandperform)
	{
		return new IFlowDefineNpcGroupPerformType_UnionUnion
		{
			Type = IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcHandInHandPerform,
			Value = _iflowdefinenpchandinhandperform
		};
	}

	public IFlowDefineNpcMotorcycleSharingPerformT AsIFlowDefineNpcMotorcycleSharingPerform()
	{
		return As<IFlowDefineNpcMotorcycleSharingPerformT>();
	}

	public static IFlowDefineNpcGroupPerformType_UnionUnion FromIFlowDefineNpcMotorcycleSharingPerform(IFlowDefineNpcMotorcycleSharingPerformT _iflowdefinenpcmotorcyclesharingperform)
	{
		return new IFlowDefineNpcGroupPerformType_UnionUnion
		{
			Type = IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcMotorcycleSharingPerform,
			Value = _iflowdefinenpcmotorcyclesharingperform
		};
	}

	public IFlowDefineNpcCancelMotorcycleSharingPerformT AsIFlowDefineNpcCancelMotorcycleSharingPerform()
	{
		return As<IFlowDefineNpcCancelMotorcycleSharingPerformT>();
	}

	public static IFlowDefineNpcGroupPerformType_UnionUnion FromIFlowDefineNpcCancelMotorcycleSharingPerform(IFlowDefineNpcCancelMotorcycleSharingPerformT _iflowdefinenpccancelmotorcyclesharingperform)
	{
		return new IFlowDefineNpcGroupPerformType_UnionUnion
		{
			Type = IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcCancelMotorcycleSharingPerform,
			Value = _iflowdefinenpccancelmotorcyclesharingperform
		};
	}

	public IFlowDefineNpcSupportedWalkingPerformT AsIFlowDefineNpcSupportedWalkingPerform()
	{
		return As<IFlowDefineNpcSupportedWalkingPerformT>();
	}

	public static IFlowDefineNpcGroupPerformType_UnionUnion FromIFlowDefineNpcSupportedWalkingPerform(IFlowDefineNpcSupportedWalkingPerformT _iflowdefinenpcsupportedwalkingperform)
	{
		return new IFlowDefineNpcGroupPerformType_UnionUnion
		{
			Type = IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcSupportedWalkingPerform,
			Value = _iflowdefinenpcsupportedwalkingperform
		};
	}

	public IFlowDefineNpcCancelSupportedWalkingPerformT AsIFlowDefineNpcCancelSupportedWalkingPerform()
	{
		return As<IFlowDefineNpcCancelSupportedWalkingPerformT>();
	}

	public static IFlowDefineNpcGroupPerformType_UnionUnion FromIFlowDefineNpcCancelSupportedWalkingPerform(IFlowDefineNpcCancelSupportedWalkingPerformT _iflowdefinenpccancelsupportedwalkingperform)
	{
		return new IFlowDefineNpcGroupPerformType_UnionUnion
		{
			Type = IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcCancelSupportedWalkingPerform,
			Value = _iflowdefinenpccancelsupportedwalkingperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFlowDefineNpcGroupPerformType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcGroupPerformType => IFlowDefineNpcGroupPerformType.Pack(builder, _o.AsIFlowDefineNpcGroupPerformType()).Value, 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcHandInHandPerform => IFlowDefineNpcHandInHandPerform.Pack(builder, _o.AsIFlowDefineNpcHandInHandPerform()).Value, 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcMotorcycleSharingPerform => IFlowDefineNpcMotorcycleSharingPerform.Pack(builder, _o.AsIFlowDefineNpcMotorcycleSharingPerform()).Value, 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcCancelMotorcycleSharingPerform => IFlowDefineNpcCancelMotorcycleSharingPerform.Pack(builder, _o.AsIFlowDefineNpcCancelMotorcycleSharingPerform()).Value, 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcSupportedWalkingPerform => IFlowDefineNpcSupportedWalkingPerform.Pack(builder, _o.AsIFlowDefineNpcSupportedWalkingPerform()).Value, 
			IFlowDefineNpcGroupPerformType_Union.IFlowDefineNpcCancelSupportedWalkingPerform => IFlowDefineNpcCancelSupportedWalkingPerform.Pack(builder, _o.AsIFlowDefineNpcCancelSupportedWalkingPerform()).Value, 
			_ => 0, 
		};
	}
}
