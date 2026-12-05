using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleControlDestroyCondition_UnionUnion
{
	public ITeleControlDestroyCondition_Union Type { get; set; }

	public object Value { get; set; }

	public ITeleControlDestroyCondition_UnionUnion()
	{
		Type = ITeleControlDestroyCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeleControlDestroyConditionT AsITeleControlDestroyCondition()
	{
		return As<ITeleControlDestroyConditionT>();
	}

	public static ITeleControlDestroyCondition_UnionUnion FromITeleControlDestroyCondition(ITeleControlDestroyConditionT _itelecontroldestroycondition)
	{
		return new ITeleControlDestroyCondition_UnionUnion
		{
			Type = ITeleControlDestroyCondition_Union.ITeleControlDestroyCondition,
			Value = _itelecontroldestroycondition
		};
	}

	public ILetGoDestroyConditionT AsILetGoDestroyCondition()
	{
		return As<ILetGoDestroyConditionT>();
	}

	public static ITeleControlDestroyCondition_UnionUnion FromILetGoDestroyCondition(ILetGoDestroyConditionT _iletgodestroycondition)
	{
		return new ITeleControlDestroyCondition_UnionUnion
		{
			Type = ITeleControlDestroyCondition_Union.ILetGoDestroyCondition,
			Value = _iletgodestroycondition
		};
	}

	public ICreateBulletDestroyConditionT AsICreateBulletDestroyCondition()
	{
		return As<ICreateBulletDestroyConditionT>();
	}

	public static ITeleControlDestroyCondition_UnionUnion FromICreateBulletDestroyCondition(ICreateBulletDestroyConditionT _icreatebulletdestroycondition)
	{
		return new ITeleControlDestroyCondition_UnionUnion
		{
			Type = ITeleControlDestroyCondition_Union.ICreateBulletDestroyCondition,
			Value = _icreatebulletdestroycondition
		};
	}

	public IThrowDestroyConditionT AsIThrowDestroyCondition()
	{
		return As<IThrowDestroyConditionT>();
	}

	public static ITeleControlDestroyCondition_UnionUnion FromIThrowDestroyCondition(IThrowDestroyConditionT _ithrowdestroycondition)
	{
		return new ITeleControlDestroyCondition_UnionUnion
		{
			Type = ITeleControlDestroyCondition_Union.IThrowDestroyCondition,
			Value = _ithrowdestroycondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeleControlDestroyCondition_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeleControlDestroyCondition_Union.ITeleControlDestroyCondition => ITeleControlDestroyCondition.Pack(builder, _o.AsITeleControlDestroyCondition()).Value, 
			ITeleControlDestroyCondition_Union.ILetGoDestroyCondition => ILetGoDestroyCondition.Pack(builder, _o.AsILetGoDestroyCondition()).Value, 
			ITeleControlDestroyCondition_Union.ICreateBulletDestroyCondition => ICreateBulletDestroyCondition.Pack(builder, _o.AsICreateBulletDestroyCondition()).Value, 
			ITeleControlDestroyCondition_Union.IThrowDestroyCondition => IThrowDestroyCondition.Pack(builder, _o.AsIThrowDestroyCondition()).Value, 
			_ => 0, 
		};
	}
}
