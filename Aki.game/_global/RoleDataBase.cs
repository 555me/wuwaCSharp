using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.RoleUi;

public abstract class RoleDataBase
{
	protected int Id;

	protected string Name;

	protected SModelConfig? RoleModelConfig;

	private readonly Dictionary<Type, RoleModuleDataBase> ModelDataMap = new Dictionary<Type, RoleModuleDataBase>();

	private readonly Type[] ModelDataList = new Type[7]
	{
		typeof(RoleLevelData),
		typeof(RoleAttributeData),
		typeof(RoleSkillData),
		typeof(RoleResonanceData),
		typeof(RolePhantomData),
		typeof(RoleAudioData),
		typeof(RoleFavorData)
	};

	private int SkinId = -1;

	private bool BackgroundMusicEnable = true;

	private readonly int QualityId;

	private readonly int Priority;

	public RoleDataBase(int id)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		RoleInfo roleConfig = GetRoleConfig();
		Name = RoleConfig.Instance.GetRoleName(roleConfig.Name);
		QualityId = roleConfig.QualityId;
		Priority = roleConfig.Priority;
		InitModelData();
	}

	private void InitModelData()
	{
		int roleId = GetRoleId();
		Type[] modelDataList = ModelDataList;
		foreach (Type type in modelDataList)
		{
			ModelDataMap[type] = (RoleModuleDataBase)Activator.CreateInstance(type, roleId);
		}
	}

	public RoleLevelData GetLevelData()
	{
		return (RoleLevelData)ModelDataMap[typeof(RoleLevelData)];
	}

	public RoleAttributeData GetAttributeData()
	{
		return (RoleAttributeData)ModelDataMap[typeof(RoleAttributeData)];
	}

	public RoleSkillData GetSkillData()
	{
		return (RoleSkillData)ModelDataMap[typeof(RoleSkillData)];
	}

	public RoleResonanceData GetResonanceData()
	{
		return (RoleResonanceData)ModelDataMap[typeof(RoleResonanceData)];
	}

	public RolePhantomData GetPhantomData()
	{
		return (RolePhantomData)ModelDataMap[typeof(RolePhantomData)];
	}

	public RoleAudioData GetAudioData()
	{
		return (RoleAudioData)ModelDataMap[typeof(RoleAudioData)];
	}

	public RoleFavorData GetFavorData()
	{
		return (RoleFavorData)ModelDataMap[typeof(RoleFavorData)];
	}

	public void SetRoleSkinId(int skinId)
	{
		SkinId = skinId;
	}

	public virtual int GetRoleSkinId()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (SkinId <= 0)
		{
			RoleInfo roleConfig = GetRoleConfig();
			return roleConfig.SkinId;
		}
		return SkinId;
	}

	public void SetBackgroundMusicEnabled(bool bEnable)
	{
		BackgroundMusicEnable = bEnable;
	}

	public bool GetBackgroundMusicEnabled()
	{
		return BackgroundMusicEnable;
	}

	public Nullable GetElementInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		return ElementInfoConfig.Instance.GetElementInfo(roleConfig.ElementId);
	}

	public RoleQualityInfo GetQualityConfig()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		return RoleConfig.Instance.GetRoleQualityInfo(roleConfig.QualityId).Value;
	}

	public RoleInfo GetRoleConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoleConfig.Instance.GetRoleConfig(GetRoleId()).Value;
	}

	public int GetQualityId()
	{
		return QualityId;
	}

	public int GetPriority()
	{
		return Priority;
	}

	public IReadOnlyList<SkillTree>? GetRoleSkillTreeConfig()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(GetRoleId());
		if (!roleConfig.HasValue)
		{
			return null;
		}
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		RoleInfo value = roleConfig.Value;
		return instance.GetSkillTreeNodeListByGroupId(value.SkillTreeGroupId);
	}

	public int GetDataId()
	{
		return Id;
	}

	public List<AttrListScrollData> GetShowAttrList()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		IReadOnlyList<PropertyIndex> propertyIndexList = PropertyIndexConfig.Instance.GetPropertyIndexList();
		if (propertyIndexList == null)
		{
			return list;
		}
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(Id, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true
		});
		BaseAttributeComponent baseAttributeComponent = ((teamItem != null) ? ((Entity)teamItem.EntityHandle.Entity).GetComponent<BaseAttributeComponent>() : null);
		foreach (PropertyIndex item2 in propertyIndexList)
		{
			PropertyIndex current = item2;
			if (current.IsShow)
			{
				float num = 0f;
				float num2 = 0f;
				if (baseAttributeComponent != null)
				{
					num = baseAttributeComponent.GetBaseValue((EAttributeType)current.Id);
					num2 = baseAttributeComponent.GetCurrentValue((EAttributeType)current.Id) - num;
				}
				else
				{
					RoleAttributeData attributeData = GetAttributeData();
					num = attributeData.GetRoleBaseAttr(current.Id);
					num2 = attributeData.GetRoleAddAttr(current.Id);
				}
				RoleAttrListScrollData item = new RoleAttrListScrollData(current.Id, num, num2, current.Priority, isRatio: false, CommonComponentDefine.EAttributeType.NormalType);
				list.Add(item);
			}
		}
		FormationAttrListScrollData[] teamAttribute = GetTeamAttribute();
		list.AddRange(teamAttribute);
		list.Sort(SortAttrList);
		return list;
	}

	private FormationAttrListScrollData[] GetTeamAttribute()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		List<FormationAttrListScrollData> list = new List<FormationAttrListScrollData>();
		int[] array = new int[1] { 10 };
		foreach (int num in array)
		{
			Nullable config = ConfigFormationPropertyById.GetConfig(num, true);
			if (!config.HasValue)
			{
				continue;
			}
			LevelGeneralController instance = LevelGeneralController.Instance;
			FormationProperty value = config.Value;
			if (instance.CheckCondition(value.Condition.ToString(), null, true))
			{
				IAttributeData data = FormationAttributeModel.Instance.GetData((EFormationAttributeId)num);
				if (data != null)
				{
					double baseValue = data.Max / 100f;
					value = config.Value;
					FormationAttrListScrollData item = new FormationAttrListScrollData(num, baseValue, 0.0, value.Priority, isRatio: false, CommonComponentDefine.EAttributeType.NormalType);
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	public virtual float GetShowAttributeValueById(int id)
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(Id, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true
		});
		object obj;
		if (teamItem == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entityHandle = teamItem.EntityHandle;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseAttributeComponent>() : null);
			}
		}
		BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)obj;
		float num = 0f;
		if (baseAttributeComponent != null)
		{
			num = baseAttributeComponent.GetCurrentValue((EAttributeType)id);
			if (num == 0f)
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)44, "角色界面获取实体属性值为0", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			}
		}
		else
		{
			RoleAttributeData attributeData = GetAttributeData();
			int roleBaseAttr = attributeData.GetRoleBaseAttr(id);
			int roleAddAttr = attributeData.GetRoleAddAttr(id);
			num = roleBaseAttr + roleAddAttr;
			if (num == 0f)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("id", id);
				buffer[1] = ("baseAttr", roleBaseAttr);
				buffer[2] = ("addAttr", roleAddAttr);
				instance.Warn((ELogModule)29, (ELogAuthor)44, "角色界面从服务器获取的属性值为0", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		return num;
	}

	public float GetBaseAttributeValueById(int id)
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(Id, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true
		});
		BaseAttributeComponent baseAttributeComponent = ((teamItem != null) ? ((Entity)teamItem.EntityHandle.Entity).GetComponent<BaseAttributeComponent>() : null);
		float num = 0f;
		return baseAttributeComponent?.GetBaseValue((EAttributeType)id) ?? ((float)GetAttributeData().GetRoleBaseAttr(id));
	}

	protected int SortAttrList(AttrListScrollData dataA, AttrListScrollData dataB)
	{
		bool flag = dataA.Priority != 0;
		bool flag2 = dataB.Priority != 0;
		if (flag & flag2)
		{
			return dataA.Priority - dataB.Priority;
		}
		if (flag)
		{
			return -1;
		}
		if (flag2)
		{
			return 1;
		}
		return dataA.Id - dataB.Id;
	}

	public abstract bool IsTrialRole();

	public abstract bool IsOnlineRole();

	public abstract int GetRoleId();

	public abstract string GetName(int? playerId = null);

	public abstract bool CanChangeName();

	public abstract int GetRoleCreateTime();

	public abstract bool GetIsNew();

	public virtual bool TryRemoveNewFlag()
	{
		return false;
	}
}
