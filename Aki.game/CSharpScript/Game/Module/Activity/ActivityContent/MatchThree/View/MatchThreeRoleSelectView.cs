using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeRoleSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeRoleSelectView matchThreeRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					matchThreeRoleSelectView.Params = (matchThreeRoleSelectView.OpenParam as MatchThreeRoleSelectViewParams) ?? new MatchThreeRoleSelectViewParams();
					matchThreeRoleSelectView.ActivityData = ActivityMatchThreeController.Instance.GetMatchThreeData();
					if (matchThreeRoleSelectView.IsSelectMode)
					{
						matchThreeRoleSelectView.ConfirmBtn = new ButtonItem(((ULGUIBehaviour)matchThreeRoleSelectView.GetButton(11)).RootUIComp.Get());
						matchThreeRoleSelectView.ConfirmBtn.SetFunction(matchThreeRoleSelectView.OnClickConfirm);
						matchThreeRoleSelectView.InitRoleLayout();
					}
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = matchThreeRoleSelectView.GetScrollViewWithScrollbar(5);
					Func<MatchThreeSkillItem> gridProxyCreateFunction = () => new MatchThreeSkillItem();
					AActor owner = ((UActorComponent)matchThreeRoleSelectView.GetItem(7)).GetOwner();
					matchThreeRoleSelectView.SkillScroll = new GenericScrollViewNew<MatchThreeSkillItem, MatchThreeSkill>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					matchThreeRoleSelectView.BuildRoleDataList();
					matchThreeRoleSelectView.RefreshModeUi();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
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
	private struct _003CRefreshRoleSpine_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeRoleSelectView _003C_003E4__this;

		public MatchThreeRole roleConfig;

		private USpineSkeletonAnimationComponent _003Cspine_003E5__2;

		private int _003Cserial_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeRoleSelectView matchThreeRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				_003Cspine_003E5__2 = matchThreeRoleSelectView.GetSpine(0);
				if (_003Cspine_003E5__2 != null && !string.IsNullOrEmpty(roleConfig.SpineAtlasPath) && !string.IsNullOrEmpty(roleConfig.SpineSkeletonDataPath))
				{
					_003Cserial_003E5__3 = ++matchThreeRoleSelectView.SpineLoadSerial;
					UniTask val2 = matchThreeRoleSelectView.SetSpineAssetByPath(roleConfig.SpineAtlasPath, roleConfig.SpineSkeletonDataPath, _003Cspine_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSpine_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				goto end_IL_000e;
				IL_00dd:
				val.GetResult();
				if (_003Cserial_003E5__3 == matchThreeRoleSelectView.SpineLoadSerial && ((UnrealObject)_003Cspine_003E5__2).IsValid())
				{
					matchThreeRoleSelectView.PlayRoleSpineAnim(_003Cspine_003E5__2);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cspine_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cspine_003E5__2 = null;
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

	private MatchThreeRoleSelectViewParams? Params;

	private ActivityMatchThreeData? ActivityData;

	private GenericLayout<MatchThreeRoleToggleItem, MatchThreeRoleToggleData>? RoleLayout;

	private GenericScrollViewNew<MatchThreeSkillItem, MatchThreeSkill>? SkillScroll;

	private ButtonItem? ConfirmBtn;

	private readonly List<MatchThreeRoleToggleData> RoleDataList = new List<MatchThreeRoleToggleData>();

	private readonly List<MatchThreeSkill> SkillDataList = new List<MatchThreeSkill>();

	private int CurrentIndex = -1;

	private bool SkipCloseCallback;

	private int SpineLoadSerial;

	private EMatchThreeRolePopupMode Mode => Params?.Mode ?? EMatchThreeRolePopupMode.Select;

	private bool IsSelectMode => Mode == EMatchThreeRolePopupMode.Select;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickPre));
		num++;
		span2[num] = (10, new Action(OnClickNext));
		num++;
		span2[num] = (14, new Action(OnClickCloseMask));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (RoleDataList.Count == 0)
		{
			return;
		}
		CurrentIndex = -1;
		int initialIndex = FindInitialIndex();
		if (IsSelectMode)
		{
			RoleLayout?.RefreshByData(RoleDataList, () =>
			{
				SelectRole(initialIndex, playSwitchAnim: false);
			});
		}
		else
		{
			SelectRole(initialIndex, playSwitchAnim: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		USpineSkeletonAnimationComponent? spine = GetSpine(0);
		if (spine != null)
		{
			((FMulticastScriptDelegate)spine.AnimationComplete).Clear();
		}
		if (!SkipCloseCallback)
		{
			Params?.OnClosed?.Invoke();
		}
	}

	protected override void OnAfterDestroy()
	{
		if (Mode == EMatchThreeRolePopupMode.Unlock)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MatchThreeRoleUnlockViewClosed");
		}
	}

	private void InitRoleLayout()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? val = GetItem(3) ?? GetItem(2);
		AActor val2 = ((val != null) ? ((UActorComponent)val).GetOwner() : null);
		if (val2 == null)
		{
			return;
		}
		UActorComponent componentByClass = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIHorizontalLayout.StaticClass()));
		object obj = ((componentByClass is UUILayoutBase) ? componentByClass : null);
		if (obj == null)
		{
			UActorComponent componentByClass2 = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass()));
			obj = ((componentByClass2 is UUILayoutBase) ? componentByClass2 : null);
			if (obj == null)
			{
				UActorComponent componentByClass3 = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIGridLayout.StaticClass()));
				obj = ((componentByClass3 is UUILayoutBase) ? componentByClass3 : null);
			}
		}
		UUILayoutBase val3 = (UUILayoutBase)obj;
		if (val3 != null)
		{
			Func<MatchThreeRoleToggleItem> gridProxyCreateFunction = InitRoleToggle;
			AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
			RoleLayout = new GenericLayout<MatchThreeRoleToggleItem, MatchThreeRoleToggleData>(val3, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		}
	}

	private void RefreshModeUi()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		bool isSelectMode = IsSelectMode;
		bool uIActive = Mode == EMatchThreeRolePopupMode.Unlock;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isSelectMode);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isSelectMode);
			}
		}
		UUIButtonComponent? button2 = GetButton(10);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(isSelectMode);
			}
		}
		UUIButtonComponent? button3 = GetButton(11);
		if (button3 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button3).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(isSelectMode);
			}
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		UUIText? text = GetText(13);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIButtonComponent? button4 = GetButton(14);
		if (button4 != null)
		{
			UUIItem val4 = ((ULGUIBehaviour)button4).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(true);
			}
		}
	}

	private MatchThreeRoleToggleItem InitRoleToggle()
	{
		MatchThreeRoleToggleItem matchThreeRoleToggleItem = new MatchThreeRoleToggleItem();
		matchThreeRoleToggleItem.SetClickCallback((int _, int index) =>
		{
			SelectRole(index, playSwitchAnim: true);
		});
		return matchThreeRoleToggleItem;
	}

	private void BuildRoleDataList()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		RoleDataList.Clear();
		if (ActivityData == null)
		{
			return;
		}
		if (!IsSelectMode)
		{
			AddRoleData(Params?.FocusRoleId ?? 0);
			return;
		}
		foreach (MatchThreeRole allRoleConfig in ActivityMatchThreeConfig.Instance.GetAllRoleConfigs())
		{
			RoleDataList.Add(CreateRoleToggleData(allRoleConfig));
		}
	}

	private void AddRoleData(int roleId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = ActivityMatchThreeConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			RoleDataList.Add(CreateRoleToggleData(roleConfig.Value));
		}
	}

	private MatchThreeRoleToggleData CreateRoleToggleData(MatchThreeRole role)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return new MatchThreeRoleToggleData
		{
			RoleId = role.Id,
			IsUnlocked = ActivityData.IsRoleUnlocked(role),
			PreLevel = role.PreLevel,
			ShowRedDot = ActivityData.HasNewRoleRedDot(role.Id)
		};
	}

	private int FindInitialIndex()
	{
		if (RoleDataList.Count == 0)
		{
			return 0;
		}
		int num = (IsSelectMode ? (Params?.ViewModel?.SelectedRoleId).GetValueOrDefault() : (Params?.FocusRoleId ?? 0));
		if (num <= 0)
		{
			return 0;
		}
		for (int i = 0; i < RoleDataList.Count; i++)
		{
			if (RoleDataList[i].RoleId == num)
			{
				return i;
			}
		}
		return 0;
	}

	private void SelectRole(int index, bool playSwitchAnim)
	{
		if (index < 0 || index >= RoleDataList.Count)
		{
			return;
		}
		if (index == CurrentIndex)
		{
			TryClearRoleRedDot(RoleDataList[index]);
			return;
		}
		CurrentIndex = index;
		if (playSwitchAnim)
		{
			PlayOrReplaySequence("Swtich");
		}
		if (IsSelectMode)
		{
			RoleLayout?.SelectGridProxy(index);
		}
		TryClearRoleRedDot(RoleDataList[index]);
		RefreshCurrentRole();
	}

	private void TryClearRoleRedDot(MatchThreeRoleToggleData roleData)
	{
		if (ActivityData != null && roleData.ShowRedDot && roleData.IsUnlocked)
		{
			ActivityData.MarkNewRoleRedDotClicked(roleData.RoleId);
			roleData.ShowRedDot = false;
			if (IsSelectMode)
			{
				RoleLayout?.GetLayoutItemByIndex(CurrentIndex)?.Refresh(roleData, isSelected: true, CurrentIndex);
			}
		}
	}

	private void RefreshCurrentRole()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData == null || CurrentIndex < 0 || CurrentIndex >= RoleDataList.Count)
		{
			return;
		}
		MatchThreeRoleToggleData matchThreeRoleToggleData = RoleDataList[CurrentIndex];
		Nullable roleConfig = ActivityMatchThreeConfig.Instance.GetRoleConfig(matchThreeRoleToggleData.RoleId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		matchThreeRoleToggleData.IsUnlocked = ActivityData.IsRoleUnlocked(roleConfig.Value);
		RefreshRoleName(roleConfig.Value);
		UniTaskExtensions.Forget(RefreshRoleSpine(roleConfig.Value));
		bool flag = !IsSelectMode || matchThreeRoleToggleData.IsUnlocked;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(IsSelectMode && !matchThreeRoleToggleData.IsUnlocked);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		if (flag)
		{
			RefreshSkillList(roleConfig.Value);
		}
		if (IsSelectMode)
		{
			RefreshArrowVisible();
			RefreshConfirmButton(matchThreeRoleToggleData);
		}
	}

	private void RefreshRoleName(MatchThreeRole roleConfig)
	{
		UUIText text = GetText(1);
		if (text != null)
		{
			if (string.IsNullOrEmpty(roleConfig.Name))
			{
				text.SetText(string.Empty, true);
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, roleConfig.Name);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpine_003Ed__31))]
	private UniTask RefreshRoleSpine(MatchThreeRole roleConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpine_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleConfig = roleConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpine_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayRoleSpineAnim(USpineSkeletonAnimationComponent spine)
	{
		((FMulticastScriptDelegate)spine.AnimationComplete).Clear();
		spine.SetTimeScale(1f);
		spine.SetAnimation(0, (Mode == EMatchThreeRolePopupMode.Unlock) ? "pose" : "idle", true);
	}

	private void RefreshSkillList(MatchThreeRole role)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		SkillDataList.Clear();
		for (int i = 0; i < role.SkillsLength; i++)
		{
			Nullable skillConfig = ActivityMatchThreeConfig.Instance.GetSkillConfig(role.Skills(i));
			if (skillConfig.HasValue)
			{
				SkillDataList.Add(skillConfig.Value);
			}
		}
		SkillScroll?.RefreshByData(SkillDataList);
	}

	private void RefreshArrowVisible()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(CurrentIndex > 0);
			}
		}
		UUIButtonComponent? button2 = GetButton(10);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(CurrentIndex < RoleDataList.Count - 1);
			}
		}
	}

	private void RefreshConfirmButton(MatchThreeRoleToggleData roleData)
	{
		if (ConfirmBtn != null)
		{
			ConfirmBtn.SetEnableClick(roleData.IsUnlocked);
			ConfirmBtn.SetLocalTextNew(roleData.IsUnlocked ? "RolePanel_Confirm" : "RolePanel_Locked");
		}
	}

	private void OnClickPre()
	{
		SelectRole(CurrentIndex - 1, playSwitchAnim: true);
	}

	private void OnClickNext()
	{
		SelectRole(CurrentIndex + 1, playSwitchAnim: true);
	}

	private void OnClickCloseMask()
	{
		CloseMe();
	}

	private void OnClickConfirm(int _)
	{
		if (IsSelectMode && ActivityData != null && Params?.ViewModel != null && CurrentIndex >= 0 && CurrentIndex < RoleDataList.Count)
		{
			MatchThreeRoleToggleData matchThreeRoleToggleData = RoleDataList[CurrentIndex];
			if (matchThreeRoleToggleData.IsUnlocked)
			{
				Params.ViewModel.SelectedRoleId = matchThreeRoleToggleData.RoleId;
				ActivityData.SaveSelectedRoleId(Params.ViewModel.ChapterData.Chapter, matchThreeRoleToggleData.RoleId);
				Params.OnRoleSelected?.Invoke();
				SkipCloseCallback = true;
				CloseMe();
			}
		}
	}
}
