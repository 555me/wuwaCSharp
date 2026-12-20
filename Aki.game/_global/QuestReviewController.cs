using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public class QuestReviewController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenQuestReviewAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int entryId;

		public bool useLoopMusic;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				QuestReviewEntryData questReviewEntryDataById = QuestReviewModel.Instance.GetQuestReviewEntryDataById(entryId);
				if (questReviewEntryDataById != null)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.QuestReviewMainView, new object[2] { questReviewEntryDataById, useLoopMusic }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenQuestReviewAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				result = false;
				goto end_IL_0007;
				IL_00a4:
				result = val.GetResult().HasValue;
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
	private struct _003COpenQuestReviewTipsViewAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int entryId;

		public int nodeId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					QuestReviewTipsParam param = new QuestReviewTipsParam
					{
						EntryId = entryId,
						NodeId = nodeId
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.QuestReviewTipsView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenQuestReviewTipsViewAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003CRequestQuestReviewData_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					QuestReviewInfoRequest val = QuestReviewInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)17910, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestQuestReviewData_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				QuestReviewInfoResponse val3 = (QuestReviewInfoResponse)val2.GetResult();
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 20134);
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

	private readonly List<Action<int?>> ViewRefreshDelegates = new List<Action<int?>>();

	private readonly Action OnEnterGameSuccess = () =>
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		Instance.RequestQuestReviewData();
	};

	private readonly Action<IMessage?, CallbackStatus?> OnQuestReviewInfoNotify = (IMessage? __msg, CallbackStatus? _) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestReviewInfoNotify val = (QuestReviewInfoNotify)__msg;
		QuestReviewModel.Instance.UpdateAllQuestReviewEntryData((IEnumerable<QuestReviewEntryInfo>)val.EntryInfos);
		QuestReviewModel.Instance.UpdateAllQuestReviewTabData((IEnumerable<QuestReviewTabInfo>)val.TabInfos);
		QuestReviewModel.Instance.UpdateAllQuestReviewLineData((IEnumerable<QuestReviewLineInfo>)val.LineInfos);
		QuestReviewModel.Instance.UpdateAllQuestReviewNodeData((IEnumerable<QuestReviewNodeInfo>)val.NodeInfos);
	};

	private static QuestReviewController? _Instance;

	public CustomPromise<object> BurnFinishPromise { get; set; }

	public CustomPromise<object> FusionFinishPromise { get; set; }

	public CustomPromise<object> NewTabUnlockPromise { get; set; }

	public static QuestReviewController Instance => _Instance;

	protected override bool OnInit()
	{
		AddListeners();
		BurnFinishPromise = new CustomPromise<object>();
		FusionFinishPromise = new CustomPromise<object>();
		NewTabUnlockPromise = new CustomPromise<object>();
		return true;
	}

	protected override bool OnClear()
	{
		ViewRefreshDelegates.Clear();
		RemoveListeners();
		return true;
	}

	public void AddViewRefreshDelegate(Action<int?> @delegate)
	{
		ViewRefreshDelegates.Add(@delegate);
	}

	public void RemoveViewRefreshDelegate(Action<int?> @delegate)
	{
		int num = ViewRefreshDelegates.IndexOf(@delegate);
		if (num >= 0)
		{
			ViewRefreshDelegates.RemoveAt(num);
		}
	}

	public void TriggerViewRefresh(int tabId = 0)
	{
		foreach (Action<int?> viewRefreshDelegate in ViewRefreshDelegates)
		{
			viewRefreshDelegate(tabId);
		}
	}

	public void OpenQuestReview(int entryId, bool useLoopMusic = true)
	{
		QuestReviewEntryData questReviewEntryDataById = QuestReviewModel.Instance.GetQuestReviewEntryDataById(entryId);
		if (questReviewEntryDataById != null)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestReviewMainView, new object[2] { questReviewEntryDataById, useLoopMusic });
		}
	}

	[AsyncStateMachine(typeof(_003COpenQuestReviewAsync_003Ed__7))]
	public UniTask<bool> OpenQuestReviewAsync(int entryId, bool useLoopMusic = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenQuestReviewAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.entryId = entryId;
		obj.useLoopMusic = useLoopMusic;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenQuestReviewAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenQuestReviewTipsViewAsync_003Ed__8))]
	public UniTask<bool> OpenQuestReviewTipsViewAsync(int entryId, int nodeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenQuestReviewTipsViewAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.entryId = entryId;
		obj.nodeId = nodeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenQuestReviewTipsViewAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenQuestNodeDetail(int nodeId)
	{
		QuestReviewNodeData questReviewNodeDataById = QuestReviewModel.Instance.GetQuestReviewNodeDataById(nodeId);
		if (questReviewNodeDataById != null)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestReviewDetailView, questReviewNodeDataById);
		}
	}

	private void AddListeners()
	{
		Net.Instance.Register((ENotifyMessageId)16455, OnQuestReviewInfoNotify);
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, OnEnterGameSuccess);
	}

	private void RemoveListeners()
	{
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, OnEnterGameSuccess);
		Net.Instance.UnRegister((ENotifyMessageId)16455);
	}

	[AsyncStateMachine(typeof(_003CRequestQuestReviewData_003Ed__13))]
	public UniTask RequestQuestReviewData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestQuestReviewData_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestQuestReviewData_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetBurnFinish()
	{
		if (BurnFinishPromise != null)
		{
			BurnFinishPromise.SetResult((object)null);
			BurnFinishPromise = null;
		}
	}

	public void SetFusionFinish()
	{
		if (FusionFinishPromise != null)
		{
			FusionFinishPromise.SetResult((object)null);
			FusionFinishPromise = null;
			Instance.TriggerViewRefresh(-1);
		}
	}

	public void SetNewTabUnlockFinish()
	{
		if (NewTabUnlockPromise != null)
		{
			NewTabUnlockPromise.SetResult((object)null);
			NewTabUnlockPromise = null;
			Instance.TriggerViewRefresh(-2);
		}
	}

	public void ResetPlayPromises()
	{
		BurnFinishPromise = new CustomPromise<object>();
		FusionFinishPromise = new CustomPromise<object>();
		NewTabUnlockPromise = new CustomPromise<object>();
	}

	public void GmResetBurn()
	{
		SetBurnFinish();
		SetFusionFinish();
		ResetPlayPromises();
		QuestReviewModel.Instance.GetQuestReviewLineDataById(3200).HasFused = false;
		QuestReviewModel.Instance.GetQuestReviewLineDataById(3200).IsFirstTimeShow = true;
		QuestReviewModel.Instance.GetQuestReviewLineDataById(3100).IsFirstTimeDestroy = true;
		QuestReviewModel.Instance.GetQuestReviewLineDataById(3400).IsFirstTimeDestroy = true;
		QuestReviewModel.Instance.GetQuestReviewLineDataById(3500).IsFirstTimeDestroy = true;
		QuestReviewModel.Instance.GetQuestReviewLineDataById(3600).IsFirstTimeDestroy = true;
		QuestReviewModel.Instance.GetQuestReviewTabDataById(3).IsFirstTimeShow = true;
		QuestReviewModel.Instance.SetQuestLineFused(value: false);
	}

	public static QuestReviewController GetOrCreateInstance()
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
		_Instance = new QuestReviewController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestReviewController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
