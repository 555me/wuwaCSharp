using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle.View;

public class EncircleSelectLevelItemGrid : GridProxyAbstract<IEncircleSelectLevelData>
{
	private const string NORMAL_COLOR = "FFFFFF";

	private const string LOCK_COLOR = "C2D1DD";

	private IEncircleSelectLevelData? LevelData;

	private int Index;

	private bool IsOpen;

	private bool IsPrevComplete;

	private int TickId = -1;

	private Nullable EncircleConfigData;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedSelectButton));
		BtnBindInfo = list2;
	}

	private void InitTickSystem()
	{
		TickId = TickSystem.Instance.Add((Action<float>)RefreshTimeTick, "EncircleSelectLevelItemGrid", (ETickingGroup)0, true, 0, true).Id;
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	protected override void OnStart()
	{
		InitTickSystem();
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<EncircleChallengePb>(EEventName.EncircleDataUpdate, OnEncircleDataUpdate);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.EncircleDataUpdate, (Delegate)new Action<EncircleChallengePb>(OnEncircleDataUpdate));
	}

	protected override void OnBeforeShow()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Resume(TickId);
		}
	}

	public void RefreshView(IEncircleSelectLevelData data)
	{
		LevelData = data;
		EncircleConfigData = ActivityEncircleConfig.Instance.GetEncircleGroup(LevelData.GroupId);
		RefreshOpen();
		RefreshDesc();
		RefreshComplete();
		RefreshRedPoint();
	}

	private void RefreshOpen()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData == null)
		{
			return;
		}
		EncircleChallengeGroup value = EncircleConfigData.Value;
		IsOpen = encircleData.CheckChallengeIsOpen(value.Challenges(0));
		value = EncircleConfigData.Value;
		IsPrevComplete = encircleData.CheckPreChallengeComplete(value.Challenges(0));
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(IsOpen && IsPrevComplete);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!IsOpen || !IsPrevComplete);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(!IsOpen);
		}
		UUISprite? sprite = GetSprite(11);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(IsOpen);
		}
		if (!IsOpen)
		{
			UUIText? text = GetText(6);
			if (text != null)
			{
				value = EncircleConfigData.Value;
				text.SetText(encircleData.GetUnlockDesc(value.Challenges(0)), true);
			}
		}
		if (!IsOpen || !IsPrevComplete)
		{
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(FColor.FromHex("C2D1DD"));
			}
			UUISprite? sprite2 = GetSprite(11);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetColor(FColor.FromHex("C2D1DD"));
			}
		}
		else
		{
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				((UUIItem)text3).SetColor(FColor.FromHex("FFFFFF"));
			}
			UUISprite? sprite3 = GetSprite(11);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetColor(FColor.FromHex("FFFFFF"));
			}
		}
	}

	private void RefreshRedPoint()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData != null)
		{
			EncircleChallengeGroup value = EncircleConfigData.Value;
			bool uIActive = encircleData.CheckGroupRedPointShow(value.Id);
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshDesc()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText? artText = GetArtText(3);
		if (artText != null)
		{
			artText.SetText((Index + 1).ToString());
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		EncircleChallengeGroup value = EncircleConfigData.Value;
		instance.SetLocalTextNew(text, value.LevelTitle);
	}

	private void RefreshComplete()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData != null)
		{
			EncircleChallengeGroup value = EncircleConfigData.Value;
			bool uIActive = encircleData.CheckChallengeComplete(value.Challenges(0));
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
			value = EncircleConfigData.Value;
			bool uIActive2 = encircleData.CheckChallengeComplete(value.Challenges(1));
			UUIItem? item2 = GetItem(8);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive2);
			}
			UUIItem? item3 = GetItem(9);
			if (item3 != null)
			{
				item3.SetUIActive(uIActive2);
			}
		}
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	private void OnEncircleDataUpdate(EncircleChallengePb newData)
	{
		if (LevelData != null)
		{
			RefreshView(LevelData);
		}
	}

	private void OnClickedSelectButton()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOpen)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Encirle_LevelLockTips_Text");
		}
		else if (!IsPrevComplete)
		{
			ActivityEncircleConfig instance = ActivityEncircleConfig.Instance;
			EncircleChallengeGroup value = EncircleConfigData.Value;
			Nullable encircleChallengeConfig = instance.GetEncircleChallengeConfig(value.Challenges(0));
			ActivityEncircleConfig instance2 = ActivityEncircleConfig.Instance;
			EncircleChallenge value2 = encircleChallengeConfig.Value;
			Nullable encircleChallengeConfig2 = instance2.GetEncircleChallengeConfig(value2.PreId);
			if (encircleChallengeConfig2.HasValue)
			{
				value2 = encircleChallengeConfig2.Value;
				string levelTitle = value2.LevelTitle;
				string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(levelTitle, levelTitle);
				ScrollingTipsController.Instance.ShowTipsByTextId("Encirle_DifficultyLockTips_Text", multiTextByKey);
			}
		}
		else
		{
			DetailArgs param = new DetailArgs
			{
				GroupId = LevelData.GroupId
			};
			UiManager.Instance.OpenView(EUiViewName.EncircleLevelDetailView, param);
		}
	}

	protected override void OnAfterHide()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
		RemoveEventListener();
	}

	public void RefreshTimeTick(float deltaTime)
	{
		RefreshOpen();
	}
}
