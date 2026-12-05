using System.Collections.Generic;

public class PhantomTipsData : CommonTipsBaseData
{
	public int PhantomId;

	public int Level;

	public string RarityId = "";

	public string PropertyTexture = "";

	public int PropertyId;

	public bool IsBreak;

	public List<CommonComponentDefine.TipsAttributeData> BreakAttributeList = new List<CommonComponentDefine.TipsAttributeData>();

	public bool IsMain;

	public List<CommonComponentDefine.TipsAttributeData> MainAttributeList = new List<CommonComponentDefine.TipsAttributeData>();

	public string MainSkillText = "";

	public string[]? MainSkillParameter;

	public string SkillIcon = "";

	public bool IsSub;

	public List<CommonComponentDefine.TipsAttributeData> SubAttributeList = new List<CommonComponentDefine.TipsAttributeData>();

	public bool IsUnlockSub;

	public string UnlockSubTips = "";
}
