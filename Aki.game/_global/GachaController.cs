using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class GachaController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGachaInfoRequestAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaController gachaController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				double num2 = TimeUtil.Instance.GetServerTime() - gachaController.LastGetInfoTime;
				gachaController.LastGetInfoTime = TimeUtil.Instance.GetServerTime();
				if (!(num2 < 1.0))
				{
					GachaInfoRequest val2 = GachaInfoRequest.Create();
					val = Net.Instance.CallAsync((ERequestMessageId)24769, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGachaInfoRequestAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				goto end_IL_000e;
				IL_00b1:
				GachaInfoResponse val3 = (GachaInfoResponse)val.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)160, (ELogAuthor)8, "请求抽奖数据失败", default(ReadOnlySpan<(string, object)>));
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24599);
				}
				else if (LoadingModel.Instance.IsLoading)
				{
					Log.Instance.Info((ELogModule)160, (ELogAuthor)35, "[GachaController.GachaInfoRequest] 在Loading中,打开抽卡界面取消", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					GachaModel.Instance.InitGachaInfoMap((IReadOnlyList<GachaInfo>)val3.GachaInfos);
					GachaModel.Instance.TodayResultCount = val3.DailyTotalLeftTimes;
					GachaModel.Instance.RecordId = val3.RecordId;
					EventSystem.Instance.Emit(EEventName.RefreshGachaMainView);
					EventSystem.Instance.Emit(EEventName.OnOpenGachaChanged);
				}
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
	private struct _003CGachaPoolDetailRequestAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GachaPoolDetailResponse> _003C_003Et__builder;

		public int poolId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaPoolDetailResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					GachaPoolDetailRequest val = GachaPoolDetailRequest.Create();
					val.PoolId = poolId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22753, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGachaPoolDetailRequestAsync_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				GachaPoolDetailResponse val3 = (GachaPoolDetailResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29972);
					result = val3;
				}
				else
				{
					result = val3;
				}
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
	private struct _003CGachaRequest_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int gachaId;

		public int gachaTimes;

		public GachaController _003C_003E4__this;

		public int poolId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Expected Obj, but got Unknown
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Invalid comparison between Unknown and I4
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaController gachaController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					GachaRequest val = GachaRequest.Create();
					val.GachaId = gachaId;
					val.GachaTimes = gachaTimes;
					RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
					foreach (RoleInstance roleInstance in roleList)
					{
						if (roleInstance != null)
						{
							gachaController.GachaRoleRecord.Add(roleInstance.GetDataId());
						}
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)15674, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGachaRequest_003Ed__18>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				GachaResponse val3 = (GachaResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode == 1400017)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.GachaIsInValid);
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
						gachaController.RefreshGachaMainView();
					}
					else if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24377);
					}
					else
					{
						GachaModel.Instance.UpdateCount(gachaId, gachaTimes, poolId);
						List<GachaResult> list = new List<GachaResult>();
						IEnumerator<GachaResult> enumerator = val3.GachaResults.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								GachaResult current = enumerator.Current;
								list.Add(new GachaResult
								{
									Proto_GachaReward = current.GachaReward,
									Proto_BottomExtraReward = current.BottomExtraReward,
									Proto_TransformRewards = new List<GachaReward>((IEnumerable<GachaReward>)current.TransformRewards),
									Proto_ExtraRewards = new List<GachaReward>((IEnumerable<GachaReward>)current.ExtraRewards)
								});
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						GachaModel.Instance.CurGachaResult = list.ToArray();
						UiManager.Instance.OpenView(EUiViewName.DrawMainView);
						KuroSdkReport.Instance.OnGachaResult(gachaId, (IReadOnlyList<GachaResult>)val3.GachaResults);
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

	private HashSet<int> GachaRoleRecord;

	private double LastGetInfoTime;

	private const int MinGetInfoInterval = 1;

	private static GachaController? _Instance;

	public static GachaController Instance => _Instance;

	protected override bool OnInit()
	{
		GachaRoleRecord = new HashSet<int>();
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.GachaMainView, OpenView);
		return true;
	}

	private void OpenView()
	{
		OpenGachaMainView(isFunctionViewOpen: true);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenDataUpdate);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenDataUpdate);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)RefreshGachaMainView);
		EventSystem.Instance.Add(EEventName.AfterCloseGachaScene, (Action)OnAfterCloseGachaScent);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenDataUpdate));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenDataUpdate));
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)RefreshGachaMainView);
		EventSystem.Instance.Remove(EEventName.AfterCloseGachaScene, (Action)OnAfterCloseGachaScent);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28624, (Action<IMessage, CallbackStatus>)OnGachaResultNotify);
		Net.Instance.Register((ENotifyMessageId)19691, (Action<IMessage, CallbackStatus>)OnGachaNewNotify);
		Net.Instance.Register((ENotifyMessageId)17962, (Action<IMessage, CallbackStatus>)OnGachaDiscountNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28624);
		Net.Instance.UnRegister((ENotifyMessageId)19691);
		Net.Instance.UnRegister((ENotifyMessageId)17962);
	}

	private void OnWorldDone()
	{
		if (FunctionModel.Instance.IsOpen(10009) && !UiManager.Instance.IsViewOpen(EUiViewName.GachaMainView))
		{
			GachaInfoRequest(openView: false);
		}
	}

	private void OnGachaNewNotify(IMessage? msg, CallbackStatus? status)
	{
		if (FunctionModel.Instance.IsOpen(10009))
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.DrawMainView) || UiManager.Instance.IsViewOpen(EUiViewName.GachaScanView) || UiManager.Instance.IsViewOpen(EUiViewName.GachaResultView))
			{
				GachaModel.Instance.IsCacheShowNewNotify = true;
			}
			else if (!UiManager.Instance.IsViewOpen(EUiViewName.GachaMainView))
			{
				GachaInfoRequest(openView: false);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.GachaNewNotify);
			}
		}
	}

	private void OnGachaResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GachaResultNotify val = (GachaResultNotify)msg;
		List<GachaResult> list = new List<GachaResult>();
		foreach (GachaResult gachaResult2 in val.GachaResults)
		{
			GachaResult gachaResult = new GachaResult();
			gachaResult.Proto_GachaReward = gachaResult2.GachaReward;
			gachaResult.Proto_BottomExtraReward = gachaResult2.BottomExtraReward;
			gachaResult.Proto_TransformRewards = new List<GachaReward>((IEnumerable<GachaReward>)gachaResult2.TransformRewards);
			gachaResult.Proto_ExtraRewards = new List<GachaReward>((IEnumerable<GachaReward>)gachaResult2.ExtraRewards);
			list.Add(gachaResult);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DrawMainView) || UiManager.Instance.IsViewOpen(EUiViewName.GachaScanView))
		{
			IGachaViewOpenData resultViewData = new GachaViewOpenData
			{
				SkipOnLoadResourceFinish = false,
				ResultViewHideExtraReward = false,
				IsOnlyShowGold = false
			};
			GachaModel.Instance.CacheGachaInfo(new CommonShowRoleInfo
			{
				ResultViewData = resultViewData,
				GachaResult = list.ToArray()
			});
		}
		else
		{
			GachaModel.Instance.CurGachaResult = list.ToArray();
			UiManager.Instance.OpenView(EUiViewName.DrawMainView);
		}
	}

	private void OnGachaDiscountNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		GachaDiscountNotify val = (GachaDiscountNotify)msg;
		ProtoGachaInfo gachaInfo = GachaModel.Instance.GetGachaInfo(val.GachaId);
		if (gachaInfo == null)
		{
			Log.Instance.Error((ELogModule)160, (ELogAuthor)35, $"OnGachaDiscountNotify: GachaInfo not found, gachaId={val.GachaId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GachaDiscountInfo[] array = new GachaDiscountInfo[val.GachaDiscountInfos.Count];
		val.GachaDiscountInfos.CopyTo(array, 0);
		List<GachaDiscountInfo> list = new List<GachaDiscountInfo>(gachaInfo.GachaDiscountInfos);
		GachaDiscountInfo[] array2 = array;
		foreach (GachaDiscountInfo next in array2)
		{
			GachaDiscountInfo val2 = list.Find((GachaDiscountInfo discount) => discount.Times == next.Times);
			if (val2 != null)
			{
				val2.UsedTimes = next.UsedTimes;
				val2.LimitTimes = next.LimitTimes;
				val2.DiscountConsume = next.DiscountConsume;
			}
			else
			{
				list.Add(next);
			}
		}
		gachaInfo.GachaDiscountInfos = list.ToArray();
		EventSystem.Instance.Emit(EEventName.RefreshGachaMainView);
	}

	private void OnFunctionOpenDataUpdate(EFunctionType functionType, bool isOpen)
	{
		if ((functionType == EFunctionType.Gacha) & isOpen)
		{
			GachaModel.Instance.InitGachaPoolOpenRecord();
			GachaInfoRequest(openView: false);
		}
	}

	private void RefreshGachaMainView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.GachaMainView))
		{
			GachaInfoRequest(openView: false);
		}
	}

	public bool CanCloseView()
	{
		if (!GachaModel.Instance.CanCloseView)
		{
			EventSystem.Instance.Emit(EEventName.CloseGachaSceneView);
			return false;
		}
		return true;
	}

	public void GachaHistoryRequest(int gachaId)
	{
	}

	public bool IsNewRole(int roleId)
	{
		bool flag = !GachaRoleRecord.Contains(roleId);
		if (flag)
		{
			GachaRoleRecord.Add(roleId);
		}
		return flag;
	}

	[AsyncStateMachine(typeof(_003CGachaRequest_003Ed__18))]
	public UniTask GachaRequest(int gachaId, int gachaTimes, int poolId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CGachaRequest_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gachaId = gachaId;
		obj.gachaTimes = gachaTimes;
		obj.poolId = poolId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGachaRequest_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenGachaMainView(bool isFunctionViewOpen = false)
	{
		if (FunctionModel.Instance.IsOpen(10009))
		{
			GachaInfoRequest(openView: true, isFunctionViewOpen);
		}
	}

	[AsyncStateMachine(typeof(_003CGachaPoolDetailRequestAsync_003Ed__20))]
	public UniTask<GachaPoolDetailResponse> GachaPoolDetailRequestAsync(int poolId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGachaPoolDetailRequestAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<GachaPoolDetailResponse>.Create();
		obj.poolId = poolId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGachaPoolDetailRequestAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void GachaInfoRequest(bool openView, bool isFunctionViewOpen = false)
	{
		double num = TimeUtil.Instance.GetServerTime() - LastGetInfoTime;
		LastGetInfoTime = TimeUtil.Instance.GetServerTime();
		if (num < 1.0)
		{
			if (openView && !UiManager.Instance.IsViewOpen(EUiViewName.GachaMainView))
			{
				UiManager.Instance.OpenView(EUiViewName.GachaMainView);
			}
			return;
		}
		GachaInfoRequest val = GachaInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)24769, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			GachaInfoResponse val2 = (GachaInfoResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)160, (ELogAuthor)8, "请求抽奖数据失败", default(ReadOnlySpan<(string, object)>));
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24599);
			}
			else if (LoadingModel.Instance.IsLoading)
			{
				Log.Instance.Info((ELogModule)160, (ELogAuthor)35, "[GachaController.GachaInfoRequest] 在Loading中,打开抽卡界面取消", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				GachaModel.Instance.InitGachaInfoMap((IReadOnlyList<GachaInfo>)val2.GachaInfos);
				GachaModel.Instance.TodayResultCount = val2.DailyTotalLeftTimes;
				GachaModel.Instance.RecordId = val2.RecordId;
				EventSystem.Instance.Emit(EEventName.RefreshGachaMainView);
				EventSystem.Instance.Emit(EEventName.OnOpenGachaChanged);
				if (openView && !UiManager.Instance.IsViewOpen(EUiViewName.GachaMainView))
				{
					UiManager.Instance.OpenView(EUiViewName.GachaMainView);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CGachaInfoRequestAsync_003Ed__22))]
	public UniTask GachaInfoRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGachaInfoRequestAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGachaInfoRequestAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryGachaInfoRequest(Action<bool>? callback = null)
	{
		double num = TimeUtil.Instance.GetServerTime() - LastGetInfoTime;
		LastGetInfoTime = TimeUtil.Instance.GetServerTime();
		if (num < 1.0)
		{
			callback?.Invoke(obj: true);
		}
		GachaInfoRequest val = GachaInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)24769, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			GachaInfoResponse val2 = (GachaInfoResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)160, (ELogAuthor)8, "请求抽奖数据失败", default(ReadOnlySpan<(string, object)>));
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24599);
				callback?.Invoke(obj: false);
			}
			else if (LoadingModel.Instance.IsLoading)
			{
				Log.Instance.Info((ELogModule)160, (ELogAuthor)35, "[GachaController.GachaInfoRequest] 在Loading中,打开抽卡界面取消", default(ReadOnlySpan<(string, object)>));
				callback?.Invoke(obj: false);
			}
			else
			{
				GachaModel.Instance.InitGachaInfoMap((IReadOnlyList<GachaInfo>)val2.GachaInfos);
				GachaModel.Instance.TodayResultCount = val2.DailyTotalLeftTimes;
				GachaModel.Instance.RecordId = val2.RecordId;
				EventSystem.Instance.Emit(EEventName.RefreshGachaMainView);
				EventSystem.Instance.Emit(EEventName.OnOpenGachaChanged);
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void OpenGachaView(int openData = 0)
	{
		TryGachaInfoRequest((bool isSuccess) =>
		{
			if (isSuccess && !UiManager.Instance.IsViewOpen(EUiViewName.GachaMainView))
			{
				UiManager.Instance.OpenView(EUiViewName.GachaMainView, openData);
			}
		});
	}

	public void GachaUsePoolRequest(int gachaId, int poolId)
	{
		GachaUsePoolRequest val = GachaUsePoolRequest.Create();
		val.GachaId = gachaId;
		val.PoolId = poolId;
		Net.Instance.Call((ERequestMessageId)18382, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			GachaUsePoolResponse val2 = (GachaUsePoolResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)160, (ELogAuthor)44, "选择卡池失败", default(ReadOnlySpan<(string, object)>));
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26770);
			}
			else
			{
				ProtoGachaInfo gachaInfo = GachaModel.Instance.GetGachaInfo(gachaId);
				if (gachaInfo == null)
				{
					Log.Instance.Error((ELogModule)160, (ELogAuthor)44, "卡池设置失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					gachaInfo.UsePoolId = poolId;
					EventSystem.Instance.Emit(EEventName.GachaPoolSelectResponse, gachaId, poolId);
				}
			}
		}), 0);
	}

	public void PreloadGachaResultResource(Action<EUiRoleLoadResult> callback)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		GachaResult[] curGachaResult = GachaModel.Instance.CurGachaResult;
		for (int i = 0; i < curGachaResult.Length; i++)
		{
			int itemId = curGachaResult[i].Proto_GachaReward.ItemId;
			switch (GachaConfig.Instance.GetItemIdType(itemId))
			{
			case InventoryDefine.EItemDataType.RoleItem:
			{
				RoleInfo value = GachaConfig.Instance.GetRoleInfoById(itemId).Value;
				if (!dictionary.ContainsKey(itemId))
				{
					dictionary.Add(itemId, value: true);
					list.AddRange(UiModelResourcesManager.Instance.GetRoleResourcesPath(value.Id));
				}
				int value2 = WeaponModel.Instance.GetWeaponIdByRoleDataId(value.Id).Value;
				string[] collection = UiModelResourcesManager.Instance.GetWeaponResourcesPath(value2).ToArray();
				if (!dictionary.ContainsKey(itemId))
				{
					dictionary.Add(itemId, value: true);
					list.AddRange(collection);
				}
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(value.Id);
				UiModelResourcesManager instance = UiModelResourcesManager.Instance;
				RoleInfo value3 = roleConfig.Value;
				list.AddRange(instance.GetHuluResourcesPath(CharacterUtils.GetHuluModelId(value3.PartyId)));
				break;
			}
			case InventoryDefine.EItemDataType.WeaponItem:
			{
				string[] collection = UiModelResourcesManager.Instance.GetWeaponResourcesPath(itemId).ToArray();
				if (!dictionary.ContainsKey(itemId))
				{
					dictionary.Add(itemId, value: true);
					list.AddRange(collection);
				}
				break;
			}
			}
		}
		UiModelResourcesManager.Instance.LoadUiModelResources(list, (EUiRoleLoadResult result, Dictionary<string, UObject> _) =>
		{
			callback(result);
		}, (EResourceLoadPriority)100);
	}

	public void CommonShowRoleResult(RewardItemPackage itemPackage, bool skipOpenAnime, bool hideExtraReward)
	{
		int id = itemPackage.RewardItem.Id;
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(id) != InventoryDefine.EItemDataType.RoleItem)
		{
			return;
		}
		List<GachaResult> list = new List<GachaResult>();
		GachaResult gachaResult = new GachaResult();
		GachaReward val = GachaReward.Create();
		val.ItemId = id;
		val.ItemCount = 1;
		gachaResult.Proto_GachaReward = val;
		List<GachaReward> list2 = new List<GachaReward>();
		foreach (RewardItem rewardItem in itemPackage.RewardItems)
		{
			GachaReward val2 = GachaReward.Create();
			val2.ItemId = rewardItem.Id;
			val2.ItemCount = rewardItem.Count;
			list2.Add(val2);
		}
		gachaResult.Proto_TransformRewards = list2.ToArray();
		list.Add(gachaResult);
		IGachaViewOpenData gachaViewOpenData = new GachaViewOpenData
		{
			SkipOnLoadResourceFinish = skipOpenAnime,
			ResultViewHideExtraReward = hideExtraReward,
			IsOnlyShowGold = false
		};
		if (UiManager.Instance.IsViewOpen(EUiViewName.DrawMainView) || UiManager.Instance.IsViewOpen(EUiViewName.GachaScanView))
		{
			GachaModel.Instance.CacheGachaInfo(new CommonShowRoleInfo
			{
				ResultViewData = gachaViewOpenData,
				GachaResult = list.ToArray()
			});
			return;
		}
		GachaModel.Instance.CurGachaResult = list.ToArray();
		if (gachaViewOpenData.SkipOnLoadResourceFinish)
		{
			UiManager.Instance.OpenView(EUiViewName.GachaScanView, gachaViewOpenData);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.DrawMainView, gachaViewOpenData);
		}
	}

	private void OnAfterCloseGachaScent()
	{
		ICommonShowRoleInfo cachedGachaInfo = GachaModel.Instance.GetCachedGachaInfo();
		if (cachedGachaInfo != null)
		{
			GachaModel.Instance.CurGachaResult = cachedGachaInfo.GachaResult;
			if (cachedGachaInfo.ResultViewData.SkipOnLoadResourceFinish)
			{
				UiManager.Instance.OpenView(EUiViewName.GachaScanView, cachedGachaInfo.ResultViewData);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.DrawMainView, cachedGachaInfo.ResultViewData);
			}
		}
	}

	public void OpenGachaSelectionView(ProtoGachaInfo gachaInfo)
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.GachaSelectionView))
		{
			GachaSelectionViewData gachaSelectionViewData = new GachaSelectionViewData();
			gachaSelectionViewData.GachaInfo = gachaInfo;
			UiManager.Instance.OpenView(EUiViewName.GachaSelectionView, gachaSelectionViewData);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.GachaSelectionViewRefresh, gachaInfo);
		}
	}

	public static GachaController GetOrCreateInstance()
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
		_Instance = new GachaController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GachaController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
