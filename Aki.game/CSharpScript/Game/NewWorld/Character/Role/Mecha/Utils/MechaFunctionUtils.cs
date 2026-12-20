using CSharpScript.Game.Input;

namespace CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;

public static class MechaFunctionUtils
{
	[StaticVariableRuleIgnore]
	public static readonly int MeleeKeyModuleTagId = GameplayTagDefine.EGameplayTagId["角色.机甲通用.键位模组.近战"];

	[StaticVariableRuleIgnore]
	public static readonly int RemoteKeyModuleTagId = GameplayTagDefine.EGameplayTagId["角色.机甲通用.键位模组.远程"];

	public static bool CurrentIsOnMecha()
	{
		return SceneTeamModel.Instance.GetCurrentTeamItem?.IsMecha() ?? false;
	}

	public static BaseTagComponent? GetCurrentMechaTagComponent()
	{
		if (!CurrentIsOnMecha())
		{
			return null;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return null;
		}
		return ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
	}

	public static EInputDataType GetCurrentMechaInputDataType()
	{
		BaseTagComponent? currentMechaTagComponent = GetCurrentMechaTagComponent();
		if (currentMechaTagComponent != null && currentMechaTagComponent.HasTag(RemoteKeyModuleTagId))
		{
			return EInputDataType.RemoteMecha;
		}
		return EInputDataType.MeleeMecha;
	}
}
