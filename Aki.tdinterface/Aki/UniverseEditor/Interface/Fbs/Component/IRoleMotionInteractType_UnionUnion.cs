using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRoleMotionInteractType_UnionUnion
{
	public IRoleMotionInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IRoleMotionInteractType_UnionUnion()
	{
		Type = IRoleMotionInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoleMotionInteractTypeT AsIRoleMotionInteractType()
	{
		return As<IRoleMotionInteractTypeT>();
	}

	public static IRoleMotionInteractType_UnionUnion FromIRoleMotionInteractType(IRoleMotionInteractTypeT _irolemotioninteracttype)
	{
		return new IRoleMotionInteractType_UnionUnion
		{
			Type = IRoleMotionInteractType_Union.IRoleMotionInteractType,
			Value = _irolemotioninteracttype
		};
	}

	public IPetalGrabRoleMotionInteractT AsIPetalGrabRoleMotionInteract()
	{
		return As<IPetalGrabRoleMotionInteractT>();
	}

	public static IRoleMotionInteractType_UnionUnion FromIPetalGrabRoleMotionInteract(IPetalGrabRoleMotionInteractT _ipetalgrabrolemotioninteract)
	{
		return new IRoleMotionInteractType_UnionUnion
		{
			Type = IRoleMotionInteractType_Union.IPetalGrabRoleMotionInteract,
			Value = _ipetalgrabrolemotioninteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRoleMotionInteractType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRoleMotionInteractType_Union.IRoleMotionInteractType => IRoleMotionInteractType.Pack(builder, _o.AsIRoleMotionInteractType()).Value, 
			IRoleMotionInteractType_Union.IPetalGrabRoleMotionInteract => IPetalGrabRoleMotionInteract.Pack(builder, _o.AsIPetalGrabRoleMotionInteract()).Value, 
			_ => 0, 
		};
	}
}
