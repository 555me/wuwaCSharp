namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public interface IAttributeListItem : IKurotatoRoleSkillInfo
{
	bool? JustChanged { get; set; }

	IKurotatoAttrPreviewDelta? Preview { get; set; }
}
