using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffMainProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestConfirm_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SheriffMainProxy _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffMainProxy sheriffMainProxy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					int value = sheriffMainProxy.EndingConfigCache.EndingId.Value;
					int valueOrDefault = sheriffMainProxy.EndingConfigCache.CaseProgressId.GetValueOrDefault();
					val = SheriffController.Instance.OnUiGameplayFinish(sheriffMainProxy.GameplayId, valueOrDefault, value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestConfirm_003Ed__49>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	public Action? OnClueRecordsCallback;

	public Action<bool>? OnAnalysisClueEndCallback;

	public Action? OnBackFromDetailClueCallback;

	public Action? OnCheckClueDetailCallback;

	public Action? OnConclusionInfoCallback;

	public Action? OnGameplayAllEndCallback;

	public Action? OnClueHintStateChangeCallback;

	public Action? OnClickedReplayDialog;

	public Action<bool>? OnRefreshHintButton;

	public int CurrentClickedClueIndex;

	public bool BackFromDetailClue;

	protected int CurQuestionIndex;

	protected int QuestionCount;

	public bool NeedRemainHoverItem;

	public int GamepadHoverIndex = -1;

	public int ConfirmClueIndex = -1;

	protected List<int> QuestionIds = new List<int>();

	protected Dictionary<int, ISheriffQuestionJsonConfig> QuestionConfigRecord = new Dictionary<int, ISheriffQuestionJsonConfig>();

	protected Dictionary<int, List<int>> ClueRecordsMap = new Dictionary<int, List<int>>();

	protected SheriffAnomalyInfo AnomalyInfo;

	protected Dictionary<int, string> ConclusionKeyMap = new Dictionary<int, string>();

	protected int FirstQuestionId;

	protected ISheriffQuestionResultJsonConfig? EndingConfigCache;

	protected Dictionary<int, int> FailureCountMap = new Dictionary<int, int>();

	protected bool NeedHintToggle;

	protected int GameplayId;

	public SheriffMainProxy(int gameplayId)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		GameplayId = gameplayId;
		Nullable anomalyConfigByQuestionId = SheriffConfig.Instance.GetAnomalyConfigByQuestionId(GameplayId);
		SheriffModel instance = SheriffModel.Instance;
		SheriffAnomaly value = anomalyConfigByQuestionId.Value;
		AnomalyInfo = instance.GetAnomalyInfo(value.Id);
	}

	public void InitData()
	{
		InitQuestionConfig();
	}

	public void InitGameDataOnBegin()
	{
		QuestionIds.Clear();
		QuestionIds.Add(FirstQuestionId);
		CurQuestionIndex = 0;
		ClueRecordsMap.Clear();
		EndingConfigCache = null;
		BackFromDetailClue = false;
		NeedHintToggle = false;
	}

	protected void InitQuestionConfig()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SheriffQuestionMainCsv value = SheriffConfig.Instance.GetQuestionMainById(GameplayId).Value;
		if (value.QuestionConfigs.Length == 0)
		{
			return;
		}
		int num = 0;
		foreach (ISheriffQuestionJsonConfig item in Json.Decode<List<ISheriffQuestionJsonConfig>>(value.QuestionConfigs, (JsonSerializerOptions)null))
		{
			QuestionConfigRecord[item.QuestionId] = item;
			if (FirstQuestionId == 0)
			{
				FirstQuestionId = item.QuestionId;
			}
			if (num == 0)
			{
				num = item.QuestionId;
			}
		}
		while (num != 0 && QuestionCount < 10)
		{
			if (!QuestionConfigRecord.TryGetValue(num, out ISheriffQuestionJsonConfig value2))
			{
				Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffQuestion questionConfig Error", new ReadOnlySpan<(string, object)>(("id", (object)num)));
				break;
			}
			QuestionCount++;
			if (value2.ResultConfigs.Count == 0)
			{
				Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffQuestion ResultConfigs Error", new ReadOnlySpan<(string, object)>(("id", (object)value2.QuestionId)));
				break;
			}
			num = value2.ResultConfigs[0].NextQuestionId.GetValueOrDefault();
		}
		if (QuestionCount > 10)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffQuestion Config Error, QuestionCount > 10", default(ReadOnlySpan<(string, object)>));
		}
	}

	public int GetCurQuestionIndex()
	{
		return CurQuestionIndex;
	}

	public int GetQuestionIdByIndex(int index)
	{
		return QuestionIds[index];
	}

	public int GetQuestionDataLength()
	{
		return QuestionCount;
	}

	public List<int> GetClueRecords(int questionIndex)
	{
		if (!ClueRecordsMap.TryGetValue(questionIndex, out List<int> value))
		{
			return new List<int>();
		}
		return value;
	}

	public void SetClueRecords(int questionIndex, List<int> clueIds)
	{
		ClueRecordsMap[questionIndex] = clueIds;
		OnClueRecordsCallback?.Invoke();
	}

	public List<int> GetQuestionList()
	{
		return QuestionIds;
	}

	public void ClickClueDetail(int clueIndex)
	{
		NeedRemainHoverItem = true;
		ConfirmClueIndex = GamepadHoverIndex;
		CurrentClickedClueIndex = clueIndex;
		OnCheckClueDetailCallback?.Invoke();
	}

	public void OnHoverClue(int index)
	{
		GamepadHoverIndex = index;
	}

	public void CloseClueDetail()
	{
		BackFromDetailClue = true;
		OnBackFromDetailClueCallback?.Invoke();
	}

	public SheriffAnomalyInfo GetAnomalyInfo()
	{
		return AnomalyInfo;
	}

	public int GetCurrentClueLength()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int id = QuestionIds[CurQuestionIndex];
		SheriffQuestionCsv value = SheriffConfig.Instance.GetQuestionById(id).Value;
		return value.NeedClueCount;
	}

	public void SetConclusionKey(string key)
	{
		int questionIdByIndex = GetQuestionIdByIndex(CurQuestionIndex);
		ConclusionKeyMap[questionIdByIndex] = key;
	}

	public string GetConclusionKey(int questionId)
	{
		if (!ConclusionKeyMap.TryGetValue(questionId, out string value))
		{
			return "";
		}
		return value;
	}

	public ISheriffQuestionJsonConfig GetQuestionConfig(int questionId)
	{
		return QuestionConfigRecord[questionId];
	}

	public List<string> GetBeforeDialogStateId()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int questionIdByIndex = GetQuestionIdByIndex(CurQuestionIndex);
		SheriffQuestionCsv value = SheriffConfig.Instance.GetQuestionById(questionIdByIndex).Value;
		return NoLinq.ToList<string>((IEnumerable<string>)value.EnterFlowStateId());
	}

	public void DoAfterAnalysisClueLogic(bool isReset, ISheriffQuestionResultJsonConfig? config = null)
	{
		SetNeedHintToggle(needHintToggle: false);
		if (isReset)
		{
			NeedRemainHoverItem = true;
			ConfirmClueIndex = GamepadHoverIndex;
			ClueRecordsMap.Remove(GetCurQuestionIndex());
			OnAnalysisClueEndCallback?.Invoke(obj: false);
		}
		else if (config != null && config.EndingId.HasValue)
		{
			EndingConfigCache = config;
			OnConclusionInfoCallback?.Invoke();
		}
		else
		{
			QuestionIds.Add(config.NextQuestionId.Value);
			CurQuestionIndex++;
			OnAnalysisClueEndCallback?.Invoke(obj: true);
		}
	}

	public void RestartGameplay()
	{
		InitGameDataOnBegin();
		OnAnalysisClueEndCallback?.Invoke(obj: true);
	}

	public void CloseGameplay()
	{
		OnGameplayAllEndCallback?.Invoke();
	}

	public void ReplaySelectClueDialog()
	{
		OnClickedReplayDialog?.Invoke();
	}

	[AsyncStateMachine(typeof(_003CRequestConfirm_003Ed__49))]
	public UniTask<bool> RequestConfirm()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestConfirm_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestConfirm_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckNeedHintButton()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int questionIdByIndex = GetQuestionIdByIndex(GetCurQuestionIndex());
		SheriffQuestionCsv value = SheriffConfig.Instance.GetQuestionById(questionIdByIndex).Value;
		bool flag = (FailureCountMap.TryGetValue(questionIdByIndex, out var value2) ? value2 : 0) >= value.SoftPityCount;
		bool flag2 = true;
		int[] array = value.SoftPityClueIds();
		foreach (int item in array)
		{
			if (!AnomalyInfo.ClueIds.Contains(item))
			{
				flag2 = false;
				break;
			}
		}
		return flag & flag2;
	}

	public void SetFailureCount()
	{
		int questionIdByIndex = GetQuestionIdByIndex(GetCurQuestionIndex());
		int num = (FailureCountMap.TryGetValue(questionIdByIndex, out var value) ? value : 0);
		FailureCountMap[questionIdByIndex] = num + 1;
	}

	public bool CheckNeedHintToggle()
	{
		return NeedHintToggle;
	}

	public void SetNeedHintToggle(bool needHintToggle)
	{
		NeedHintToggle = needHintToggle;
	}

	public bool CheckIsHinting(int clueId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (clueId <= 0)
		{
			return false;
		}
		if (!CheckNeedHintToggle())
		{
			return false;
		}
		int questionIdByIndex = GetQuestionIdByIndex(GetCurQuestionIndex());
		SheriffQuestionCsv value = SheriffConfig.Instance.GetQuestionById(questionIdByIndex).Value;
		return Array.IndexOf(value.SoftPityClueIds(), clueId) >= 0;
	}

	public void RefreshHintToggleState()
	{
		OnClueHintStateChangeCallback?.Invoke();
	}

	public void RefreshHintButtonEnable(bool isCurIndex)
	{
		OnRefreshHintButton?.Invoke(isCurIndex);
	}
}
