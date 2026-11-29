using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTeleControlDestroyConditionUnion
{
	public TTeleControlDestroyCondition Type { get; set; }

	public object Value { get; set; }

	public TTeleControlDestroyConditionUnion()
	{
		Type = TTeleControlDestroyCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICreateBulletDestroyConditionT AsICreateBulletDestroyCondition()
	{
		return As<ICreateBulletDestroyConditionT>();
	}

	public static TTeleControlDestroyConditionUnion FromICreateBulletDestroyCondition(ICreateBulletDestroyConditionT _icreatebulletdestroycondition)
	{
		return new TTeleControlDestroyConditionUnion
		{
			Type = TTeleControlDestroyCondition.ICreateBulletDestroyCondition,
			Value = _icreatebulletdestroycondition
		};
	}

	public ILetGoDestroyConditionT AsILetGoDestroyCondition()
	{
		return As<ILetGoDestroyConditionT>();
	}

	public static TTeleControlDestroyConditionUnion FromILetGoDestroyCondition(ILetGoDestroyConditionT _iletgodestroycondition)
	{
		return new TTeleControlDestroyConditionUnion
		{
			Type = TTeleControlDestroyCondition.ILetGoDestroyCondition,
			Value = _iletgodestroycondition
		};
	}

	public IThrowDestroyConditionT AsIThrowDestroyCondition()
	{
		return As<IThrowDestroyConditionT>();
	}

	public static TTeleControlDestroyConditionUnion FromIThrowDestroyCondition(IThrowDestroyConditionT _ithrowdestroycondition)
	{
		return new TTeleControlDestroyConditionUnion
		{
			Type = TTeleControlDestroyCondition.IThrowDestroyCondition,
			Value = _ithrowdestroycondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTeleControlDestroyConditionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTeleControlDestroyCondition.ICreateBulletDestroyCondition => ICreateBulletDestroyCondition.Pack(builder, _o.AsICreateBulletDestroyCondition()).Value, 
			TTeleControlDestroyCondition.ILetGoDestroyCondition => ILetGoDestroyCondition.Pack(builder, _o.AsILetGoDestroyCondition()).Value, 
			TTeleControlDestroyCondition.IThrowDestroyCondition => IThrowDestroyCondition.Pack(builder, _o.AsIThrowDestroyCondition()).Value, 
			_ => 0, 
		};
	}
}
