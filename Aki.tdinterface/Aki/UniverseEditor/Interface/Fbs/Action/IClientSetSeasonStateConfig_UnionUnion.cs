using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientSetSeasonStateConfig_UnionUnion
{
	public IClientSetSeasonStateConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IClientSetSeasonStateConfig_UnionUnion()
	{
		Type = IClientSetSeasonStateConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientSetSeasonStateConfigT AsIClientSetSeasonStateConfig()
	{
		return As<IClientSetSeasonStateConfigT>();
	}

	public static IClientSetSeasonStateConfig_UnionUnion FromIClientSetSeasonStateConfig(IClientSetSeasonStateConfigT _iclientsetseasonstateconfig)
	{
		return new IClientSetSeasonStateConfig_UnionUnion
		{
			Type = IClientSetSeasonStateConfig_Union.IClientSetSeasonStateConfig,
			Value = _iclientsetseasonstateconfig
		};
	}

	public ISwitchSeasonT AsISwitchSeason()
	{
		return As<ISwitchSeasonT>();
	}

	public static IClientSetSeasonStateConfig_UnionUnion FromISwitchSeason(ISwitchSeasonT _iswitchseason)
	{
		return new IClientSetSeasonStateConfig_UnionUnion
		{
			Type = IClientSetSeasonStateConfig_Union.ISwitchSeason,
			Value = _iswitchseason
		};
	}

	public ILoopSeasonChangeT AsILoopSeasonChange()
	{
		return As<ILoopSeasonChangeT>();
	}

	public static IClientSetSeasonStateConfig_UnionUnion FromILoopSeasonChange(ILoopSeasonChangeT _iloopseasonchange)
	{
		return new IClientSetSeasonStateConfig_UnionUnion
		{
			Type = IClientSetSeasonStateConfig_Union.ILoopSeasonChange,
			Value = _iloopseasonchange
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientSetSeasonStateConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientSetSeasonStateConfig_Union.IClientSetSeasonStateConfig => IClientSetSeasonStateConfig.Pack(builder, _o.AsIClientSetSeasonStateConfig()).Value, 
			IClientSetSeasonStateConfig_Union.ISwitchSeason => ISwitchSeason.Pack(builder, _o.AsISwitchSeason()).Value, 
			IClientSetSeasonStateConfig_Union.ILoopSeasonChange => ILoopSeasonChange.Pack(builder, _o.AsILoopSeasonChange()).Value, 
			_ => 0, 
		};
	}
}
