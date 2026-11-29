namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmConfigItemT
{
	public string CnName { get; set; }

	public EGmType GmType { get; set; }

	public EGmSubType GmSubType { get; set; }

	public TParseType ParseType { get; set; }

	public string Code { get; set; }

	public bool Hide { get; set; }

	public byte NullMask { get; set; }

	public IGmConfigItemT()
	{
		CnName = null;
		GmType = EGmType.Quest;
		GmSubType = EGmSubType.Process;
		ParseType = TParseType.Client;
		Code = null;
		Hide = false;
		NullMask = 0;
	}
}
