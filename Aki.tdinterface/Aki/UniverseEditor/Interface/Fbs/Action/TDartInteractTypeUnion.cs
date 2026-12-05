using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TDartInteractTypeUnion
{
	public TDartInteractType Type { get; set; }

	public object Value { get; set; }

	public TDartInteractTypeUnion()
	{
		Type = TDartInteractType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDartChampionOwnerInteractTypeT AsIDartChampionOwnerInteractType()
	{
		return As<IDartChampionOwnerInteractTypeT>();
	}

	public static TDartInteractTypeUnion FromIDartChampionOwnerInteractType(IDartChampionOwnerInteractTypeT _idartchampionownerinteracttype)
	{
		return new TDartInteractTypeUnion
		{
			Type = TDartInteractType.IDartChampionOwnerInteractType,
			Value = _idartchampionownerinteracttype
		};
	}

	public IDartMachineInteractTypeT AsIDartMachineInteractType()
	{
		return As<IDartMachineInteractTypeT>();
	}

	public static TDartInteractTypeUnion FromIDartMachineInteractType(IDartMachineInteractTypeT _idartmachineinteracttype)
	{
		return new TDartInteractTypeUnion
		{
			Type = TDartInteractType.IDartMachineInteractType,
			Value = _idartmachineinteracttype
		};
	}

	public IDartPlayableRoleInteractTypeT AsIDartPlayableRoleInteractType()
	{
		return As<IDartPlayableRoleInteractTypeT>();
	}

	public static TDartInteractTypeUnion FromIDartPlayableRoleInteractType(IDartPlayableRoleInteractTypeT _idartplayableroleinteracttype)
	{
		return new TDartInteractTypeUnion
		{
			Type = TDartInteractType.IDartPlayableRoleInteractType,
			Value = _idartplayableroleinteracttype
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDartInteractTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDartInteractType.IDartChampionOwnerInteractType => IDartChampionOwnerInteractType.Pack(builder, _o.AsIDartChampionOwnerInteractType()).Value, 
			TDartInteractType.IDartMachineInteractType => IDartMachineInteractType.Pack(builder, _o.AsIDartMachineInteractType()).Value, 
			TDartInteractType.IDartPlayableRoleInteractType => IDartPlayableRoleInteractType.Pack(builder, _o.AsIDartPlayableRoleInteractType()).Value, 
			_ => 0, 
		};
	}
}
