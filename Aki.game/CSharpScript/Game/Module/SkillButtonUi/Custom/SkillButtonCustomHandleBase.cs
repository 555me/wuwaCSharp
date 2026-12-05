using System.Collections.Generic;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleBase
{
	public ESkillButtonCustomHandle HandleType;

	protected SkillButtonData? SkillButtonData;

	public List<int> TagIds = new List<int>();

	public List<long> BuffIds = new List<long>();

	public List<string> Params = new List<string>();

	public bool ForceEnable;

	public bool SkillCdModifyMark;

	public bool EnableModifyMark;

	public bool CustomHdModifyMark;

	public bool EnableSlideControlModifyMark;

	public bool CustomSkillTexturePathModifyMark;

	public bool CustomSkillIconNameModifyMark;

	public int CustomHdMarkFrom = -1;

	public void Init(SkillButtonData skillButtonData)
	{
		SkillButtonData = skillButtonData;
		OnInit();
	}

	protected virtual void OnInit()
	{
	}

	public virtual void Refresh()
	{
	}

	public virtual void RefreshByTagChanged()
	{
	}

	public virtual bool RefreshOnInputControllerChange()
	{
		return false;
	}

	public void ClearModifyMark()
	{
		SkillCdModifyMark = false;
		EnableModifyMark = false;
		CustomHdModifyMark = false;
		EnableSlideControlModifyMark = false;
		CustomSkillTexturePathModifyMark = false;
		CustomSkillIconNameModifyMark = false;
	}

	public virtual float GetCustomRemainingCoolDown()
	{
		return 0f;
	}
}
