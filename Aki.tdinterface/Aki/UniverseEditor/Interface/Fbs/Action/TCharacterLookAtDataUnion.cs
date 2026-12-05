using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCharacterLookAtDataUnion
{
	public TCharacterLookAtData Type { get; set; }

	public object Value { get; set; }

	public TCharacterLookAtDataUnion()
	{
		Type = TCharacterLookAtData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICharacterLookAtEmptyDataT AsICharacterLookAtEmptyData()
	{
		return As<ICharacterLookAtEmptyDataT>();
	}

	public static TCharacterLookAtDataUnion FromICharacterLookAtEmptyData(ICharacterLookAtEmptyDataT _icharacterlookatemptydata)
	{
		return new TCharacterLookAtDataUnion
		{
			Type = TCharacterLookAtData.ICharacterLookAtEmptyData,
			Value = _icharacterlookatemptydata
		};
	}

	public ICharacterLookAtEntityDataT AsICharacterLookAtEntityData()
	{
		return As<ICharacterLookAtEntityDataT>();
	}

	public static TCharacterLookAtDataUnion FromICharacterLookAtEntityData(ICharacterLookAtEntityDataT _icharacterlookatentitydata)
	{
		return new TCharacterLookAtDataUnion
		{
			Type = TCharacterLookAtData.ICharacterLookAtEntityData,
			Value = _icharacterlookatentitydata
		};
	}

	public ICharacterLookAtPlayerDataT AsICharacterLookAtPlayerData()
	{
		return As<ICharacterLookAtPlayerDataT>();
	}

	public static TCharacterLookAtDataUnion FromICharacterLookAtPlayerData(ICharacterLookAtPlayerDataT _icharacterlookatplayerdata)
	{
		return new TCharacterLookAtDataUnion
		{
			Type = TCharacterLookAtData.ICharacterLookAtPlayerData,
			Value = _icharacterlookatplayerdata
		};
	}

	public ICharacterLookAtPositionDataT AsICharacterLookAtPositionData()
	{
		return As<ICharacterLookAtPositionDataT>();
	}

	public static TCharacterLookAtDataUnion FromICharacterLookAtPositionData(ICharacterLookAtPositionDataT _icharacterlookatpositiondata)
	{
		return new TCharacterLookAtDataUnion
		{
			Type = TCharacterLookAtData.ICharacterLookAtPositionData,
			Value = _icharacterlookatpositiondata
		};
	}

	public ICharacterLookAtUnlockDataT AsICharacterLookAtUnlockData()
	{
		return As<ICharacterLookAtUnlockDataT>();
	}

	public static TCharacterLookAtDataUnion FromICharacterLookAtUnlockData(ICharacterLookAtUnlockDataT _icharacterlookatunlockdata)
	{
		return new TCharacterLookAtDataUnion
		{
			Type = TCharacterLookAtData.ICharacterLookAtUnlockData,
			Value = _icharacterlookatunlockdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCharacterLookAtDataUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCharacterLookAtData.ICharacterLookAtEmptyData => ICharacterLookAtEmptyData.Pack(builder, _o.AsICharacterLookAtEmptyData()).Value, 
			TCharacterLookAtData.ICharacterLookAtEntityData => ICharacterLookAtEntityData.Pack(builder, _o.AsICharacterLookAtEntityData()).Value, 
			TCharacterLookAtData.ICharacterLookAtPlayerData => ICharacterLookAtPlayerData.Pack(builder, _o.AsICharacterLookAtPlayerData()).Value, 
			TCharacterLookAtData.ICharacterLookAtPositionData => ICharacterLookAtPositionData.Pack(builder, _o.AsICharacterLookAtPositionData()).Value, 
			TCharacterLookAtData.ICharacterLookAtUnlockData => ICharacterLookAtUnlockData.Pack(builder, _o.AsICharacterLookAtUnlockData()).Value, 
			_ => 0, 
		};
	}
}
