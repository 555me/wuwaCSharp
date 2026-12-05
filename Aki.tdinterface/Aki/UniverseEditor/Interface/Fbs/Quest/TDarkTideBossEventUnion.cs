using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TDarkTideBossEventUnion
{
	public TDarkTideBossEvent Type { get; set; }

	public object Value { get; set; }

	public TDarkTideBossEventUnion()
	{
		Type = TDarkTideBossEvent.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideChonglouTrialBossEventT AsIDarkTideChonglouTrialBossEvent()
	{
		return As<IDarkTideChonglouTrialBossEventT>();
	}

	public static TDarkTideBossEventUnion FromIDarkTideChonglouTrialBossEvent(IDarkTideChonglouTrialBossEventT _idarktidechongloutrialbossevent)
	{
		return new TDarkTideBossEventUnion
		{
			Type = TDarkTideBossEvent.IDarkTideChonglouTrialBossEvent,
			Value = _idarktidechongloutrialbossevent
		};
	}

	public IDarkTideHaiweixiaArenaBossEventT AsIDarkTideHaiweixiaArenaBossEvent()
	{
		return As<IDarkTideHaiweixiaArenaBossEventT>();
	}

	public static TDarkTideBossEventUnion FromIDarkTideHaiweixiaArenaBossEvent(IDarkTideHaiweixiaArenaBossEventT _idarktidehaiweixiaarenabossevent)
	{
		return new TDarkTideBossEventUnion
		{
			Type = TDarkTideBossEvent.IDarkTideHaiweixiaArenaBossEvent,
			Value = _idarktidehaiweixiaarenabossevent
		};
	}

	public IDarkTideHecatePollutionBossEventT AsIDarkTideHecatePollutionBossEvent()
	{
		return As<IDarkTideHecatePollutionBossEventT>();
	}

	public static TDarkTideBossEventUnion FromIDarkTideHecatePollutionBossEvent(IDarkTideHecatePollutionBossEventT _idarktidehecatepollutionbossevent)
	{
		return new TDarkTideBossEventUnion
		{
			Type = TDarkTideBossEvent.IDarkTideHecatePollutionBossEvent,
			Value = _idarktidehecatepollutionbossevent
		};
	}

	public IDarkTideMechaAssemblyBossEventT AsIDarkTideMechaAssemblyBossEvent()
	{
		return As<IDarkTideMechaAssemblyBossEventT>();
	}

	public static TDarkTideBossEventUnion FromIDarkTideMechaAssemblyBossEvent(IDarkTideMechaAssemblyBossEventT _idarktidemechaassemblybossevent)
	{
		return new TDarkTideBossEventUnion
		{
			Type = TDarkTideBossEvent.IDarkTideMechaAssemblyBossEvent,
			Value = _idarktidemechaassemblybossevent
		};
	}

	public IDarkTideWyvernPositionBossEventT AsIDarkTideWyvernPositionBossEvent()
	{
		return As<IDarkTideWyvernPositionBossEventT>();
	}

	public static TDarkTideBossEventUnion FromIDarkTideWyvernPositionBossEvent(IDarkTideWyvernPositionBossEventT _idarktidewyvernpositionbossevent)
	{
		return new TDarkTideBossEventUnion
		{
			Type = TDarkTideBossEvent.IDarkTideWyvernPositionBossEvent,
			Value = _idarktidewyvernpositionbossevent
		};
	}

	public IDarkTideXinjilemuChaseBossEventT AsIDarkTideXinjilemuChaseBossEvent()
	{
		return As<IDarkTideXinjilemuChaseBossEventT>();
	}

	public static TDarkTideBossEventUnion FromIDarkTideXinjilemuChaseBossEvent(IDarkTideXinjilemuChaseBossEventT _idarktidexinjilemuchasebossevent)
	{
		return new TDarkTideBossEventUnion
		{
			Type = TDarkTideBossEvent.IDarkTideXinjilemuChaseBossEvent,
			Value = _idarktidexinjilemuchasebossevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDarkTideBossEventUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDarkTideBossEvent.IDarkTideChonglouTrialBossEvent => IDarkTideChonglouTrialBossEvent.Pack(builder, _o.AsIDarkTideChonglouTrialBossEvent()).Value, 
			TDarkTideBossEvent.IDarkTideHaiweixiaArenaBossEvent => IDarkTideHaiweixiaArenaBossEvent.Pack(builder, _o.AsIDarkTideHaiweixiaArenaBossEvent()).Value, 
			TDarkTideBossEvent.IDarkTideHecatePollutionBossEvent => IDarkTideHecatePollutionBossEvent.Pack(builder, _o.AsIDarkTideHecatePollutionBossEvent()).Value, 
			TDarkTideBossEvent.IDarkTideMechaAssemblyBossEvent => IDarkTideMechaAssemblyBossEvent.Pack(builder, _o.AsIDarkTideMechaAssemblyBossEvent()).Value, 
			TDarkTideBossEvent.IDarkTideWyvernPositionBossEvent => IDarkTideWyvernPositionBossEvent.Pack(builder, _o.AsIDarkTideWyvernPositionBossEvent()).Value, 
			TDarkTideBossEvent.IDarkTideXinjilemuChaseBossEvent => IDarkTideXinjilemuChaseBossEvent.Pack(builder, _o.AsIDarkTideXinjilemuChaseBossEvent()).Value, 
			_ => 0, 
		};
	}
}
