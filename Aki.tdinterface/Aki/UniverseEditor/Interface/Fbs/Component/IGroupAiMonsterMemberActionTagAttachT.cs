namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupAiMonsterMemberActionTagAttachT
{
	public string ActionTag { get; set; }

	public int AttachEntityId { get; set; }

	public byte NullMask { get; set; }

	public IGroupAiMonsterMemberActionTagAttachT()
	{
		ActionTag = null;
		AttachEntityId = 0;
		NullMask = 0;
	}
}
