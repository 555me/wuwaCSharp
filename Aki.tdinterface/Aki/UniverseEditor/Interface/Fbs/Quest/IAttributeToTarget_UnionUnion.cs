using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAttributeToTarget_UnionUnion
{
	public IAttributeToTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IAttributeToTarget_UnionUnion()
	{
		Type = IAttributeToTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAttributeToTargetT AsIAttributeToTarget()
	{
		return As<IAttributeToTargetT>();
	}

	public static IAttributeToTarget_UnionUnion FromIAttributeToTarget(IAttributeToTargetT _iattributetotarget)
	{
		return new IAttributeToTarget_UnionUnion
		{
			Type = IAttributeToTarget_Union.IAttributeToTarget,
			Value = _iattributetotarget
		};
	}

	public IHealthAttributeToTargetT AsIHealthAttributeToTarget()
	{
		return As<IHealthAttributeToTargetT>();
	}

	public static IAttributeToTarget_UnionUnion FromIHealthAttributeToTarget(IHealthAttributeToTargetT _ihealthattributetotarget)
	{
		return new IAttributeToTarget_UnionUnion
		{
			Type = IAttributeToTarget_Union.IHealthAttributeToTarget,
			Value = _ihealthattributetotarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAttributeToTarget_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAttributeToTarget_Union.IAttributeToTarget => IAttributeToTarget.Pack(builder, _o.AsIAttributeToTarget()).Value, 
			IAttributeToTarget_Union.IHealthAttributeToTarget => IHealthAttributeToTarget.Pack(builder, _o.AsIHealthAttributeToTarget()).Value, 
			_ => 0, 
		};
	}
}
