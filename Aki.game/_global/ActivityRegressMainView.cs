using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int CaptionNameList = 0;

		public const int Bg = 1;

		public const int SubViewRoot = 2;

		public const int Bg2 = 3;

		public const int TimeItem = 4;

		public const int TimeText = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeSubUi_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EActivityMainSubViewNewType subViewType;

		public ActivityRegressMainView _003C_003E4__this;

		public int subTabIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainView activityRegressMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				UniTask val2;
				if (subViewType != activityRegressMainView.CurrentSubViewType)
				{
					if (activityRegressMainView.CurrentSubViewType.HasValue)
					{
						val2 = activityRegressMainView.HideSubUi(activityRegressMainView.CurrentSubViewType.Value);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeSubUi_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_00b0;
					}
					goto IL_00b7;
				}
				goto end_IL_000e;
				IL_00b7:
				val2 = activityRegressMainView.OpenSubUi(subViewType, subTabIndex);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeSubUi_003Ed__26>(ref val, ref this);
					return;
				}
				goto IL_011b;
				IL_011b:
				val.GetResult();
				activityRegressMainView.CurrentSubViewType = subViewType;
				activityRegressMainView.UpdateTitle();
				if (subViewType == EActivityMainSubViewNewType.Recommend)
				{
					ActivityRegressModel.Instance.ActivityData?.SetRecommendRedDotChecked();
				}
				if (subViewType == EActivityMainSubViewNewType.DoubleDrop)
				{
					ActivityRegressModel.Instance.ActivityData?.SetDoubleDropRedDotChecked();
				}
				if (subViewType == EActivityMainSubViewNewType.Adventure)
				{
					ActivityRegressModel.Instance.ActivityData?.SetAdventureRedDotChecked();
					ActivityNewPlayerSupportController.Instance.NotifyRedDotRefresh();
				}
				if (activityRegressMainView.CurrentSubViewType == EActivityMainSubViewNewType.RoleGachaPool || activityRegressMainView.CurrentSubViewType == EActivityMainSubViewNewType.MainLine)
				{
					activityRegressMainView.GetItem(4).SetUIActive(false);
				}
				else
				{
					activityRegressMainView.GetItem(4).SetUIActive(true);
				}
				goto end_IL_000e;
				IL_00b0:
				val.GetResult();
				goto IL_00b7;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSubUi_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ActivityRegressMainSubViewBase> _003C_003Et__builder;

		public ActivityRegressMainView _003C_003E4__this;

		public EActivityMainSubViewNewType viewType;

		private ActivityRegressMainSubViewBase _003CsubUi_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainView activityRegressMainView = _003C_003E4__this;
			ActivityRegressMainSubViewBase result;
			try
			{
				UUIItem item;
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CsubUi_003E5__2 = null;
					item = activityRegressMainView.GetItem(2);
					switch (viewType)
					{
					case EActivityMainSubViewNewType.Sign:
						break;
					case EActivityMainSubViewNewType.BattlePass:
						goto IL_00ed;
					case EActivityMainSubViewNewType.Recommend:
						goto IL_016b;
					case EActivityMainSubViewNewType.DoubleDrop:
						goto IL_01f9;
					case EActivityMainSubViewNewType.Adventure:
						goto IL_0277;
					case EActivityMainSubViewNewType.RoleGachaPool:
						goto IL_0305;
					case EActivityMainSubViewNewType.MainLine:
						goto IL_0380;
					default:
						goto end_IL_000f;
					}
					_003CsubUi_003E5__2 = new ActivityRegressSignInSubView();
					val2 = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync("UiItem_CircumfluenceSignin", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ed;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026b;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f9;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0377;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03ef;
					}
					IL_0380:
					_003CsubUi_003E5__2 = new ActivityRegressNewVersionMainQuestView();
					val2 = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync("UiItem_MissionGuide", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_03ef;
					IL_016b:
					_003CsubUi_003E5__2 = new ActivityRegressRecommendView();
					val2 = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync((activityRegressMainView.OpenType == EActivityRegressMainViewOpenDataType.NewPlayer) ? "UiItem_BeginnerSupportRecommend" : "UiItem_CircumfluenceRecommend30", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01ed;
					IL_03ef:
					val.GetResult();
					break;
					IL_0305:
					_003CsubUi_003E5__2 = new ActivityRegressNewVersionRoleView();
					val2 = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync("UiItem_InvocationGuide", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_0377;
					IL_015f:
					val.GetResult();
					break;
					IL_0377:
					val.GetResult();
					break;
					IL_0277:
					_003CsubUi_003E5__2 = new ActivityRegressAdventureView();
					val2 = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync((activityRegressMainView.OpenType == EActivityRegressMainViewOpenDataType.NewPlayer) ? "UiItem_BeginnerSupportRoleDevelop" : "UiItem_CircumfluenceRoleDevelop30", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_02f9;
					IL_00e1:
					val.GetResult();
					break;
					IL_026b:
					val.GetResult();
					break;
					IL_00ed:
					_003CsubUi_003E5__2 = new RegressBpMainView();
					val2 = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync("UiItem_CircumfluenceBPRoot", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_015f;
					IL_01ed:
					val.GetResult();
					break;
					IL_02f9:
					val.GetResult();
					break;
					IL_01f9:
					_003CsubUi_003E5__2 = new ActivityRegressDoubleDropView();
					val2 = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync("UiItem_CircumfluenceChallenge", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_026b;
					end_IL_000f:
					break;
				}
				result = _003CsubUi_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubUi_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubUi_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CCreateTabs_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainView activityRegressMainView = _003C_003E4__this;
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
						goto IL_012b;
					}
					CommonTabComponentData<ActivityRegressTabItemPanel> data = new CommonTabComponentData<ActivityRegressTabItemPanel>(activityRegressMainView.ProxyCreateTabItem, activityRegressMainView.OnTabSelected, activityRegressMainView.GetCommonData);
					activityRegressMainView.CaptionTabComponent = new ActivityRegressMainCaptionListPanel();
					AActor owner = ((UActorComponent)activityRegressMainView.GetItem(0)).GetOwner();
					activityRegressMainView.CaptionTabComponent.Init(data);
					val2 = activityRegressMainView.CaptionTabComponent.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTabs_003Ed__33>(ref val, ref this);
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
				val2 = activityRegressMainView.RefreshTabs();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTabs_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_012b;
				IL_012b:
				val.GetResult();
				activityRegressMainView.CaptionTabComponent.BindTabTitleCallBack(() =>
				{
					UiManager.Instance.CloseView(EUiViewName.ActivityRegressMainView);
				});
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
	private struct _003CHideSubUi_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressMainView _003C_003E4__this;

		public EActivityMainSubViewNewType viewType;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainView activityRegressMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				if (activityRegressMainView.SubViewMap.TryGetValue(viewType, out ActivityRegressMainSubViewBase value))
				{
					val = value.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideSubUi_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				goto end_IL_000e;
				IL_007b:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressMainView _003C_003E4__this;

		private EActivityMainSubViewNewType _003CopenSubViewType_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainView activityRegressMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityRegressMainView.RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
					IActivityRegressMainViewOpenData activityRegressMainViewOpenData = (IActivityRegressMainViewOpenData)activityRegressMainView.OpenParam;
					_003CopenSubViewType_003E5__2 = activityRegressMainViewOpenData.SubView;
					activityRegressMainView.OpenType = activityRegressMainViewOpenData.OpenType;
					switch (activityRegressMainViewOpenData.OpenType)
					{
					case EActivityRegressMainViewOpenDataType.Regress:
						activityRegressMainView.ActivityData = ActivityRegressModel.Instance.ActivityData;
						break;
					case EActivityRegressMainViewOpenDataType.NewPlayer:
					{
						activityRegressMainView.ActivityData = ActivityNewPlayerSupportController.Instance.ActivityData;
						string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_ActivityBeginnerSupportRecommendBg");
						activityRegressMainView.SetTextureByPath(resourcePath, activityRegressMainView.GetTexture(1));
						break;
					}
					}
					UniTask val = activityRegressMainView.CreateTabs();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				int num2 = activityRegressMainView.TabTypeList.IndexOf(_003CopenSubViewType_003E5__2);
				activityRegressMainView.CaptionTabComponent.SelectToggleByIndex((num2 >= 0) ? num2 : 0, bIgnored: true);
				activityRegressMainView.CaptionTabComponent.SetPnlListUiActive(_003CopenSubViewType_003E5__2 != EActivityMainSubViewNewType.Sign);
				activityRegressMainView.CaptionTabComponent.BindCanExecuteChange(activityRegressMainView.CanToggleChange);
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
	private struct _003COpenSubUi_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressMainView _003C_003E4__this;

		public EActivityMainSubViewNewType viewType;

		public int subTabIndex;

		private ActivityRegressMainSubViewBase _003CsubView_003E5__2;

		private Awaiter<ActivityRegressMainSubViewBase> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainView activityRegressMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter<ActivityRegressMainSubViewBase> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011a;
					}
					if (activityRegressMainView.SubViewMap.ContainsKey(viewType))
					{
						goto IL_00a6;
					}
					val2 = activityRegressMainView.CreateSubUi(viewType).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ActivityRegressMainSubViewBase>, _003COpenSubUi_003Ed__22>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ActivityRegressMainSubViewBase result = val2.GetResult();
				if (result != null)
				{
					activityRegressMainView.SubViewMap[viewType] = result;
				}
				goto IL_00a6;
				IL_00a6:
				_003CsubView_003E5__2 = activityRegressMainView.SubViewMap[viewType];
				val = _003CsubView_003E5__2.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenSubUi_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_011a;
				IL_011a:
				val.GetResult();
				_003CsubView_003E5__2.Update(subTabIndex);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubView_003E5__2 = null;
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
	private struct _003CRefreshTabs_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainView activityRegressMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IActivityRegressMainViewOpenData activityRegressMainViewOpenData = (IActivityRegressMainViewOpenData)activityRegressMainView.OpenParam;
					activityRegressMainView.TabTypeList = ActivityRegressModel.Instance.GetNewRegressSubView(activityRegressMainViewOpenData.SubView == EActivityMainSubViewNewType.Sign, activityRegressMainView.OpenType);
					List<CommonTabItemData> list = new List<CommonTabItemData>();
					for (int i = 0; i < activityRegressMainView.TabTypeList.Count; i++)
					{
						CommonTabItemData commonTabItemData = new CommonTabItemData
						{
							Index = i,
							Data = activityRegressMainView.CaptionTabComponent.GetTabComponentData(i)
						};
						list.Add(commonTabItemData);
						if (activityRegressMainView.TabTypeList[i] == EActivityMainSubViewNewType.Recommend)
						{
							commonTabItemData.RedDotName = ERedDotName.ActivityRegressRecommend;
						}
						if (activityRegressMainView.TabTypeList[i] == EActivityMainSubViewNewType.DoubleDrop)
						{
							commonTabItemData.RedDotName = ERedDotName.ActivityRegressDoubleDrop;
						}
						if (activityRegressMainView.TabTypeList[i] == EActivityMainSubViewNewType.Adventure)
						{
							commonTabItemData.RedDotName = ERedDotName.ActivityRegressAdventure;
						}
					}
					UniTask val = activityRegressMainView.CaptionTabComponent.RefreshTabItemByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabs_003Ed__34>(ref val2, ref this);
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

	private const int TAB_CD = 600;

	private ActivityBaseData? ActivityData;

	private EActivityRegressMainViewOpenDataType OpenType;

	private TimerHandle? RefreshTimer;

	private readonly Dictionary<EActivityMainSubViewNewType, ActivityRegressMainSubViewBase> SubViewMap = new Dictionary<EActivityMainSubViewNewType, ActivityRegressMainSubViewBase>();

	private EActivityMainSubViewNewType? CurrentSubViewType;

	private ActivityRegressMainCaptionListPanel? CaptionTabComponent;

	private List<EActivityMainSubViewNewType> TabTypeList = new List<EActivityMainSubViewNewType>();

	private bool IgnoreFireEvent;

	private string RemainTimeText = "";

	private double LastClickTime;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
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

	protected override void OnBeforeShow()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSubViewType.HasValue && SubViewMap.TryGetValue(CurrentSubViewType.Value, out ActivityRegressMainSubViewBase value))
		{
			bool isShowOrShowing = value.IsShowOrShowing;
			value.SetActive(visibility: true);
			if (!isShowOrShowing)
			{
				UiViewSequence.StopSequenceByKey("Switch", needEvent: true, toLastFrame: true);
				PlaySequenceAsync("Switch", blockClick: true);
				value.OnParentShow();
			}
		}
		RefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		RefreshTime();
	}

	private void RefreshTime()
	{
		ActivityBaseData? activityData = ActivityData;
		if (activityData == null || !activityData.CheckIfInShowTime())
		{
			CloseMe();
			return;
		}
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, RemainTimeText);
		GetText(5).SetText(remainTimeText, true);
	}

	private void OnTimerRefresh(float _)
	{
		RefreshTime();
	}

	private void ClearTimer()
	{
		if (RefreshTimer != null && TimerSystem.Instance.Has(RefreshTimer))
		{
			TimerSystem.Instance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	protected override void OnAfterHide()
	{
		ClearTimer();
		if (CurrentSubViewType.HasValue && SubViewMap.TryGetValue(CurrentSubViewType.Value, out ActivityRegressMainSubViewBase value))
		{
			value.SetActive(visibility: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CloseAllSubUi();
		if (CaptionTabComponent == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ActivityRegressTabItemPanel> item in CaptionTabComponent.GetTabItemMap())
		{
			item.Value.Clear();
		}
		CaptionTabComponent.Destroy();
		CaptionTabComponent = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)OnActivityUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)OnActivityUpdate);
	}

	[AsyncStateMachine(typeof(_003COpenSubUi_003Ed__22))]
	private UniTask OpenSubUi(EActivityMainSubViewNewType viewType, int subTabIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSubUi_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj.subTabIndex = subTabIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSubUi_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideSubUi_003Ed__23))]
	private UniTask HideSubUi(EActivityMainSubViewNewType viewType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideSubUi_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideSubUi_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CloseAllSubUi()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EActivityMainSubViewNewType, ActivityRegressMainSubViewBase> item in SubViewMap)
		{
			ActivityRegressMainSubViewBase value = item.Value;
			value.UnBindPassRecallBaseCallBack();
			UniTaskExtensions.Forget<bool>(value.CloseMeAsync());
		}
		SubViewMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CCreateSubUi_003Ed__25))]
	private UniTask<ActivityRegressMainSubViewBase> CreateSubUi(EActivityMainSubViewNewType viewType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSubUi_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ActivityRegressMainSubViewBase>.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSubUi_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeSubUi_003Ed__26))]
	private UniTask ChangeSubUi(EActivityMainSubViewNewType subViewType, int subTabIndex = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeSubUi_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.subViewType = subViewType;
		obj.subTabIndex = subTabIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeSubUi_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateTitle()
	{
		string text = null;
		if (CurrentSubViewType == EActivityMainSubViewNewType.Sign)
		{
			text = "RecallActivity_Sign_Title";
		}
		string titleIconPath = GetTitleIconPath();
		string iconPath = ((titleIconPath != null) ? UiResourceConfig.Instance.GetResourcePath(titleIconPath) : "");
		if (text != null)
		{
			CaptionTabComponent.UpdateTitle(iconPath, new CommonTabTitleData(text));
		}
		GetItem(4).SetUIActive(CurrentSubViewType != EActivityMainSubViewNewType.Sign);
	}

	private string? GetTypeTitleIconPath(EActivityMainSubViewNewType type)
	{
		return type switch
		{
			EActivityMainSubViewNewType.BattlePass => "SP_IconCircumfluence1", 
			EActivityMainSubViewNewType.Recommend => "SP_IconTab01", 
			EActivityMainSubViewNewType.DoubleDrop => "SP_IconCircumfluence3", 
			EActivityMainSubViewNewType.Adventure => "SP_IconBeginnerDev", 
			EActivityMainSubViewNewType.Sign => "SP_IconCircumfluence1", 
			EActivityMainSubViewNewType.RoleGachaPool => "SP_IconComDrawcard", 
			EActivityMainSubViewNewType.MainLine => "SP_FuncIconRenwu", 
			_ => null, 
		};
	}

	private string? GetTypeTitle(EActivityMainSubViewNewType type)
	{
		return type switch
		{
			EActivityMainSubViewNewType.BattlePass => "Regress_BattlePass_Title", 
			EActivityMainSubViewNewType.Recommend => "Regress_Recommend_Title", 
			EActivityMainSubViewNewType.DoubleDrop => "Regress_DoubleDrop_Title", 
			EActivityMainSubViewNewType.Adventure => "Regress_Adventure_Title", 
			EActivityMainSubViewNewType.Sign => "Regress_Sign_Title", 
			EActivityMainSubViewNewType.RoleGachaPool => "Regress_NewVersion_Role_Title", 
			EActivityMainSubViewNewType.MainLine => "Regress_NewVersion_MainLine_Title", 
			_ => null, 
		};
	}

	private string? GetTitleIconPath()
	{
		return CurrentSubViewType switch
		{
			EActivityMainSubViewNewType.BattlePass => "SP_IconCircumfluence1", 
			EActivityMainSubViewNewType.Recommend => "SP_IconTab01", 
			EActivityMainSubViewNewType.DoubleDrop => "SP_IconCircumfluence3", 
			EActivityMainSubViewNewType.Adventure => "SP_IconBeginnerDev", 
			EActivityMainSubViewNewType.Sign => "SP_IconCircumfluence1", 
			EActivityMainSubViewNewType.RoleGachaPool => "SP_IconComDrawcard", 
			EActivityMainSubViewNewType.MainLine => "SP_FuncIconRenwu", 
			_ => null, 
		};
	}

	private void OnActivityUpdate()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		if (CurrentSubViewType.HasValue && SubViewMap.TryGetValue(CurrentSubViewType.Value, out ActivityRegressMainSubViewBase value))
		{
			value.Update();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTabs_003Ed__33))]
	private UniTask CreateTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTabs_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTabs_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshTabs_003Ed__34))]
	private UniTask RefreshTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabs_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabs_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ActivityRegressTabItemPanel ProxyCreateTabItem(UUIItem? uiItem, int? index)
	{
		return new ActivityRegressTabItemPanel();
	}

	private void OnTabSelected(int index)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (IgnoreFireEvent)
		{
			IgnoreFireEvent = false;
			return;
		}
		LastClickTime = Time.Instance.Now;
		UniTaskExtensions.Forget(ChangeSubUi(TabTypeList[index]));
	}

	private CommonTabData GetCommonData(int index)
	{
		EActivityMainSubViewNewType type = TabTypeList[index];
		string textId = GetTypeTitle(type) ?? "";
		string typeTitleIconPath = GetTypeTitleIconPath(type);
		return new CommonTabData((typeTitleIconPath != null) ? UiResourceConfig.Instance.GetResourcePath(typeTitleIconPath) : "", new CommonTabTitleData(textId));
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int num = 600;
		if (LastClickTime == 0.0 || Time.Instance.Now - LastClickTime >= (double)num)
		{
			return true;
		}
		return false;
	}
}
