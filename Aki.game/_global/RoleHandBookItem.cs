using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleHandBookItem : UiPanelBase
{
	private enum ERoleHandBookItemDefine
	{
		NameText,
		IconTexture,
		FragmentTitleText,
		FragmentCostText,
		ConfirmButton,
		ActiveTimeTitleText,
		ActiveTimeText,
		ActiveTimeItem,
		IconItem,
		FragmentItem,
		ItemTipsButton
	}

	private ButtonItem? ConfirmButton;

	private int? RoleId;

	private ALevelSequenceActor? ShowSequence;

	public RoleHandBookItem(int roleId, UUIItem item)
	{
		RoleId = roleId;
		if (item != null)
		{
			CreateThenShowByActor(((UActorComponent)item).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	public void PlaySequence()
	{
		ALevelSequenceActor? showSequence = ShowSequence;
		if (showSequence != null)
		{
			((UMovieSceneSequencePlayer)showSequence.SequencePlayer).Play();
		}
	}

	private void ConfirmClick(int _)
	{
		if (IsCanRoleActive())
		{
			RoleController.Instance.SendRoleActiveRequest(RoleId.Value);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.RoleHandBookRootView, EUiViewName.RoleHandBookSelectionView);
		}
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAddCommonItemList, (Delegate)new Action<IReadOnlyList<IProto_NormalItem>>(OnAddCommonItemList));
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> _)
	{
		UpdateCostInfo();
	}

	protected override void OnStart()
	{
		if (RoleId.HasValue)
		{
			ConfirmButton = new ButtonItem(GetItem(4));
			ConfirmButton.SetFunction(ConfirmClick);
			UpdateComponent(RoleId.Value);
			AddEventListener();
		}
	}

	public void UpdateComponent(int roleId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		RoleId = roleId;
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId.Value).Value;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId.Value);
		GetText(0).ShowTextNew(value.Name);
		ConfirmButton.UnBindRedDot();
		ConfirmButton.BindRedDot(ERedDotName.RoleHandBookActiveButton, RoleId.Value);
		UUIItem item = GetItem(7);
		UUIItem item2 = GetItem(8);
		UUIItem item3 = GetItem(9);
		if (IsRoleUnlock())
		{
			ConfirmButton.SetLocalText("Detail");
			LguiUtil.Instance.SetLocalText(GetText(5), "ActiveTime");
			GetText(6).SetText(TimeUtil.Instance.DateFormat4(new DateTime(1970, 1, 1).AddSeconds(roleInstanceById.GetRoleCreateTime()).AddMilliseconds(TimeUtil.Instance.InverseMillisecond)), true);
			item.SetUIActive(true);
			item2.SetUIActive(false);
			item3.SetUIActive(false);
		}
		else
		{
			if (IsCanRoleActive())
			{
				ConfirmButton.SetLocalText("Tuning");
			}
			else
			{
				ConfirmButton.SetLocalText("Detail");
			}
			UpdateCostInfo();
			item.SetUIActive(false);
			item2.SetUIActive(true);
			item3.SetUIActive(true);
		}
		if (ShowSequence != null)
		{
			ALevelSequenceActor tmp = ShowSequence;
			TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("RoleHandBookItem.UpdateComponent", (AActor)(object)tmp, (TClearFunction)null);
			}), (Stat)null, (string)null);
			ShowSequence = null;
		}
		GachaEffectConfig value2 = GachaConfig.Instance.GetGachaEffectConfigByTimesAndQuality(1, value.QualityId).Value;
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(value2.FinalShowSequencePath, (Action<ULevelSequence, string>)((ULevelSequence levelSequenceObject, string _) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
			{
				FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
				val.bRestoreState = true;
				AActor val2 = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, false);
				ShowSequence = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
				ShowSequence.PlaybackSettings = val;
				ShowSequence.SetSequence(levelSequenceObject);
			}
		}), 100, MemoryTag);
	}

	public void UpdateCostInfo()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleId.HasValue)
		{
			return;
		}
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId.Value).Value;
		Dictionary<int, int> dictionary = value.ExchangeConsume();
		Nullable val = null;
		int? num = null;
		using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				val = ItemConfig.Instance.GetConfig(current.Key);
				num = current.Value;
			}
		}
		ItemInfo value2 = val.Value;
		SetTextureByPath(value2.Icon, GetTexture(1));
		LguiUtil.Instance.SetLocalText(GetText(2), "RoleFragment");
		InventoryModel instance = InventoryModel.Instance;
		value2 = val.Value;
		int itemCountByConfigId = instance.GetItemCountByConfigId(value2.Id);
		LguiUtil.Instance.SetLocalText(GetText(3), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { itemCountByConfigId, num }));
	}

	public bool IsRoleUnlock()
	{
		return RoleModel.Instance.GetRoleInstanceById(RoleId.Value) != null;
	}

	public bool IsCanRoleActive()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId.Value).Value;
		bool flag = IsRoleUnlock();
		Dictionary<int, int> dictionary = value.ExchangeConsume();
		Nullable val = null;
		int? num = null;
		using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				val = ItemConfig.Instance.GetConfig(current.Key);
				num = current.Value;
			}
		}
		InventoryModel instance = InventoryModel.Instance;
		ItemInfo value2 = val.Value;
		int itemCountByConfigId = instance.GetItemCountByConfigId(value2.Id);
		if (!flag && itemCountByConfigId >= num.Value)
		{
			return true;
		}
		return false;
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		RemoveEventListener();
		ConfirmButton.UnBindRedDot();
		RoleId = null;
		if (ShowSequence != null)
		{
			ALevelSequenceActor tmp = ShowSequence;
			TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("RoleHandBookItem.OnBeforeDestroy", (AActor)(object)tmp, (TClearFunction)null);
			}), (Stat)null, (string)null);
			ShowSequence = null;
		}
	}

	protected void OnClickItem()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId.Value).Value;
		Dictionary<int, int> dictionary = value.ExchangeConsume();
		int? num = null;
		using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				num = current;
			}
		}
		ItemController.Instance.OpenItemTipsByItemId(num.Value);
	}
}
