using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveInteractDanmakuTrigger_UnionUnion
{
	public ILiveInteractDanmakuTrigger_Union Type { get; set; }

	public object Value { get; set; }

	public ILiveInteractDanmakuTrigger_UnionUnion()
	{
		Type = ILiveInteractDanmakuTrigger_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveInteractDanmakuTriggerT AsILiveInteractDanmakuTrigger()
	{
		return As<ILiveInteractDanmakuTriggerT>();
	}

	public static ILiveInteractDanmakuTrigger_UnionUnion FromILiveInteractDanmakuTrigger(ILiveInteractDanmakuTriggerT _iliveinteractdanmakutrigger)
	{
		return new ILiveInteractDanmakuTrigger_UnionUnion
		{
			Type = ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTrigger,
			Value = _iliveinteractdanmakutrigger
		};
	}

	public ILiveInteractDanmakuTriggerSkillGenreT AsILiveInteractDanmakuTriggerSkillGenre()
	{
		return As<ILiveInteractDanmakuTriggerSkillGenreT>();
	}

	public static ILiveInteractDanmakuTrigger_UnionUnion FromILiveInteractDanmakuTriggerSkillGenre(ILiveInteractDanmakuTriggerSkillGenreT _iliveinteractdanmakutriggerskillgenre)
	{
		return new ILiveInteractDanmakuTrigger_UnionUnion
		{
			Type = ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerSkillGenre,
			Value = _iliveinteractdanmakutriggerskillgenre
		};
	}

	public ILiveInteractDanmakuTriggerSkillIdT AsILiveInteractDanmakuTriggerSkillId()
	{
		return As<ILiveInteractDanmakuTriggerSkillIdT>();
	}

	public static ILiveInteractDanmakuTrigger_UnionUnion FromILiveInteractDanmakuTriggerSkillId(ILiveInteractDanmakuTriggerSkillIdT _iliveinteractdanmakutriggerskillid)
	{
		return new ILiveInteractDanmakuTrigger_UnionUnion
		{
			Type = ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerSkillId,
			Value = _iliveinteractdanmakutriggerskillid
		};
	}

	public ILiveInteractDanmakuTriggerBattleEventT AsILiveInteractDanmakuTriggerBattleEvent()
	{
		return As<ILiveInteractDanmakuTriggerBattleEventT>();
	}

	public static ILiveInteractDanmakuTrigger_UnionUnion FromILiveInteractDanmakuTriggerBattleEvent(ILiveInteractDanmakuTriggerBattleEventT _iliveinteractdanmakutriggerbattleevent)
	{
		return new ILiveInteractDanmakuTrigger_UnionUnion
		{
			Type = ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerBattleEvent,
			Value = _iliveinteractdanmakutriggerbattleevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILiveInteractDanmakuTrigger_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTrigger => ILiveInteractDanmakuTrigger.Pack(builder, _o.AsILiveInteractDanmakuTrigger()).Value, 
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerSkillGenre => ILiveInteractDanmakuTriggerSkillGenre.Pack(builder, _o.AsILiveInteractDanmakuTriggerSkillGenre()).Value, 
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerSkillId => ILiveInteractDanmakuTriggerSkillId.Pack(builder, _o.AsILiveInteractDanmakuTriggerSkillId()).Value, 
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerBattleEvent => ILiveInteractDanmakuTriggerBattleEvent.Pack(builder, _o.AsILiveInteractDanmakuTriggerBattleEvent()).Value, 
			_ => 0, 
		};
	}
}
