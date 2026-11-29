namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlItemBase
{
	private readonly int Uid;

	private readonly int ConfigId;

	private readonly int TemplateId;

	private readonly int BoundSize;

	private readonly EDangoBrawlItemType ConfigType;

	private readonly EDangoBrawlTemplateType TemplateType;

	public int MyUid => Uid;

	public int MyConfigId => ConfigId;

	public int MyTemplateId => TemplateId;

	public int MyBoundSize => BoundSize;

	public EDangoBrawlItemType MyType => ConfigType;

	public EDangoBrawlTemplateType MyTemplateType => TemplateType;

	public DangoBrawlItemBase(int uid, int configId)
	{
		Uid = uid;
		ConfigId = configId;
		ConfigType = DangoBrawlConfig.Instance.GetItemConfigTypeById(ConfigId);
		TemplateId = DangoBrawlUtil.GetTemplateId(configId);
		TemplateType = DangoBrawlUtil.GetTemplateType(TemplateId);
		BoundSize = DangoBrawlUtil.GetTemplateBoundSize(TemplateId);
	}
}
