using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEndingAction : SolarSchoolActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayEndingAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEnding ending;

		public SolarSchoolEndingAction _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEndingAction solarSchoolEndingAction = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0165;
					}
					Nullable flow = SolarSchoolConfig.Instance.GetFlow(ending.FlowId);
					if (flow.HasValue)
					{
						SolarSchoolFlow value = flow.Value;
						if (!string.IsNullOrEmpty(value.FlowListName))
						{
							SolarSchoolFlow value2 = flow.Value;
							SolarSchoolGamePlayModel.Instance.SelectEnding(ending.Id);
							val = SolarSchoolVisualNovelEntry.PlayAsync(value2.FlowListName, value2.FlowId, value2.StateId, ending.FlowId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayEndingAsync_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_0165;
						}
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("endingId", ending.Id);
					buffer[1] = ("flowId", ending.FlowId);
					instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 结局对应的 Flow 配置无效", (ReadOnlySpan<(string, object)>)buffer);
					solarSchoolEndingAction.MarkFailed();
					goto end_IL_0011;
					IL_0165:
					bool result = val.GetResult();
					if (!solarSchoolEndingAction.IsDone())
					{
						if (!result)
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("endingId", ending.Id);
							buffer2[1] = ("flowId", ending.FlowId);
							instance2.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 结局剧情播放失败", (ReadOnlySpan<(string, object)>)buffer2);
							solarSchoolEndingAction.MarkFailed();
						}
						else if (solarSchoolEndingAction.EndingType == ESolarSchoolEndingType.True)
						{
							solarSchoolEndingAction.ShowTrueEndingConfirm(ending.Id);
						}
						else
						{
							solarSchoolEndingAction.CompleteEnding(ending.Id);
						}
					}
					end_IL_0011:;
				}
				catch (Exception ex)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("endingId", ending.Id);
					buffer3[1] = ("error", ex.Message);
					instance3.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 结局剧情播放异常", (ReadOnlySpan<(string, object)>)buffer3);
					solarSchoolEndingAction.MarkFailed();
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

	private ESolarSchoolEndingType EndingType;

	private bool IsWaitingForSelection;

	private ConfirmBoxDataNew? EndingConfirmData;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		EndingType = (ESolarSchoolEndingType)ActivityActionBase.GetParamInt(parameters, "EndingType");
	}

	protected override void OnStart()
	{
		List<SolarSchoolEnding> list = SolarSchoolUtils.FilterAvailableEndings(SolarSchoolConfig.Instance.GetEndingList(SolarSchoolGamePlayModel.Instance.ActivityId), EndingType);
		switch (EndingType)
		{
		case ESolarSchoolEndingType.True:
			StartTrueEnding(list);
			break;
		case ESolarSchoolEndingType.Career:
		case ESolarSchoolEndingType.Affection:
			OpenChooseEndingView(list);
			break;
		default:
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 结局 Action 的 EndingType 非法", new ReadOnlySpan<(string, object)>(("endingType", (object)EndingType)));
			MarkFailed();
			break;
		}
	}

	protected override void OnDelete()
	{
		CancelRuntime();
	}

	protected override void OnFinish()
	{
		IsWaitingForSelection = false;
		SolarSchoolGamePlayModel.Instance.SetDateHiddenByEnding(hidden: false);
	}

	private void StartTrueEnding(IReadOnlyList<SolarSchoolEnding> trueEndings)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (trueEndings.Count == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 真结局 Action 被触发但真结局条件未满足", default(ReadOnlySpan<(string, object)>));
			MarkFailed();
		}
		else
		{
			UniTaskExtensions.Forget(PlayEndingAsync(trueEndings[0]));
		}
	}

	private void OpenChooseEndingView(IReadOnlyList<SolarSchoolEnding> endings)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (endings.Count == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 结局 Action 被触发但没有满足条件的结局", new ReadOnlySpan<(string, object)>(("endingType", (object)EndingType)));
			MarkFailed();
			return;
		}
		IsWaitingForSelection = true;
		SolarSchoolGamePlayModel.Instance.SetDateHiddenByEnding(hidden: true);
		List<int> list = new List<int>(endings.Count);
		for (int i = 0; i < endings.Count; i++)
		{
			SolarSchoolEnding val = endings[i];
			list.Add(val.Id);
		}
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolChooseEndingView, new SolarSchoolChooseEndingViewParam(SolarSchoolGamePlayModel.Instance.ActivityId, EndingType, list, (int endingId) =>
		{
			OnEndingSelected(endingId);
		}, OnSelectionCancelled), (bool success, int _) =>
		{
			if (success && !IsWaitingForSelection)
			{
				UiManager.Instance.CloseView(EUiViewName.SolarSchoolChooseEndingView);
			}
			else if (!success)
			{
				OnSelectionCancelled();
			}
		});
	}

	private void OnEndingSelected(int endingId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (!IsWaitingForSelection)
		{
			return;
		}
		IsWaitingForSelection = false;
		List<SolarSchoolEnding> list = SolarSchoolUtils.FilterAvailableEndings(SolarSchoolConfig.Instance.GetEndingList(SolarSchoolGamePlayModel.Instance.ActivityId), EndingType);
		Nullable val = null;
		foreach (SolarSchoolEnding item in list)
		{
			SolarSchoolEnding current = item;
			if (current.Id == endingId)
			{
				val = current;
				break;
			}
		}
		if (!val.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("endingId", endingId);
			buffer[1] = ("endingType", EndingType);
			instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 结局选择结果不在当前候选中", (ReadOnlySpan<(string, object)>)buffer);
			MarkFailed();
		}
		else
		{
			UniTaskExtensions.Forget(PlayEndingAsync(val.Value));
		}
	}

	private void OnSelectionCancelled()
	{
		if (IsWaitingForSelection)
		{
			IsWaitingForSelection = false;
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 玩家未完成结局选择", new ReadOnlySpan<(string, object)>(("endingType", (object)EndingType)));
			MarkFailed();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayEndingAsync_003Ed__11))]
	private UniTask PlayEndingAsync(SolarSchoolEnding ending)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEndingAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ending = ending;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEndingAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowTrueEndingConfirm(int endingId)
	{
		if (!ConfirmBoxConfig.Instance.GetConfirmBoxConfig(624).HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", 624);
			buffer[1] = ("endingId", endingId);
			instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 真结局确认框配置缺失，等待确认，不完成行为", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolTrueEndingConfirm)
		{
			DestroyFunction = () =>
			{
				EndingConfirmData = null;
			}
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CompleteEnding(endingId);
		};
		EndingConfirmData = confirmBoxDataNew;
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			EndingConfirmData = null;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("configId", 624);
			buffer2[1] = ("endingId", endingId);
			instance2.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 真结局确认框打开失败，等待确认，不完成行为", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private void CompleteEnding(int endingId)
	{
		SolarSchoolController.Instance.SendReachEnding(endingId);
		MarkDone();
	}

	private void CancelRuntime()
	{
		IsWaitingForSelection = false;
		if (EndingConfirmData != null)
		{
			EndingConfirmData.FunctionMap.Clear();
			EndingConfirmData = null;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolConfirmPopupView);
		}
		SolarSchoolVisualNovelEntry.StopCurrent();
		if (UiManager.Instance.IsViewOpen(EUiViewName.SolarSchoolChooseEndingView))
		{
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolChooseEndingView);
		}
	}
}
