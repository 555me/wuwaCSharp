using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSpawnCenterPosBase_UnionUnion
{
	public IPasserbyNpcSpawnCenterPosBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcSpawnCenterPosBase_UnionUnion()
	{
		Type = IPasserbyNpcSpawnCenterPosBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcSpawnCenterPosBaseT AsIPasserbyNpcSpawnCenterPosBase()
	{
		return As<IPasserbyNpcSpawnCenterPosBaseT>();
	}

	public static IPasserbyNpcSpawnCenterPosBase_UnionUnion FromIPasserbyNpcSpawnCenterPosBase(IPasserbyNpcSpawnCenterPosBaseT _ipasserbynpcspawncenterposbase)
	{
		return new IPasserbyNpcSpawnCenterPosBase_UnionUnion
		{
			Type = IPasserbyNpcSpawnCenterPosBase_Union.IPasserbyNpcSpawnCenterPosBase,
			Value = _ipasserbynpcspawncenterposbase
		};
	}

	public IPasserbyNpcSelfSpawnCenterPosT AsIPasserbyNpcSelfSpawnCenterPos()
	{
		return As<IPasserbyNpcSelfSpawnCenterPosT>();
	}

	public static IPasserbyNpcSpawnCenterPosBase_UnionUnion FromIPasserbyNpcSelfSpawnCenterPos(IPasserbyNpcSelfSpawnCenterPosT _ipasserbynpcselfspawncenterpos)
	{
		return new IPasserbyNpcSpawnCenterPosBase_UnionUnion
		{
			Type = IPasserbyNpcSpawnCenterPosBase_Union.IPasserbyNpcSelfSpawnCenterPos,
			Value = _ipasserbynpcselfspawncenterpos
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcSpawnCenterPosBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcSpawnCenterPosBase_Union.IPasserbyNpcSpawnCenterPosBase => IPasserbyNpcSpawnCenterPosBase.Pack(builder, _o.AsIPasserbyNpcSpawnCenterPosBase()).Value, 
			IPasserbyNpcSpawnCenterPosBase_Union.IPasserbyNpcSelfSpawnCenterPos => IPasserbyNpcSelfSpawnCenterPos.Pack(builder, _o.AsIPasserbyNpcSelfSpawnCenterPos()).Value, 
			_ => 0, 
		};
	}
}
