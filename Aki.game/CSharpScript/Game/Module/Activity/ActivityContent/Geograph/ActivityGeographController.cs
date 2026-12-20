using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

[Controller(0)]
public class ActivityGeographController : ActivityControllerBase
{
	internal enum RoundOperation
	{
		Enter = 1,
		Leave,
		Retake,
		ConfirmHintCircle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeMapWithMaskAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGeographController _003C_003E4__this;

		public WorldMapView mapView;

		public int mapId;

		public ActivityGeographDefine.GeographMapEntrancePanelParam panelParams;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGeographController activityGeographController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					val2 = activityGeographController.OpenChangeMapMaskAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CChangeMapWithMaskAsync_003Ed__35>(ref val2, ref this);
						return;
					}
					goto IL_0078;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fc;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0175;
					}
					IL_0175:
					val.GetResult();
					break;
					IL_0078:
					if (val2.GetResult())
					{
						val3 = mapView.ChangeWorldMapAsync(CreateChangeMapParams(mapId, panelParams.LevelId));
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapWithMaskAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_00fc;
					}
					goto end_IL_000e;
					IL_00fc:
					val.GetResult();
					if (mapView.GetCurrentExtraUiPanel() is GeographMapEntrancePanel geographMapEntrancePanel)
					{
						val3 = geographMapEntrancePanel.SwitchLevelAsync(panelParams);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapWithMaskAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0175;
					}
					EventSystem.Instance.Emit(EEventName.OpenExtraUiFromMap, EWorldMapExtraUiPanelName.Geograph, (object)panelParams);
					break;
				}
				activityGeographController.CloseChangeMapMask();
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
	private struct _003COpenChangeMapMaskAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityGeographController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected Obj, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGeographController CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				if (!CS_0024_003C_003E8__locals5.IsEnterMaskOpen && !CS_0024_003C_003E8__locals5.IsChangeMapMaskOpen)
				{
					CS_0024_003C_003E8__locals5.IsChangeMapMaskOpen = true;
					CS_0024_003C_003E8__locals5.ChangeMapMaskTimeoutTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals5.CloseChangeMapMask();
					}), 10000f, (Stat)null, "GeographChangeMap", true, 1f);
					UniTask val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.GeographEnter, ELoadingPerform.CameraFade, "GeographChangeMap", 0.2f);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChangeMapMaskAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				result = false;
				goto end_IL_000e;
				IL_00d3:
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003COpenGeographMainView_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public int selectLevelId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int? result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f2;
				}
				if (ActivityGeographModel.Instance.MarkFirstUnlockRead())
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityGeographModel.Instance.ActivityId);
				}
				ActivityGeographDefine.GeographMainViewOpenParam param = new ActivityGeographDefine.GeographMainViewOpenParam
				{
					SelectLevelId = selectLevelId
				};
				if (!UiManager.Instance.IsViewShow(EUiViewName.GeographMainView))
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.GeographMainView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenGeographMainView_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				}
				ActivityGeographModel.Instance.SetCurrentSelectLevelId(selectLevelId);
				EventSystem.Instance.Emit(EEventName.GeographLevelUpdate, selectLevelId);
				result = null;
				goto end_IL_0007;
				IL_00f2:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003COpenMainViewOverMapAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGeographController _003C_003E4__this;

		public int levelId;

		private Awaiter<int?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGeographController activityGeographController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val3;
				Awaiter val2;
				Awaiter<int?> val;
				UiViewBase viewByName;
				switch (num)
				{
				default:
					if (!UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
					{
						val = activityGeographController.OpenGeographMainView(levelId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenMainViewOverMapAsync_003Ed__45>(ref val, ref this);
							return;
						}
						goto IL_0096;
					}
					if (UiManager.Instance.IsViewHide(EUiViewName.GeographMainView))
					{
						val3 = UiManager.Instance.CloseViewAsync(EUiViewName.GeographMainView).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenMainViewOverMapAsync_003Ed__45>(ref val3, ref this);
							return;
						}
						goto IL_011f;
					}
					goto IL_0127;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b8;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01bf:
					val = UiManager.Instance.OpenViewAsync(EUiViewName.GeographMainView, new ActivityGeographDefine.GeographMainViewOpenParam
					{
						SelectLevelId = levelId
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenMainViewOverMapAsync_003Ed__45>(ref val, ref this);
						return;
					}
					break;
					IL_0127:
					viewByName = UiManager.Instance.GetViewByName(EUiViewName.WorldMapView);
					if (viewByName != null)
					{
						viewByName.SkipReleaseScene = true;
					}
					if (viewByName is WorldMapView worldMapView && worldMapView.GetCurrentExtraUiPanel() is GeographMapEntrancePanel geographMapEntrancePanel)
					{
						UniTask val4 = geographMapEntrancePanel.CloseWithSequenceAsync();
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenMainViewOverMapAsync_003Ed__45>(ref val2, ref this);
							return;
						}
						goto IL_01b8;
					}
					goto IL_01bf;
					IL_0096:
					val.GetResult();
					activityGeographController.IsOpeningMainViewOverMap = false;
					goto end_IL_000e;
					IL_011f:
					val3.GetResult();
					goto IL_0127;
					IL_01b8:
					val2.GetResult();
					goto IL_01bf;
				}
				val.GetResult();
				activityGeographController.IsOpeningMainViewOverMap = false;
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
	private struct _003CReopenRetainedMapAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int mapId;

		public ActivityGeographController _003C_003E4__this;

		public ActivityGeographDefine.GeographMapEntrancePanelParam panelParams;

		private bool _003CneedChangeMap_003E5__2;

		private bool _003CmaskOpened_003E5__3;

		private WorldMapView _003CmapView_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGeographController activityGeographController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				bool result;
				UniTask val3;
				switch (num)
				{
				default:
					_003CneedChangeMap_003E5__2 = mapId != 0 && mapId != WorldMapModel.Instance.CurrentWorldMapConfigId;
					val2 = activityGeographController.OpenChangeMapMaskAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CReopenRetainedMapAsync_003Ed__34>(ref val2, ref this);
						return;
					}
					goto IL_00a1;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0160;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_022c;
					}
					IL_00a1:
					result = val2.GetResult();
					_003CmaskOpened_003E5__3 = result;
					UiManager.Instance.CloseAllPopView();
					_003CmapView_003E5__4 = UiManager.Instance.GetViewByName(EUiViewName.WorldMapView) as WorldMapView;
					if (_003CmapView_003E5__4?.GetCurrentExtraUiPanel() is GeographMapEntrancePanel geographMapEntrancePanel)
					{
						geographMapEntrancePanel.PrepareLevel(panelParams);
					}
					val3 = UiManager.Instance.NormalResetToViewAsync(EUiViewName.WorldMapView, callJs: false);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReopenRetainedMapAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0160;
					IL_0160:
					val.GetResult();
					if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
					{
						if (!((_003CmapView_003E5__4 != null) & _003CneedChangeMap_003E5__2))
						{
							break;
						}
						val3 = _003CmapView_003E5__4.ChangeWorldMapAsync(CreateChangeMapParams(mapId, panelParams.LevelId));
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReopenRetainedMapAsync_003Ed__34>(ref val, ref this);
							return;
						}
						goto IL_022c;
					}
					if (_003CmaskOpened_003E5__3)
					{
						activityGeographController.CloseChangeMapMask();
					}
					activityGeographController.IsReopeningRetainedMap = false;
					activityGeographController.OpenMapWithMask(mapId, panelParams);
					goto end_IL_000e;
					IL_022c:
					val.GetResult();
					break;
				}
				EventSystem.Instance.Emit(EEventName.OpenExtraUiFromMap, EWorldMapExtraUiPanelName.Geograph, (object)panelParams);
				if (_003CmaskOpened_003E5__3)
				{
					activityGeographController.CloseChangeMapMask();
				}
				activityGeographController.IsReopeningRetainedMap = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmapView_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmapView_003E5__4 = null;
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
	private struct _003CTryShowPhotoTaskItemAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem parent;

		public string previewImagePath;

		private GeographPhotoItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				}
				if (parent != null)
				{
					bool flag = !string.IsNullOrEmpty(previewImagePath);
					parent.SetUIActive(flag);
					if (flag)
					{
						_003Citem_003E5__2 = new GeographPhotoItem();
						UniTask val2 = _003Citem_003E5__2.InitAsync("UiItem_PhotoTaskPhotoActivityItem", parent);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryShowPhotoTaskItemAsync_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_00ac;
					}
				}
				goto end_IL_0007;
				IL_00ac:
				val.GetResult();
				_003Citem_003E5__2.SetPhotoPath(previewImagePath);
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private ActivityGeographData? ActivityGeographData;

	private const string EnterMaskContext = "GeographEnterGameplayMap";

	private const float EnterMaskFadeInTime = 0.2f;

	private const float EnterMaskFadeOutTime = 0.2f;

	private const float EnterMaskTimeout = 10000f;

	private bool IsEnterMaskOpen;

	private TimerHandle? EnterMaskTimeoutTimer;

	private bool IsOpeningMainViewOverMap;

	private bool IsReopeningRetainedMap;

	private const string ChangeMapMaskContext = "GeographChangeMap";

	private bool IsChangeMapMaskOpen;

	private TimerHandle? ChangeMapMaskTimeoutTimer;

	private const string ExitMaskContext = "GeographExitToActivityCenter";

	private const float ExitMaskFadeInTime = 0.2f;

	private const float ExitMaskFadeOutTime = 0.2f;

	private const float ExitMaskTimeout = 10000f;

	private bool IsExitMaskOpen;

	private TimerHandle? ExitMaskTimeoutTimer;

	private static ActivityGeographController? _Instance;

	public static ActivityGeographController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24779, (Action<IMessage, CallbackStatus>)OnLevelUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24779);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		int num = ActivityGeographData?.Id ?? 0;
		if (num != 0 && closeActivities.Contains(num) && (UiManager.Instance.IsViewOpen(EUiViewName.WorldMapView) || UiManager.Instance.IsViewHide(EUiViewName.WorldMapView)))
		{
			UiManager.Instance.ResetToBattleView();
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<int?>(OpenGeographMainView());
	}

	public bool TryBlockInMultiplayer()
	{
		if (!OnlineModel.Instance.GetIsTeamModel() && !GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("Geograph_Prohibit_Multi");
		return true;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_PhotoActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewGeograph();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return ActivityGeographData = new ActivityGeographData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COpenGeographMainView_003Ed__29))]
	public UniTask<int?> OpenGeographMainView(int selectLevelId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenGeographMainView_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj.selectLevelId = selectLevelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenGeographMainView_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenResultView(int levelId, bool useCurrentPhoto = false)
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		UiManager.Instance.OpenView(EUiViewName.GeographResultView, new ActivityGeographDefine.GeographResultViewOpenParam
		{
			LevelId = levelId,
			PhotoSessionId = (useCurrentPhoto ? instance.PhotoSessionId : 0),
			PhotoTexture = (useCurrentPhoto ? instance.LastPhotoTexture : null)
		});
	}

	[AsyncStateMachine(typeof(_003CTryShowPhotoTaskItemAsync_003Ed__31))]
	public UniTask TryShowPhotoTaskItemAsync(UUIItem? parent, string? previewImagePath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryShowPhotoTaskItemAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.parent = parent;
		obj.previewImagePath = previewImagePath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryShowPhotoTaskItemAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnPhotoSaveViewOpened(int sessionId, bool opened, bool judgement)
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		if (sessionId == instance.PhotoSessionId)
		{
			if (!opened || !judgement || instance.LastPhotoTexture == null)
			{
				instance.ReleasePhotoSession(sessionId);
			}
			else
			{
				instance.IsAwaitingPhotoResult = true;
			}
		}
	}

	public void OpenGeographMap(int levelId)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (TryBlockInMultiplayer())
		{
			return;
		}
		ActivityGeographModel.Instance.IsAwaitingPhotoResult = false;
		ActivityGeographDefine.GeographMapEntrancePanelParam geographMapEntrancePanelParam = new ActivityGeographDefine.GeographMapEntrancePanelParam
		{
			LevelId = levelId
		};
		int mapId = ActivityGeographConfig.Instance.GetMapId(levelId);
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
		{
			if (mapId != 0 && mapId != WorldMapModel.Instance.CurrentWorldMapConfigId && UiManager.Instance.GetViewByName(EUiViewName.WorldMapView) is WorldMapView mapView)
			{
				UniTaskExtensions.Forget(ChangeMapWithMaskAsync(mapView, mapId, geographMapEntrancePanelParam));
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OpenExtraUiFromMap, EWorldMapExtraUiPanelName.Geograph, (object)geographMapEntrancePanelParam);
			}
		}
		else if (UiManager.Instance.IsViewHide(EUiViewName.WorldMapView))
		{
			if (!IsReopeningRetainedMap)
			{
				IsReopeningRetainedMap = true;
				UniTaskExtensions.Forget(ReopenRetainedMapAsync(mapId, geographMapEntrancePanelParam));
			}
		}
		else
		{
			OpenMapWithMask(mapId, geographMapEntrancePanelParam);
		}
	}

	[AsyncStateMachine(typeof(_003CReopenRetainedMapAsync_003Ed__34))]
	private UniTask ReopenRetainedMapAsync(int mapId, ActivityGeographDefine.GeographMapEntrancePanelParam panelParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CReopenRetainedMapAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.panelParams = panelParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReopenRetainedMapAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeMapWithMaskAsync_003Ed__35))]
	private UniTask ChangeMapWithMaskAsync(WorldMapView mapView, int mapId, ActivityGeographDefine.GeographMapEntrancePanelParam panelParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapWithMaskAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapView = mapView;
		obj.mapId = mapId;
		obj.panelParams = panelParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapWithMaskAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static WorldMapChangeMapParams CreateChangeMapParams(int mapId, int levelId)
	{
		return new WorldMapChangeMapParams
		{
			MarkId = 0,
			MarkType = EMarkType.GeographAnswer,
			MapId = mapId,
			AreaId = ActivityGeographConfig.Instance.GetAreaId(levelId),
			Focal = false,
			FocusTween = false
		};
	}

	[AsyncStateMachine(typeof(_003COpenChangeMapMaskAsync_003Ed__37))]
	private UniTask<bool> OpenChangeMapMaskAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenChangeMapMaskAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenChangeMapMaskAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CloseChangeMapMask()
	{
		if (IsChangeMapMaskOpen)
		{
			IsChangeMapMaskOpen = false;
			if (ChangeMapMaskTimeoutTimer != null)
			{
				TimerSystem.RealTimeInstance.Remove(ChangeMapMaskTimeoutTimer);
				ChangeMapMaskTimeoutTimer = null;
			}
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.GeographEnter, "GeographChangeMap", null, 0.2f);
		}
	}

	private void OpenMapWithMask(int mapId, ActivityGeographDefine.GeographMapEntrancePanelParam panelParams)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		if (!IsEnterMaskOpen)
		{
			IsEnterMaskOpen = true;
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.GeographEnter, ELoadingPerform.CameraFade, "GeographEnterGameplayMap", () =>
			{
				OpenMapAfterMaskShown(mapId, panelParams);
			}, 0.2f);
			EnterMaskTimeoutTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
			{
				CloseEnterMask();
			}), 10000f, (Stat)null, "GeographEnterGameplayMap", true, 1f);
		}
	}

	private void OpenMapAfterMaskShown(int mapId, ActivityGeographDefine.GeographMapEntrancePanelParam panelParams)
	{
		EventSystem.Instance.Add<EWorldMapExtraUiPanelName>(EEventName.OnWorldMapExtraUiOpen, OnEnterMaskPanelOpened);
		float num = 1f;
		Vector2D startMapPosition = GetStartMapPosition(panelParams.LevelId, num);
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MapId = mapId,
			AreaId = ActivityGeographConfig.Instance.GetAreaId(panelParams.LevelId),
			StartWorldPosition = startMapPosition,
			StartScale = ((startMapPosition != null) ? new float?(num) : ((float?)null)),
			SkipToExtraUiName = EWorldMapExtraUiPanelName.Geograph,
			SkipToExtraUiParam = panelParams
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data, (bool success, int _) =>
		{
			if (!success)
			{
				CloseEnterMask();
			}
		});
	}

	private static Vector2D? GetStartMapPosition(int levelId, float mapScale)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		GeographVector2DInt? defaultOpenPoint = ActivityGeographConfig.Instance.GetDefaultOpenPoint(levelId);
		if (!defaultOpenPoint.HasValue)
		{
			return null;
		}
		FVector2D val = GeographUiUtil.WorldToMapUi(defaultOpenPoint.Value.X, defaultOpenPoint.Value.Y);
		return Vector2D.Create((double)((0f - val.X) * mapScale), (double)((0f - val.Y) * mapScale));
	}

	private void OnEnterMaskPanelOpened(EWorldMapExtraUiPanelName panelName)
	{
		if (panelName == EWorldMapExtraUiPanelName.Geograph)
		{
			CloseEnterMask();
		}
	}

	private void CloseEnterMask()
	{
		if (IsEnterMaskOpen)
		{
			IsEnterMaskOpen = false;
			EventSystem.Instance.Remove<EWorldMapExtraUiPanelName>(EEventName.OnWorldMapExtraUiOpen, OnEnterMaskPanelOpened);
			if (EnterMaskTimeoutTimer != null)
			{
				TimerSystem.RealTimeInstance.Remove(EnterMaskTimeoutTimer);
				EnterMaskTimeoutTimer = null;
			}
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.GeographEnter, "GeographEnterGameplayMap", null, 0.2f);
		}
	}

	public void ExitGameplayMapToMainView(int levelId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOpeningMainViewOverMap)
		{
			IsOpeningMainViewOverMap = true;
			UniTaskExtensions.Forget(OpenMainViewOverMapAsync(levelId));
		}
	}

	[AsyncStateMachine(typeof(_003COpenMainViewOverMapAsync_003Ed__45))]
	private UniTask OpenMainViewOverMapAsync(int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMainViewOverMapAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMainViewOverMapAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ExitActivityOrMap()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.WorldMapView) || UiManager.Instance.IsViewHide(EUiViewName.WorldMapView))
		{
			PlayExitMaskThenBackToActivityCenter();
			return;
		}
		UiManager.Instance.CloseView(EUiViewName.GeographMainView, (bool _) =>
		{
			RefreshActivityListSort();
		});
	}

	private void RefreshActivityListSort()
	{
		ActivityGeographData activityGeographData = ActivityGeographData;
		if (activityGeographData != null && activityGeographData.FinishSinkState != activityGeographData.SortSinkStateCached)
		{
			EventSystem.Instance.Emit(EEventName.ActivityViewChange, activityGeographData.Id);
		}
	}

	private void PlayExitMaskThenBackToActivityCenter()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		if (!IsExitMaskOpen)
		{
			IsExitMaskOpen = true;
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.GeographExit, ELoadingPerform.CameraFade, "GeographExitToActivityCenter", BackToActivityCenter, 0.2f);
			ExitMaskTimeoutTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
			{
				CloseExitMask();
			}), 10000f, (Stat)null, "GeographExitToActivityCenter", true, 1f);
		}
	}

	private void BackToActivityCenter()
	{
		bool flag;
		switch (UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.ViewInfo?.GetContainerLayerType())
		{
		case ELayerType.Normal:
		case ELayerType.CG:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			UiManager.Instance.NormalResetToView(EUiViewName.CommonActivityView, (bool _) =>
			{
				RefreshActivityListSort();
				CloseExitMask();
			});
			return;
		}
		UiManager.Instance.ResetToBattleView((bool success) =>
		{
			if (!success)
			{
				CloseExitMask();
			}
			else if (!ActivityController.Instance.OpenActivityById(ActivityGeographData?.Id ?? 0, EActivityViewOpenType.Other, null, (bool _) =>
			{
				CloseExitMask();
			}))
			{
				CloseExitMask();
			}
		});
	}

	private void CloseExitMask()
	{
		if (IsExitMaskOpen)
		{
			IsExitMaskOpen = false;
			if (ExitMaskTimeoutTimer != null)
			{
				TimerSystem.RealTimeInstance.Remove(ExitMaskTimeoutTimer);
				ExitMaskTimeoutTimer = null;
			}
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.GeographExit, "GeographExitToActivityCenter", null, 0.2f);
		}
	}

	public ActivityGeographData? GetActivityData()
	{
		if (ActivityGeographData == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)124, "地理玩法活动数据为空", default(ReadOnlySpan<(string, object)>));
		}
		return ActivityGeographData;
	}

	internal void ReportRoundOperation(int levelId, RoundOperation operation)
	{
		if (levelId > 0)
		{
			GeographRoundOperationRequest val = GeographRoundOperationRequest.Create();
			val.LevelId = levelId;
			val.Operation = (int)operation;
			Net.Instance.Call((ERequestMessageId)25200, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		}
	}

	public void OnGeographCameraOpened(int levelId)
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		if (instance.IsPhotoTaken(levelId) || instance.IsPhotoCompleted(levelId))
		{
			ReportRoundOperation(levelId, RoundOperation.Retake);
		}
	}

	public void SubmitGuess(int levelId, int x, int y, Action<int>? onScore = null)
	{
		GeographSubmitGuessRequest val = GeographSubmitGuessRequest.Create();
		val.LevelId = levelId;
		val.X = x;
		val.Y = y;
		Net.Instance.Call((ERequestMessageId)28193, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			GeographSubmitGuessResponse val2 = (GeographSubmitGuessResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15150);
				}
				else
				{
					onScore?.Invoke(val2.Score);
				}
			}
		}), 0);
	}

	public void UseHint(int levelId, int hintStage, Action? onSuccess = null)
	{
		GeographUseHintRequest val = GeographUseHintRequest.Create();
		val.LevelId = levelId;
		val.HintStage = hintStage;
		Net.Instance.Call((ERequestMessageId)28509, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			GeographUseHintResponse val2 = (GeographUseHintResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29051);
				}
				else
				{
					onSuccess?.Invoke();
				}
			}
		}), 0);
	}

	public void TakeAllReward(Action<List<int>>? onTaken = null)
	{
		int activityId = ActivityGeographModel.Instance.ActivityId;
		if (activityId == 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)124, "图寻一键领奖：ActivityId 为 0，活动数据尚未初始化", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GeographTakeAllRewardRequest val = GeographTakeAllRewardRequest.Create();
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)24111, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			GeographTakeAllRewardResponse val2 = (GeographTakeAllRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16726);
				}
				else
				{
					List<int> list = new List<int>((IEnumerable<int>)val2.LevelIds);
					foreach (int item in list)
					{
						ActivityGeographModel.Instance.MarkLevelRewarded(item);
					}
					onTaken?.Invoke(list);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityGeographModel.Instance.ActivityId);
				}
			}
		}), 0);
	}

	private void OnLevelUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		GeographLevelUpdateNotify val = (GeographLevelUpdateNotify)msg;
		if (((val != null) ? val.LevelInfo : null) == null)
		{
			return;
		}
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		int id = val.LevelInfo.Id;
		bool flag = instance.UpdateLevel(val.LevelInfo);
		EventSystem.Instance.Emit(EEventName.GeographLevelUpdate, id);
		if (flag)
		{
			GeographAnswer? answer = instance.GetAnswer(id);
			int num = ((answer != null) ? answer.MapMarkId : 0);
			if (num != 0)
			{
				EventSystem.Instance.Emit(EEventName.OnMarkItemShowStateChange, num);
			}
		}
		bool flag2 = instance.IsAwaitingPhotoResult && instance.IsPhotoCompleted(id);
		if (flag | flag2)
		{
			instance.IsAwaitingPhotoResult = false;
			OpenResultView(id, flag2);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityGeographModel.Instance.ActivityId);
	}

	public static ActivityGeographController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityGeographController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityGeographController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
