namespace CSharpScript.Game.Module.RoleLangCustomModel;

public interface IRoleLangSetVoiceParam
{
	int RoleId { get; set; }

	int Lang { get; set; }

	bool NeedRequest { get; set; }

	bool IsCustom { get; set; }

	bool IsCover { get; set; }
}
