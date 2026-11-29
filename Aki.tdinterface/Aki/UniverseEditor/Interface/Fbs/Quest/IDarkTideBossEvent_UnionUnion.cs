using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDarkTideBossEvent_UnionUnion
{
	public IDarkTideBossEvent_Union Type { get; set; }

	public object Value { get; set; }

	public IDarkTideBossEvent_UnionUnion()
	{
		Type = IDarkTideBossEvent_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideBossEventT AsIDarkTideBossEvent()
	{
		return As<IDarkTideBossEventT>();
	}

	public static IDarkTideBossEvent_UnionUnion FromIDarkTideBossEvent(IDarkTideBossEventT _idarktidebossevent)
	{
		return new IDarkTideBossEvent_UnionUnion
		{
			Type = IDarkTideBossEvent_Union.IDarkTideBossEvent,
			Value = _idarktidebossevent
		};
	}

	public IDarkTideXinjilemuChaseBossEventT AsIDarkTideXinjilemuChaseBossEvent()
	{
		return As<IDarkTideXinjilemuChaseBossEventT>();
	}

	public static IDarkTideBossEvent_UnionUnion FromIDarkTideXinjilemuChaseBossEvent(IDarkTideXinjilemuChaseBossEventT _idarktidexinjilemuchasebossevent)
	{
		return new IDarkTideBossEvent_UnionUnion
		{
			Type = IDarkTideBossEvent_Union.IDarkTideXinjilemuChaseBossEvent,
			Value = _idarktidexinjilemuchasebossevent
		};
	}

	public IDarkTideHecatePollutionBossEventT AsIDarkTideHecatePollutionBossEvent()
	{
		return As<IDarkTideHecatePollutionBossEventT>();
	}

	public static IDarkTideBossEvent_UnionUnion FromIDarkTideHecatePollutionBossEvent(IDarkTideHecatePollutionBossEventT _idarktidehecatepollutionbossevent)
	{
		return new IDarkTideBossEvent_UnionUnion
		{
			Type = IDarkTideBossEvent_Union.IDarkTideHecatePollutionBossEvent,
			Value = _idarktidehecatepollutionbossevent
		};
	}

	public IDarkTideHaiweixiaArenaBossEventT AsIDarkTideHaiweixiaArenaBossEvent()
	{
		return As<IDarkTideHaiweixiaArenaBossEventT>();
	}

	public static IDarkTideBossEvent_UnionUnion FromIDarkTideHaiweixiaArenaBossEvent(IDarkTideHaiweixiaArenaBossEventT _idarktidehaiweixiaarenabossevent)
	{
		return new IDarkTideBossEvent_UnionUnion
		{
			Type = IDarkTideBossEvent_Union.IDarkTideHaiweixiaArenaBossEvent,
			Value = _idarktidehaiweixiaarenabossevent
		};
	}

	public IDarkTideWyvernPositionBossEventT AsIDarkTideWyvernPositionBossEvent()
	{
		return As<IDarkTideWyvernPositionBossEventT>();
	}

	public static IDarkTideBossEvent_UnionUnion FromIDarkTideWyvernPositionBossEvent(IDarkTideWyvernPositionBossEventT _idarktidewyvernpositionbossevent)
	{
		return new IDarkTideBossEvent_UnionUnion
		{
			Type = IDarkTideBossEvent_Union.IDarkTideWyvernPositionBossEvent,
			Value = _idarktidewyvernpositionbossevent
		};
	}

	public IDarkTideChonglouTrialBossEventT AsIDarkTideChonglouTrialBossEvent()
	{
		return As<IDarkTideChonglouTrialBossEventT>();
	}

	public static IDarkTideBossEvent_UnionUnion FromIDarkTideChonglouTrialBossEvent(IDarkTideChonglouTrialBossEventT _idarktidechongloutrialbossevent)
	{
		return new IDarkTideBossEvent_UnionUnion
		{
			Type = IDarkTideBossEvent_Union.IDarkTideChonglouTrialBossEvent,
			Value = _idarktidechongloutrialbossevent
		};
	}

	public IDarkTideMechaAssemblyBossEventT AsIDarkTideMechaAssemblyBossEvent()
	{
		return As<IDarkTideMechaAssemblyBossEventT>();
	}

	public static IDarkTideBossEvent_UnionUnion FromIDarkTideMechaAssemblyBossEvent(IDarkTideMechaAssemblyBossEventT _idarktidemechaassemblybossevent)
	{
		return new IDarkTideBossEvent_UnionUnion
		{
			Type = IDarkTideBossEvent_Union.IDarkTideMechaAssemblyBossEvent,
			Value = _idarktidemechaassemblybossevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDarkTideBossEvent_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDarkTideBossEvent_Union.IDarkTideBossEvent => IDarkTideBossEvent.Pack(builder, _o.AsIDarkTideBossEvent()).Value, 
			IDarkTideBossEvent_Union.IDarkTideXinjilemuChaseBossEvent => IDarkTideXinjilemuChaseBossEvent.Pack(builder, _o.AsIDarkTideXinjilemuChaseBossEvent()).Value, 
			IDarkTideBossEvent_Union.IDarkTideHecatePollutionBossEvent => IDarkTideHecatePollutionBossEvent.Pack(builder, _o.AsIDarkTideHecatePollutionBossEvent()).Value, 
			IDarkTideBossEvent_Union.IDarkTideHaiweixiaArenaBossEvent => IDarkTideHaiweixiaArenaBossEvent.Pack(builder, _o.AsIDarkTideHaiweixiaArenaBossEvent()).Value, 
			IDarkTideBossEvent_Union.IDarkTideWyvernPositionBossEvent => IDarkTideWyvernPositionBossEvent.Pack(builder, _o.AsIDarkTideWyvernPositionBossEvent()).Value, 
			IDarkTideBossEvent_Union.IDarkTideChonglouTrialBossEvent => IDarkTideChonglouTrialBossEvent.Pack(builder, _o.AsIDarkTideChonglouTrialBossEvent()).Value, 
			IDarkTideBossEvent_Union.IDarkTideMechaAssemblyBossEvent => IDarkTideMechaAssemblyBossEvent.Pack(builder, _o.AsIDarkTideMechaAssemblyBossEvent()).Value, 
			_ => 0, 
		};
	}
}
