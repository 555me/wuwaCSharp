using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBattleTagType_UnionUnion
{
	public ISetBattleTagType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetBattleTagType_UnionUnion()
	{
		Type = ISetBattleTagType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetBattleTagTypeT AsISetBattleTagType()
	{
		return As<ISetBattleTagTypeT>();
	}

	public static ISetBattleTagType_UnionUnion FromISetBattleTagType(ISetBattleTagTypeT _isetbattletagtype)
	{
		return new ISetBattleTagType_UnionUnion
		{
			Type = ISetBattleTagType_Union.ISetBattleTagType,
			Value = _isetbattletagtype
		};
	}

	public IBattleStateMonsterLandingT AsIBattleStateMonsterLanding()
	{
		return As<IBattleStateMonsterLandingT>();
	}

	public static ISetBattleTagType_UnionUnion FromIBattleStateMonsterLanding(IBattleStateMonsterLandingT _ibattlestatemonsterlanding)
	{
		return new ISetBattleTagType_UnionUnion
		{
			Type = ISetBattleTagType_Union.IBattleStateMonsterLanding,
			Value = _ibattlestatemonsterlanding
		};
	}

	public IBattleStateFinalMonsterLandingT AsIBattleStateFinalMonsterLanding()
	{
		return As<IBattleStateFinalMonsterLandingT>();
	}

	public static ISetBattleTagType_UnionUnion FromIBattleStateFinalMonsterLanding(IBattleStateFinalMonsterLandingT _ibattlestatefinalmonsterlanding)
	{
		return new ISetBattleTagType_UnionUnion
		{
			Type = ISetBattleTagType_Union.IBattleStateFinalMonsterLanding,
			Value = _ibattlestatefinalmonsterlanding
		};
	}

	public IBattleStateMonsterSleepT AsIBattleStateMonsterSleep()
	{
		return As<IBattleStateMonsterSleepT>();
	}

	public static ISetBattleTagType_UnionUnion FromIBattleStateMonsterSleep(IBattleStateMonsterSleepT _ibattlestatemonstersleep)
	{
		return new ISetBattleTagType_UnionUnion
		{
			Type = ISetBattleTagType_Union.IBattleStateMonsterSleep,
			Value = _ibattlestatemonstersleep
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetBattleTagType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetBattleTagType_Union.ISetBattleTagType => ISetBattleTagType.Pack(builder, _o.AsISetBattleTagType()).Value, 
			ISetBattleTagType_Union.IBattleStateMonsterLanding => IBattleStateMonsterLanding.Pack(builder, _o.AsIBattleStateMonsterLanding()).Value, 
			ISetBattleTagType_Union.IBattleStateFinalMonsterLanding => IBattleStateFinalMonsterLanding.Pack(builder, _o.AsIBattleStateFinalMonsterLanding()).Value, 
			ISetBattleTagType_Union.IBattleStateMonsterSleep => IBattleStateMonsterSleep.Pack(builder, _o.AsIBattleStateMonsterSleep()).Value, 
			_ => 0, 
		};
	}
}
