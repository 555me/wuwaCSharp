using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDefaultLookAtType_UnionUnion
{
	public IDefaultLookAtType_Union Type { get; set; }

	public object Value { get; set; }

	public IDefaultLookAtType_UnionUnion()
	{
		Type = IDefaultLookAtType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDefaultLookAtTypeT AsIDefaultLookAtType()
	{
		return As<IDefaultLookAtTypeT>();
	}

	public static IDefaultLookAtType_UnionUnion FromIDefaultLookAtType(IDefaultLookAtTypeT _idefaultlookattype)
	{
		return new IDefaultLookAtType_UnionUnion
		{
			Type = IDefaultLookAtType_Union.IDefaultLookAtType,
			Value = _idefaultlookattype
		};
	}

	public ILookAtBubbleEntityT AsILookAtBubbleEntity()
	{
		return As<ILookAtBubbleEntityT>();
	}

	public static IDefaultLookAtType_UnionUnion FromILookAtBubbleEntity(ILookAtBubbleEntityT _ilookatbubbleentity)
	{
		return new IDefaultLookAtType_UnionUnion
		{
			Type = IDefaultLookAtType_Union.ILookAtBubbleEntity,
			Value = _ilookatbubbleentity
		};
	}

	public ILookAtTargetT AsILookAtTarget()
	{
		return As<ILookAtTargetT>();
	}

	public static IDefaultLookAtType_UnionUnion FromILookAtTarget(ILookAtTargetT _ilookattarget)
	{
		return new IDefaultLookAtType_UnionUnion
		{
			Type = IDefaultLookAtType_Union.ILookAtTarget,
			Value = _ilookattarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDefaultLookAtType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDefaultLookAtType_Union.IDefaultLookAtType => IDefaultLookAtType.Pack(builder, _o.AsIDefaultLookAtType()).Value, 
			IDefaultLookAtType_Union.ILookAtBubbleEntity => ILookAtBubbleEntity.Pack(builder, _o.AsILookAtBubbleEntity()).Value, 
			IDefaultLookAtType_Union.ILookAtTarget => ILookAtTarget.Pack(builder, _o.AsILookAtTarget()).Value, 
			_ => 0, 
		};
	}
}
