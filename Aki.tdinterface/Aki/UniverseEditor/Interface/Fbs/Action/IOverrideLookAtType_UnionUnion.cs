using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOverrideLookAtType_UnionUnion
{
	public IOverrideLookAtType_Union Type { get; set; }

	public object Value { get; set; }

	public IOverrideLookAtType_UnionUnion()
	{
		Type = IOverrideLookAtType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOverrideLookAtTypeT AsIOverrideLookAtType()
	{
		return As<IOverrideLookAtTypeT>();
	}

	public static IOverrideLookAtType_UnionUnion FromIOverrideLookAtType(IOverrideLookAtTypeT _ioverridelookattype)
	{
		return new IOverrideLookAtType_UnionUnion
		{
			Type = IOverrideLookAtType_Union.IOverrideLookAtType,
			Value = _ioverridelookattype
		};
	}

	public ICheckFlowLookAtT AsICheckFlowLookAt()
	{
		return As<ICheckFlowLookAtT>();
	}

	public static IOverrideLookAtType_UnionUnion FromICheckFlowLookAt(ICheckFlowLookAtT _icheckflowlookat)
	{
		return new IOverrideLookAtType_UnionUnion
		{
			Type = IOverrideLookAtType_Union.ICheckFlowLookAt,
			Value = _icheckflowlookat
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOverrideLookAtType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOverrideLookAtType_Union.IOverrideLookAtType => IOverrideLookAtType.Pack(builder, _o.AsIOverrideLookAtType()).Value, 
			IOverrideLookAtType_Union.ICheckFlowLookAt => ICheckFlowLookAt.Pack(builder, _o.AsICheckFlowLookAt()).Value, 
			_ => 0, 
		};
	}
}
