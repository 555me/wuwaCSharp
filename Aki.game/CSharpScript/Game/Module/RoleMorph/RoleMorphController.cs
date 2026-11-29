using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.RoleMorph.Handle;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.RoleMorph;

[Controller(0)]
public class RoleMorphController : UiControllerBase
{
	private readonly Dictionary<int, Func<RoleMorphHandleBase>> HandleMap = new Dictionary<int, Func<RoleMorphHandleBase>>
	{
		{
			5012,
			() => new RoleMorphPaoTaiHandle()
		},
		{
			5020,
			() => new RoleMorphLiuLiDaoLingHandle()
		},
		{
			5021,
			() => new RoleMorphGuYingXiongKaiHandle()
		},
		{
			5073,
			() => new RoleMorphGrandCannonHandle()
		}
	};

	private RoleMorphHandleBase? CurMorphHandle;

	private static RoleMorphController? _Instance;

	public static RoleMorphController Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		if (CurMorphHandle != null)
		{
			CurMorphHandle.EndMorph();
			CurMorphHandle = null;
		}
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangeRole);
	}

	private void OnChangeRole(int _1, int _2)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		EndMorph();
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			ref Nullable roleConfig = ref curRoleData.RoleConfig;
			int? num;
			if (!roleConfig.HasValue)
			{
				num = null;
			}
			else
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				num = valueOrDefault.Id;
			}
			int? num2 = num;
			if (num2.HasValue && HandleMap.TryGetValue(num2.Value, out Func<RoleMorphHandleBase> value))
			{
				CurMorphHandle = value();
				CurMorphHandle.InitRoleData(curRoleData);
				CurMorphHandle.BeginMorph();
			}
		}
	}

	public void EndMorph()
	{
		if (CurMorphHandle != null)
		{
			CurMorphHandle.EndMorph();
			CurMorphHandle = null;
		}
	}

	public static RoleMorphController GetOrCreateInstance()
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
		_Instance = new RoleMorphController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleMorphController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
