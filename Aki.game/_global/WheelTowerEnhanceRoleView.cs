using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerEnhanceRoleView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerEnhanceRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerEnhanceRoleView wheelTowerEnhanceRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerEnhanceRoleView.CaptionItem = new PopupCaptionItem(wheelTowerEnhanceRoleView.GetItem(0));
					wheelTowerEnhanceRoleView.CaptionItem.SetCloseCallBack(wheelTowerEnhanceRoleView.OnCloseBtnClick);
					UUILoopScrollViewComponent? loopScrollViewComponent = wheelTowerEnhanceRoleView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)wheelTowerEnhanceRoleView.GetItem(2)).GetOwner();
					wheelTowerEnhanceRoleView.RoleLoopScrollView = new LoopScrollView<WheelTowerEnhanceRoleGridItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), wheelTowerEnhanceRoleView.CreateRoleItem);
					wheelTowerEnhanceRoleView.RoleIdList = WheelTowerModel.Instance.GetEnhanceRoleIdList();
					wheelTowerEnhanceRoleView.TagLayout = new GenericLayout<RoleTagMediumIconItem, int>((UUILayoutBase)(object)wheelTowerEnhanceRoleView.GetMultiTemplateLayout(5), () => new RoleTagMediumIconItem());
					wheelTowerEnhanceRoleView.SkillLayout = new GenericLayout<WheelTowerRoleEnhanceSkillItem, WheelTowerRoleEnhanceSkillData>((UUILayoutBase)(object)wheelTowerEnhanceRoleView.GetVerticalLayout(6), () => new WheelTowerRoleEnhanceSkillItem());
					UniTask val = wheelTowerEnhanceRoleView.RoleLoopScrollView.RefreshByDataAsync(wheelTowerEnhanceRoleView.RoleIdList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (wheelTowerEnhanceRoleView.RoleIdList.Count > 0)
				{
					wheelTowerEnhanceRoleView.OnRoleItemClick(wheelTowerEnhanceRoleView.RoleIdList[0]);
				}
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

	private const string TEXT_SPECIAL_UP_ROLE_TIPS = "NewTower_Addenergy";

	private int SelectedRoleId;

	private List<int> RoleIdList = new List<int>();

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<WheelTowerEnhanceRoleGridItem, int>? RoleLoopScrollView;

	private GenericLayout<RoleTagMediumIconItem, int>? TagLayout;

	private GenericLayout<WheelTowerRoleEnhanceSkillItem, WheelTowerRoleEnhanceSkillData>? SkillLayout;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRightPanel()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(SelectedRoleId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleInfo value = roleConfig.Value;
		SetTextureShowUntilLoaded(value.FormationRoleCard, GetTexture(3));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		value = roleConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(roleConfig.Value);
		bool flag = roleTagByRoleInfo != null && roleTagByRoleInfo.Length != 0;
		GenericLayout<RoleTagMediumIconItem, int>? tagLayout = TagLayout;
		if (tagLayout != null)
		{
			UUIItem? rootUiItem = tagLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(flag);
			}
		}
		if (flag && roleTagByRoleInfo != null)
		{
			TagLayout?.RefreshByData(new _003C_003Ez__ReadOnlyArray<int>(roleTagByRoleInfo.ToArray()));
		}
		List<WheelTowerRoleEnhanceSkillData> enhanceSkillInfoList = WheelTowerModel.Instance.GetEnhanceSkillInfoList(SelectedRoleId);
		SkillLayout?.RefreshByData(enhanceSkillInfoList);
		int specialUpRoleAddEnergy = WheelTowerModel.Instance.GetSpecialUpRoleAddEnergy(SelectedRoleId);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(specialUpRoleAddEnergy > 0);
		}
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			text2.SetText($"+{specialUpRoleAddEnergy}", true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "NewTower_Addenergy", new _003C_003Ez__ReadOnlySingleElementList<object>(specialUpRoleAddEnergy));
	}

	private void OnRoleItemClick(int roleId)
	{
		SelectedRoleId = roleId;
		int gridIndex = RoleIdList.FindIndex((int id) => id == roleId);
		RoleLoopScrollView?.SelectGridProxy(gridIndex);
		PlayOrReplaySequence("Switch");
		RefreshRightPanel();
	}

	private WheelTowerEnhanceRoleGridItem CreateRoleItem()
	{
		WheelTowerEnhanceRoleGridItem wheelTowerEnhanceRoleGridItem = new WheelTowerEnhanceRoleGridItem();
		wheelTowerEnhanceRoleGridItem.SetToggleClickCallback(OnRoleItemClick);
		return wheelTowerEnhanceRoleGridItem;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
