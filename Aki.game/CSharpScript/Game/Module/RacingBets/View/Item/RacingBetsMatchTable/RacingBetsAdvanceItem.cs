using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RacingBets.View.Item.RacingBetsMatchTable;

public class RacingBetsAdvanceItem : RacingBetsMatchItemBase
{
	private class EComponent
	{
		public const int TextTitle = 0;

		public const int LayoutDango = 1;

		public const int ItemDango = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsAdvanceItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsAdvanceItem racingBetsAdvanceItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string textStringId = ((racingBetsAdvanceItem.MatchTableType == ERacingBetsMatchTableType.GroupMatch) ? "RacingBets_Advance_Elimination" : "RacingBets_Advance_Final");
					LguiUtil.Instance.SetLocalTextNew(racingBetsAdvanceItem.GetText(0), textStringId);
					racingBetsAdvanceItem.DangoLayout = new GenericLayout<RacingBetsMatchTableDangoItem, IRacingBetsMatchTableDangoItemData>((UUILayoutBase)(object)racingBetsAdvanceItem.GetGridLayout(1), () => new RacingBetsMatchTableDangoItem());
					List<int> advanceMatchDangoList = RacingBetsModel.Instance.GetAdvanceMatchDangoList(racingBetsAdvanceItem.MatchTableType);
					Nullable matchTableConfigById = RacingBetsConfig.Instance.GetMatchTableConfigById((int)racingBetsAdvanceItem.MatchTableType);
					RacingBetsMatch value = matchTableConfigById.Value;
					int[] advancedDangoIdTargetGroupMatchListArray = value.GetAdvancedDangoIdTargetGroupMatchListArray();
					RacingBetsModel instance = RacingBetsModel.Instance;
					value = matchTableConfigById.Value;
					bool isNeedPlayLevelSequence = instance.GetRacingBetsGroupMatchData(value.FarewellMatchId).IsGroupMatchFinished();
					List<IRacingBetsMatchTableDangoItemData> list = new List<IRacingBetsMatchTableDangoItemData>();
					for (int num2 = 0; num2 < 6 * advancedDangoIdTargetGroupMatchListArray.Length; num2++)
					{
						int dangoId = ((num2 < advanceMatchDangoList.Count) ? advanceMatchDangoList[num2] : 0);
						list.Add(new RacingBetsMatchTableDangoItemData
						{
							DangoId = dangoId,
							IsNeedCheer = false,
							IsMatchFinished = false,
							IsPromote = false,
							IsNeedPlayLevelSequence = isNeedPlayLevelSequence,
							IsCurMatch = false
						});
					}
					UniTask val = racingBetsAdvanceItem.DangoLayout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	public ERacingBetsMatchTableType MatchTableType = ERacingBetsMatchTableType.GroupMatch;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
