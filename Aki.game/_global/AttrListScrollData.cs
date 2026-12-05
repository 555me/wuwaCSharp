using CSharpScript.Game.Module.Util;

public class AttrListScrollData : ScrollViewDataBase
{
	public int Id;

	public double BaseValue;

	public double AddValue;

	public int Priority;

	public bool IsRatio;

	public CommonComponentDefine.EAttributeType AttributeType;

	public bool IsUnknown;

	public int CombineNum;

	public bool NeedHighLight;

	public AttrListScrollData(int id, double baseValue, double addValue, int priority, bool isRatio, CommonComponentDefine.EAttributeType attributeType)
	{
		Id = id;
		BaseValue = baseValue;
		AddValue = addValue;
		Priority = priority;
		IsRatio = isRatio;
		AttributeType = attributeType;
	}

	public virtual string GetName()
	{
		return "";
	}

	public virtual string GetIcon()
	{
		return "";
	}

	public virtual string GetDesc()
	{
		return "";
	}
}
