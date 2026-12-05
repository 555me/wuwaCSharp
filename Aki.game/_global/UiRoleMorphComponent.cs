using System.Collections.Generic;

public class UiRoleMorphComponent : UiModelMorphComponent
{
	private UiRoleDataComponent? UiRoleDataComponent;

	protected override void OnStart()
	{
		base.OnStart();
		UiRoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		UiRoleDataComponent = null;
	}

	protected override void PreloadMorphId()
	{
		MorphIdMap = UiModelUtil.Instance.GetRoleMorphConfigMap(UiRoleDataComponent.RoleConfigId, UiRoleDataComponent.RoleSkinId);
		Dictionary<EUiModelMorphType, IUiMorphId>? morphIdMap = MorphIdMap;
		IsEnableMorphInternal = morphIdMap == null || morphIdMap.Count != 0;
	}

	public override List<string>? GetAllMorphPathList()
	{
		PreloadMorphId();
		if (MorphIdMap == null || MorphIdMap.Count == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (IUiMorphId value in MorphIdMap.Values)
		{
			if (!string.IsNullOrEmpty(value.MainMeshPath))
			{
				list.Add(value.MainMeshPath);
			}
			if (!string.IsNullOrEmpty(value.AnimPath))
			{
				list.Add(value.AnimPath);
			}
			if (value.ChildMeshPathList != null && value.ChildMeshPathList.Count > 0)
			{
				list.AddRange(value.ChildMeshPathList);
			}
		}
		return list;
	}

	public override List<IUiMorphId>? GetSpecialMorphIdList()
	{
		Dictionary<EUiModelMorphType, IUiMorphId> roleMorphConfigMap = UiModelUtil.Instance.GetRoleMorphConfigMap(UiRoleDataComponent.RoleConfigId, UiRoleDataComponent.RoleSkinId);
		if (roleMorphConfigMap == null || roleMorphConfigMap.Count == 0)
		{
			return null;
		}
		List<IUiMorphId> list = new List<IUiMorphId>();
		foreach (KeyValuePair<EUiModelMorphType, IUiMorphId> item in roleMorphConfigMap)
		{
			if (item.Key != EUiModelMorphType.默认形态)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}
}
