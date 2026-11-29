using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IRunningNodeStatusT
{
	public int Id { get; set; }

	public int InstId { get; set; }

	public int Status { get; set; }

	public int ChildQuestStatus { get; set; }

	public int CurActionIdx { get; set; }

	public int EndActionIdx { get; set; }

	public List<string> OptionGuids { get; set; }

	public int ErrActionIdx { get; set; }

	public string CurActionGuid { get; set; }

	public string EndActionGuid { get; set; }

	public byte NullMask { get; set; }

	public IRunningNodeStatusT()
	{
		Id = 0;
		InstId = 0;
		Status = 0;
		ChildQuestStatus = 0;
		CurActionIdx = 0;
		EndActionIdx = 0;
		OptionGuids = null;
		ErrActionIdx = 0;
		CurActionGuid = null;
		EndActionGuid = null;
		NullMask = 0;
	}
}
