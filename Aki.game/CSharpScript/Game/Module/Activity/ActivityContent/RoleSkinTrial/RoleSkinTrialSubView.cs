using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinTrial;

public class RoleSkinTrialSubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TexInfluence = 0;

		public const int PanelRole = 1;

		public const int TitleItem = 2;

		public const int DescriptionItem = 3;

		public const int RewardListItem = 4;

		public const int FunctionArea = 5;

		public const int PanelDone = 6;

		public const int PanelOngoing = 7;

		public const int BtnReward = 8;

		public const int TexColor1 = 9;

		public const int TexColor2 = 10;

		public const int TexColor3 = 11;

		public const int TexColor4 = 12;

		public const int TexColor5 = 13;

		public const int ShopBtn = 14;

		public const int MainNameText = 15;

		public const int SubNameText = 16;

		public const int SpineTexture = 17;

		public const int HorizontalMaskItem = 18;

		public const int SpineParentItem = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkinTrialSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkinTrialSubView roleSkinTrialSubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				switch (num)
				{
				default:
				{
					UUIItem item = roleSkinTrialSubView.GetItem(2);
					roleSkinTrialSubView.TitleComponent = new ActivityTitleTypeA();
					val2 = roleSkinTrialSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a5;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0121:
					val.GetResult();
					item2 = roleSkinTrialSubView.GetItem(4);
					roleSkinTrialSubView.RewardListComponent = new ActivityRewardList<ActivitySmallItemGrid, IItemGridData>();
					val2 = roleSkinTrialSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01a5;
					IL_009f:
					val.GetResult();
					item3 = roleSkinTrialSubView.GetItem(3);
					roleSkinTrialSubView.DescriptionComponent = new ActivityDescriptionTypeB();
					val2 = roleSkinTrialSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0121;
					IL_01a5:
					val.GetResult();
					item4 = roleSkinTrialSubView.GetItem(5);
					roleSkinTrialSubView.FunctionalComponent = new ActivityFunctionalTypeA(roleSkinTrialSubView.ActivityBaseData);
					val2 = roleSkinTrialSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				roleSkinTrialSubView.RoleLayout = new GenericLayout<RoleItem, RoleItemData>((UUILayoutBase)(object)roleSkinTrialSubView.GetHorizontalLayout(1), roleSkinTrialSubView.InitRoleItem);
				roleSkinTrialSubView.RewardListComponent.SetTitleByTextId("CollectActivity_reward");
				roleSkinTrialSubView.RewardListComponent.InitGridLayout(roleSkinTrialSubView.InitGridItem);
				roleSkinTrialSubView.FunctionalComponent.FunctionButton.SetFunction(roleSkinTrialSubView.ButtonInstanceEnterClick);
				roleSkinTrialSubView.LevelSequenceSwitchPlayer = new LevelSequencePlayer(roleSkinTrialSubView.RootItem);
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
	private struct _003CRefreshSpine_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkinTrialSubView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkinTrialSubView roleSkinTrialSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int selectIdByIndex = roleSkinTrialSubView.CurrentData.GetSelectIdByIndex(index);
					RoleSkinTrialInfo value = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(selectIdByIndex).Value;
					int previewSkinId = value.PreviewSkinId;
					RoleSkinData? roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(previewSkinId);
					string smallSpineAtlas = roleSkinData.GetSmallSpineAtlas();
					string spineSkeletonData = roleSkinData.GetSpineSkeletonData();
					roleSkinTrialSubView.GetItem(19).SetUIActive(false);
					UniTask val = roleSkinTrialSubView.SetSpineAssetByPath(smallSpineAtlas, spineSkeletonData, roleSkinTrialSubView.GetSpine(17));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSpine_003Ed__28>(ref val2, ref this);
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
				roleSkinTrialSubView.GetSpine(17).SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				roleSkinTrialSubView.GetItem(19).SetUIActive(true);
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

	private int SelectToggleIndex;

	private GenericLayout<RoleItem, RoleItemData> RoleLayout;

	private RoleSkinTrialData CurrentData;

	private LevelSequencePlayer LevelSequenceSwitchPlayer;

	private ActivityTitleTypeA TitleComponent;

	private ActivityDescriptionTypeB DescriptionComponent;

	private ActivityRewardList<ActivitySmallItemGrid, IItemGridData> RewardListComponent;

	private ActivityFunctionalTypeA FunctionalComponent;

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(ButtonRewardClaimedClick));
		num++;
		span2[num] = (14, new Action(OnShopButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnStateChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnStateChange));
	}

	private void OnStateChange(int id)
	{
		if (id == ActivityBaseData.Id)
		{
			RefreshReward(SelectToggleIndex);
		}
	}

	private ActivitySmallItemGrid InitGridItem()
	{
		return new ActivitySmallItemGrid();
	}

	private RoleItem InitRoleItem()
	{
		return new RoleItem
		{
			ToggleCallBack = ToggleCallBack
		};
	}

	private void ToggleCallBack(RoleItemData data)
	{
		SelectToggleIndex = data.Index;
		RefreshViewBySelectToggleIndex(SelectToggleIndex);
		RefreshLayout();
		PlaySwitchSequence();
	}

	protected override void OnRefreshView()
	{
		CurrentData = ActivityBaseData as RoleSkinTrialData;
		SelectToggleIndex = 0;
		RefreshViewBySelectToggleIndex(SelectToggleIndex);
		RefreshTitleComponent();
		PlaySwitchSequence();
		RefreshHorizontalLayout();
		RefreshLayout();
	}

	private void RefreshViewBySelectToggleIndex(int index)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		RefreshReward(index);
		RefreshDescriptionComponent(index);
		RefreshNameText(index);
		RefreshUiConfigPerformance(index);
		RefreshSpine(index);
		RefreshInfluenceTexture(index);
	}

	private void RefreshTitleComponent()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		ActivityTitleTypeA titleComponent = TitleComponent;
		object obj;
		Activity val;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj = val.DescTheme;
		}
		titleComponent.SetSubTitleVisible(!StringUtils.IsEmpty((string)obj));
		object obj2;
		if (!localConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj2 = val.DescTheme;
		}
		if (!StringUtils.IsEmpty((string)obj2))
		{
			ActivityTitleTypeA titleComponent2 = TitleComponent;
			val = localConfig.Value;
			titleComponent2.SetSubTitleByTextId(val.DescTheme);
		}
		RefreshTimeTitle();
	}

	private void RefreshTimeTitle()
	{
		var (flag, timeTextByText, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityBaseData);
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshDescriptionComponent(int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int selectIdByIndex = CurrentData.GetSelectIdByIndex(index);
		RoleSkinTrialInfo value = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(selectIdByIndex).Value;
		string text = value.Introduction;
		if (StringUtils.IsEmpty(text))
		{
			Activity value2 = ActivityBaseData.LocalConfig.Value;
			text = value2.Desc;
		}
		bool flag = !StringUtils.IsEmpty(text);
		DescriptionComponent.SetContentVisible(flag);
		if (flag)
		{
			DescriptionComponent.SetContentByTextId(text);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimeTitle();
	}

	private void RefreshReward(int index)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		int selectIdByIndex = CurrentData.GetSelectIdByIndex(index);
		IItemGridData[] rewardDataById = CurrentData.GetRewardDataById(selectIdByIndex);
		RewardListComponent.SetItemLayoutVisible(rewardDataById != null && rewardDataById.Length != 0);
		ChallengeState rewardStateById = CurrentData.GetRewardStateById(selectIdByIndex);
		if (rewardDataById != null && rewardDataById.Length != 0)
		{
			RewardListComponent.RefreshItemLayout(rewardDataById);
		}
		GetItem(6).SetUIActive((int)rewardStateById == 2);
		GetItem(7).SetUIActive((int)rewardStateById == 0);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive((int)rewardStateById == 1);
	}

	private void RefreshUiConfigPerformance(int index)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		int selectIdByIndex = CurrentData.GetSelectIdByIndex(index);
		Nullable roleSkinTrialUiConfigById = CurrentData.GetRoleSkinTrialUiConfigById(selectIdByIndex);
		UUITexture? texture = GetTexture(9);
		object obj;
		RoleSkinTrialUiConfig valueOrDefault;
		if (!roleSkinTrialUiConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = roleSkinTrialUiConfigById.GetValueOrDefault();
			obj = valueOrDefault.Color1;
		}
		if (obj == null)
		{
			obj = "";
		}
		((UUIItem)texture).SetColor(FColor.FromHex((string)obj));
		UUITexture? texture2 = GetTexture(10);
		object obj2;
		if (!roleSkinTrialUiConfigById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = roleSkinTrialUiConfigById.GetValueOrDefault();
			obj2 = valueOrDefault.Color2;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		((UUIItem)texture2).SetColor(FColor.FromHex((string)obj2));
		UUITexture? texture3 = GetTexture(11);
		object obj3;
		if (!roleSkinTrialUiConfigById.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = roleSkinTrialUiConfigById.GetValueOrDefault();
			obj3 = valueOrDefault.Color3;
		}
		if (obj3 == null)
		{
			obj3 = "";
		}
		((UUIItem)texture3).SetColor(FColor.FromHex((string)obj3));
		UUITexture? texture4 = GetTexture(12);
		object obj4;
		if (!roleSkinTrialUiConfigById.HasValue)
		{
			obj4 = null;
		}
		else
		{
			valueOrDefault = roleSkinTrialUiConfigById.GetValueOrDefault();
			obj4 = valueOrDefault.Color4;
		}
		if (obj4 == null)
		{
			obj4 = "";
		}
		((UUIItem)texture4).SetColor(FColor.FromHex((string)obj4));
		UUITexture? texture5 = GetTexture(13);
		object obj5;
		if (!roleSkinTrialUiConfigById.HasValue)
		{
			obj5 = null;
		}
		else
		{
			valueOrDefault = roleSkinTrialUiConfigById.GetValueOrDefault();
			obj5 = valueOrDefault.Color5;
		}
		if (obj5 == null)
		{
			obj5 = "";
		}
		((UUIItem)texture5).SetColor(FColor.FromHex((string)obj5));
	}

	private void RefreshLayout()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		List<int> roleList = CurrentData.GetRoleList();
		List<RoleItemData> list = new List<RoleItemData>();
		for (int i = 0; i < roleList.Count; i++)
		{
			int num = roleList[i];
			RoleItemData roleItemData = new RoleItemData();
			roleItemData.RoleId = num;
			roleItemData.ActivityId = CurrentData.Id;
			roleItemData.Index = i;
			roleItemData.SelectState = i == SelectToggleIndex;
			roleItemData.FinishState = (int)CurrentData.GetRewardStateById(num) == 2;
			roleItemData.RoleSkinTrialData = CurrentData;
			list.Add(roleItemData);
		}
		RoleLayout.RefreshByData(list);
	}

	private void ButtonInstanceEnterClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (RoleController.Instance.IsInRoleTrial())
			{
				GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			}
			else
			{
				int selectIdByIndex = CurrentData.GetSelectIdByIndex(SelectToggleIndex);
				RoleSkinTrialController.EnterRoleTrialDungeonDirectly(CurrentData.GetInstanceIdById(selectIdByIndex).Value, CurrentData.Id, selectIdByIndex);
			}
		});
	}

	private void RefreshNameText(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int selectIdByIndex = CurrentData.GetSelectIdByIndex(index);
		RoleSkinTrialInfo value = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(selectIdByIndex).Value;
		int previewSkinId = value.PreviewSkinId;
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(previewSkinId);
		LguiUtil.Instance.SetLocalTextNew(GetText(15), roleSkinData.GetTitleName());
		LguiUtil.Instance.SetLocalTextNew(GetText(16), roleSkinData.GetSubTitle());
	}

	[AsyncStateMachine(typeof(_003CRefreshSpine_003Ed__28))]
	private UniTask RefreshSpine(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSpine_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSpine_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlaySwitchSequence()
	{
		if (LevelSequenceSwitchPlayer.GetCurrentSequence() == "Switch")
		{
			LevelSequenceSwitchPlayer.ReplaySequenceByKey("Switch");
		}
		else
		{
			LevelSequenceSwitchPlayer.PlayLevelSequenceByName("Switch");
		}
	}

	private void ButtonRewardClaimedClick()
	{
		int selectIdByIndex = CurrentData.GetSelectIdByIndex(SelectToggleIndex);
		RoleSkinTrialController.RequestRoleSkinTrailInstanceReward(CurrentData.Id, selectIdByIndex);
	}

	private void OnShopButtonClick()
	{
		int selectIdByIndex = CurrentData.GetSelectIdByIndex(SelectToggleIndex);
		SkipTaskManager.RunByConfigId(CurrentData.GetAccessIdById(selectIdByIndex));
	}

	private void RefreshInfluenceTexture(int index)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		int selectIdByIndex = CurrentData.GetSelectIdByIndex(index);
		Nullable roleSkinTrialInfoById = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(selectIdByIndex);
		RoleConfig instance = RoleConfig.Instance;
		RoleSkinTrialInfo value = roleSkinTrialInfoById.Value;
		Nullable roleConfig = instance.GetRoleConfig(value.RoleId);
		if (roleConfig.HasValue)
		{
			RoleInfo value2 = roleConfig.Value;
			int partyId = value2.PartyId;
			Nullable influenceConfig = InfluenceConfig.Instance.GetInfluenceConfig(partyId);
			object obj;
			Influence val;
			if (!influenceConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				val = influenceConfig.GetValueOrDefault();
				obj = val.Logo;
			}
			if (!StringUtils.IsEmpty((string)obj))
			{
				UUITexture texture = GetTexture(0);
				val = influenceConfig.Value;
				SetTextureByPath(val.Logo, texture);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequenceSwitchPlayer?.Clear();
	}

	private void RefreshHorizontalLayout()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = CurrentData.GetRoleList().Count > 1;
		((ULGUIBehaviour)GetHorizontalLayout(1)).RootUIComp.Get().SetUIActive(uIActive);
		GetItem(18).SetUIActive(uIActive);
	}
}
