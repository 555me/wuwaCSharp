namespace CSharpScript.Game.Module.RoleLangCustomModel;

public class RoleLangSetVoiceParam : IRoleLangSetVoiceParam
{
	public int RoleId { get; set; }

	public int Lang { get; set; }

	public bool NeedRequest { get; set; }

	public bool IsCustom { get; set; }

	public bool IsCover { get; set; }
}
