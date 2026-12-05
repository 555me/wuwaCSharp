namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class AttributeListItem : KurotatoRoleSkillInfo, IAttributeListItem, IKurotatoRoleSkillInfo
{
	public bool? JustChanged { get; set; }

	public IKurotatoAttrPreviewDelta? Preview { get; set; }
}
