using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class GolemHackingController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestGolemCrackUpdate_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GolemHackingController _003C_003E4__this;

		public int levelId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Invalid comparison between Unknown and I4
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GolemHackingController golemHackingController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				if ((int)golemHackingController.GetActivityData().GetLevelInfo(levelId).State != 2)
				{
					GolemCrackUpdateRequest val2 = GolemCrackUpdateRequest.Create();
					val2.ActivityId = golemHackingController.ActivityId;
					val2.GolemCrackLevelInfo = GolemCrackLevelInfo.Create();
					val2.GolemCrackLevelInfo.Id = levelId;
					val = Net.Instance.CallAsync((ERequestMessageId)18769, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGolemCrackUpdate_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				}
				result = true;
				goto end_IL_000e;
				IL_00c8:
				GolemCrackUpdateResponse val3 = (GolemCrackUpdateResponse)val.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 17437);
					result = false;
				}
				else
				{
					golemHackingController.GetActivityData().OnLevelClear(levelId);
					result = true;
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

	public int ActivityId;

	public bool IsActivityOpen;

	public int ActivityOpenTime;

	public int CacheLevelId;

	public bool CacheHardMode;

	public bool CacheRewardFocus;

	private static GolemHackingController? _Instance;

	public static GolemHackingController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_GolemHackingActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new GolemHackingActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new GolemHackingActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public GolemHackingActivityData? GetActivityData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as GolemHackingActivityData;
	}

	public void OnUiGameplayFinish(int configId)
	{
		GeneralLogicTreeController.Instance.RequestFinishUiGameplay((UiGamePlayType)8, $"{configId}");
	}

	public int OpenGameplayView(IReadOnlyList<int> randomList, Action<bool> closeCb, bool isMainLevel, TOpenViewCallBack? openCb = null)
	{
		if (randomList.Count == 0)
		{
			return 0;
		}
		int randomItem = MathUtils.Instance.GetRandomItem<int>(randomList);
		GolemHackingOpenViewInfo param = new GolemHackingOpenViewInfo
		{
			ConfigId = randomItem,
			CloseCb = closeCb,
			IsMainLevel = isMainLevel
		};
		UiManager.Instance.OpenView(EUiViewName.GolemHackingGameView, param, openCb);
		return randomItem;
	}

	public int OpenGameplayViewByPlot(List<int> randomList, Action<bool> closeCb, bool isMainLevel)
	{
		if (randomList.Count == 0)
		{
			return 0;
		}
		int randomItem = MathUtils.Instance.GetRandomItem<int>((IReadOnlyList<int>)randomList);
		GolemHackingOpenViewInfo param = new GolemHackingOpenViewInfo
		{
			ConfigId = randomItem,
			CloseCb = closeCb,
			IsMainLevel = isMainLevel
		};
		UiManager.Instance.OpenViewByPlot(EUiViewName.GolemHackingGameView, param);
		return randomItem;
	}

	[AsyncStateMachine(typeof(_003CRequestGolemCrackUpdate_003Ed__15))]
	public UniTask<bool> RequestGolemCrackUpdate(int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGolemCrackUpdate_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGolemCrackUpdate_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseActivityView(IReadOnlySet<int> closeActivities, bool force = false)
	{
		if (closeActivities.Contains(ActivityId) | force)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
			confirmBoxDataNew.FunctionMap[1] = ConfirmCallback;
			confirmBoxDataNew.FunctionMap[0] = ConfirmCallback;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		static void ConfirmCallback()
		{
			UiManager.Instance.ResetToBattleView();
		}
	}

	public static GolemHackingController GetOrCreateInstance()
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
		_Instance = new GolemHackingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GolemHackingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
