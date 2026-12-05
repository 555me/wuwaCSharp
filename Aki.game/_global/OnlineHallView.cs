using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class OnlineHallView : UiTickViewBase
{
	private enum EOnlineHallViewComponents
	{
		BackBtn,
		PermissionsSettingBtn,
		TogFriend,
		FilterBtn,
		OnlineWorldList,
		OnlineWorldListItem,
		EmptyTips,
		SettingText,
		HallTopItem,
		TeamTopItem,
		TeamPlayerNumberText,
		MatchingItem,
		SearchUIDTextInput,
		UIDClearOrPasteBtn,
		FilterText,
		RefreshBtn,
		RefreshBtnText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFilterHallDataAndRefresh_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineHallView _003C_003E4__this;

		public IReadOnlyList<OnlineTeamData> data;

		private Awaiter<List<OnlineTeamData>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineHallView CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter<List<OnlineTeamData>> val;
				if (num != 0)
				{
					val = CS_0024_003C_003E8__locals6.GetFinalTeamData(data).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<OnlineTeamData>>, _003CFilterHallDataAndRefresh_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				List<OnlineTeamData> result = val.GetResult();
				CS_0024_003C_003E8__locals6.GetItem(6).SetUIActive(result.Count <= 0);
				if (CS_0024_003C_003E8__locals6.TeamLoopScroll != null)
				{
					CS_0024_003C_003E8__locals6.TeamLoopScroll.RefreshByData(result, keepContentPosition: false, () =>
					{
						if (CS_0024_003C_003E8__locals6.TeamLoopScroll.GetDisplayGridNum() > 0)
						{
							OnlineTeamItem onlineTeamItem = CS_0024_003C_003E8__locals6.TeamLoopScroll.UnsafeGetGridProxy(0);
							if (onlineTeamItem != null)
							{
								Log.Instance.Info((ELogModule)69, (ELogAuthor)5, "TeamLoopScroll_Item_Alpha:" + onlineTeamItem.GetRootItem().GetAlpha(), default(ReadOnlySpan<(string, object)>));
							}
						}
					}, playGridAnim: true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetFinalHallData_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<OnlineHallData>> _003C_003Et__builder;

		public IReadOnlyList<OnlineHallData> data;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<OnlineHallData> result2;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = KuroSdkModel.Instance.GetSdkBlockUserMap().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CGetFinalHallData_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				if (data != null)
				{
					List<OnlineHallData> list = new List<OnlineHallData>();
					IEnumerator<OnlineHallData> enumerator = data.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							OnlineHallData current = enumerator.Current;
							if (current.GetIfCanShowInHallList(result))
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					result2 = list;
				}
				else
				{
					result2 = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CGetFinalTeamData_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<OnlineTeamData>> _003C_003Et__builder;

		public IReadOnlyList<OnlineTeamData> data;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<OnlineTeamData> result2;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = KuroSdkModel.Instance.GetSdkBlockUserMap().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CGetFinalTeamData_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				List<OnlineTeamData> list = new List<OnlineTeamData>();
				IEnumerator<OnlineTeamData> enumerator = data.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						OnlineTeamData current = enumerator.Current;
						if (current.GetIfCanShowInHallList(result))
						{
							list.Add(current);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				result2 = list;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineHallView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineHallView onlineHallView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fe;
					}
					if (OnlineModel.Instance.GetIsTeamModel())
					{
						goto IL_0087;
					}
					val2 = OnlineController.Instance.RefreshWorldList().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				goto IL_0087;
				IL_00fe:
				val.GetResult();
				onlineHallView.MatchingCountDown.SetUiActive(visibility: false);
				onlineHallView.InitWorldList();
				goto end_IL_000e;
				IL_0087:
				onlineHallView.MatchingCountDown = new InstanceDungeonMatchingCountDown();
				UniTask val3 = onlineHallView.MatchingCountDown.CreateByActorAsync(((UActorComponent)onlineHallView.GetItem(11)).GetOwner());
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_00fe;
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
	private struct _003COnRefreshHallList_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineHallView _003C_003E4__this;

		public IReadOnlyList<OnlineHallData> data;

		private Awaiter<List<OnlineHallData>?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineHallView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter<List<OnlineHallData>> val;
				if (num != 0)
				{
					val = CS_0024_003C_003E8__locals7.GetFinalHallData(data).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<OnlineHallData>>, _003COnRefreshHallList_003Ed__21>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				List<OnlineHallData> result = val.GetResult();
				UUIItem item = CS_0024_003C_003E8__locals7.GetItem(6);
				UUIItem val2 = ((ULGUIBehaviour)CS_0024_003C_003E8__locals7.GetLoopScrollViewComponent(4)).RootUIComp.Get();
				if (result == null || result.Count <= 0)
				{
					item.SetUIActive(true);
					val2.SetUIActive(false);
				}
				else
				{
					val2.SetUIActive(true);
					item.SetUIActive(false);
					if (CS_0024_003C_003E8__locals7.HallLoopScroll != null)
					{
						CS_0024_003C_003E8__locals7.HallLoopScroll.RefreshByData(result, keepContentPosition: false, () =>
						{
							if (CS_0024_003C_003E8__locals7.HallLoopScroll.GetDisplayGridNum() > 0)
							{
								OnlineHallItem onlineHallItem = CS_0024_003C_003E8__locals7.HallLoopScroll.UnsafeGetGridProxy(0);
								if (onlineHallItem != null)
								{
									Log.Instance.Info((ELogModule)69, (ELogAuthor)5, "HallLoopScroll_Item_Alpha:" + onlineHallItem.GetRootItem().GetAlpha(), default(ReadOnlySpan<(string, object)>));
								}
							}
						}, playGridAnim: true);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTeamTitleText_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineHallView _003C_003E4__this;

		private Awaiter<List<OnlineTeamData>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineHallView onlineHallView = _003C_003E4__this;
			try
			{
				Awaiter<List<OnlineTeamData>> val;
				if (num != 0)
				{
					val = onlineHallView.GetFinalTeamData(OnlineModel.Instance.GetTeamList()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<OnlineTeamData>>, _003CRefreshTeamTitleText_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				List<OnlineTeamData> result = val.GetResult();
				UUIItem item = onlineHallView.GetItem(9);
				UUIText? text = onlineHallView.GetText(10);
				item.SetUIActive(true);
				text.SetText(result.Count + "/" + OnlineModel.Instance.TeamMaxSize, true);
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

	private const int REFERSH_BTN_CD = 5;

	private LoopScrollView<OnlineHallItem, OnlineHallData>? HallLoopScroll;

	private LoopScrollView<OnlineTeamItem, OnlineTeamData>? TeamLoopScroll;

	private InstanceDungeonMatchingCountDown? MatchingCountDown;

	private ButtonAndSpriteItem? FunctionButtonItem;

	private int NextCanClickRefreshBtnLeftTime;

	private TimerHandle? RefreshBtnHandle;

	public OnlineHallView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCloseBtn));
		num++;
		span2[num] = (1, new Action(OnClickPermissionBtn));
		num++;
		span2[num] = (3, new Action(OnClickSearchConfirmBtn));
		num++;
		span2[num] = (15, new Action(OnClickRefreshBtnBtn));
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

	protected override void OnStart()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		InitTitle();
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(false);
			RefreshTeamList(OnlineModel.Instance.GetTeamList());
		}
		else
		{
			RefreshHallList(OnlineModel.Instance.StrangerWorld);
		}
		OnlineModel.Instance.SetHallShowCanJoin(isShow: false);
		OnlineModel.Instance.SetHallShowFriend(isShow: false);
		OnlineModel.Instance.HallViewIsShowSearching = false;
		OnRefreshPermissionsSetting();
		FriendModel.Instance.ShowingView = ViewInfo.Name;
		bool flag = !Info.Instance.IsHomeConsolePlatform();
		if (flag)
		{
			FunctionButtonItem = new ButtonAndSpriteItem(GetItem(13));
			FunctionButtonItem.BindCallback(OnClickClearSearchInputBtn);
		}
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		GetInputText(12).OnTextChange.Bind((Action<string>)SetClearOrPaste);
		SetClearOrPaste(null);
		RefreshFilterText();
		LguiUtil.Instance.SetLocalTextNew(GetText(16), "OnlineHallViewRefreshBtnNormal");
		KuroSdkController.Instance.RefreshOnlineHallActivity();
	}

	protected override void OnAfterShow()
	{
		MatchingCountDown.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		MatchingCountDown.BindOnClickBtnCancelMatching(() =>
		{
			MatchingCountDown?.PlayAnimation("Close");
			InstanceDungeonEntranceController.Instance.CancelMatchRequest();
		});
		MatchingCountDown?.BindOnAfterCloseAnimation((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				MatchingCountDown?.SetUiActive(visibility: false);
			}
		});
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			MatchingCountDown?.PlayAnimation("Start");
			MatchingCountDown.StartTimer();
		}
	}

	protected override void OnBeforeDestroy()
	{
		GetExtendToggle(2).OnStateChange.Remove((Action<EToggleState>)OnToggleFriendClicked);
		HallLoopScroll = null;
		TeamLoopScroll = null;
		MatchingCountDown = null;
		RemoveRefreshBtnHandle();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshPermissionsSetting, (Action)OnRefreshPermissionsSetting);
		EventSystem.Instance.Add(EEventName.OnRefreshWorldList, (Action)OnRefreshWorldList);
		EventSystem.Instance.Add(EEventName.OnRefreshOnlineTeamList, (Action)OnRefreshTeamList);
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Add(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
		EventSystem.Instance.Add<int>(EEventName.OnSearchWorld, CallBackSearchWorld);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshPermissionsSetting, (Action)OnRefreshPermissionsSetting);
		EventSystem.Instance.Remove(EEventName.OnRefreshWorldList, (Action)OnRefreshWorldList);
		EventSystem.Instance.Remove(EEventName.OnRefreshOnlineTeamList, (Action)OnRefreshTeamList);
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Remove(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
		EventSystem.Instance.Remove(EEventName.OnSearchWorld, (Delegate)new Action<int>(CallBackSearchWorld));
	}

	private void InitTitle()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			GetItem(8).SetUIActive(false);
			UniTaskExtensions.Forget(RefreshTeamTitleText());
			bool isMyTeam = OnlineModel.Instance.GetIsMyTeam();
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(isMyTeam);
			}
		}
		else
		{
			GetExtendToggle(2).OnStateChange.Add((Action<EToggleState>)OnToggleFriendClicked);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTeamTitleText_003Ed__17))]
	private UniTask RefreshTeamTitleText()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTeamTitleText_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTeamTitleText_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitWorldList()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(4);
		if (!OnlineModel.Instance.GetIsTeamModel())
		{
			AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
			AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
			HallLoopScroll = new LoopScrollView<OnlineHallItem, OnlineHallData>(loopScrollViewComponent, gridActor, ProxyCreateHallItemFunction, isAsync: true);
		}
		else
		{
			AActor owner2 = ((UActorComponent)GetItem(5)).GetOwner();
			AUIBaseActor gridActor2 = (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
			TeamLoopScroll = new LoopScrollView<OnlineTeamItem, OnlineTeamData>(loopScrollViewComponent, gridActor2, ProxyCreateTeamItemFunction, isAsync: true);
		}
	}

	[AsyncStateMachine(typeof(_003CGetFinalHallData_003Ed__19))]
	private UniTask<List<OnlineHallData>?> GetFinalHallData(IReadOnlyList<OnlineHallData>? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetFinalHallData_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<OnlineHallData>>.Create();
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetFinalHallData_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshHallList(IReadOnlyList<OnlineHallData>? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OnRefreshHallList(data));
	}

	[AsyncStateMachine(typeof(_003COnRefreshHallList_003Ed__21))]
	private UniTask OnRefreshHallList(IReadOnlyList<OnlineHallData>? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnRefreshHallList_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRefreshHallList_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetFinalTeamData_003Ed__22))]
	private UniTask<List<OnlineTeamData>> GetFinalTeamData(IReadOnlyList<OnlineTeamData> data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetFinalTeamData_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<OnlineTeamData>>.Create();
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetFinalTeamData_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFilterHallDataAndRefresh_003Ed__23))]
	private UniTask FilterHallDataAndRefresh(IReadOnlyList<OnlineTeamData> data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFilterHallDataAndRefresh_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFilterHallDataAndRefresh_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTeamList(IReadOnlyList<OnlineTeamData> data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(FilterHallDataAndRefresh(data));
	}

	private void RefreshFilterText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(14), OnlineModel.Instance.HallViewIsShowSearching ? "Online_ResetSearch" : "Online_Search");
	}

	private OnlineHallItem ProxyCreateHallItemFunction()
	{
		return new OnlineHallItem(ViewInfo.Name);
	}

	private OnlineTeamItem ProxyCreateTeamItemFunction()
	{
		return new OnlineTeamItem();
	}

	private void OnToggleFriendClicked(EToggleState state)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		OnlineModel.Instance.HallViewIsShowSearching = false;
		GetInputText(12).SetText("", false);
		SetClearOrPaste(null);
		RefreshFilterText();
		if ((int)state == 1)
		{
			OnlineModel.Instance.SetHallShowFriend(isShow: true);
			IReadOnlyList<OnlineHallData> data;
			if (!OnlineModel.Instance.ShowCanJoin)
			{
				data = OnlineModel.Instance.FriendWorld;
			}
			else
			{
				IReadOnlyList<OnlineHallData> canJoinFormFriend = OnlineModel.Instance.GetCanJoinFormFriend();
				data = canJoinFormFriend;
			}
			RefreshHallList(data);
		}
		if ((int)state == 0)
		{
			OnlineModel.Instance.SetHallShowFriend(isShow: false);
			IReadOnlyList<OnlineHallData> data2;
			if (!OnlineModel.Instance.ShowCanJoin)
			{
				data2 = OnlineModel.Instance.StrangerWorld;
			}
			else
			{
				IReadOnlyList<OnlineHallData> canJoinFormFriend = OnlineModel.Instance.GetCanJoinFormStranger();
				data2 = canJoinFormFriend;
			}
			RefreshHallList(data2);
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickPermissionBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.OnlineSettingView);
	}

	private void OnRefreshPermissionsSetting()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		UUIText text = GetText(7);
		string textTableId = "PermissionsSetting_" + (int)OnlineModel.Instance.CurrentPermissionsSetting;
		LguiUtil.Instance.SetLocalText(text, textTableId);
		KuroSdkController.Instance.RefreshOnlineHallActivity();
	}

	private void OnRefreshWorldList()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)GetExtendToggle(2).ToggleState == 1)
		{
			RefreshHallList(OnlineModel.Instance.FriendWorld);
		}
		else
		{
			RefreshHallList(OnlineModel.Instance.StrangerWorld);
		}
	}

	private void OnRefreshTeamList()
	{
		RefreshTeamList(OnlineModel.Instance.GetTeamList());
		InitTitle();
	}

	private void OnMatchingChange()
	{
		switch (InstanceDungeonEntranceModel.Instance.GetMatchingState())
		{
		case EInstanceMatchState.Default:
		{
			InstanceDungeonMatchingCountDown? matchingCountDown2 = MatchingCountDown;
			if (matchingCountDown2 != null && matchingCountDown2.GetActive())
			{
				MatchingCountDown?.PlayAnimation("Close");
			}
			break;
		}
		case EInstanceMatchState.MatchConfirm:
		{
			InstanceDungeonMatchingCountDown? matchingCountDown = MatchingCountDown;
			if (matchingCountDown != null && matchingCountDown.GetActive())
			{
				MatchingCountDown?.PlayAnimation("Close");
			}
			break;
		}
		case EInstanceMatchState.Matching:
			MatchingCountDown?.PlayAnimation("Start");
			MatchingCountDown.SetMatchingTime(0);
			MatchingCountDown.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
			MatchingCountDown.StartTimer();
			break;
		}
	}

	private void OnMatchingBegin()
	{
		MatchingCountDown?.PlayAnimation("Start");
		MatchingCountDown.SetMatchingTime(0);
		MatchingCountDown.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		MatchingCountDown.StartTimer();
	}

	private void SetClearOrPaste(string? _)
	{
		if (FunctionButtonItem != null)
		{
			if (GetInputText(12).GetText() == "")
			{
				FunctionButtonItem.RefreshSprite("SP_Paste");
			}
			else
			{
				FunctionButtonItem.RefreshSprite("SP_Clear");
			}
		}
	}

	private void OnClickClearSearchInputBtn()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		UUITextInputComponent inputText = GetInputText(12);
		if (inputText.GetText() == "")
		{
			if (Platform.Instance.IsCloudGame())
			{
				string pasteTarget = "";
				string pasteTargetRef = string.Empty;
				UKuroCloudGameWrapper.ClipBoardPaste();
				TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					ULGUIBPLibrary.ClipBoardPaste(ref pasteTargetRef);
					pasteTarget = pasteTargetRef;
					inputText.SetText(pasteTarget, false);
				}), 200f, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				string text = "";
				string empty = string.Empty;
				ULGUIBPLibrary.ClipBoardPaste(ref empty);
				text = empty;
				inputText.SetText(text, false);
			}
		}
		else
		{
			inputText.SetText("", false);
		}
		SetClearOrPaste(null);
	}

	private void OnClickSearchConfirmBtn()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		if (!OnlineModel.Instance.HallViewIsShowSearching)
		{
			string text = GetInputText(12).GetText();
			if (text.Length > 0)
			{
				OnlineController.Instance.LobbyQueryPlayersRequest(int.Parse(text));
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("OnlineUserIdIsNull");
			}
		}
		else
		{
			OnlineModel.Instance.HallViewIsShowSearching = false;
			((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(true);
			GetInputText(12).SetText("", false);
			SetClearOrPaste(null);
			RefreshFilterText();
			RefreshHallList(((int)GetExtendToggle(2).ToggleState == 1) ? OnlineModel.Instance.FriendWorld : OnlineModel.Instance.StrangerWorld);
		}
	}

	private void OnClickRefreshBtnBtn()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (NextCanClickRefreshBtnLeftTime > 0)
		{
			return;
		}
		NextCanClickRefreshBtnLeftTime = 5;
		UUIButtonComponent refreshBtn = GetButton(15);
		((UUISelectableComponent)refreshBtn).SetSelfInteractive(false);
		RemoveRefreshBtnHandle();
		UUIText text = GetText(16);
		LguiUtil.Instance.SetLocalTextNew(text, "OnlineHallViewRefreshBtnCd", new _003C_003Ez__ReadOnlySingleElementList<object>(NextCanClickRefreshBtnLeftTime.ToString()));
		RefreshBtnHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			NextCanClickRefreshBtnLeftTime--;
			if (NextCanClickRefreshBtnLeftTime <= 0)
			{
				((UUISelectableComponent)refreshBtn).SetSelfInteractive(true);
				RemoveRefreshBtnHandle();
				LguiUtil.Instance.SetLocalTextNew(text, "OnlineHallViewRefreshBtnNormal");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "OnlineHallViewRefreshBtnCd", new _003C_003Ez__ReadOnlySingleElementList<object>(NextCanClickRefreshBtnLeftTime.ToString()));
			}
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(OnlineController.Instance.RefreshWorldList(), (Action<bool>)((bool isSuccess) =>
		{
			if (!isSuccess)
			{
				LoopScrollView<OnlineHallItem, OnlineHallData>? hallLoopScroll = HallLoopScroll;
				if (hallLoopScroll != null)
				{
					UUIInturnAnimController uiAnimController = hallLoopScroll.GetUiAnimController();
					if (uiAnimController != null)
					{
						uiAnimController.Play("Start", -1, false);
					}
				}
			}
		})));
	}

	private void RemoveRefreshBtnHandle()
	{
		if (RefreshBtnHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshBtnHandle);
		}
		RefreshBtnHandle = null;
	}

	private void CallBackSearchWorld(int i)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(false);
		IReadOnlyList<OnlineHallData> searchResult = OnlineModel.Instance.SearchResult;
		if (searchResult != null)
		{
			RefreshHallList(searchResult);
			OnlineModel.Instance.HallViewIsShowSearching = true;
		}
		RefreshFilterText();
	}
}
