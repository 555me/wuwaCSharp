using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowSequence
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStopPromise_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowSequence _003C_003E4__this;

		public bool isForced;

		private Awaiter _003C_003Eu__1;

		private Transform _003CfinalTransform_003E5__2;

		private bool _003CbGroundFixed_003E5__3;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowSequence flowSequence = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				TsBaseCharacter baseCharacter;
				switch (num)
				{
				default:
					val3 = PlotController.Instance.CheckFormation();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStopPromise_003Ed__35>(ref val2, ref this);
						return;
					}
					goto IL_0083;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0316;
					}
					IL_03b2:
					_003CfinalTransform_003E5__2 = null;
					break;
					IL_0083:
					val2.GetResult();
					val3 = PlotController.Instance.CheckSwitchSubLevel();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStopPromise_003Ed__35>(ref val2, ref this);
						return;
					}
					goto IL_00e9;
					IL_0316:
					val.GetResult();
					baseCharacter = Global.BaseCharacter;
					if (_003CbGroundFixed_003E5__3 && ((baseCharacter != null) ? ((ACharacter)baseCharacter).CharacterMovement : null) != null && ((ACharacter)baseCharacter).CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3))
					{
						baseCharacter.KuroSetMovementMode(new SetMovementModeInfo
						{
							Mode = TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)baseCharacter).CharacterMovement.DefaultLandMovementMode),
							CustomMode = 0,
							Context = "[FlowSequence.StopPromise] 跳过剧情传送后贴地恢复"
						});
					}
					FlowNetworks.RequestSeqEndPosition(flowSequence.Context, (IVector)(object)_003CfinalTransform_003E5__2.GetLocation(), (IRotator)(object)_003CfinalTransform_003E5__2.GetRotation().Rotator((Rotator)null));
					goto IL_03b2;
					IL_00e9:
					val2.GetResult();
					if (!flowSequence.IsSkipping)
					{
						if (!isForced)
						{
							val3 = FlowController.Instance.WaitSubActionsFinishAsync();
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStopPromise_003Ed__35>(ref val2, ref this);
								return;
							}
							goto IL_015f;
						}
					}
					else if (!AutoRunModel.Instance.IsInLogicTreeGmMode())
					{
						int num2 = ((flowSequence.CurTalkItem != null && flowSequence.IdIndexMap.TryGetValue(flowSequence.CurTalkItem.Id, out var value)) ? value : 0);
						if (num2 >= 0 && num2 < flowSequence.IsFadeEnd.Count && flowSequence.IsFadeEnd[num2])
						{
							PlotModel.Instance.IsFadeIn = true;
						}
						if (flowSequence.FinalPos == null)
						{
							break;
						}
						_003CfinalTransform_003E5__2 = ((num2 < flowSequence.FinalPos.Count) ? flowSequence.FinalPos[num2] : null);
						if (_003CfinalTransform_003E5__2 == null)
						{
							Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "剧情SeqDA的FinalPos未配置，跳过时最终位置将不准确，联系策划修改", default(ReadOnlySpan<(string, object)>));
							goto IL_03b2;
						}
						Vector val4 = _003CfinalTransform_003E5__2.GetLocation();
						_003CbGroundFixed_003E5__3 = false;
						CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
						if (characterActorComponent != null)
						{
							var (flag, val5) = characterActorComponent.FixActorLocation(-60f, showLog: true, val4, "FlowSequence.Stop");
							if (flag && val5 != null)
							{
								val4 = Vector.Create((IVector)(object)val5);
								_003CbGroundFixed_003E5__3 = true;
							}
						}
						val = TeleportController.Instance.TeleportToPositionNoLoading(val4.ToUeVector(false), _003CfinalTransform_003E5__2.GetRotation().Rotator((Rotator)null).ToUeRotator(), "FlowSequence.Stop", bNeedRestoreCamera: false).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStopPromise_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0316;
					}
					goto end_IL_000e;
					IL_015f:
					val2.GetResult();
					goto end_IL_000e;
				}
				List<FName>.Enumerator enumerator = flowSequence.NpcPerformArray.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						FName current = enumerator.Current;
						if (!flowSequence.NpcPerformRelationMap.TryGetValue(current, out NpcRelation value2))
						{
							Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[FlowSequence] Relation快照获取失败", new ReadOnlySpan<(string, object)>(("Key", (object)((object)current/*cast due to constrained. prefix*/).ToString())));
						}
						else
						{
							SeqNpcPerformStateManager.Instance.Restore(value2, "FlowSequence结束");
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

	public const int FINISH_INDEX = -1;

	public const int INVALID_INDEX = -2;

	private bool IsInitInner;

	private bool IsPlayingInner;

	private ShowTalk? CurShowTalk;

	private readonly Dictionary<int, int> IdIndexMap = new Dictionary<int, int>();

	private int NextSequenceIndex = -2;

	private ITalkItem? CurTalkItem;

	private FlowContext? Context;

	private bool IsSubtitleShowed;

	private bool IsOptionSelected;

	private bool IsSkipping;

	private int? NextTalkIndex = 0;

	private List<Transform?>? FinalPos;

	private readonly List<bool> IsFadeEnd = new List<bool>();

	private readonly Dictionary<int, HashSet<string>> FrameEventsMap = new Dictionary<int, HashSet<string>>();

	private readonly Dictionary<string, List<ActionInfo>> FrameEvents = new Dictionary<string, List<ActionInfo>>();

	public CustomPromise? SubtitleActionPromise;

	public CustomPromise? OptionActionPromise;

	private readonly Dictionary<int, ITalkItemQte> CurrentQte = new Dictionary<int, ITalkItemQte>();

	private readonly Dictionary<int, int> QteLatentAction = new Dictionary<int, int>();

	private TimerHandle? DelayEnableSkipTimer;

	private readonly List<FName> NpcPerformArray = new List<FName>();

	private readonly Dictionary<FName, NpcRelation> NpcPerformRelationMap = new Dictionary<FName, NpcRelation>();

	private int LastId = -1;

	private bool LastHasOption;

	public bool IsInit => IsInitInner;

	public bool IsPlaying => IsPlayingInner;

	public void Clear()
	{
		IsInitInner = false;
		IsPlayingInner = false;
		CurShowTalk = null;
		IdIndexMap.Clear();
		NextSequenceIndex = -2;
		CurTalkItem = null;
		Context = null;
		IsSubtitleShowed = false;
		IsOptionSelected = false;
		IsSkipping = false;
		NextTalkIndex = null;
		FinalPos = null;
		IsFadeEnd.Clear();
		FrameEventsMap.Clear();
		FrameEvents.Clear();
		LastId = -1;
		LastHasOption = false;
		CurrentQte.Clear();
		QteLatentAction.Clear();
		if (DelayEnableSkipTimer != null)
		{
			TimerSystem.Instance.Remove(DelayEnableSkipTimer);
		}
		DelayEnableSkipTimer = null;
		NpcPerformArray.Clear();
		NpcPerformRelationMap.Clear();
	}

	public void Init(ShowTalk inParams, FlowContext context)
	{
		Clear();
		CurShowTalk = inParams;
		if (CurShowTalk == null || StringUtils.IsEmpty(CurShowTalk.SequenceDataAsset))
		{
			FlowController.Instance.LogError("[FlowSequence] 配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (CurShowTalk.TalkSequence != null)
		{
			for (int i = 0; i < CurShowTalk.TalkSequence.Count; i++)
			{
				foreach (int item in CurShowTalk.TalkSequence[i])
				{
					if (!IdIndexMap.TryAdd(item, i))
					{
						FlowController.Instance.LogError("[FlowSequence] 初始化分段时Id重复", default(ReadOnlySpan<(string, object)>));
					}
				}
			}
		}
		Context = context;
		Context.CurTalkId = -1;
		Context.CurOptionId = -1;
		Context.CurSubActionId = 0;
		NextSequenceIndex = 0;
		NextTalkIndex = 0;
		IsInitInner = true;
		EventSystem.Instance.Add<float>(EEventName.PlotSequencePlay, OnSequenceStart);
	}

	private void OnSequenceStart(float viewBlendDuration)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		float num = viewBlendDuration * 1000f;
		if (num > 20f && num < 180000f)
		{
			DelayEnableSkipTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				FlowController.Instance.EnableSkip(enable: true);
				DelayEnableSkipTimer = null;
			}), num, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			FlowController.Instance.EnableSkip(enable: true);
		}
	}

	public void Start(bool bSeamless)
	{
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected Obj, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected Obj, but got Unknown
		if (!IsInit || IsPlaying)
		{
			return;
		}
		IsPlayingInner = true;
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelA)
		{
			SequenceModel.Instance.Type = EPlotSequenceType.过场;
		}
		else if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelB)
		{
			SequenceModel.Instance.Type = EPlotSequenceType.站桩;
		}
		PlotController.Instance.PlotViewManager.EmitPlotStartShowTalk(CurShowTalk);
		PlotModel.Instance.CurShowTalk = CurShowTalk;
		PlotModel.Instance.ResetOptionReadState(CurShowTalk);
		List<ISequenceFrameEvent> list = new List<ISequenceFrameEvent>();
		if (CurShowTalk.TalkFrameEvents != null)
		{
			foreach (IShowTalkFrameEvent talkFrameEvent in CurShowTalk.TalkFrameEvents)
			{
				list.Add(talkFrameEvent.FrameEvent);
				Dictionary<int, HashSet<string>> frameEventsMap = SequenceModel.Instance.FrameEventsMap;
				IShowTalkFrameEventPosition position = talkFrameEvent.Position;
				HashSet<string> value;
				if (!frameEventsMap.ContainsKey((position != null) ? position.TalkItemId : 0))
				{
					HashSet<string> hashSet = new HashSet<string>();
					hashSet.Add(talkFrameEvent.FrameEvent.EventKey);
					SequenceModel.Instance.FrameEventsMap.Add(talkFrameEvent.Position.TalkItemId, hashSet);
				}
				else if (SequenceModel.Instance.FrameEventsMap.TryGetValue(talkFrameEvent.Position.TalkItemId, out value))
				{
					value.Add(talkFrameEvent.FrameEvent.EventKey);
					SequenceModel.Instance.FrameEventsMap[talkFrameEvent.Position.TalkItemId] = value;
				}
			}
		}
		List<string> list2 = new List<string>();
		EPlotLevel? plotLevel = PlotModel.Instance.PlotConfig.PlotLevel;
		if ((plotLevel == EPlotLevel.LevelB || plotLevel == EPlotLevel.ControlEntity) && CurShowTalk.TalkItems != null)
		{
			foreach (ITalkItem talkItem in CurShowTalk.TalkItems)
			{
				string sequenceMouthAnimKey = SequenceMouthAnimUtil.GetSequenceMouthAnimKey(talkItem);
				if (sequenceMouthAnimKey != null && !list2.Contains(sequenceMouthAnimKey))
				{
					list2.Add(sequenceMouthAnimKey);
				}
			}
		}
		if (!Context.IsBackground)
		{
			SequenceController.Instance.Play(new PlaySequenceData
			{
				Path = CurShowTalk.SequenceDataAsset,
				ResetCamera = CurShowTalk.ResetCamera,
				FrameEvents = list,
				SeqBlendAnim = CurShowTalk.SeqBlendAnim
			}, list2, OnSequenceStop, bSeamless);
		}
		else
		{
			SequenceController.Instance.ManualFinish();
			SequenceController.Instance.LoadData(new PlaySequenceData
			{
				Path = CurShowTalk.SequenceDataAsset,
				ResetCamera = CurShowTalk.ResetCamera,
				FrameEvents = list
			}, Skip);
		}
	}

	public void Stop(bool isForced = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsInit)
		{
			if (IsPlaying)
			{
				IsPlayingInner = false;
				SequenceController.Instance.ManualFinish();
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(StopPromise(isForced), (Action)FinalHandle));
		}
	}

	[AsyncStateMachine(typeof(_003CStopPromise_003Ed__35))]
	private UniTask StopPromise(bool isForced)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStopPromise_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isForced = isForced;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStopPromise_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FinalHandle()
	{
		if (IsInit && Context != null)
		{
			Context.CurTalkId = -1;
			Context.CurOptionId = -1;
			Context.CurSubActionId = 0;
			Context.CurShowTalk = null;
			Context.CurShowTalkActionId = 0;
			PlotModel.Instance.ClearOptionReadState();
			PlotModel.Instance.CurShowTalk = null;
			PlotModel.Instance.OptionEnable = true;
			FlowController.Instance.EnableSkip(enable: false);
			EventSystem.Instance.Remove<float>(EEventName.PlotSequencePlay, OnSequenceStart);
			Clear();
			EventSystem.Instance.Emit(EEventName.PlotEndShowTalk);
			FlowController.Instance.RunNextAction();
		}
	}

	public void Skip()
	{
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInit || !IsPlaying || IsSkipping)
		{
			return;
		}
		IsSkipping = true;
		if (SequenceModel.Instance.CurFinalPos.Count != 0)
		{
			FinalPos = new List<Transform>(SequenceModel.Instance.CurFinalPos);
		}
		foreach (bool item in SequenceModel.Instance.IsFadeEnd)
		{
			IsFadeEnd.Add(item);
		}
		foreach (KeyValuePair<string, List<ActionInfo>> frameEvent in SequenceModel.Instance.FrameEvents)
		{
			FrameEvents[frameEvent.Key] = frameEvent.Value;
		}
		foreach (KeyValuePair<int, HashSet<string>> item2 in SequenceModel.Instance.FrameEventsMap)
		{
			FrameEventsMap[item2.Key] = item2.Value;
		}
		foreach (KeyValuePair<int, HashSet<string>> item3 in SequenceModel.Instance.FrameEventsMap)
		{
			FrameEventsMap[item3.Key] = item3.Value;
		}
		foreach (Entity item4 in SequenceModel.Instance.NeedHideNpcSet)
		{
			CreatureController.Instance.SetEntityEnable(item4, enable: true, "显示NPC");
		}
		SequenceModel.Instance.NeedHideNpcSet.Clear();
		if (SequenceModel.Instance.PlotBindingVehicle?.Entity != null)
		{
			CreatureController.Instance.SetEntityEnable((Entity?)(object)SequenceModel.Instance.PlotBindingVehicle?.Entity, enable: true, "Plot enable vehicle");
			SequenceModel.Instance.PlotBindingVehicle = null;
		}
		foreach (FName item5 in SequenceModel.Instance.NpcGroupPerform)
		{
			NpcPerformArray.Add(item5);
			if (SequenceModel.Instance.NpcRelationMap.TryGetValue(item5, out NpcRelation value))
			{
				NpcPerformRelationMap[item5] = value;
			}
		}
		SequenceController.Instance.ManualFinish();
		IsPlayingInner = false;
		if (CurrentQte.Count > 0)
		{
			foreach (int item6 in new List<int>(CurrentQte.Keys))
			{
				OnQteEnd(item6);
			}
		}
		if (IsSubtitleShowed)
		{
			OnSubtitleEnd(CurTalkItem.Id);
		}
		else if (HasOption() && !IsOptionSelected)
		{
			ITalkItem? curTalkItem = CurTalkItem;
			RunSequenceFrameEventsWhenSkip((curTalkItem != null) ? new int?(curTalkItem.Id) : ((int?)null));
			OnSelectOption(FlowController.Instance.GetRecommendedOption(CurTalkItem));
		}
		else if (NextTalkIndex >= CurShowTalk.TalkItems.Count)
		{
			ITalkItem? curTalkItem2 = CurTalkItem;
			RunSequenceFrameEventsWhenSkip((curTalkItem2 != null) ? new int?(curTalkItem2.Id) : ((int?)null));
			OnSequenceStop(_: false);
		}
		else
		{
			ITalkItem? curTalkItem3 = CurTalkItem;
			RunSequenceFrameEventsWhenSkip((curTalkItem3 != null) ? new int?(curTalkItem3.Id) : ((int?)null));
			int id = CurShowTalk.TalkItems[NextTalkIndex.Value].Id;
			OnSubtitleStart(id);
			OnSubtitleEnd(id);
		}
	}

	private void SubtitleActionCallback(bool result)
	{
		if (SubtitleActionPromise != null)
		{
			CustomPromise? subtitleActionPromise = SubtitleActionPromise;
			SubtitleActionPromise = null;
			subtitleActionPromise.SetResult();
		}
		if (IsSkipping && result)
		{
			if (HasOption())
			{
				OnSelectOption(FlowController.Instance.GetRecommendedOption(CurTalkItem));
				return;
			}
			if (NextTalkIndex >= CurShowTalk.TalkItems.Count)
			{
				OnSequenceStop(_: false);
				return;
			}
			int id = CurShowTalk.TalkItems[NextTalkIndex.Value].Id;
			OnSubtitleStart(id);
			OnSubtitleEnd(id);
		}
	}

	private void OptionActionCallback(bool result)
	{
		if (OptionActionPromise != null)
		{
			CustomPromise? optionActionPromise = OptionActionPromise;
			OptionActionPromise = null;
			optionActionPromise.SetResult();
		}
		if (result && IsSkipping)
		{
			if (NextTalkIndex >= CurShowTalk.TalkItems.Count)
			{
				OnSequenceStop(_: false);
				return;
			}
			int id = CurShowTalk.TalkItems[NextTalkIndex.Value].Id;
			OnSubtitleStart(id);
			OnSubtitleEnd(id);
		}
	}

	private bool HasOption()
	{
		ITalkItem? curTalkItem = CurTalkItem;
		if (((curTalkItem != null) ? curTalkItem.Options : null) != null)
		{
			ITalkItem? curTalkItem2 = CurTalkItem;
			if (curTalkItem2 == null)
			{
				return false;
			}
			return curTalkItem2.Options?.Count > 0;
		}
		return false;
	}

	private void CheckLastAndSetNew()
	{
		if (LastHasOption && !IsOptionSelected)
		{
			FlowController.Instance.LogError("遗漏选项", ("Miss TalkItem Id", (object)LastId));
		}
		ITalkItem? curTalkItem = CurTalkItem;
		LastId = ((curTalkItem != null) ? curTalkItem.Id : (-1));
		LastHasOption = HasOption();
	}

	public void OnJumpTalk(int talkId)
	{
		if (!IsInit)
		{
			return;
		}
		NextSequenceIndex = IdIndexMap.GetValueOrDefault(talkId, -1);
		SequenceController.Instance.SetNextSequenceIndex(NextSequenceIndex);
		NextTalkIndex = -1;
		for (int i = 0; i < CurShowTalk.TalkItems.Count; i++)
		{
			if (CurShowTalk.TalkItems[i].Id == talkId)
			{
				NextTalkIndex = i;
				break;
			}
		}
		if (IsSkipping)
		{
			OnSubtitleStart(talkId);
			OnSubtitleEnd(talkId);
		}
	}

	public void OnFinishTalk()
	{
		if (IsInit)
		{
			NextSequenceIndex = -1;
			SequenceController.Instance.SetNextSequenceIndex(NextSequenceIndex);
			if (IsSkipping)
			{
				OnSequenceStop(_: false);
			}
		}
	}

	public bool IsCurrentSubtitle(int talkId)
	{
		if (IsSubtitleShowed)
		{
			ITalkItem? curTalkItem = CurTalkItem;
			if (curTalkItem == null)
			{
				return false;
			}
			return curTalkItem.Id == talkId;
		}
		return false;
	}

	public void OnSubtitleStart(int talkId)
	{
		if (!IsInit)
		{
			return;
		}
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence][Subtitle] 字幕显示", new ReadOnlySpan<(string, object)>(("talkId", (object)talkId)));
		ITalkItem val = null;
		foreach (ITalkItem talkItem in CurShowTalk.TalkItems)
		{
			if (talkItem.Id == talkId)
			{
				val = talkItem;
				break;
			}
		}
		if (GetNextTalkItem().Id != talkId)
		{
			FlowController instance = FlowController.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("talkId", talkId);
			buffer[1] = ("SeqIndex", SequenceModel.Instance.SubSeqIndex);
			buffer[2] = ("index in seq", NextTalkIndex);
			instance.LogError("[FlowSequence][Subtitle] Seq字幕顺序与编辑器对不上", buffer);
			NextTalkIndex = CurShowTalk.TalkItems.IndexOf(val);
		}
		NextTalkIndex++;
		if (val == null)
		{
			FlowController.Instance.LogError("[FlowSequence][Subtitle] 依赖编辑器的Seq找不到字幕", ("talkItem.ID", (object)talkId));
		}
		IsSubtitleShowed = true;
		Context.CurTalkId = talkId;
		Context.CurOptionId = -1;
		CurTalkItem = val;
		CheckLastAndSetNew();
		IsOptionSelected = false;
	}

	public bool OnSubtitleEnd(int? id = null)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		if (IsSkipping)
		{
			RunSequenceFrameEventsWhenSkip(id.Value);
		}
		if (!IsInit || !IsSubtitleShowed)
		{
			return false;
		}
		if (id.HasValue && CurTalkItem.Id != id)
		{
			FlowController instance = FlowController.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", id);
			buffer[1] = ("cur", CurTalkItem.Id);
			instance.LogError("[FlowSequence] 结束对话Id错误", buffer);
			return false;
		}
		IsSubtitleShowed = false;
		SubtitleActionPromise = new CustomPromise();
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence][Subtitle] 字幕关闭", default(ReadOnlySpan<(string, object)>));
		RunSubActions(CurTalkItem.Actions, SubtitleActionCallback);
		return true;
	}

	public int OnQteStart(int id)
	{
		ITalkItem val = null;
		foreach (ITalkItem talkItem in CurShowTalk.TalkItems)
		{
			if (talkItem.Id == id)
			{
				val = talkItem;
				break;
			}
		}
		if (GetNextTalkItem().Id != id)
		{
			FlowController instance = FlowController.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("id", id);
			buffer[1] = ("SeqIndex", SequenceModel.Instance.SubSeqIndex);
			buffer[2] = ("index in seq", NextTalkIndex);
			instance.LogError("[FlowSequence][Subtitle] Qte在Seq中顺序与编辑器不符合", buffer);
			NextTalkIndex = CurShowTalk.TalkItems.IndexOf(val);
		}
		NextTalkIndex++;
		ITalkItemQte val2 = (ITalkItemQte)(object)((val is ITalkItemQte) ? val : null);
		CurrentQte[id] = val2;
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence][Subtitle] Qte开启", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return val2.QteId;
	}

	public void OnQteExecute(int talkId, bool result)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected I4, but got Unknown
		if (!CurrentQte.TryGetValue(talkId, out ITalkItemQte value))
		{
			return;
		}
		QteLatentAction[talkId] = -1;
		if (((ITalkItem)value).Options == null || ((ITalkItem)value).Options.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ((ITalkItem)value).Options.Count; i++)
		{
			ITalkOption val = ((ITalkItem)value).Options[i];
			if (val.TypeParams == null)
			{
				continue;
			}
			ETalkOptionParamType type = val.TypeParams.Type;
			switch ((int)type)
			{
			case 0:
				if (result)
				{
					OnQteOption((ITalkItem)(object)value, i);
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("id", talkId);
					buffer2[1] = ("optionIndex", i);
					instance2.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence][Subtitle] Qte成功执行", (ReadOnlySpan<(string, object)>)buffer2);
				}
				break;
			case 1:
				if (!result)
				{
					OnQteOption((ITalkItem)(object)value, i);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("id", talkId);
					buffer[1] = ("optionIndex", i);
					instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence][Subtitle] Qte失败执行", (ReadOnlySpan<(string, object)>)buffer);
				}
				break;
			case 2:
				if (result)
				{
					QteLatentAction[talkId] = i;
				}
				break;
			case 3:
				if (!result)
				{
					QteLatentAction[talkId] = i;
				}
				break;
			}
		}
	}

	public void OnQteEnd(int talkId)
	{
		if (!CurrentQte.ContainsKey(talkId))
		{
			return;
		}
		if (!QteLatentAction.ContainsKey(talkId))
		{
			if (!IsSkipping)
			{
				return;
			}
			OnQteExecute(talkId, result: false);
		}
		ITalkItemQte talkItem = CurrentQte[talkId];
		int num = QteLatentAction[talkId];
		QteLatentAction.Remove(talkId);
		CurrentQte.Remove(talkId);
		if (num != -1)
		{
			OnQteOption((ITalkItem)(object)talkItem, num);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("id", talkId);
			buffer[1] = ("delay option index", num);
			buffer[2] = ("delay no more", IsSkipping);
			instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence][Subtitle] Qte关闭", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void OnSequenceStop(bool _)
	{
		CheckLastAndSetNew();
		IsPlayingInner = false;
		Stop();
	}

	public bool OnSelectOption(int index)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		if (!IsInit)
		{
			return false;
		}
		if (Context.CurOptionId != -1 || IsOptionSelected)
		{
			return false;
		}
		IsOptionSelected = true;
		ITalkItem curTalkItem = CurTalkItem;
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence] 选择选项", new ReadOnlySpan<(string, object)>(("index", (object)index)));
		int num = curTalkItem.Options?.Count ?? 0;
		List<ActionInfo> actions = ((index < num) ? curTalkItem.Options[index].Actions : null);
		if (index >= num)
		{
			FlowController.Instance.LogError("[FlowSequence] 选项超出下标", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		FlowController.Instance.SelectOption(curTalkItem.Id, index);
		OptionActionPromise = new CustomPromise();
		RunSubActions(actions, OptionActionCallback);
		return true;
	}

	private void OnQteOption(ITalkItem talkItem, int index)
	{
		if (talkItem.Options != null && talkItem.Options.Count != 0)
		{
			FlowController.Instance.SelectOption(talkItem.Id, index);
			RunSubActions(talkItem.Options[index].Actions, null, append: true);
		}
	}

	private void RunSubActions(List<ActionInfo>? actions, Action<bool>? callback = null, bool append = false)
	{
		FlowController.Instance.ExecuteSubActions(actions, (bool result) =>
		{
			callback?.Invoke(result);
		}, append);
	}

	public ITalkItem? CreateSubtitleFromTalkItem(int talkId)
	{
		if (!IsInit)
		{
			return null;
		}
		ITalkItem val = null;
		foreach (ITalkItem talkItem in CurShowTalk.TalkItems)
		{
			if (talkItem.Id == talkId)
			{
				val = talkItem;
				break;
			}
		}
		if (val == null)
		{
			FlowController.Instance.LogError("[FlowSequence] 剧情Seq找不到字幕", ("talkId", (object)talkId));
		}
		return val;
	}

	public ITalkItem? GetNextTalkItem()
	{
		if (!NextTalkIndex.HasValue || CurShowTalk == null || CurShowTalk.TalkItems.Count <= 0 || !(CurShowTalk.TalkItems.Count > NextTalkIndex))
		{
			return null;
		}
		return CurShowTalk.TalkItems[NextTalkIndex.Value];
	}

	public void RunSequenceFrameEventsWhenSkip(int? id)
	{
		if (!id.HasValue)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "RunSequenceFrameEventsWhenSkip 但id为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HashSet<string> hashSet = null;
		if (FrameEventsMap.TryGetValue(id.Value, out HashSet<string> value))
		{
			hashSet = value;
		}
		if (hashSet == null)
		{
			return;
		}
		foreach (string item in hashSet)
		{
			if (FrameEvents.TryGetValue(item, out List<ActionInfo> value2) && value2.Count != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("id", id);
				buffer[1] = ("key", item);
				instance.Info((ELogModule)115, (ELogAuthor)46, "RunSequenceFrameEventsWhenSkip", (ReadOnlySpan<(string, object)>)buffer);
				FlowController.Instance.ExecuteSubActions(value2, (bool result) =>
				{
				});
			}
		}
	}

	public List<int> GetAllQte()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		List<int> list = new List<int>();
		ShowTalk? curShowTalk = CurShowTalk;
		if (((curShowTalk != null) ? curShowTalk.TalkItems : null) != null)
		{
			foreach (ITalkItem talkItem in CurShowTalk.TalkItems)
			{
				if ((int)talkItem.Type.GetValueOrDefault() == 4)
				{
					list.Add(((ITalkItemQte)((talkItem is ITalkItemQte) ? talkItem : null)).QteId);
				}
			}
		}
		return list;
	}
}
