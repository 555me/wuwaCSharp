using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsDangoRankItem : UiPanelBase
{
	private enum EComponent
	{
		RankText,
		HeadTexture,
		NameText,
		DiceTexture,
		BetItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLerpRankTargetPosition_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDangoRankItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDangoRankItem racingBetsDangoRankItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				racingBetsDangoRankItem.LerpPromise = new CustomPromise();
				racingBetsDangoRankItem.StartOffsetY = racingBetsDangoRankItem.GetDangoAnchorOffsetY(racingBetsDangoRankItem.DangoInfo.LastRank);
				racingBetsDangoRankItem.EndOffsetY = racingBetsDangoRankItem.GetDangoAnchorOffsetY(racingBetsDangoRankItem.DangoInfo.Rank);
				racingBetsDangoRankItem.CurLerpTime = 0f;
				racingBetsDangoRankItem.TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)racingBetsDangoRankItem.OnTick, 20f, 1f, (Stat)null, (string)null, true);
				if (racingBetsDangoRankItem.LerpPromise != null)
				{
					UniTask promise = racingBetsDangoRankItem.LerpPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLerpRankTargetPosition_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00e2;
				}
				goto end_IL_000e;
				IL_00e2:
				val.GetResult();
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
	private struct _003CRefreshAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDangoRankItem _003C_003E4__this;

		private string _003CendSequenceName_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDangoRankItem racingBetsDangoRankItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem? rootItem;
				UUIText? text;
				CustomPromise<bool> stopPromise2;
				switch (num)
				{
				default:
					if (racingBetsDangoRankItem.DangoInfo.LastRank != racingBetsDangoRankItem.DangoInfo.Rank)
					{
						racingBetsDangoRankItem.ReleaseHandle();
						racingBetsDangoRankItem.ReleaseLerpPromise();
						bool flag = racingBetsDangoRankItem.DangoInfo.Rank < racingBetsDangoRankItem.DangoInfo.LastRank;
						string sequenceName = (flag ? "RiseIn" : "DownIn");
						_003CendSequenceName_003E5__2 = (flag ? "RiseOut" : "DownOut");
						CustomPromise<bool> stopPromise = new CustomPromise<bool>();
						if (racingBetsDangoRankItem.UiLevelSequence != null)
						{
							val2 = racingBetsDangoRankItem.UiLevelSequence.PlaySequenceAsync(sequenceName, stopPromise, blockClick: false, playReverse: false, Time.Instance.TimeDilation);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_010a;
						}
						goto IL_0111;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016c;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_016c:
					val.GetResult();
					rootItem = racingBetsDangoRankItem.RootItem;
					if (rootItem != null)
					{
						rootItem.SetHierarchyIndex(racingBetsDangoRankItem.DangoInfo.Rank);
					}
					text = racingBetsDangoRankItem.GetText(0);
					if (text != null)
					{
						text.SetText(racingBetsDangoRankItem.DangoInfo.Rank.ToString(), true);
					}
					stopPromise2 = new CustomPromise<bool>();
					if (racingBetsDangoRankItem.UiLevelSequence != null)
					{
						val2 = racingBetsDangoRankItem.UiLevelSequence.PlaySequenceAsync(_003CendSequenceName_003E5__2, stopPromise2, blockClick: false, playReverse: false, Time.Instance.TimeDilation);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__14>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_010a:
					val.GetResult();
					goto IL_0111;
					IL_0111:
					val2 = racingBetsDangoRankItem.LerpRankTargetPosition();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_016c;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CendSequenceName_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CendSequenceName_003E5__2 = null;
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

	public UiBehaviorLevelSequence? UiLevelSequence;

	private RacingBetsDungeonDangoInfo DangoInfo;

	private int DangoRankInterval;

	public int LerpTime = 1000;

	private float CurLerpTime;

	private float StartOffsetY;

	private float EndOffsetY;

	private CustomPromise? LerpPromise;

	private TimerHandle? TimerHandle;

	private UCurveFloat? LerpCurve;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnBeforeCreateImplement()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	public void Init(RacingBetsDungeonDangoInfo data, UCurveFloat lerpCurve, int itemInterval)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		DangoInfo = data;
		LerpCurve = lerpCurve;
		DangoRankInterval = itemInterval;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.Rank.ToString(), true);
		}
		DangoData dangoData = DangoManager.Instance.GetDangoData(data.DangoId);
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.ShowTextNew(dangoData.NameKey);
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffsetY(GetDangoAnchorOffsetY(data.Rank));
		}
		Dango value = dangoData.DangoConfig.Value;
		SetTextureShowUntilLoaded(value.IconSmall, GetTexture(1));
		Nullable diceConfig = data.GetDiceConfig();
		if (diceConfig.HasValue)
		{
			Dice value2 = diceConfig.Value;
			SetTextureShowUntilLoaded(value2.RollDiceBackgroundIcon, GetTexture(3));
		}
		bool uIActive = RacingBetsModel.Instance.IsDungeonBettingDango(data.DangoId);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__14))]
	public UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLerpRankTargetPosition_003Ed__15))]
	public UniTask LerpRankTargetPosition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLerpRankTargetPosition_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLerpRankTargetPosition_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTick(float deltaTime)
	{
		CurLerpTime += deltaTime;
		float num = (float)LerpTime / Time.Instance.TimeDilation;
		if (CurLerpTime >= num)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorOffsetY(EndOffsetY);
			}
			ReleaseLerpPromise();
			ReleaseHandle();
		}
		else if (LerpCurve != null)
		{
			float anchorOffsetY = LerpCurve.GetFloatValue(CurLerpTime / num) * (EndOffsetY - StartOffsetY) + StartOffsetY;
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetAnchorOffsetY(anchorOffsetY);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		ReleaseHandle();
		ReleaseLerpPromise();
	}

	private float GetDangoAnchorOffsetY(int rank)
	{
		if (RootItem == null)
		{
			return 0f;
		}
		return (float)(-(rank - 1)) * (RootItem.GetHeight() + (float)DangoRankInterval);
	}

	public void ReleaseHandle()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void ReleaseLerpPromise()
	{
		if (LerpPromise != null)
		{
			LerpPromise.SetResult();
			LerpPromise = null;
		}
	}
}
