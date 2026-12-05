using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class TowerApplyFloorDataView : UiViewBase
{
	private enum EChildType
	{
		TitleText,
		DescriptionText,
		OldRoleItem,
		OldStarRootItem,
		NewRoleItem,
		NewStarRootItem,
		CancelButton,
		ConfirmButton,
		StarItem,
		RoleItem
	}

	public TowerApplyFloorDataView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickCancelButton));
		num++;
		span2[num] = (7, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitView();
	}

	private void InitView()
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		TowerFloorInfo currentNotConfirmedFloor = TowerModel.Instance.CurrentNotConfirmedFloor;
		if (currentNotConfirmedFloor == null)
		{
			Log.Instance.Error((ELogModule)171, (ELogAuthor)5, "打开爬塔成绩确认框时失败，未能获取到新挑战数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(currentNotConfirmedFloor.TowerId);
		UUIItem item = GetItem(8);
		UUIItem item2 = GetItem(5);
		for (int i = 0; i < currentNotConfirmedFloor.Star; i++)
		{
			LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2);
		}
		UUIItem item3 = GetItem(3);
		for (int j = 0; j < floorData.Star; j++)
		{
			LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item3);
		}
		item.SetUIActive(false);
		UUIItem item4 = GetItem(9);
		UUIItem item5 = GetItem(4);
		List<int> list = new List<int>();
		foreach (TowerRolePb item7 in currentNotConfirmedFloor.Formation)
		{
			list.Add(item7.RoleId);
		}
		foreach (int role in list)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(item4, (USceneComponent?)(object)item5);
			TowerRoleComplexItem newRole = new TowerRoleComplexItem();
			UniTaskExtensions.ContinueWith(newRole.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()), (Action)(() =>
			{
				newRole.RefreshRoleId(role);
			}));
		}
		UUIItem item6 = GetItem(2);
		List<int> list2 = new List<int>();
		foreach (TowerRolePb item8 in floorData.Formation)
		{
			list2.Add(item8.RoleId);
		}
		foreach (int role2 in list2)
		{
			UUIItem val2 = LguiUtil.Instance.CopyItem(item4, (USceneComponent?)(object)item6);
			TowerRoleComplexItem newRole2 = new TowerRoleComplexItem();
			UniTaskExtensions.ContinueWith(newRole2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()), (Action)(() =>
			{
				newRole2.RefreshRoleId(role2);
			}));
		}
		item4.SetUIActive(false);
		string textStringId = "";
		if (currentNotConfirmedFloor.Difficulties == 1)
		{
			textStringId = "Text_LowRiskAreaFloor_Text";
		}
		else if (currentNotConfirmedFloor.Difficulties == 2)
		{
			textStringId = "Text_HighRiskAreaFloor_Text";
		}
		else if (currentNotConfirmedFloor.Difficulties == 3)
		{
			textStringId = "Text_VariationAreaFloor_Text";
		}
		else if (currentNotConfirmedFloor.Difficulties == 4)
		{
			textStringId = "Text_OverLockAreaFloor_Text";
		}
		string towerAreaName = TowerClimbConfig.Instance.GetTowerAreaName(currentNotConfirmedFloor.TowerId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { towerAreaName, currentNotConfirmedFloor.FloorNumber }));
	}

	protected override void OnBeforeDestroy()
	{
		TowerModel.Instance.ClearNotConfirmedData();
	}

	private void OnClickCancelButton()
	{
		CloseMe();
	}

	private void OnClickConfirmButton()
	{
		TowerController.Instance.TowerApplyFloorDataRequest(apply: true);
		CloseMe();
	}
}
