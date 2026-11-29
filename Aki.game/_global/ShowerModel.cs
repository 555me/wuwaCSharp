using System;
using System.Collections.Generic;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Model(0)]
public class ShowerModel : ModelBase
{
	private readonly Dictionary<int, RoleInstance> SelectInviteMap = new Dictionary<int, RoleInstance>();

	private readonly Dictionary<int, RoleInstance> CurInviteMap = new Dictionary<int, RoleInstance>();

	private int CurSelectPosIndexInternal;

	private List<int> VehicleSeatConfigIds = new List<int>();

	private readonly List<int> RolePosIdList = new List<int>();

	public bool IsInShower;

	private static ShowerModel? _Instance;

	public int CurSelectPosIndex => CurSelectPosIndexInternal;

	public int PosCount => RolePosIdList.Count;

	public static ShowerModel Instance => _Instance;

	public string GetInviteNumString()
	{
		return $"{SelectInviteMap.Count}/{PosCount}";
	}

	public RoleInstance? GetRoleInstanceByPos(int posIndex)
	{
		if (SelectInviteMap.TryGetValue(posIndex, out RoleInstance value))
		{
			return value;
		}
		return null;
	}

	public void SetShowerSeatConfigIds(List<int>? configIds)
	{
		if (configIds == null || IsInShower)
		{
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		int num = ((obj != null) ? ((Entity)obj).GetComponent<CharacterDriveVehicleComponent>() : null)?.Seat ?? (-1);
		if (num == -1)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "共浴 玩家座位id undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		VehicleSeatConfigIds = configIds;
		RolePosIdList.Clear();
		for (int i = 0; i < VehicleSeatConfigIds.Count; i++)
		{
			if (i != num)
			{
				RolePosIdList.Add(i);
			}
		}
	}

	public WorldEntity? GetShowerSeatEntityByPos(int posIndex)
	{
		if (posIndex >= PosCount)
		{
			return null;
		}
		int num = VehicleSeatConfigIds[RolePosIdList[posIndex]];
		if (num == 0)
		{
			return null;
		}
		List<EntityHandle> outEntities = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesWithPbDataId(num, ref outEntities);
		WorldEntity worldEntity = ((outEntities.Count <= 0) ? null : outEntities[0]?.Entity);
		if (worldEntity == null)
		{
			return null;
		}
		return worldEntity;
	}

	public void RightPos()
	{
		if (CurSelectPosIndexInternal >= PosCount - 1)
		{
			CurSelectPosIndexInternal = 0;
		}
		else
		{
			CurSelectPosIndexInternal++;
		}
	}

	public void LeftPos()
	{
		if (CurSelectPosIndexInternal <= 0)
		{
			CurSelectPosIndexInternal = PosCount - 1;
		}
		else
		{
			CurSelectPosIndexInternal--;
		}
	}

	public void ChangePos(int posIndex)
	{
		if (posIndex < PosCount && posIndex >= 0)
		{
			CurSelectPosIndexInternal = posIndex;
		}
	}

	public void InviteRole(RoleInstance roleInstance)
	{
		int curSelectPosIndexInternal = CurSelectPosIndexInternal;
		int num = -1;
		foreach (KeyValuePair<int, RoleInstance> item in SelectInviteMap)
		{
			if (item.Value.GetRoleId() == roleInstance.GetRoleId())
			{
				num = item.Key;
				break;
			}
		}
		RoleInstance value;
		if (curSelectPosIndexInternal == num)
		{
			SelectInviteMap.Remove(curSelectPosIndexInternal);
		}
		else if (SelectInviteMap.TryGetValue(curSelectPosIndexInternal, out value))
		{
			SelectInviteMap[curSelectPosIndexInternal] = roleInstance;
			if (num != -1)
			{
				SelectInviteMap[num] = value;
			}
		}
		else
		{
			if (num != -1)
			{
				SelectInviteMap.Remove(num);
			}
			SelectInviteMap[curSelectPosIndexInternal] = roleInstance;
		}
	}

	public int GetRolePos(RoleInstance roleInstance)
	{
		foreach (KeyValuePair<int, RoleInstance> item in SelectInviteMap)
		{
			if (item.Value.GetRoleId() == roleInstance.GetRoleId())
			{
				return item.Key;
			}
		}
		return -1;
	}

	public bool CheckRoleInCurPos(RoleInstance roleInstance)
	{
		if (SelectInviteMap.TryGetValue(CurSelectPosIndexInternal, out RoleInstance value))
		{
			return value.GetRoleId() == roleInstance.GetRoleId();
		}
		return false;
	}

	public void ExitAndClear()
	{
		VehicleSeatConfigIds.Clear();
		RolePosIdList.Clear();
		SelectInviteMap.Clear();
		CurInviteMap.Clear();
		IsInShower = false;
		CurSelectPosIndexInternal = 0;
		if (UiManager.Instance.IsViewOpen(EUiViewName.ShowerMainView))
		{
			UiManager.Instance.CloseView(EUiViewName.ShowerMainView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.ShowerInviteView))
		{
			UiManager.Instance.CloseView(EUiViewName.ShowerInviteView);
		}
	}

	public void ClearCurInviteRoles()
	{
		SelectInviteMap.Clear();
		CurSelectPosIndexInternal = 0;
	}

	public void ResetCurInviteRoles()
	{
		SelectInviteMap.Clear();
		foreach (KeyValuePair<int, RoleInstance> item in CurInviteMap)
		{
			SelectInviteMap[item.Key] = item.Value;
		}
	}

	public void SendAndSave()
	{
		IsInShower = true;
		foreach (KeyValuePair<int, RoleInstance> item in CurInviteMap)
		{
			if (!SelectInviteMap.ContainsKey(item.Key))
			{
				EventSystem.Instance.Emit(EEventName.OnRemoveRideSharingPassenger, item.Value.GetRoleId(), RolePosIdList[item.Key]);
			}
		}
		foreach (KeyValuePair<int, RoleInstance> item2 in SelectInviteMap)
		{
			EventSystem.Instance.Emit(EEventName.OnChangeRideSharingPassenger, item2.Value.GetRoleId(), RolePosIdList[item2.Key]);
		}
		CurInviteMap.Clear();
		foreach (KeyValuePair<int, RoleInstance> item3 in SelectInviteMap)
		{
			CurInviteMap[item3.Key] = item3.Value;
		}
	}

	public static ShowerModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ShowerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ShowerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
