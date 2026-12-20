using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiChildViewData
{
	private static readonly IReadOnlyList<EBattleUiChild> BattleUiChildren = new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[16]
	{
		EBattleUiChild.Common,
		EBattleUiChild.HeadState,
		EBattleUiChild.PartState,
		EBattleUiChild.DamageView,
		EBattleUiChild.BattleHud,
		EBattleUiChild.BattleFloat,
		EBattleUiChild.InteractionHint,
		EBattleUiChild.PanelQTE,
		EBattleUiChild.GuideTipsView,
		EBattleUiChild.PositionOfficial,
		EBattleUiChild.MotorcycleControlTop,
		EBattleUiChild.MotorcycleMobileSkillButton,
		EBattleUiChild.MotorcycleMobileJoystick,
		EBattleUiChild.MotorcycleControlHud,
		EBattleUiChild.MechaMusicPlayer,
		EBattleUiChild.MechaMobileSkillButton
	});

	private readonly List<int> VisibleStateList = new List<int>();

	private readonly List<int[]> SubVisibleStateList = new List<int[]>();

	private readonly Dictionary<EBattleUiChild, List<Action>> CallbackMap = new Dictionary<EBattleUiChild, List<Action>>();

	private readonly HashSet<EBattleUiCommonChildVisibleReason> BattleUiCommonChildReasonSet = new HashSet<EBattleUiCommonChildVisibleReason>();

	private bool BattleViewRenderableInternal = true;

	public bool BattleViewRenderable
	{
		get
		{
			return BattleViewRenderableInternal;
		}
		set
		{
			if (BattleViewRenderableInternal != value)
			{
				BattleViewRenderableInternal = value;
				EventSystem.Instance.Emit(EEventName.BattleViewRenderableChanged, value);
			}
		}
	}

	public void AddBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason visibleReason)
	{
		BattleUiCommonChildReasonSet.Add(visibleReason);
		SetChildrenVisible(EBattleUiVisibleReason.Default, BattleUiChildren, BattleUiCommonChildReasonSet.Count > 0);
	}

	public void RemoveBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason visibleReason)
	{
		BattleUiCommonChildReasonSet.Remove(visibleReason);
		SetChildrenVisible(EBattleUiVisibleReason.Default, BattleUiChildren, BattleUiCommonChildReasonSet.Count > 0);
	}

	public void Init()
	{
		BattleViewRenderable = true;
		VisibleStateList.Clear();
		SubVisibleStateList.Clear();
		for (int i = 0; i < 48; i++)
		{
			VisibleStateList.Add(1);
			int[] array = new int[26];
			array[0] = 1;
			SubVisibleStateList.Add(array);
		}
		VisibleStateList.Add(0);
		SubVisibleStateList.Add(new int[26]);
	}

	public void OnLeaveLevel()
	{
	}

	public void Clear()
	{
	}

	public bool GetChildVisible(EBattleUiChild childType)
	{
		return VisibleStateList[(int)childType] == 0;
	}

	public bool SetChildVisible(EBattleUiVisibleReason visibleReason, EBattleUiChild childType, bool bVisible, bool dispatchEvent = true, int subVisibleReason = 0)
	{
		int num = VisibleStateList[(int)childType];
		int num2 = VisibleStateUtil.SetVisible(SubVisibleStateList[(int)childType][(int)visibleReason], bVisible, subVisibleReason);
		SubVisibleStateList[(int)childType][(int)visibleReason] = num2;
		bool bVisible2 = num2 == 0;
		int num3 = VisibleStateUtil.SetVisible(num, bVisible2, (int)visibleReason);
		VisibleStateList[(int)childType] = num3;
		if (dispatchEvent && num != num3 && (num == 0 || num3 == 0))
		{
			HandleCallback(childType);
		}
		if (childType == EBattleUiChild.InteractionHint)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("visibleReason", visibleReason);
			buffer[1] = ("childType", childType);
			buffer[2] = ("bVisible", bVisible);
			buffer[3] = ("subVisibleReason", subVisibleReason);
			instance.Info((ELogModule)195, (ELogAuthor)94, "SetChildVisible", (ReadOnlySpan<(string, object)>)buffer);
		}
		return num3 == 0;
	}

	public void SetChildrenVisible(EBattleUiVisibleReason visibleReason, IEnumerable<EBattleUiChild> childrenType, bool bVisible, bool dispatchEvent = true, int subVisibleReason = 0)
	{
		foreach (EBattleUiChild item in childrenType)
		{
			SetChildVisible(visibleReason, item, bVisible, dispatchEvent, subVisibleReason);
		}
	}

	public void HideBattleView(EBattleUiVisibleReason visibleReason, IEnumerable<EBattleUiChild>? excludeChildren = null, int subVisibleReason = 0)
	{
		for (int i = 0; i < 48; i++)
		{
			SetChildVisible(visibleReason, (EBattleUiChild)i, bVisible: false, dispatchEvent: false, subVisibleReason);
		}
		if (excludeChildren != null)
		{
			foreach (EBattleUiChild excludeChild in excludeChildren)
			{
				SetChildVisible(visibleReason, excludeChild, bVisible: true, dispatchEvent: false, subVisibleReason);
			}
		}
		HandleAllCallback();
	}

	public void ShowBattleView(EBattleUiVisibleReason visibleReason, int subVisibleReason = 0)
	{
		for (int i = 0; i < 48; i++)
		{
			SetChildVisible(visibleReason, (EBattleUiChild)i, bVisible: true, dispatchEvent: false, subVisibleReason);
		}
		HandleAllCallback();
	}

	public bool GetVisibleByReason(EBattleUiChild childType, EBattleUiVisibleReason reason)
	{
		return VisibleStateUtil.GetVisibleByType(VisibleStateList[(int)childType], (int)reason);
	}

	public void AddCallback(EBattleUiChild childType, Action callback)
	{
		if (!CallbackMap.TryGetValue(childType, out List<Action> value))
		{
			value = new List<Action>();
			CallbackMap[childType] = value;
		}
		value.Add(callback);
	}

	public void RemoveCallback(EBattleUiChild childType, Action callback)
	{
		if (CallbackMap.TryGetValue(childType, out List<Action> value))
		{
			value.Remove(callback);
		}
	}

	private void HandleCallback(EBattleUiChild childType)
	{
		if (!CallbackMap.TryGetValue(childType, out List<Action> value))
		{
			return;
		}
		foreach (Action item in value)
		{
			item();
		}
	}

	private void HandleAllCallback()
	{
		try
		{
			foreach (List<Action> value in CallbackMap.Values)
			{
				foreach (Action item in value)
				{
					item();
				}
			}
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)35, (ELogAuthor)17, "childViewError", ex, new ReadOnlySpan<(string, object)>(("", (object)ex.Message)));
		}
	}

	public void DebugLogAllChildState()
	{
		for (int i = 0; i < 49; i++)
		{
			if (VisibleStateList[i] == 0)
			{
				continue;
			}
			for (int j = 0; j < 26; j++)
			{
				if (VisibleStateUtil.GetVisibleByType(VisibleStateList[i], j))
				{
					continue;
				}
				int visibleState = ((i < SubVisibleStateList.Count) ? SubVisibleStateList[i][j] : 0);
				List<int> list = new List<int>();
				for (int k = 0; k < 31; k++)
				{
					if (!VisibleStateUtil.GetVisibleByType(visibleState, k))
					{
						list.Add(k);
					}
				}
			}
		}
	}

	public void HideBattleViewRoot(EBattleUiVisibleReason visibleReason, IEnumerable<EBattleUiChild>? excludeChildren = null)
	{
		bool flag = true;
		if (excludeChildren != null)
		{
			bool flag2 = true;
			foreach (EBattleUiChild excludeChild in excludeChildren)
			{
				if (excludeChild != EBattleUiChild.DamageView)
				{
					flag2 = false;
					break;
				}
				flag = false;
			}
			if (!flag2)
			{
				HideBattleView(visibleReason, excludeChildren);
				return;
			}
		}
		BattleViewRenderable = false;
		SetChildVisible(visibleReason, EBattleUiChild.DamageView, !flag);
		SetChildVisible(visibleReason, EBattleUiChild.BattleHud, bVisible: false);
		SetChildVisible(visibleReason, EBattleUiChild.BattleFloat, bVisible: false);
		SetChildVisible(visibleReason, EBattleUiChild.HeadState, bVisible: false);
		SetChildVisible(visibleReason, EBattleUiChild.PartState, bVisible: false);
		SetChildVisible(visibleReason, EBattleUiChild.InteractionHint, bVisible: false);
		SetChildVisible(visibleReason, EBattleUiChild.PanelQTE, bVisible: false);
		SetChildVisible(visibleReason, EBattleUiChild.PanelQta, bVisible: false);
		SetChildVisible(visibleReason, EBattleUiChild.GuideTipsView, bVisible: false);
	}

	public void ShowBattleViewRoot(EBattleUiVisibleReason visibleReason)
	{
		BattleViewRenderable = true;
		ShowBattleView(visibleReason);
	}
}
