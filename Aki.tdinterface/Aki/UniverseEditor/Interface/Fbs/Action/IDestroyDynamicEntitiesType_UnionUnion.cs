using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyDynamicEntitiesType_UnionUnion
{
	public IDestroyDynamicEntitiesType_Union Type { get; set; }

	public object Value { get; set; }

	public IDestroyDynamicEntitiesType_UnionUnion()
	{
		Type = IDestroyDynamicEntitiesType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDestroyDynamicEntitiesTypeT AsIDestroyDynamicEntitiesType()
	{
		return As<IDestroyDynamicEntitiesTypeT>();
	}

	public static IDestroyDynamicEntitiesType_UnionUnion FromIDestroyDynamicEntitiesType(IDestroyDynamicEntitiesTypeT _idestroydynamicentitiestype)
	{
		return new IDestroyDynamicEntitiesType_UnionUnion
		{
			Type = IDestroyDynamicEntitiesType_Union.IDestroyDynamicEntitiesType,
			Value = _idestroydynamicentitiestype
		};
	}

	public IDestroyVisionDisplayT AsIDestroyVisionDisplay()
	{
		return As<IDestroyVisionDisplayT>();
	}

	public static IDestroyDynamicEntitiesType_UnionUnion FromIDestroyVisionDisplay(IDestroyVisionDisplayT _idestroyvisiondisplay)
	{
		return new IDestroyDynamicEntitiesType_UnionUnion
		{
			Type = IDestroyDynamicEntitiesType_Union.IDestroyVisionDisplay,
			Value = _idestroyvisiondisplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDestroyDynamicEntitiesType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDestroyDynamicEntitiesType_Union.IDestroyDynamicEntitiesType => IDestroyDynamicEntitiesType.Pack(builder, _o.AsIDestroyDynamicEntitiesType()).Value, 
			IDestroyDynamicEntitiesType_Union.IDestroyVisionDisplay => IDestroyVisionDisplay.Pack(builder, _o.AsIDestroyVisionDisplay()).Value, 
			_ => 0, 
		};
	}
}
