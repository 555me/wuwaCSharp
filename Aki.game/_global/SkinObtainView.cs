using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SkinObtainView : UiViewBase
{
	private enum EComponent
	{
		BackBtn,
		TextureSpine,
		TitleText,
		TitleSubText,
		HorizontalLayout,
		RewardItem,
		ConfirmBtn,
		ShareBtn,
		FrameTexture1,
		FrameTexture2,
		TextureImage,
		RewardParentItem,
		TextObtainTip
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRoleSpine_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkinData data;

		public SkinObtainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkinObtainView skinObtainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (data != null)
				{
					string smallSpineAtlas = data.GetSmallSpineAtlas();
					string spineSkeletonData = data.GetSpineSkeletonData();
					UniTask val2 = skinObtainView.SetSpineAssetByPath(smallSpineAtlas, spineSkeletonData, skinObtainView.GetSpine(1));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSpine_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0097;
				}
				goto end_IL_000e;
				IL_0097:
				val.GetResult();
				skinObtainView.GetSpine(1).SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private RoleSkinData? ObtainSkinData;

	private TItem[]? ExtraRewardData;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	public SkinObtainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBackBtn));
		num++;
		span2[num] = (6, new Action(OnClickConfirmBtn));
		num++;
		span2[num] = (7, new Action(OnClickShareBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(4), InitGridItem);
		SkinObtainViewData skinObtainViewData = (SkinObtainViewData)OpenParam;
		int configId = skinObtainViewData.ObtainSkinData[0].ConfigId;
		ObtainSkinData = RoleSkinModel.Instance.GetRoleSkinData(configId);
		RewardItemData[] otherRewardData = skinObtainViewData.OtherRewardData;
		if (otherRewardData == null)
		{
			return;
		}
		List<TItem> list = new List<TItem>();
		RewardItemData[] array = otherRewardData;
		foreach (RewardItemData rewardItemData in array)
		{
			InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(rewardItemData.ConfigId);
			if (itemDataTypeByConfigId != InventoryDefine.EItemDataType.WeaponSkinItem)
			{
				InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(rewardItemData.ConfigId, 0);
				int count = 0;
				if (itemDataTypeByConfigId == InventoryDefine.EItemDataType.VirtualItem)
				{
					count = rewardItemData.Count;
				}
				TItem item = new TItem(itemData, count);
				list.Add(item);
			}
		}
		ExtraRewardData = list.ToArray();
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickConfirmBtn()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int roleId = ObtainSkinData.GetRoleId();
		bool flag = ObtainSkinData.GetIfHaveRole();
		if (RoleModel.Instance.IsMainRole(roleId))
		{
			roleId = RoleModel.Instance.GetCurSelectMainRoleId().Value;
			flag = true;
		}
		if (!flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ObtainNoRole);
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
			return;
		}
		BlackScreenController.Instance.AddBlackScreenAsync("Start", "OpenRoleSkinView");
		CloseMe((bool _) =>
		{
			SkinController.Instance.SkipToSkinView(roleId, EUiTabViewName.RoleSkinTabView, needLoadRole: true, ObtainSkinData.GetItemId(), (bool flag2, int num) =>
			{
				BlackScreenController.Instance.RemoveBlackScreen("Close", "OpenRoleSkinView");
			});
		});
	}

	private void OnClickShareBtn()
	{
		RoleSkinData obtainSkinData = ObtainSkinData;
		PhotoSaveViewParam param = new PhotoSaveViewParam
		{
			ScreenShot = false,
			IsHiddenBattleView = false,
			HandBookPhotoData = null,
			RoleSkinData = obtainSkinData,
			ShareId = 16
		};
		UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
	}

	protected override void OnBeforeShow()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(12), "ObtainRoleSkin");
		RefreshView();
	}

	protected override void OnBeforeHide()
	{
	}

	private void RefreshView()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		RefreshName(ObtainSkinData);
		RefreshSubName(ObtainSkinData);
		RefreshLayout(ObtainSkinData);
		RefreshRoleSpine(ObtainSkinData);
		RefreshFrameTextureColor(ObtainSkinData);
		RefreshFrameTextureColor2(ObtainSkinData);
	}

	private void RefreshName(RoleSkinData? data)
	{
		if (data == null)
		{
			GetText(2).SetText("", true);
			return;
		}
		string titleName = data.GetTitleName();
		LguiUtil.Instance.SetLocalTextNew(GetText(2), titleName);
	}

	private void RefreshSubName(RoleSkinData? data)
	{
		if (data == null)
		{
			GetText(3).SetText("", true);
			return;
		}
		string subTitle = data.GetSubTitle();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), subTitle);
	}

	private void RefreshLayout(RoleSkinData? data)
	{
		if (ExtraRewardData == null)
		{
			ItemLayout?.SetActive(bActive: false);
			return;
		}
		TItem[] extraRewardData = ExtraRewardData;
		ItemLayout?.SetActive(extraRewardData.Length != 0);
		ItemLayout?.RefreshByData(extraRewardData);
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpine_003Ed__17))]
	private UniTask RefreshRoleSpine(RoleSkinData? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpine_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpine_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshFrameTextureColor(RoleSkinData? data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			((UUIItem)GetTexture(8)).SetUIActive(false);
			return;
		}
		((UUIItem)GetTexture(8)).SetUIActive(true);
		FColor color = FColor.FromHex(data.GetObtainFrameColor1());
		((UUIItem)GetTexture(8)).SetColor(color);
	}

	private void RefreshFrameTextureColor2(RoleSkinData? data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			((UUIItem)GetTexture(9)).SetUIActive(false);
			return;
		}
		((UUIItem)GetTexture(9)).SetUIActive(true);
		FColor color = FColor.FromHex(data.GetObtainFrameColor2());
		((UUIItem)GetTexture(9)).SetColor(color);
	}
}
