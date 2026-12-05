using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientSetSeasonStateUnion
{
	public TClientSetSeasonState Type { get; set; }

	public object Value { get; set; }

	public TClientSetSeasonStateUnion()
	{
		Type = TClientSetSeasonState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILoopSeasonChangeT AsILoopSeasonChange()
	{
		return As<ILoopSeasonChangeT>();
	}

	public static TClientSetSeasonStateUnion FromILoopSeasonChange(ILoopSeasonChangeT _iloopseasonchange)
	{
		return new TClientSetSeasonStateUnion
		{
			Type = TClientSetSeasonState.ILoopSeasonChange,
			Value = _iloopseasonchange
		};
	}

	public ISwitchSeasonT AsISwitchSeason()
	{
		return As<ISwitchSeasonT>();
	}

	public static TClientSetSeasonStateUnion FromISwitchSeason(ISwitchSeasonT _iswitchseason)
	{
		return new TClientSetSeasonStateUnion
		{
			Type = TClientSetSeasonState.ISwitchSeason,
			Value = _iswitchseason
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientSetSeasonStateUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientSetSeasonState.ILoopSeasonChange => ILoopSeasonChange.Pack(builder, _o.AsILoopSeasonChange()).Value, 
			TClientSetSeasonState.ISwitchSeason => ISwitchSeason.Pack(builder, _o.AsISwitchSeason()).Value, 
			_ => 0, 
		};
	}
}
