using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemConfirmBox : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemBoard inParams;

		public OpenSystemConfirmBox _003C_003E4__this;

		public GeneralContext context;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpenSystemConfirmBox openSystemConfirmBox = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ab;
				}
				CustomPromise<bool> customPromise;
				ConfirmBoxDataNew confirmBoxDataNew;
				if (inParams == null)
				{
					result = true;
				}
				else
				{
					customPromise = new CustomPromise<bool>();
					confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)inParams.BoardId)
					{
						FinishOpenFunction = (bool isSuccess, int _) =>
						{
							customPromise.SetResult(isSuccess);
						}
					};
					if (inParams.BoardId != 312)
					{
						goto IL_0139;
					}
					if (QuestNewModel.Instance.IsInFocusMode())
					{
						int curFocusQuestId = QuestNewModel.Instance.GetCurFocusQuestId();
						Log.Instance.Warn((ELogModule)104, (ELogAuthor)19, "OpenSystemConfirmBox.已经在专注模式中了", new ReadOnlySpan<(string, object)>(("focusQuestId", (object)curFocusQuestId)));
						result = false;
					}
					else
					{
						int? questId = openSystemConfirmBox.GetQuestIdByContext(context);
						if (questId.HasValue)
						{
							confirmBoxDataNew.FunctionMap[2] = () =>
							{
								QuestNewController.Instance.RequestSetQuestFocusMode(questId.Value);
							};
							goto IL_0139;
						}
						Log.Instance.Error((ELogModule)104, (ELogAuthor)19, "OpenSystemConfirmBox.上下文中拿不到任务Id,不是从任务中调用的", new ReadOnlySpan<(string, object)>(("context", (object)context.Type)));
						result = false;
					}
				}
				goto end_IL_000e;
				IL_0139:
				if (ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
				{
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_01ab;
				}
				result = false;
				goto end_IL_000e;
				IL_01ab:
				result = val.GetResult();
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

	public OpenSystemConfirmBox(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__1))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.inParams = inParams;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		if (inParams == null)
		{
			return null;
		}
		return ConfirmBoxController.Instance.GetUiViewName(inParams.BoardId);
	}

	private int? GetQuestIdByContext(GeneralContext context)
	{
		int? result = null;
		switch (context.Type)
		{
		case EGeneralContextType.GeneralLogicTree:
			result = (context as GeneralLogicTreeContext).TreeConfigId;
			break;
		case EGeneralContextType.Quest:
			result = (context as QuestContext).QuestId;
			break;
		}
		return result;
	}
}
