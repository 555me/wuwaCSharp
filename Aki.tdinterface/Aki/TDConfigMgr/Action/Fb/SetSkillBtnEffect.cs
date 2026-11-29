using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetSkillBtnEffect : ActionParams
{
	private ISetSkillBtnEffect Instance;

	private IMusicBattleBtnEffect? _SkillBtnEffectDataCache;

	private bool _SkillBtnEffectDataInited;

	public virtual ESkillButtonType SkillBtnType => (ESkillButtonType)Instance.SkillBtnType;

	public virtual IMusicBattleBtnEffect SkillBtnEffectData
	{
		get
		{
			if (_SkillBtnEffectDataInited)
			{
				return _SkillBtnEffectDataCache;
			}
			_SkillBtnEffectDataInited = true;
			_SkillBtnEffectDataCache = IMusicBattleBtnEffect.Create(Instance.SkillBtnEffectData);
			return _SkillBtnEffectDataCache;
		}
	}

	public virtual float Time => Instance.Time;

	public static SetSkillBtnEffect Create(ISetSkillBtnEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetSkillBtnEffect
		{
			Instance = instance.Value
		};
	}
}
