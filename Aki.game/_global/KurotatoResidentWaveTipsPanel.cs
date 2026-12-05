using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class KurotatoResidentWaveTipsPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int TextWaveNum = 0;

		public const int TextWaveTitle = 1;

		public const int PanelDrag = 2;

		public const int PanelPoint = 3;

		public const int Texture = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoResidentWaveTipsPanel _003C_003E4__this;

		private KurotatoWavePointItem _003CwavePointTemplate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoResidentWaveTipsPanel kurotatoResidentWaveTipsPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				List<UniTask> list;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)kurotatoResidentWaveTipsPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_007b;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0109:
					val.GetResult();
					kurotatoResidentWaveTipsPanel.WavePointWidth = _003CwavePointTemplate_003E5__2.GetRootItem().GetWidth();
					item = kurotatoResidentWaveTipsPanel.GetItem(2);
					list = new List<UniTask>();
					for (int i = 1; i < 12; i++)
					{
						KurotatoWavePointItem kurotatoWavePointItem = new KurotatoWavePointItem();
						kurotatoResidentWaveTipsPanel.WavePointItems[i] = kurotatoWavePointItem;
						list.Add(kurotatoWavePointItem.CreateByActorAsync(((UActorComponent)LguiUtil.Instance.CopyItem(_003CwavePointTemplate_003E5__2.GetRootItem(), (USceneComponent?)(object)item)).GetOwner()));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_007b:
					val.GetResult();
					_003CwavePointTemplate_003E5__2 = new KurotatoWavePointItem();
					kurotatoResidentWaveTipsPanel.WavePointItems[0] = _003CwavePointTemplate_003E5__2;
					val2 = _003CwavePointTemplate_003E5__2.CreateByActorAsync(((UActorComponent)kurotatoResidentWaveTipsPanel.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CwavePointTemplate_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CwavePointTemplate_003E5__2 = null;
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

	private const int WAVE_POINT_COUNT = 12;

	private const int WAVE_POINT_CENTER_INDEX = 6;

	private const float WAVE_POINT_MOVE_SPEED = 0.25f;

	private LevelSequencePlayer SequencePlayer;

	private readonly KurotatoWavePointItem[] WavePointItems = new KurotatoWavePointItem[12];

	private float WavePointWidth;

	private bool NeedTick;

	private float MoveLengthRecord;

	private bool TickEnabled;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeShow()
	{
		BehaviorTreeUpdateDelegateProxy behaviorDelegate = KurotatoModel.Instance.BattleData.BehaviorDelegate;
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.Batch.ToEnumString(), OnBatchUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.MaxBatch.ToEnumString(), OnMaxBatchUpdate);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
		TickEnabled = true;
		Refresh(advanced: false);
		GetItem(4).SetUIActive(false);
	}

	protected override void OnBeforeHide()
	{
		BehaviorTreeUpdateDelegateProxy behaviorDelegate = KurotatoModel.Instance.BattleData.BehaviorDelegate;
		behaviorDelegate.RemoveTreeVarUpdateDelegate(EKurotatoSystemVarType.Batch.ToEnumString(), OnBatchUpdate);
		behaviorDelegate.RemoveTreeVarUpdateDelegate(EKurotatoSystemVarType.MaxBatch.ToEnumString(), OnMaxBatchUpdate);
		EventSystem.Instance.Remove<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
		TickEnabled = false;
		NeedTick = false;
	}

	public void ShowTips()
	{
		Show();
	}

	public void HideTips()
	{
		Hide();
	}

	public void OnTick(float delta)
	{
		if (TickEnabled && NeedTick)
		{
			float num = 0.25f * delta;
			if (MoveLengthRecord - num < 0f)
			{
				num = MoveLengthRecord;
			}
			MoveLengthRecord -= num;
			if (MoveLengthRecord <= 0f)
			{
				NeedTick = false;
			}
			for (int i = 0; i < 12; i++)
			{
				KurotatoWavePointItem kurotatoWavePointItem = WavePointItems[i];
				kurotatoWavePointItem.GetRootItem().SetAnchorOffsetX(kurotatoWavePointItem.GetRootItem().GetAnchorOffsetX() - num);
			}
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "MoveLeft")
		{
			NeedTick = true;
			MoveLengthRecord = WavePointWidth;
		}
	}

	private void OnBatchUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		int num2 = (int)((lastVarDefine != null) ? MathUtils.Instance.LongToNumber(lastVarDefine.Int) : num);
		bool flag = num > num2;
		Refresh(flag);
		if (flag)
		{
			SequencePlayer.PlayOrReplaySequenceByName("Move");
		}
	}

	private void OnMaxBatchUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		Refresh(advanced: false);
	}

	private void Refresh(bool advanced)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		bool isEndlessWave = instance.GetIsEndlessWave();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), isEndlessWave ? "SurvivorsCombat_EndlessMode" : "SurvivorsCombat_WavePeriod");
		((UUIItem)GetText(0)).SetUIActive(!isEndlessWave);
		GetItem(2).SetUIActive(!isEndlessWave);
		if (isEndlessWave)
		{
			return;
		}
		int batch = instance.BattleData.GetBatch();
		int maxBatch = instance.BattleData.GetMaxBatch();
		GetText(0).SetText($"{batch}/{maxBatch}", true);
		int curLevelId = instance.GetCurLevelId();
		List<KurotatoWave> waveByLevelId = KurotatoConfig.Instance.GetWaveByLevelId(curLevelId);
		bool flag = false;
		foreach (KurotatoWave item in waveByLevelId)
		{
			KurotatoWave current = item;
			if (current.Wave == batch)
			{
				flag = current.WaveType == 1;
				break;
			}
		}
		GetItem(4).SetUIActive(flag);
		((UUIItem)GetText(0)).SetUIActive(!flag);
		LayoutWavePoints(batch, maxBatch, advanced);
	}

	private void LayoutWavePoints(int curWave, int maxBatch, bool advanced)
	{
		int num = curWave - 1;
		int num2 = Math.Max(0, 6 - num);
		int num3 = (advanced ? 1 : 0);
		for (int i = 0; i < 12; i++)
		{
			UUIItem rootItem = WavePointItems[i].GetRootItem();
			if (i < num2)
			{
				rootItem.SetUIActive(false);
				continue;
			}
			int num4 = i - num2;
			int num5 = num - (6 - num2) + num4;
			rootItem.SetUIActive(num5 < maxBatch);
			WavePointItems[i].SetLightVisible(num5 <= num);
			rootItem.SetAnchorOffsetX(WavePointWidth * (float)(num2 - 6 + num4 + num3));
		}
	}
}
