using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class CalabashSkinModel : ModelBase
{
	private readonly HashSet<int> UnLockSkinSet = new HashSet<int>();

	private int CurrentEquippedSkinId;

	private static CalabashSkinModel? _Instance;

	public static CalabashSkinModel Instance => _Instance;

	protected override bool OnClear()
	{
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.CalabashSkinRedDot);
		return true;
	}

	private bool TryAddCalabashSkinRedDot(int configId)
	{
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.CalabashSkinRedDot, configId))
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.CalabashSkinRedDot, configId);
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		if (curSelectMainRoleId.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.RoleSkinRedDotRefresh, curSelectMainRoleId.Value);
			EventSystem.Instance.Emit(EEventName.HuluSkinRedDotRefresh);
		}
		return true;
	}

	private void SetCurrentEquippedSkinId(int skinId)
	{
		CurrentEquippedSkinId = skinId;
	}

	private void SetUnLockSkinData(int[] skinIdList)
	{
		UnLockSkinSet.Clear();
		foreach (int item in skinIdList)
		{
			UnLockSkinSet.Add(item);
		}
	}

	public void RemoveCalabashSkinRedDot(int configId)
	{
		NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.CalabashSkinRedDot, configId);
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		if (curSelectMainRoleId.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.RoleSkinRedDotRefresh, curSelectMainRoleId.Value);
			EventSystem.Instance.Emit(EEventName.HuluSkinRedDotRefresh);
		}
	}

	public int GetCurrentEquipSkinId()
	{
		return CurrentEquippedSkinId;
	}

	public int GetSkinCountById(int skinId)
	{
		return UnLockSkinSet.Contains(skinId) ? 1 : 0;
	}

	public void NotifyCalabashSkinData(int equipSkinId, int[] skinIdList)
	{
		SetCurrentEquippedSkinId(equipSkinId);
		SetUnLockSkinData(skinIdList);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("equipSkinId", equipSkinId);
		buffer[1] = ("skinIdList", skinIdList);
		instance.Info((ELogModule)297, (ELogAuthor)10, "葫芦皮肤全量推送", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void NotifyAddUnlockSkinData(int[] skinIdList)
	{
		foreach (int num in skinIdList)
		{
			UnLockSkinSet.Add(num);
			TryAddCalabashSkinRedDot(num);
		}
		Log.Instance.Info((ELogModule)297, (ELogAuthor)10, "葫芦皮肤增量推送", new ReadOnlySpan<(string, object)>(("skinIdList", (object)skinIdList)));
	}

	public void NotifyCurrentEquippedSkinId(int skinId)
	{
		SetCurrentEquippedSkinId(skinId);
		Log.Instance.Info((ELogModule)297, (ELogAuthor)10, "葫芦皮肤装备", new ReadOnlySpan<(string, object)>(("skinId", (object)skinId)));
	}

	public bool CheckCalabashSkinHasRedDotByRoleId(int roleId)
	{
		if (roleId != RoleModel.Instance.GetCurSelectMainRoleId())
		{
			return false;
		}
		return CheckCalabashSkinHasRedDot();
	}

	public bool CheckCalabashSkinHasRedDot()
	{
		foreach (int item in UnLockSkinSet)
		{
			if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.CalabashSkinRedDot, item))
			{
				return true;
			}
		}
		return false;
	}

	public static CalabashSkinModel GetOrCreateInstance()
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
		_Instance = new CalabashSkinModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CalabashSkinModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
