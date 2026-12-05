using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupSequenceBindingBase_UnionUnion
{
	public INpcGroupSequenceBindingBase_Union Type { get; set; }

	public object Value { get; set; }

	public INpcGroupSequenceBindingBase_UnionUnion()
	{
		Type = INpcGroupSequenceBindingBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcGroupSequenceBindingBaseT AsINpcGroupSequenceBindingBase()
	{
		return As<INpcGroupSequenceBindingBaseT>();
	}

	public static INpcGroupSequenceBindingBase_UnionUnion FromINpcGroupSequenceBindingBase(INpcGroupSequenceBindingBaseT _inpcgroupsequencebindingbase)
	{
		return new INpcGroupSequenceBindingBase_UnionUnion
		{
			Type = INpcGroupSequenceBindingBase_Union.INpcGroupSequenceBindingBase,
			Value = _inpcgroupsequencebindingbase
		};
	}

	public INpcGroupSequenceStaticEntityBindingT AsINpcGroupSequenceStaticEntityBinding()
	{
		return As<INpcGroupSequenceStaticEntityBindingT>();
	}

	public static INpcGroupSequenceBindingBase_UnionUnion FromINpcGroupSequenceStaticEntityBinding(INpcGroupSequenceStaticEntityBindingT _inpcgroupsequencestaticentitybinding)
	{
		return new INpcGroupSequenceBindingBase_UnionUnion
		{
			Type = INpcGroupSequenceBindingBase_Union.INpcGroupSequenceStaticEntityBinding,
			Value = _inpcgroupsequencestaticentitybinding
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcGroupSequenceBindingBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcGroupSequenceBindingBase_Union.INpcGroupSequenceBindingBase => INpcGroupSequenceBindingBase.Pack(builder, _o.AsINpcGroupSequenceBindingBase()).Value, 
			INpcGroupSequenceBindingBase_Union.INpcGroupSequenceStaticEntityBinding => INpcGroupSequenceStaticEntityBinding.Pack(builder, _o.AsINpcGroupSequenceStaticEntityBinding()).Value, 
			_ => 0, 
		};
	}
}
