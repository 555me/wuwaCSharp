using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtData_UnionUnion
{
	public ICharacterLookAtData_Union Type { get; set; }

	public object Value { get; set; }

	public ICharacterLookAtData_UnionUnion()
	{
		Type = ICharacterLookAtData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICharacterLookAtDataT AsICharacterLookAtData()
	{
		return As<ICharacterLookAtDataT>();
	}

	public static ICharacterLookAtData_UnionUnion FromICharacterLookAtData(ICharacterLookAtDataT _icharacterlookatdata)
	{
		return new ICharacterLookAtData_UnionUnion
		{
			Type = ICharacterLookAtData_Union.ICharacterLookAtData,
			Value = _icharacterlookatdata
		};
	}

	public ICharacterLookAtEmptyDataT AsICharacterLookAtEmptyData()
	{
		return As<ICharacterLookAtEmptyDataT>();
	}

	public static ICharacterLookAtData_UnionUnion FromICharacterLookAtEmptyData(ICharacterLookAtEmptyDataT _icharacterlookatemptydata)
	{
		return new ICharacterLookAtData_UnionUnion
		{
			Type = ICharacterLookAtData_Union.ICharacterLookAtEmptyData,
			Value = _icharacterlookatemptydata
		};
	}

	public ICharacterLookAtEntityDataT AsICharacterLookAtEntityData()
	{
		return As<ICharacterLookAtEntityDataT>();
	}

	public static ICharacterLookAtData_UnionUnion FromICharacterLookAtEntityData(ICharacterLookAtEntityDataT _icharacterlookatentitydata)
	{
		return new ICharacterLookAtData_UnionUnion
		{
			Type = ICharacterLookAtData_Union.ICharacterLookAtEntityData,
			Value = _icharacterlookatentitydata
		};
	}

	public ICharacterLookAtPositionDataT AsICharacterLookAtPositionData()
	{
		return As<ICharacterLookAtPositionDataT>();
	}

	public static ICharacterLookAtData_UnionUnion FromICharacterLookAtPositionData(ICharacterLookAtPositionDataT _icharacterlookatpositiondata)
	{
		return new ICharacterLookAtData_UnionUnion
		{
			Type = ICharacterLookAtData_Union.ICharacterLookAtPositionData,
			Value = _icharacterlookatpositiondata
		};
	}

	public ICharacterLookAtPlayerDataT AsICharacterLookAtPlayerData()
	{
		return As<ICharacterLookAtPlayerDataT>();
	}

	public static ICharacterLookAtData_UnionUnion FromICharacterLookAtPlayerData(ICharacterLookAtPlayerDataT _icharacterlookatplayerdata)
	{
		return new ICharacterLookAtData_UnionUnion
		{
			Type = ICharacterLookAtData_Union.ICharacterLookAtPlayerData,
			Value = _icharacterlookatplayerdata
		};
	}

	public ICharacterLookAtUnlockDataT AsICharacterLookAtUnlockData()
	{
		return As<ICharacterLookAtUnlockDataT>();
	}

	public static ICharacterLookAtData_UnionUnion FromICharacterLookAtUnlockData(ICharacterLookAtUnlockDataT _icharacterlookatunlockdata)
	{
		return new ICharacterLookAtData_UnionUnion
		{
			Type = ICharacterLookAtData_Union.ICharacterLookAtUnlockData,
			Value = _icharacterlookatunlockdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICharacterLookAtData_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICharacterLookAtData_Union.ICharacterLookAtData => ICharacterLookAtData.Pack(builder, _o.AsICharacterLookAtData()).Value, 
			ICharacterLookAtData_Union.ICharacterLookAtEmptyData => ICharacterLookAtEmptyData.Pack(builder, _o.AsICharacterLookAtEmptyData()).Value, 
			ICharacterLookAtData_Union.ICharacterLookAtEntityData => ICharacterLookAtEntityData.Pack(builder, _o.AsICharacterLookAtEntityData()).Value, 
			ICharacterLookAtData_Union.ICharacterLookAtPositionData => ICharacterLookAtPositionData.Pack(builder, _o.AsICharacterLookAtPositionData()).Value, 
			ICharacterLookAtData_Union.ICharacterLookAtPlayerData => ICharacterLookAtPlayerData.Pack(builder, _o.AsICharacterLookAtPlayerData()).Value, 
			ICharacterLookAtData_Union.ICharacterLookAtUnlockData => ICharacterLookAtUnlockData.Pack(builder, _o.AsICharacterLookAtUnlockData()).Value, 
			_ => 0, 
		};
	}
}
