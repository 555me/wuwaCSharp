using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonActivityView(UiViewInfo info) : UiViewBase(info)
{
	private class EActivityComponents
	{
		public const int CaptionItem = 0;

		public const int TabScrollView = 1;

		public const int TabToggle = 2;

		public const int SubView = 3;

		public const int Panel = 4;

		public const int BgTexture = 5;

		public const int BtnBack = 6;

		public const int PanelTips = 7;

		public const int Content = 8;

		public const int TabLine = 9;

		public const int TxtDebugId = 10;

		public const int BtnTopRedDot = 11;

		public const int BtnBottomRedDot = 12;

		public const int PanelTop = 13;

		public const int DropdownA = 14;

		public const int DynamicTab = 15;

		public const int PanelTab = 16;

		public const int PanelSafe = 17;

		public const int BtnActivityRecommend = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateViewSubComponents_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals26.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals26.GetItem(0));
					CS_0024_003C_003E8__locals26.CaptionItem.SetHelpCallBack(CS_0024_003C_003E8__locals26.OpenHelpView);
					CS_0024_003C_003E8__locals26.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals26.CloseView);
					CS_0024_003C_003E8__locals26.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals26.RootItem);
					CS_0024_003C_003E8__locals26.TipsButton = new ActivityTipsButton();
					list.Add(CS_0024_003C_003E8__locals26.TipsButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(7)).GetOwner()));
					CS_0024_003C_003E8__locals26.CategoryScrollView = new DynamicScrollView<ActivitySwitchToggle, ActivitySwitchToggleDynamicItem, IActivityCategoryTabData>(CS_0024_003C_003E8__locals26.GetUIDynScrollViewComponent(15), CS_0024_003C_003E8__locals26.GetItem(16), new ActivitySwitchToggleDynamicItem(), CS_0024_003C_003E8__locals26.OnCreateCategoryItemView);
					list.Add(CS_0024_003C_003E8__locals26.CategoryScrollView.Init());
					CS_0024_003C_003E8__locals26.FilterDropDown = new CommonDropDown<TableTextArgNew, ActivityPermanentFilter>(CS_0024_003C_003E8__locals26.GetItem(14), (UUIItem uiItem, ActivityPermanentFilter _) => new OneTextDropDownItem(uiItem), (UUIItem uiItem) => new OneTextTitleItem(uiItem));
					CS_0024_003C_003E8__locals26.FilterDropDown.SetOnSelectCall(CS_0024_003C_003E8__locals26.OnFilterDropDownSelect);
					CS_0024_003C_003E8__locals26.FilterDropDown.SetShowType(ECommonDropDownShowType.Down);
					list.Add(CS_0024_003C_003E8__locals26.FilterDropDown.Init());
					CS_0024_003C_003E8__locals26.RecommendBtnItem = new ButtonItem(CS_0024_003C_003E8__locals26.GetItem(18));
					CS_0024_003C_003E8__locals26.RecommendBtnItem.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals26.OnClickActivityRecommend();
					});
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateViewSubComponents_003Ed__39>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (commonActivityView.CurrentShowingActivitySubView == null)
					{
						goto IL_0079;
					}
					UniTask val = commonActivityView.CurrentShowingActivitySubView.BeforeHideSelfAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__42>(ref val2, ref this);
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
				goto IL_0079;
				IL_0079:
				commonActivityView.RemoveAllBubbleTimer();
				GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("CommonActivityView");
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ActivityController.Instance.EnableRefreshTimer(TimeUtil.Instance.InverseMillisecond);
					commonActivityView.CreateLeftScrollView();
					int num2 = (Info.Instance.IsApplicationLowMemoryDevice ? 3 : 10);
					commonActivityView.ActivitySubViewCache = new Lru<ActivityBaseData, ActivitySubViewBase>(num2, (Func<ActivityBaseData, ActivitySubViewBase>)commonActivityView.CreateActivitySubView, (Action<ActivitySubViewBase>)commonActivityView.OnEvictActivitySubView);
					UniTask val = commonActivityView.CreateViewSubComponents();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshActivityContent_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonActivityView _003C_003E4__this;

		public bool playSwitchAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(commonActivityView.CurrentSelectActivityId);
					commonActivityView.RefreshMainView(activityById);
					UniTask val = commonActivityView.RefreshSubView(activityById, playSwitchAnim);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshActivityContent_003Ed__78>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshBg_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonActivityView _003C_003E4__this;

		public ActivityBaseData activityData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					UUITexture texture = commonActivityView.GetTexture(5);
					((UUIItem)texture).SetUIActive(false);
					string bgTexturePath = activityData.BgTexturePath;
					commonActivityView.SetTextureByPath(bgTexturePath, texture, null, (bool _) =>
					{
						promise.TrySetResult();
					});
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBg_003Ed__81>(ref val, ref this);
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
	private struct _003CRefreshCaptionDecorationTag_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public CommonActivityView _003C_003E4__this;

		private ActivityCaptionDecorationTagBase _003CcaptionDecorationTag_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017e;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f6;
				}
				ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
				UniTask val2;
				if (activityById != null)
				{
					Activity value = activityById.LocalConfig.Value;
					ECaptionDecorationFunc captionDecoFunc = (ECaptionDecorationFunc)value.CaptionDecoFunc;
					ECaptionDecorationFunc eCaptionDecorationFunc = (ActivityDefine.captionDecorationFuncMap.ContainsKey(captionDecoFunc) ? captionDecoFunc : ECaptionDecorationFunc.None);
					if (commonActivityView.CurrentCaptionDecorationFunc != ECaptionDecorationFunc.None && commonActivityView.CurrentCaptionDecorationFunc != eCaptionDecorationFunc)
					{
						commonActivityView.CaptionDecorationTagCache.GetValueOrDefault(commonActivityView.CurrentCaptionDecorationFunc)?.SetUiActive(visibility: false);
					}
					commonActivityView.CurrentCaptionDecorationFunc = eCaptionDecorationFunc;
					if (eCaptionDecorationFunc != ECaptionDecorationFunc.None)
					{
						if (commonActivityView.CaptionDecorationTagCache.TryGetValue(eCaptionDecorationFunc, out _003CcaptionDecorationTag_003E5__2) && _003CcaptionDecorationTag_003E5__2 != null)
						{
							_003CcaptionDecorationTag_003E5__2.SetUiActive(visibility: true);
							goto IL_0193;
						}
						bool flag = ActivityDefine.captionDecorationFuncMap.TryGetValue(eCaptionDecorationFunc, out Func<ActivityCaptionDecorationTagBase> value2);
						UUIItem captionItemTitleIconRootItem = commonActivityView.GetCaptionItemTitleIconRootItem();
						bool flag2 = ActivityDefine.captionDecorationResourceIdMap.TryGetValue(eCaptionDecorationFunc, out string value3);
						if (flag && value2 != null && captionItemTitleIconRootItem != null && flag2 && value3 != null)
						{
							_003CcaptionDecorationTag_003E5__2 = value2();
							commonActivityView.CaptionDecorationTagCache[eCaptionDecorationFunc] = _003CcaptionDecorationTag_003E5__2;
							val2 = _003CcaptionDecorationTag_003E5__2.CreateThenShowByResourceIdAsync(value3, captionItemTitleIconRootItem);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCaptionDecorationTag_003Ed__80>(ref val, ref this);
								return;
							}
							goto IL_017e;
						}
					}
				}
				goto end_IL_000e;
				IL_0193:
				val2 = _003CcaptionDecorationTag_003E5__2.OnCaptionTagRefresh(activityId);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCaptionDecorationTag_003Ed__80>(ref val, ref this);
					return;
				}
				goto IL_01f6;
				IL_017e:
				val.GetResult();
				goto IL_0193;
				IL_01f6:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcaptionDecorationTag_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcaptionDecorationTag_003E5__2 = null;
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
	private struct _003CRefreshSubView_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonActivityView _003C_003E4__this;

		public ActivityBaseData activityData;

		public bool playSwitchAnim;

		private ActivitySubViewBase _003CsubView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				string bgm;
				switch (num)
				{
				default:
					_003CsubView_003E5__2 = commonActivityView.ActivitySubViewCache.Get(activityData);
					if (_003CsubView_003E5__2 != null)
					{
						goto IL_0127;
					}
					_003CsubView_003E5__2 = commonActivityView.ActivitySubViewCache.Create(activityData);
					if (_003CsubView_003E5__2 != null)
					{
						IActivityControllerBase activityController = ActivityManager.GetActivityController(activityData.Type);
						UUIItem item = commonActivityView.GetItem(3);
						string activityResource = activityController.GetActivityResource(activityData);
						if (commonActivityView.SubViewOpenParam != null)
						{
							_003CsubView_003E5__2.SetOpenParam(commonActivityView.SubViewOpenParam);
							commonActivityView.SubViewOpenParam = null;
						}
						_003CsubView_003E5__2.SetData(activityData);
						val2 = _003CsubView_003E5__2.CreateByPathAsync(activityResource, item);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubView_003Ed__82>(ref val, ref this);
							return;
						}
						goto IL_0120;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0120;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a0;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0120:
					val.GetResult();
					goto IL_0127;
					IL_01a0:
					val.GetResult();
					if (commonActivityView.CurrentShowingActivitySubView != null)
					{
						commonActivityView.CurrentShowingActivitySubView.SetActive(visibility: false);
						commonActivityView.ActivitySubViewCache.Put(commonActivityView.CurrentShowingActivitySubView);
					}
					commonActivityView.CaptionItem?.SetCurrencyItemVisible(bVisible: false);
					commonActivityView.CurrentShowingActivitySubView = _003CsubView_003E5__2;
					bgm = commonActivityView.CurrentShowingActivitySubView.GetBgm();
					if (string.IsNullOrEmpty(bgm))
					{
						UiAudioSystem.Instance.StopViewBgm(commonActivityView);
					}
					else
					{
						UiAudioSystem.Instance.PlayViewBgm(commonActivityView, bgm);
					}
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						commonActivityView.CurrentShowingActivitySubView.BeforeShowSelfAsync(),
						commonActivityView.RefreshCaptionDecorationTag(activityData.Id)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubView_003Ed__82>(ref val, ref this);
						return;
					}
					break;
					IL_0127:
					if (commonActivityView.CurrentSelectActivityId == activityData.Id)
					{
						val2 = commonActivityView.RefreshBg(activityData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubView_003Ed__82>(ref val, ref this);
							return;
						}
						goto IL_01a0;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				commonActivityView.CurrentShowingActivitySubView.RefreshView();
				((UUIItem)commonActivityView.GetTexture(5)).SetUIActive(true);
				commonActivityView.CurrentShowingActivitySubView.SetActive(visibility: true);
				if (playSwitchAnim)
				{
					if (commonActivityView.UiViewSequence.HasSequenceNameInPlaying("Switch"))
					{
						commonActivityView.UiViewSequence.ReplaySequence("Switch");
					}
					else
					{
						commonActivityView.UiViewSequence.PlaySequence("Switch");
					}
				}
				commonActivityView.GetItem(8).SetUIActive(true);
				commonActivityView.GetItem(9).SetUIActive(true);
				EventSystem.Instance.Emit(EEventName.OnSelectActivityAndSubViewReady, commonActivityView.CurrentSelectActivityId);
				end_IL_000e:;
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
	private struct _003CRefreshTabPageItem_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonActivityView _003C_003E4__this;

		public int tabId;

		public bool playSwitchAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Expected I4, but got Unknown
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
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
						goto IL_02be;
					}
					List<ActivityBaseData> currentShowingActivities = ActivityModel.Instance.GetCurrentShowingActivities();
					commonActivityView.ActivityDataList = commonActivityView.FilterActivitiesByTabId(currentShowingActivities, tabId);
					List<ActivityBaseData>.Enumerator enumerator;
					if (commonActivityView.IsPermanentTab(tabId) && commonActivityView.CurrentPermanentFilterId != 999)
					{
						List<ActivityBaseData> list = new List<ActivityBaseData>();
						enumerator = commonActivityView.ActivityDataList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								ActivityBaseData current = enumerator.Current;
								Activity value = current.LocalConfig.Value;
								if (value.PermanentFilterType == commonActivityView.CurrentPermanentFilterId)
								{
									list.Add(current);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						commonActivityView.ActivityDataList = list;
					}
					OnClickActivityCategorytab onClickActivityCategorytab = new OnClickActivityCategorytab();
					if (tabId == 1)
					{
						onClickActivityCategorytab.i_type = 1;
					}
					else if (tabId == 3)
					{
						onClickActivityCategorytab.i_type = 2;
					}
					else if (tabId == 999)
					{
						onClickActivityCategorytab.i_type = 3;
					}
					onClickActivityCategorytab.o_content = new List<ActivityLogReportInfo>();
					enumerator = commonActivityView.ActivityDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ActivityBaseData current2 = enumerator.Current;
							List<ActivityLogReportInfo> o_content = onClickActivityCategorytab.o_content;
							int id = current2.Id;
							_ = current2.Type;
							o_content.Add(new ActivityLogReportInfo(id, (int)current2.Type));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					LogReportController.Instance.LogReport(onClickActivityCategorytab);
					commonActivityView.RemoveAllBubbleTimer();
					val2 = commonActivityView.SubViewTabLayout.RefreshByDataAsync(commonActivityView.ActivityDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabPageItem_003Ed__75>(ref val, ref this);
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
				int index = 0;
				for (int i = 0; i < commonActivityView.ActivityDataList.Count; i++)
				{
					if (commonActivityView.CurrentSelectActivityId == commonActivityView.ActivityDataList[i].Id)
					{
						index = i;
						break;
					}
				}
				ActivityPageSelectContent scrollItemByIndex = commonActivityView.SubViewTabLayout.GetScrollItemByIndex(index);
				if (scrollItemByIndex != null)
				{
					commonActivityView.SubViewTabLayout.LateScrollTo(scrollItemByIndex.GetRootItem());
					scrollItemByIndex.SetToggleState(bSelectOn: true, bFireEvent: false);
					val2 = commonActivityView.SelectOnActivity(commonActivityView.ActivityDataList[index], playSwitchAnim);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabPageItem_003Ed__75>(ref val, ref this);
						return;
					}
					goto IL_02be;
				}
				goto end_IL_000e;
				IL_02be:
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
	private struct _003CSelectOnActivity_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityBaseData data;

		public CommonActivityView _003C_003E4__this;

		public bool playSwitchAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonActivityView commonActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (data.Id != commonActivityView.CurrentSelectActivityId)
					{
						(commonActivityView.SubViewTabLayout?.GetScrollItemByKey(commonActivityView.CurrentSelectActivityId))?.SetToggleState(bSelectOn: false, bFireEvent: false);
					}
					commonActivityView.SelectActivityIdMap[(EActivityTimeType)commonActivityView.CurrentSelectTabId.Value] = data.Id;
					if (!data.NeedSelfControlFirstRedPoint())
					{
						ActivityController.Instance.RequestReadActivity(data);
					}
					UniTask val = commonActivityView.RefreshActivityContent(playSwitchAnim);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectOnActivity_003Ed__60>(ref val2, ref this);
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

	private bool IsViewFirstShow = true;

	private bool ListShowInternal = true;

	private PopupCaptionItem? CaptionItem;

	private int HelpId;

	private object? SubViewOpenParam;

	private ActivityTipsButton? TipsButton;

	private GenericScrollViewNew<ActivityPageSelectContent, ActivityBaseData>? SubViewTabLayout;

	private int? CurrentSelectTabId;

	private readonly Dictionary<EActivityTimeType, int> SelectActivityIdMap = new Dictionary<EActivityTimeType, int>();

	private DynamicScrollView<ActivitySwitchToggle, ActivitySwitchToggleDynamicItem, IActivityCategoryTabData>? CategoryScrollView;

	private UUIExtendToggle? CurrentCategoryToggle;

	private IActivityCategoryTabData[]? TabDataList;

	private CommonDropDown<TableTextArgNew, ActivityPermanentFilter>? FilterDropDown;

	private int CurrentPermanentFilterId = 999;

	private bool IsInRefreshTabItem;

	private bool IsHideTabSidebar;

	private ECaptionDecorationFunc CurrentCaptionDecorationFunc;

	private readonly Dictionary<ECaptionDecorationFunc, ActivityCaptionDecorationTagBase> CaptionDecorationTagCache = new Dictionary<ECaptionDecorationFunc, ActivityCaptionDecorationTagBase>();

	private ActivitySubViewBase? CurrentShowingActivitySubView;

	private Lru<ActivityBaseData, ActivitySubViewBase>? ActivitySubViewCache;

	private LevelSequencePlayer? LevelSequencePlayer;

	private List<ActivityBaseData> ActivityDataList = new List<ActivityBaseData>();

	private readonly Dictionary<int, bool> RedDotStateMap = new Dictionary<int, bool>();

	private List<string> ViewSaveStateSequence = new List<string>();

	private (UUIItem?, UUIItem?) ItemRedDot = (null, null);

	private (UUIItem?, UUIItem?) BtnRedDot = (null, null);

	private ButtonItem? RecommendBtnItem;

	private int CurrentSelectActivityId
	{
		get
		{
			int? currentSelectTabId = CurrentSelectTabId;
			int? num;
			if (!currentSelectTabId.HasValue)
			{
				IActivityCategoryTabData[] tabDataList = TabDataList;
				num = ((tabDataList != null && tabDataList.Length > 0) ? tabDataList[0].Id : ((int?)null));
			}
			else
			{
				num = currentSelectTabId;
			}
			int? num2 = num;
			if (!num2.HasValue)
			{
				return 0;
			}
			if (!SelectActivityIdMap.TryGetValue((EActivityTimeType)num2.Value, out var value))
			{
				return 0;
			}
			return value;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickBack));
		num++;
		span2[num] = (11, new Action(OnClickTopRedDot));
		num++;
		span2[num] = (12, new Action(OnClickBottomRedDot));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		BindToggleRedDot();
		EventSystem.Instance.Add(EEventName.ActivityViewChange, (Delegate)new Action<int>(ActivityViewChange));
		EventSystem.Instance.Add(EEventName.ActivityViewRefreshCurrent, (Delegate)new Action<int>(OnActivityViewRefresh));
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityUpdate);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityOpen, OnActivityUpdate);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityLimitTimeEnd, OnActivityUpdate);
		EventSystem.Instance.Add(EEventName.PlaySequenceEventByStringParam, (Delegate)new Action<string>(OnPlaySequenceEventByStringParam));
		EventSystem.Instance.Add<bool, EActivityViewState, bool?>(EEventName.SetActivityViewState, UpdateListShowState);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.SetActivityViewCurrency, OnSetActivityViewCurrency);
		EventSystem.Instance.Add(EEventName.ChangeActivityViewNeedBlurState, (Delegate)new Action<bool>(OnChangeActivityViewNeedBlurState));
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnActivityRedDotUpdate);
		EventSystem.Instance.Add(EEventName.RefreshActivityRecommendRedDot, (Action)RefreshRecommendEntryRedDot);
		EventSystem.Instance.Add(EEventName.OnServerStorageInfoInited, (Action)RefreshRecommendEntryRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		UnBindToggleRedDot();
		EventSystem.Instance.Remove(EEventName.ActivityViewChange, (Delegate)new Action<int>(ActivityViewChange));
		EventSystem.Instance.Remove(EEventName.ActivityViewRefreshCurrent, (Delegate)new Action<int>(OnActivityViewRefresh));
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityUpdate);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityOpen, OnActivityUpdate);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityLimitTimeEnd, OnActivityUpdate);
		EventSystem.Instance.Remove(EEventName.PlaySequenceEventByStringParam, (Delegate)new Action<string>(OnPlaySequenceEventByStringParam));
		EventSystem.Instance.Remove<bool, EActivityViewState, bool?>(EEventName.SetActivityViewState, UpdateListShowState);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.SetActivityViewCurrency, OnSetActivityViewCurrency);
		EventSystem.Instance.Remove(EEventName.ChangeActivityViewNeedBlurState, (Delegate)new Action<bool>(OnChangeActivityViewNeedBlurState));
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnActivityRedDotUpdate);
		EventSystem.Instance.Remove(EEventName.RefreshActivityRecommendRedDot, (Action)RefreshRecommendEntryRedDot);
		EventSystem.Instance.Remove(EEventName.OnServerStorageInfoInited, (Action)RefreshRecommendEntryRedDot);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTabDataList()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityCategoryTabData> list = new List<IActivityCategoryTabData>();
		List<int> sortTabList = GetSortTabList();
		if (sortTabList == null)
		{
			return;
		}
		List<ActivityBaseData> currentShowingActivities = ActivityModel.Instance.GetCurrentShowingActivities();
		foreach (int item in sortTabList)
		{
			Nullable activityFilter = ActivityConfig.Instance.GetActivityFilter(item);
			if (!activityFilter.HasValue)
			{
				continue;
			}
			ActivityFilter value = activityFilter.Value;
			List<ActivityBaseData> list2 = FilterActivitiesByTabId(currentShowingActivities, value.Id);
			if (list2.Count != 0)
			{
				if (list.Count > 0 && value.Id == 999)
				{
					list.Add(new ActivityCategoryTabData
					{
						IsLineType = true
					});
				}
				list.Add(new ActivityCategoryTabData
				{
					Id = value.Id,
					TextId = value.FilterName,
					IsLineType = false,
					IconPath = value.FilterIcon,
					Activities = list2
				});
			}
		}
		TabDataList = list.ToArray();
		CategoryScrollView?.RefreshByData(TabDataList);
	}

	private List<int>? GetSortTabList()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActivityFilter> allActivityFilter = ActivityConfig.Instance.GetAllActivityFilter();
		if (allActivityFilter == null)
		{
			return null;
		}
		List<(int, int)> list = new List<(int, int)>();
		foreach (ActivityFilter item in allActivityFilter)
		{
			ActivityFilter current = item;
			list.Add((current.Id, current.SortId));
		}
		list.Sort(((int Id, int SortId) a, (int Id, int SortId) b) => a.SortId.CompareTo(b.SortId));
		List<int> list2 = new List<int>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list[num].Item1);
		}
		return list2;
	}

	private ActivitySwitchToggle OnCreateCategoryItemView(IActivityCategoryTabData data, UUIItem uiItem, int index)
	{
		ActivitySwitchToggle activitySwitchToggle = new ActivitySwitchToggle();
		activitySwitchToggle.InitData(data);
		activitySwitchToggle.SetOnToggleClicked(ToggleActivityTypeClick);
		return activitySwitchToggle;
	}

	private void CreateLeftScrollView()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		SubViewTabLayout = new GenericScrollViewNew<ActivityPageSelectContent, ActivityBaseData>(scrollViewWithScrollbar, InitTabItem);
	}

	[AsyncStateMachine(typeof(_003CCreateViewSubComponents_003Ed__39))]
	private UniTask CreateViewSubComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateViewSubComponents_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateViewSubComponents_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EActivityViewOpenType openType = EActivityViewOpenType.Other;
		if (OpenParam is object[] array && array.Length != 0)
		{
			openType = (EActivityViewOpenType)array[0];
			if (array.Length > 1)
			{
				_ = (int)array[1];
			}
			if (array.Length > 2)
			{
				SubViewOpenParam = array[2];
			}
		}
		ActivityModel.Instance.SendActivityViewOpenLogData(openType);
		ViewSaveStateSequence = new List<string>(ActivityViewStateSequence.Value[EActivityViewState.Side]);
		CaptionItem?.SetTitleLocalText("Activity_Title");
		SetDebugText();
		InitTabDataList();
	}

	protected override void OnBeforeShow()
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentSelectTabId.HasValue)
		{
			int num = 0;
			if (OpenParam is object[] array && array.Length != 0)
			{
				_ = (EActivityViewOpenType)array[0];
				if (array.Length > 1)
				{
					num = (int)array[1];
				}
			}
			int? num2 = null;
			List<int> list = new List<int>();
			IActivityCategoryTabData[] tabDataList = TabDataList;
			foreach (IActivityCategoryTabData activityCategoryTabData in tabDataList)
			{
				if (activityCategoryTabData.IsLineType)
				{
					continue;
				}
				foreach (ActivityBaseData activity in activityCategoryTabData.Activities)
				{
					list.Add(activity.Id);
					if (activity.Id == num)
					{
						num2 = activityCategoryTabData.Id;
					}
				}
			}
			if (!num2.HasValue && num == 0)
			{
				num2 = ActivityModel.Instance.GetDefaultOpenTabId(TabDataList);
			}
			int? num3 = num2;
			int? num4;
			if (!num3.HasValue)
			{
				IActivityCategoryTabData[] tabDataList2 = TabDataList;
				num4 = ((tabDataList2 != null && tabDataList2.Length > 0) ? tabDataList2[0].Id : ((int?)null));
			}
			else
			{
				num4 = num3;
			}
			num2 = num4;
			if (!num2.HasValue)
			{
				return;
			}
			if (ActivityModel.Instance.GetDebugPermanentFilterVisible())
			{
				if (num2 != 999)
				{
					CurrentPermanentFilterId = ActivityModel.Instance.GetActivityPermanentFilterId();
				}
				InitPermanentFilter();
			}
			BindRedDotIds(list.ToArray());
			BtnRedDot.Item1 = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(11)).RootUIComp);
			BtnRedDot.Item2 = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(12)).RootUIComp);
			SelectActivityIdMap[(EActivityTimeType)num2.Value] = num;
			SelectTabType(num2.Value, bFireEvent: true);
		}
		foreach (ActivityBaseData activityData in ActivityDataList)
		{
			if (!activityData.CheckIfInShowTime())
			{
				UniTaskExtensions.ContinueWith<bool>(ActivityController.Instance.RequestActivityData(), (Action<bool>)((bool _) =>
				{
					OnActivityUpdate();
				}));
				return;
			}
		}
		RefreshRedDot();
		RefreshIndexRedDot();
		RefreshRecommendEntryRedDot();
		if (!IsViewFirstShow)
		{
			RefreshAllBubbleAndCheckTimer();
		}
		SubViewTabLayout?.BindScrollValueChange(OnScrollUpdateRedDot);
		CurrentShowingActivitySubView?.StartTimer();
		CurrentShowingActivitySubView?.RefreshView();
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("CommonActivityView");
		IsViewFirstShow = false;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__42))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		ActivityController.Instance.DisableRefreshTimer();
		SubViewTabLayout?.UnBindScrollValueChange();
		if (CategoryScrollView != null)
		{
			CategoryScrollView.ClearChildren();
			CategoryScrollView = null;
		}
		foreach (ActivityCaptionDecorationTagBase value in CaptionDecorationTagCache.Values)
		{
			value.Destroy();
		}
		CaptionDecorationTagCache.Clear();
	}

	protected override void OnAfterDestroy()
	{
		CurrentShowingActivitySubView?.Destroy();
		if (ActivitySubViewCache != null)
		{
			ActivitySubViewCache.Enable = false;
			ActivitySubViewCache.Clear();
		}
	}

	private ActivitySubViewBase CreateActivitySubView(ActivityBaseData activityData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ActivityManager.GetActivityController(activityData.Type).CreateSubPageComponent(activityData);
	}

	private void OnEvictActivitySubView(ActivitySubViewBase uiItem)
	{
		if (uiItem.IsShowOrShowing)
		{
			uiItem.Hide();
		}
		uiItem.Destroy();
	}

	private void OnClickTopRedDot()
	{
		if (ItemRedDot.Item1 != null)
		{
			SubViewTabLayout?.ScrollTo(ItemRedDot.Item1);
		}
	}

	private void OnClickBottomRedDot()
	{
		if (ItemRedDot.Item2 != null)
		{
			SubViewTabLayout?.ScrollTo(ItemRedDot.Item2);
		}
	}

	private void OnClickBack()
	{
		UpdateListShowState(show: true);
	}

	private void OnClickActivityRecommend()
	{
		ActivityNewPlayerSupportActivityV2Controller.ReportEntranceClick(ENewPlayerSupportEntrance.ActivityRecommend);
		ActivityRecommendModel.Instance.MarkEntryFirstClickRead();
		RecommendBtnItem?.SetRedDotVisible(bVisible: false);
		ActivityRecommendController.Instance.OpenView();
	}

	private void RefreshRecommendEntryRedDot()
	{
		bool redDotVisible = ActivityRecommendModel.Instance.IsEntryFirstClickRedDotShow();
		RecommendBtnItem?.SetRedDotVisible(redDotVisible);
	}

	private void OpenHelpView()
	{
		HelpController.Instance.OpenHelpById(HelpId);
	}

	private void CloseView()
	{
		CloseMe();
	}

	private void ToggleActivityTypeClick(IActivityCategoryTabData data, UUIExtendToggle toggle, EToggleState state)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (data.Id == CurrentSelectTabId)
		{
			UUIExtendToggle? currentCategoryToggle = CurrentCategoryToggle;
			if (currentCategoryToggle != null)
			{
				currentCategoryToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
		}
		else if ((int)state == 1)
		{
			if (!string.IsNullOrEmpty(data.TextId))
			{
				CaptionItem?.SetTitleLocalText(data.TextId);
			}
			UUIExtendToggle? currentCategoryToggle2 = CurrentCategoryToggle;
			if (currentCategoryToggle2 != null)
			{
				currentCategoryToggle2.SetToggleStateForce((EToggleState)0, false, false, false);
			}
			CurrentCategoryToggle = toggle;
			SetActivityTabId(data.Id.Value);
		}
	}

	private void SetActivityTabId(int tabId, bool manual = true)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		CurrentSelectTabId = tabId;
		if (ActivityModel.Instance.GetDebugPermanentFilterVisible())
		{
			UUIItem? item = GetItem(13);
			if (item != null)
			{
				item.SetUIActive(tabId == 999);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		UUIItem? item3 = BtnRedDot.Item1;
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = BtnRedDot.Item2;
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		IsInRefreshTabItem = true;
		TTimerAction val2 = default;
		UniTaskExtensions.ContinueWith(RefreshTabPageItem(tabId, playSwitchAnim: false), (Action)(() =>
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected Obj, but got Unknown
			//IL_008a: Expected Obj, but got Unknown
			string sequenceName = (manual ? "SwitchModel" : "SwitchList");
			LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName, blockClick: true);
			GetItem(8).SetUIActive(true);
			GetItem(9).SetUIActive(true);
			RefreshIndexRedDot();
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					IsInRefreshTabItem = false;
					RefreshIndexRedDot();
					OnScrollUpdateRedDot(default);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Delay(val, 100f, (Stat)null, (string)null, true, 1f);
		}));
	}

	private void SelectTabType(int tabId, bool bFireEvent)
	{
		int? num = null;
		if (TabDataList != null)
		{
			for (int i = 0; i < TabDataList.Length; i++)
			{
				if (TabDataList[i].Id == tabId)
				{
					num = i;
					break;
				}
			}
		}
		if (num.HasValue && num != -1)
		{
			(CategoryScrollView?.GetScrollItemFromIndex(num.Value))?.OnSelected(bFireEvent);
		}
	}

	private ActivityPageSelectContent InitTabItem()
	{
		ActivityPageSelectContent activityPageSelectContent = new ActivityPageSelectContent();
		activityPageSelectContent.BindCanToggleExecuteChange(CanToggleExecuteChange);
		activityPageSelectContent.BindToggleClick(ToggleClick);
		return activityPageSelectContent;
	}

	private bool CanToggleExecuteChange(int id, bool toggleState)
	{
		return true;
	}

	private void ToggleClick(ActivityBaseData data, bool toggleState)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (toggleState)
		{
			SelectOnActivity(data, playSwitchAnim: true);
		}
	}

	[AsyncStateMachine(typeof(_003CSelectOnActivity_003Ed__60))]
	private UniTask SelectOnActivity(ActivityBaseData data, bool playSwitchAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectOnActivity_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.playSwitchAnim = playSwitchAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectOnActivity_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BindToggleRedDot()
	{
	}

	private void UnBindToggleRedDot()
	{
	}

	private void OnActivityRedDotUpdate(int activityId)
	{
		RefreshRedDot(activityId);
		RefreshIndexRedDot();
		RefreshBubbleAndCheckTimer(activityId);
	}

	public void BindRedDotIds(int[] redDotIds)
	{
		foreach (int value in redDotIds)
		{
			RefreshRedDot(value);
		}
	}

	private void RefreshRedDot(int? activityId = null)
	{
		if (activityId.HasValue)
		{
			bool activityRedDotState = ActivityModel.Instance.GetActivityRedDotState(activityId.Value);
			RedDotStateMap[activityId.Value] = activityRedDotState;
			return;
		}
		foreach (ActivityBaseData activityData in ActivityDataList)
		{
			bool activityRedDotState2 = ActivityModel.Instance.GetActivityRedDotState(activityData.Id);
			RedDotStateMap[activityData.Id] = activityRedDotState2;
		}
	}

	private void RefreshIndexRedDot()
	{
		if (IsInRefreshTabItem || IsHideTabSidebar)
		{
			ItemRedDot = (null, null);
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < ActivityDataList.Count; i++)
		{
			int id = ActivityDataList[i].Id;
			if (RedDotStateMap.TryGetValue(id, out var value) & value)
			{
				list.Add(i);
			}
		}
		if (list.Count <= 0)
		{
			ItemRedDot = (null, null);
		}
		else
		{
			ItemRedDot = (SubViewTabLayout?.GetItemByIndex(list[0]), SubViewTabLayout?.GetItemByIndex(list[list.Count - 1]));
		}
	}

	private void RefreshBubbleAndCheckTimer(int activityId)
	{
		(SubViewTabLayout?.GetGenericLayout()?.GetLayoutItemByKey(activityId))?.RefreshBubbleAndCheckTimer();
	}

	private void RefreshAllBubbleAndCheckTimer()
	{
		List<ActivityPageSelectContent> list = SubViewTabLayout?.GetGenericLayout()?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (ActivityPageSelectContent item in list)
		{
			item.RefreshBubbleAndCheckTimer();
		}
	}

	private void RemoveAllBubbleTimer()
	{
		List<ActivityPageSelectContent> list = SubViewTabLayout?.GetGenericLayout()?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (ActivityPageSelectContent item in list)
		{
			item.RemoveBubbleTimer();
		}
	}

	private void OnScrollUpdateRedDot(FVector2D _)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		(UUIItem, UUIItem) itemRedDot = ItemRedDot;
		if (itemRedDot.Item1 == null || itemRedDot.Item2 == null)
		{
			UUIItem? item = BtnRedDot.Item1;
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = BtnRedDot.Item2;
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		else
		{
			EOutOfBoundsType val = SubViewTabLayout.IsItemInViewport(itemRedDot.Item1, 0.1f);
			EOutOfBoundsType val2 = SubViewTabLayout.IsItemInViewport(itemRedDot.Item2, 0.1f);
			BtnRedDot.Item1.SetUIActive((int)val == 1);
			BtnRedDot.Item2.SetUIActive((int)val2 == 2);
		}
	}

	private void OnSetActivityViewCurrency(IReadOnlyList<int> itemConfigList)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (itemConfigList.Count > 0)
		{
			CaptionItem?.SetCurrencyItemVisible(bVisible: true);
			int[] array = new int[itemConfigList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = itemConfigList[i];
			}
			PopupCaptionItem? captionItem = CaptionItem;
			if (captionItem != null)
			{
				UniTaskExtensions.Forget(captionItem.SetCurrencyItemList(array));
			}
		}
	}

	public UUIItem GetCaptionItemToggleRootItem()
	{
		return CaptionItem?.GetToggleRootItem();
	}

	public UUIItem? GetCaptionItemTitleIconRootItem()
	{
		return CaptionItem?.GetTitleIconRootItem();
	}

	private void OnChangeActivityViewNeedBlurState(bool state)
	{
		UiBlurBehaviour?.ChangeNeedBlurState(state);
	}

	[AsyncStateMachine(typeof(_003CRefreshTabPageItem_003Ed__75))]
	private UniTask RefreshTabPageItem(int tabId, bool playSwitchAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabPageItem_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tabId = tabId;
		obj.playSwitchAnim = playSwitchAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabPageItem_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ActivityViewChange(int activityId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (activityId <= 0)
		{
			return;
		}
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
		if (activityById != null && activityById.CheckIfInShowTime())
		{
			int? num = null;
			if (activityById.TimeType == EActivityTimeType.TimeLimit)
			{
				Activity value = activityById.LocalConfig.Value;
				num = value.FilterTabType;
			}
			else
			{
				num = 999;
			}
			SelectActivityIdMap[(EActivityTimeType)num.Value] = activityById.Id;
			if (num != CurrentSelectTabId)
			{
				SelectTabType(num.Value, bFireEvent: true);
			}
			else
			{
				RefreshTabPageItem(CurrentSelectTabId.Value, playSwitchAnim: true);
			}
		}
	}

	private void OnActivityViewRefresh(int activityId)
	{
		if (CurrentSelectActivityId == activityId)
		{
			CurrentShowingActivitySubView?.RefreshView();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshActivityContent_003Ed__78))]
	private UniTask RefreshActivityContent(bool playSwitchAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshActivityContent_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playSwitchAnim = playSwitchAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshActivityContent_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMainView(ActivityBaseData activityData)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		HelpId = activityData.GetHelpId();
		CaptionItem?.SetHelpBtnActive(HelpId != 0);
		ActivityTipsButton? tipsButton = TipsButton;
		Activity value;
		if (tipsButton != null)
		{
			value = activityData.LocalConfig.Value;
			tipsButton.SetActive(value.ShowPermanentTips);
		}
		value = activityData.LocalConfig.Value;
		bool hideTabSidebar = value.HideTabSidebar;
		((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).RootUIComp.Get().SetUIActive(!hideTabSidebar);
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(!hideTabSidebar);
		}
		IsHideTabSidebar = hideTabSidebar;
		RefreshTabIcon();
	}

	[AsyncStateMachine(typeof(_003CRefreshCaptionDecorationTag_003Ed__80))]
	private UniTask RefreshCaptionDecorationTag(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCaptionDecorationTag_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCaptionDecorationTag_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshBg_003Ed__81))]
	private UniTask RefreshBg(ActivityBaseData activityData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBg_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityData = activityData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBg_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSubView_003Ed__82))]
	private UniTask RefreshSubView(ActivityBaseData activityData, bool playSwitchAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubView_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityData = activityData;
		obj.playSwitchAnim = playSwitchAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubView_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnActivityUpdate(IReadOnlySet<int> _ = null)
	{
		Action value = () =>
		{
			UiManager.Instance.ResetToBattleView();
		};
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
		confirmBoxDataNew.FunctionMap[1] = value;
		confirmBoxDataNew.FunctionMap[0] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnPlaySequenceEventByStringParam(string name)
	{
		CurrentShowingActivitySubView?.PlaySubViewSequence(name);
	}

	private void UpdateListShowState(bool show, EActivityViewState state = EActivityViewState.Side, bool? blockClick = null)
	{
		ViewSaveStateSequence = new List<string>(ActivityViewStateSequence.Value[state]);
		if (show != ListShowInternal)
		{
			ListShowInternal = show;
			UiViewSequence.PlaySequence(show ? ViewSaveStateSequence[0] : ViewSaveStateSequence[1], blockClick == true);
			CurrentShowingActivitySubView?.OnCommonViewStateChange(show);
		}
		RefreshTabIcon();
	}

	public void RefreshTabIcon()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityModel.Instance.GetActivityById(CurrentSelectActivityId).LocalConfig;
		Activity value;
		string text;
		if (!ListShowInternal)
		{
			value = localConfig.Value;
			text = value.TabResource2;
		}
		else
		{
			value = localConfig.Value;
			text = value.TabResource;
		}
		string text2 = text;
		if (!string.IsNullOrEmpty(text2))
		{
			CaptionItem?.SetTitleIcon(text2);
		}
	}

	private void SetDebugText()
	{
		UUIText text = GetText(10);
		if (!GlobalData.IsPlayInEditor)
		{
			((UUIItem)text).SetUIActive(false);
		}
		else
		{
			((UUIItem)text).SetUIActive(true);
		}
	}

	private void RefreshDebugText(int activityId, ActivityType activityType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected I4, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		GetText(10).SetText($"DebugId: {activityId} {(int)activityType} {activityType}", true);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "BackToBattleViewBtn")
		{
			UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(GetRootActor(), TSubclassOf<UActorComponent>.op_Implicit(TsUiHomeHelper.StaticClass()), false);
			AActor val = ((componentInChildren != null) ? componentInChildren.GetOwner() : null);
			if (val == null)
			{
				return null;
			}
			UActorComponent componentInChildren2 = ULGUIBPLibrary.GetComponentInChildren(val, TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()), false);
			UActorComponent obj = ((componentInChildren2 is UUIButtonComponent) ? componentInChildren2 : null);
			UUIItem val2 = ((obj != null) ? ((ULGUIBehaviour)obj).GetRootComponent() : null);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		if (text == "FirstRecommendActivityTog")
		{
			UUIItem val3 = null;
			for (int i = 0; i < ActivityDataList.Count; i++)
			{
				ref Nullable localConfig = ref ActivityDataList[i].LocalConfig;
				if (localConfig.HasValue)
				{
					Activity valueOrDefault = localConfig.GetValueOrDefault();
					if (valueOrDefault.IsTabEffectNotice)
					{
						val3 = SubViewTabLayout.GetItemByIndex(i);
						SubViewTabLayout.ScrollTo(val3);
						break;
					}
				}
			}
			if (val3 == null)
			{
				return null;
			}
			return new UUIItem[2] { val3, val3 };
		}
		if (CurrentShowingActivitySubView == null)
		{
			return null;
		}
		return CurrentShowingActivitySubView.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	public bool IsPermanentTab(int tabId)
	{
		return tabId == 999;
	}

	public List<ActivityBaseData> FilterActivitiesByTabId(List<ActivityBaseData> activities, int tabId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsPermanentTab(tabId);
		List<ActivityBaseData> list = new List<ActivityBaseData>(activities.Count);
		foreach (ActivityBaseData activity in activities)
		{
			bool num;
			if (!flag)
			{
				if (activity.TimeType != EActivityTimeType.TimeLimit)
				{
					continue;
				}
				ref Nullable localConfig = ref activity.LocalConfig;
				if (!localConfig.HasValue)
				{
					continue;
				}
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				num = valueOrDefault.FilterTabType == tabId;
			}
			else
			{
				num = activity.TimeType == EActivityTimeType.Permanent;
			}
			if (num)
			{
				list.Add(activity);
			}
		}
		return list;
	}

	private void OnFilterDropDownSelect(int index, ActivityPermanentFilter data)
	{
		CurrentPermanentFilterId = data.Id;
		if (IsPermanentTab(CurrentSelectTabId.Value))
		{
			SetActivityTabId(CurrentSelectTabId.Value, manual: false);
			ActivityModel.Instance.SetActivityPermanentFilterId(CurrentPermanentFilterId);
		}
	}

	private void InitPermanentFilter()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActivityPermanentFilter> allActivityPermanentFilter = ActivityConfig.Instance.GetAllActivityPermanentFilter();
		if (allActivityPermanentFilter == null)
		{
			return;
		}
		IActivityCategoryTabData activityCategoryTabData = null;
		if (TabDataList != null)
		{
			for (int i = 0; i < TabDataList.Length; i++)
			{
				if (TabDataList[i].Id == 999)
				{
					activityCategoryTabData = TabDataList[i];
					break;
				}
			}
		}
		List<ActivityPermanentFilter> list = new List<ActivityPermanentFilter>();
		int num = -1;
		for (int j = 0; j < allActivityPermanentFilter.Count; j++)
		{
			ActivityPermanentFilter val = allActivityPermanentFilter[j];
			if (val.Id == 999)
			{
				num = j;
				break;
			}
		}
		if (num < 0)
		{
			throw new InvalidOperationException("Sequence contains no matching element");
		}
		list.Add(allActivityPermanentFilter[num]);
		if (activityCategoryTabData != null)
		{
			HashSet<int> hashSet = new HashSet<int>();
			List<ActivityBaseData> activities = activityCategoryTabData.Activities;
			if (activities != null)
			{
				foreach (ActivityBaseData item in activities)
				{
					Activity value = item.LocalConfig.Value;
					hashSet.Add(value.PermanentFilterType);
				}
			}
			foreach (ActivityPermanentFilter item2 in allActivityPermanentFilter)
			{
				ActivityPermanentFilter current2 = item2;
				if (current2.Id != 999 && hashSet.Contains(current2.Id))
				{
					list.Add(current2);
				}
			}
		}
		int num2 = list.FindIndex((ActivityPermanentFilter x) => x.Id == CurrentPermanentFilterId);
		if (num2 == -1)
		{
			num2 = 0;
		}
		FilterDropDown.InitScroll(list, (ActivityPermanentFilter tabCfg) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			ActivityPermanentFilter val2 = tabCfg;
			return new TableTextArgNew(val2.FilterName);
		}, num2);
	}
}
