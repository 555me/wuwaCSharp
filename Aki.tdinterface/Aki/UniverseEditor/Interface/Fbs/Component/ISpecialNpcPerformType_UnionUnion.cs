using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpecialNpcPerformType_UnionUnion
{
	public ISpecialNpcPerformType_Union Type { get; set; }

	public object Value { get; set; }

	public ISpecialNpcPerformType_UnionUnion()
	{
		Type = ISpecialNpcPerformType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpecialNpcPerformTypeT AsISpecialNpcPerformType()
	{
		return As<ISpecialNpcPerformTypeT>();
	}

	public static ISpecialNpcPerformType_UnionUnion FromISpecialNpcPerformType(ISpecialNpcPerformTypeT _ispecialnpcperformtype)
	{
		return new ISpecialNpcPerformType_UnionUnion
		{
			Type = ISpecialNpcPerformType_Union.ISpecialNpcPerformType,
			Value = _ispecialnpcperformtype
		};
	}

	public IBaseRoleNpcPerformT AsIBaseRoleNpcPerform()
	{
		return As<IBaseRoleNpcPerformT>();
	}

	public static ISpecialNpcPerformType_UnionUnion FromIBaseRoleNpcPerform(IBaseRoleNpcPerformT _ibaserolenpcperform)
	{
		return new ISpecialNpcPerformType_UnionUnion
		{
			Type = ISpecialNpcPerformType_Union.IBaseRoleNpcPerform,
			Value = _ibaserolenpcperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpecialNpcPerformType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpecialNpcPerformType_Union.ISpecialNpcPerformType => ISpecialNpcPerformType.Pack(builder, _o.AsISpecialNpcPerformType()).Value, 
			ISpecialNpcPerformType_Union.IBaseRoleNpcPerform => IBaseRoleNpcPerform.Pack(builder, _o.AsIBaseRoleNpcPerform()).Value, 
			_ => 0, 
		};
	}
}
