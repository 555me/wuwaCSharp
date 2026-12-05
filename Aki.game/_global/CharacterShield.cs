using System;
using Aki.Config;

public class CharacterShield
{
	public readonly int Priority;

	public float ShieldValue;

	public int HandleId;

	public readonly int Id;

	public readonly int TemplateId;

	public readonly float Value;

	public CharacterShield(int id, int templateId, float value)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		TemplateId = templateId;
		Value = value;
		HandleId = id;
		Nullable config = ConfigShieldById.GetConfig(templateId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)36, "护盾添加失败，护盾Id不存在", new ReadOnlySpan<(string, object)>(("Id", (object)templateId)));
			return;
		}
		Shield value2 = config.Value;
		Priority = value2.Priority;
		ShieldValue = value;
	}
}
