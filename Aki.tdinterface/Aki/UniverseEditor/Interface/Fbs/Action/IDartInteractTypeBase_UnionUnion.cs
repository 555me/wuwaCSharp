using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDartInteractTypeBase_UnionUnion
{
	public IDartInteractTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IDartInteractTypeBase_UnionUnion()
	{
		Type = IDartInteractTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDartInteractTypeBaseT AsIDartInteractTypeBase()
	{
		return As<IDartInteractTypeBaseT>();
	}

	public static IDartInteractTypeBase_UnionUnion FromIDartInteractTypeBase(IDartInteractTypeBaseT _idartinteracttypebase)
	{
		return new IDartInteractTypeBase_UnionUnion
		{
			Type = IDartInteractTypeBase_Union.IDartInteractTypeBase,
			Value = _idartinteracttypebase
		};
	}

	public IDartMachineInteractTypeT AsIDartMachineInteractType()
	{
		return As<IDartMachineInteractTypeT>();
	}

	public static IDartInteractTypeBase_UnionUnion FromIDartMachineInteractType(IDartMachineInteractTypeT _idartmachineinteracttype)
	{
		return new IDartInteractTypeBase_UnionUnion
		{
			Type = IDartInteractTypeBase_Union.IDartMachineInteractType,
			Value = _idartmachineinteracttype
		};
	}

	public IDartChampionOwnerInteractTypeT AsIDartChampionOwnerInteractType()
	{
		return As<IDartChampionOwnerInteractTypeT>();
	}

	public static IDartInteractTypeBase_UnionUnion FromIDartChampionOwnerInteractType(IDartChampionOwnerInteractTypeT _idartchampionownerinteracttype)
	{
		return new IDartInteractTypeBase_UnionUnion
		{
			Type = IDartInteractTypeBase_Union.IDartChampionOwnerInteractType,
			Value = _idartchampionownerinteracttype
		};
	}

	public IDartPlayableRoleInteractTypeT AsIDartPlayableRoleInteractType()
	{
		return As<IDartPlayableRoleInteractTypeT>();
	}

	public static IDartInteractTypeBase_UnionUnion FromIDartPlayableRoleInteractType(IDartPlayableRoleInteractTypeT _idartplayableroleinteracttype)
	{
		return new IDartInteractTypeBase_UnionUnion
		{
			Type = IDartInteractTypeBase_Union.IDartPlayableRoleInteractType,
			Value = _idartplayableroleinteracttype
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDartInteractTypeBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDartInteractTypeBase_Union.IDartInteractTypeBase => IDartInteractTypeBase.Pack(builder, _o.AsIDartInteractTypeBase()).Value, 
			IDartInteractTypeBase_Union.IDartMachineInteractType => IDartMachineInteractType.Pack(builder, _o.AsIDartMachineInteractType()).Value, 
			IDartInteractTypeBase_Union.IDartChampionOwnerInteractType => IDartChampionOwnerInteractType.Pack(builder, _o.AsIDartChampionOwnerInteractType()).Value, 
			IDartInteractTypeBase_Union.IDartPlayableRoleInteractType => IDartPlayableRoleInteractType.Pack(builder, _o.AsIDartPlayableRoleInteractType()).Value, 
			_ => 0, 
		};
	}
}
