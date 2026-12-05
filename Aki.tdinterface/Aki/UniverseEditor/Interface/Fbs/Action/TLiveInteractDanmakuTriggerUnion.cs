using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLiveInteractDanmakuTriggerUnion
{
	public TLiveInteractDanmakuTrigger Type { get; set; }

	public object Value { get; set; }

	public TLiveInteractDanmakuTriggerUnion()
	{
		Type = TLiveInteractDanmakuTrigger.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveInteractDanmakuTriggerBattleEventT AsILiveInteractDanmakuTriggerBattleEvent()
	{
		return As<ILiveInteractDanmakuTriggerBattleEventT>();
	}

	public static TLiveInteractDanmakuTriggerUnion FromILiveInteractDanmakuTriggerBattleEvent(ILiveInteractDanmakuTriggerBattleEventT _iliveinteractdanmakutriggerbattleevent)
	{
		return new TLiveInteractDanmakuTriggerUnion
		{
			Type = TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerBattleEvent,
			Value = _iliveinteractdanmakutriggerbattleevent
		};
	}

	public ILiveInteractDanmakuTriggerSkillGenreT AsILiveInteractDanmakuTriggerSkillGenre()
	{
		return As<ILiveInteractDanmakuTriggerSkillGenreT>();
	}

	public static TLiveInteractDanmakuTriggerUnion FromILiveInteractDanmakuTriggerSkillGenre(ILiveInteractDanmakuTriggerSkillGenreT _iliveinteractdanmakutriggerskillgenre)
	{
		return new TLiveInteractDanmakuTriggerUnion
		{
			Type = TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillGenre,
			Value = _iliveinteractdanmakutriggerskillgenre
		};
	}

	public ILiveInteractDanmakuTriggerSkillIdT AsILiveInteractDanmakuTriggerSkillId()
	{
		return As<ILiveInteractDanmakuTriggerSkillIdT>();
	}

	public static TLiveInteractDanmakuTriggerUnion FromILiveInteractDanmakuTriggerSkillId(ILiveInteractDanmakuTriggerSkillIdT _iliveinteractdanmakutriggerskillid)
	{
		return new TLiveInteractDanmakuTriggerUnion
		{
			Type = TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillId,
			Value = _iliveinteractdanmakutriggerskillid
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLiveInteractDanmakuTriggerUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerBattleEvent => ILiveInteractDanmakuTriggerBattleEvent.Pack(builder, _o.AsILiveInteractDanmakuTriggerBattleEvent()).Value, 
			TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillGenre => ILiveInteractDanmakuTriggerSkillGenre.Pack(builder, _o.AsILiveInteractDanmakuTriggerSkillGenre()).Value, 
			TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillId => ILiveInteractDanmakuTriggerSkillId.Pack(builder, _o.AsILiveInteractDanmakuTriggerSkillId()).Value, 
			_ => 0, 
		};
	}
}
