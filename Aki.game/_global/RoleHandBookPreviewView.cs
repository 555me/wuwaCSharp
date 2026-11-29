using Aki.Config;
using UnrealEngine;

public class RoleHandBookPreviewView : RolePreviewDescribeTabView
{
	protected override void SetCharacterVoiceInfo()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = RoleModel.Instance.GetCurSelectMainRoleInstance().GetRoleConfig();
		((UUIItem)CharacterVoiceTitleText).SetUIActive(true);
		((UUIItem)CharacterVoiceNameText).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(CharacterVoiceTitleText, "CharacterVoice");
		CharacterVoiceNameText.ShowTextNew(roleConfig.CharacterVoice);
	}

	protected override void SetAttributeInfo()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = RoleModel.Instance.GetCurSelectMainRoleInstance().GetRoleConfig();
		int elementId = roleConfig.ElementId;
		ElementInfo value = ElementInfoConfig.Instance.GetElementInfo(elementId).Value;
		((UUIItem)AttributeIconTexture).SetUIActive(true);
		((UUIItem)AttributeText).SetUIActive(true);
		SetTextureByPath(value.Icon, AttributeIconTexture);
		AttributeText.ShowTextNew(value.Name);
	}
}
