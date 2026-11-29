using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

internal class RoleTeachingRolePanel : UiPanelBase
{
	private enum EComponent
	{
		ElementIcon,
		RoleName,
		StarLayout,
		StarItem,
		RoleTagLayout,
		RoleTagItem,
		DungeonScroll,
		DungeonItem,
		RoleList,
		RoleSelectButton,
		RoleSelectNewTag,
		RoleSpine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTeachingRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTeachingRolePanel roleTeachingRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01bb;
					}
					roleTeachingRolePanel.RoleSpineItem = ((AUIBaseActor)((UActorComponent)roleTeachingRolePanel.GetSpine(11)).GetOwner()).GetUIItem();
					roleTeachingRolePanel.RoleSpineItem.SetUIActive(false);
					roleTeachingRolePanel.ElementItem = new CommonElementItem();
					val2 = roleTeachingRolePanel.ElementItem.CreateThenShowByActorAsync(((UActorComponent)roleTeachingRolePanel.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUIHorizontalLayout? horizontalLayout = roleTeachingRolePanel.GetHorizontalLayout(2);
				Func<CSharpScript.Game.Module.RoleUi.StarItem> gridProxyCreateFunction = () => new CSharpScript.Game.Module.RoleUi.StarItem();
				AActor owner = ((UActorComponent)roleTeachingRolePanel.GetItem(3)).GetOwner();
				roleTeachingRolePanel.StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				UUIMultiTemplateLayout? multiTemplateLayout = roleTeachingRolePanel.GetMultiTemplateLayout(4);
				Func<RoleTagMediumIconItem> gridProxyCreateFunction2 = () => new RoleTagMediumIconItem();
				AActor owner2 = ((UActorComponent)roleTeachingRolePanel.GetItem(5)).GetOwner();
				roleTeachingRolePanel.RoleTagLayout = new GenericLayout<RoleTagMediumIconItem, int>((UUILayoutBase)(object)multiTemplateLayout, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
				roleTeachingRolePanel.RoleListPanel = new RoleTeachingRoleListPanel();
				val2 = roleTeachingRolePanel.RoleListPanel.CreateThenShowByActorAsync(((UActorComponent)roleTeachingRolePanel.GetItem(8)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_01bb;
				IL_01bb:
				val.GetResult();
				roleTeachingRolePanel.RoleList = new GenericScrollViewNew<RoleTeachingRoleItem, RoleTeachingData>(roleTeachingRolePanel.RoleListPanel.GetScrollView(), roleTeachingRolePanel.CreateRoleItem);
				UUILoopScrollViewComponent? loopScrollViewComponent = roleTeachingRolePanel.GetLoopScrollViewComponent(6);
				AActor owner3 = ((UActorComponent)roleTeachingRolePanel.GetItem(7)).GetOwner();
				roleTeachingRolePanel.DungeonList = new LoopScrollView<RoleTeachingDungeonItem, RoleTeachingDungeonItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null), () => new RoleTeachingDungeonItem(), isAsync: true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshSpine_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTeachingRolePanel _003C_003E4__this;

		public RoleTeachingData data;

		private int _003CrefreshVersion_003E5__2;

		private float[] _003Cparam_003E5__3;

		private USpineSkeletonAnimationComponent _003CroleSpine_003E5__4;

		private UUIItem _003CroleItem_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTeachingRolePanel roleTeachingRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CrefreshVersion_003E5__2 = ++roleTeachingRolePanel.SpineRefreshVersion;
					int roleSkinId = data.RoleData.GetRoleSkinId();
					Nullable val = ((roleSkinId != 0) ? SkinConfig.Instance.GetRoleSkinConfig(roleSkinId) : ((Nullable)null));
					string formationSpineAtlas;
					RoleSkin value;
					if (!val.HasValue)
					{
						formationSpineAtlas = data.RoleInfo.FormationSpineAtlas;
					}
					else
					{
						value = val.Value;
						formationSpineAtlas = value.FormationSpineAtlas;
					}
					string atlasPath = formationSpineAtlas;
					string formationSpineSkeletonData;
					if (!val.HasValue)
					{
						formationSpineSkeletonData = data.RoleInfo.FormationSpineSkeletonData;
					}
					else
					{
						value = val.Value;
						formationSpineSkeletonData = value.FormationSpineSkeletonData;
					}
					string skeletonPath = formationSpineSkeletonData;
					float[] array;
					if (!val.HasValue)
					{
						array = new float[3] { 0f, 0f, 1f };
					}
					else
					{
						value = val.Value;
						array = value.SpineParam();
					}
					_003Cparam_003E5__3 = array;
					_003CroleSpine_003E5__4 = roleTeachingRolePanel.GetSpine(11);
					_003CroleItem_003E5__5 = roleTeachingRolePanel.RoleSpineItem;
					_003CroleItem_003E5__5.SetAlpha(0f);
					_003CroleItem_003E5__5.SetUIActive(true);
					UniTask val2 = roleTeachingRolePanel.SetSpineAssetByPath(atlasPath, skeletonPath, _003CroleSpine_003E5__4);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSpine_003Ed__21>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (!roleTeachingRolePanel.IsDestroyOrDestroying && !roleTeachingRolePanel.WaitToDestroy && _003CrefreshVersion_003E5__2 == roleTeachingRolePanel.SpineRefreshVersion)
				{
					_003CroleSpine_003E5__4.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
					_003CroleItem_003E5__5.SetAnchorOffsetX(_003Cparam_003E5__3[0]);
					_003CroleItem_003E5__5.SetAnchorOffsetY(_003Cparam_003E5__3[1]);
					_003CroleItem_003E5__5.SetUIItemScale(new FVector(_003Cparam_003E5__3[2], _003Cparam_003E5__3[2], _003Cparam_003E5__3[2]));
					_003CroleItem_003E5__5.SetAlpha(1f);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__3 = null;
				_003CroleSpine_003E5__4 = null;
				_003CroleItem_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__3 = null;
			_003CroleSpine_003E5__4 = null;
			_003CroleItem_003E5__5 = null;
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

	private GenericScrollViewNew<RoleTeachingRoleItem, RoleTeachingData>? RoleList;

	private LoopScrollView<RoleTeachingDungeonItem, RoleTeachingDungeonItemData>? DungeonList;

	private RoleTeachingRoleListPanel? RoleListPanel;

	private CommonElementItem? ElementItem;

	private GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>? StarLayout;

	private GenericLayout<RoleTagMediumIconItem, int>? RoleTagLayout;

	private UUIItem? RoleSpineItem;

	private List<RoleTeachingData> RoleDataList = new List<RoleTeachingData>();

	private int SelectedRoleId;

	private int SpineRefreshVersion;

	private bool PlayDungeonListAnimation;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OpenRoleSelect));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(int? roleId = null)
	{
		PlayDungeonListAnimation = true;
		RoleDataList = AdventureGuideModel.Instance.GetRoleTeachingDataList();
		((UUISelectableComponent)GetButton(9)).SetSelfInteractive(RoleDataList.Count > 0);
		GetItem(10).SetUIActive(false);
		RoleList.RefreshByData(RoleDataList, () =>
		{
			if (!IsDestroyOrDestroying && !WaitToDestroy && RoleList != null)
			{
				if (roleId.HasValue)
				{
					if (RoleDataList.Exists((RoleTeachingData data) => data.RoleInfo.Id == roleId.Value))
					{
						ConfirmRoleSelection(roleId.Value);
						return;
					}
					GenericPromptController.Instance.ShowPromptByCode("NoJumpTo");
				}
				if (RoleDataList.Count > 0)
				{
					int num = RoleDataList.FindIndex((RoleTeachingData data) => data.RoleInfo.Id == SelectedRoleId);
					ConfirmRoleSelection(RoleDataList[(num >= 0) ? num : 0].RoleInfo.Id);
				}
				else
				{
					SelectedRoleId = 0;
					GetText(1).SetText(string.Empty, true);
					ElementItem.SetActive(visibility: false);
					StarLayout.RefreshByData(Array.Empty<IStarItemData>());
					RoleTagLayout.RefreshByData(Array.Empty<int>());
					SpineRefreshVersion++;
					RoleSpineItem.SetUIActive(false);
					DungeonList.RefreshByData(Array.Empty<RoleTeachingDungeonItemData>());
				}
			}
		});
	}

	protected override void OnBeforeDestroy()
	{
		SpineRefreshVersion++;
		RoleSpineItem = null;
		ElementItem?.Destroy();
		ElementItem = null;
		StarLayout?.ClearChildren();
		StarLayout = null;
		RoleTagLayout?.ClearChildren();
		RoleTagLayout = null;
		DungeonList?.ClearGridProxies();
		DungeonList = null;
		RoleList?.GetGenericLayout()?.ClearChildren();
		RoleList = null;
		RoleListPanel = null;
		RoleDataList.Clear();
	}

	private void OpenRoleSelect()
	{
		if (RoleDataList.Count != 0)
		{
			UiManager.Instance.OpenView(EUiViewName.RoleTeachingRoleSelectView, new RoleTeachingRoleSelectViewData
			{
				SelectedRoleId = SelectedRoleId,
				RoleDataList = RoleDataList,
				OnConfirm = ConfirmRoleSelection
			});
		}
	}

	private void ConfirmRoleSelection(int roleId)
	{
		if (IsDestroyOrDestroying || WaitToDestroy || RoleList == null)
		{
			return;
		}
		int num = RoleDataList.FindIndex((RoleTeachingData data) => data.RoleInfo.Id == roleId);
		if (num >= 0)
		{
			RoleList.SelectGridProxy(num, fireEvent: true);
			UUIItem itemByIndex = RoleList.GetItemByIndex(num);
			if (itemByIndex != null)
			{
				RoleListPanel.GetScrollView().ScrollToTopLater(itemByIndex, false);
			}
		}
	}

	private RoleTeachingRoleItem CreateRoleItem()
	{
		return new RoleTeachingRoleItem
		{
			OnSelectedRole = SelectRole
		};
	}

	private void SelectRole(int index)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (index >= 0 && index < RoleDataList.Count)
		{
			RoleTeachingData roleTeachingData = RoleDataList[index];
			SelectedRoleId = roleTeachingData.RoleInfo.Id;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), roleTeachingData.RoleInfo.Name);
			ElementItem.Refresh(roleTeachingData.RoleInfo.ElementId, isSelected: false, 0);
			ElementItem.SetActive(visibility: true);
			RefreshStars(roleTeachingData.RoleInfo.QualityId);
			RoleTagLayout.RefreshByData(RoleModel.Instance.GetRoleTagByRoleInfo(roleTeachingData.RoleInfo));
			UniTaskExtensions.Forget(RefreshSpine(roleTeachingData));
			List<SoundAreaDetectionRecord> roleTeachingDungeonRecords = AdventureGuideModel.Instance.GetRoleTeachingDungeonRecords(in roleTeachingData.Config);
			bool playDungeonListAnimation = PlayDungeonListAnimation;
			PlayDungeonListAnimation = false;
			DungeonList.RefreshByData(CreateDungeonItemData(roleTeachingDungeonRecords, SelectedRoleId), keepContentPosition: false, null, playDungeonListAnimation);
		}
	}

	private void RefreshStars(int qualityId)
	{
		List<IStarItemData> list = new List<IStarItemData>(qualityId);
		for (int i = 0; i < qualityId; i++)
		{
			list.Add(new StarItemData
			{
				StarOnActive = true
			});
		}
		StarLayout.RefreshByData(list);
	}

	[AsyncStateMachine(typeof(_003CRefreshSpine_003Ed__21))]
	private UniTask RefreshSpine(RoleTeachingData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSpine_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSpine_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static List<RoleTeachingDungeonItemData> CreateDungeonItemData(IReadOnlyList<SoundAreaDetectionRecord> records, int roleId)
	{
		List<RoleTeachingDungeonItemData> list = new List<RoleTeachingDungeonItemData>(records.Count);
		for (int i = 0; i < records.Count; i++)
		{
			list.Add(new RoleTeachingDungeonItemData
			{
				DetectRecordData = records[i],
				RoleId = roleId
			});
		}
		return list;
	}
}
