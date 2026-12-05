using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RacingBets.View.Item.RacingBetsMatchTable;

public class RacingBetsMatchItem : RacingBetsMatchItemBase
{
	private class EComponent
	{
		public const int TextureBg = 0;

		public const int SpriteEmoji = 1;

		public const int TextName = 2;

		public const int LayoutDango = 3;

		public const int ItemRole = 4;

		public const int ItemOneLegMatchPanel = 5;

		public const int ItemOneLegMatchRacing = 6;

		public const int BtnOneLegMatchReplay = 7;

		public const int TextLegMatchName = 8;

		public const int TextDate = 9;

		public const int ItemTwoLegMatchPanel = 10;

		public const int ItemFirstHaltMatchRacing = 11;

		public const int ItemSecondHaltMatchRacing = 12;

		public const int BtnFirstHaltMatchReplay = 13;

		public const int TextFirstHaltName = 14;

		public const int TextFirstHaltDate = 15;

		public const int BtnSecondHaltMatchReplay = 16;

		public const int TextSecondHaltName = 17;

		public const int TextSecondHaltDate = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMatchItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMatchItem racingBetsMatchItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsMatchItem.DangoLayout = new GenericLayout<RacingBetsMatchTableDangoItem, IRacingBetsMatchTableDangoItemData>((UUILayoutBase)(object)racingBetsMatchItem.GetHorizontalLayout(3), () => new RacingBetsMatchTableDangoItem());
					List<int> inGameDangoList = racingBetsMatchItem.MatchData.GetInGameDangoList();
					List<int> promoteDangoList = racingBetsMatchItem.MatchData.GetPromoteDangoList();
					bool flag = racingBetsMatchItem.MatchData.IsGroupMatchFinished();
					bool flag2 = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurLegMatchData()?.ParentGroupMatchData == racingBetsMatchItem.MatchData;
					bool flag3 = racingBetsMatchItem.MatchType == ERacingBetsMatchType.Farewell;
					bool flag4 = flag3 && racingBetsMatchItem.MatchData.IsGroupMatchFinished();
					List<IRacingBetsMatchTableDangoItemData> list = new List<IRacingBetsMatchTableDangoItemData>();
					for (int num2 = 0; num2 < 6; num2++)
					{
						int num3 = ((num2 < inGameDangoList.Count) ? inGameDangoList[num2] : 0);
						list.Add(new RacingBetsMatchTableDangoItemData
						{
							DangoId = num3,
							IsNeedCheer = (flag & flag3),
							IsMatchFinished = (flag && !flag3),
							IsPromote = promoteDangoList.Contains(num3),
							IsNeedPlayLevelSequence = ((flag2 && !flag) | flag4),
							IsCurMatch = flag2
						});
					}
					UniTask val = racingBetsMatchItem.DangoLayout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private static readonly Dictionary<ERacingBetsMatchType, string> TypeToBgPath;

	private static readonly Dictionary<ERacingBetsMatchType, string> TypeToEmojiPath;

	public int GroupMatchId;

	public ERacingBetsMatchType MatchType;

	private RacingBetsGroupMatchData MatchData;

	static RacingBetsMatchItem()
	{
		TypeToBgPath = new Dictionary<ERacingBetsMatchType, string>
		{
			[ERacingBetsMatchType.Normal] = "/Game/Aki/UI/UIResources/UiActivity/Image/ActivityRacehorse/T_MatchTableBgA.T_MatchTableBgA",
			[ERacingBetsMatchType.Failure] = "/Game/Aki/UI/UIResources/UiActivity/Image/ActivityRacehorse/T_MatchTableBgD.T_MatchTableBgD",
			[ERacingBetsMatchType.Farewell] = "/Game/Aki/UI/UIResources/UiActivity/Image/ActivityRacehorse/T_MatchTableBgC.T_MatchTableBgC"
		};
		TypeToEmojiPath = new Dictionary<ERacingBetsMatchType, string>
		{
			[ERacingBetsMatchType.Normal] = "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityRacehorse/SP_StateIconA.SP_StateIconA",
			[ERacingBetsMatchType.Failure] = "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityRacehorse/SP_StateIconD.SP_StateIconD",
			[ERacingBetsMatchType.Farewell] = "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityRacehorse/SP_StateIconC.SP_StateIconC"
		};
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIText)),
			(15, typeof(UUIText)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUIText)),
			(18, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action(OnFirstHalfMatchReplayClick)),
			(16, new Action(OnSecondHalfMatchReplayClick)),
			(7, new Action(OnFirstHalfMatchReplayClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (TypeToBgPath.TryGetValue(MatchType, out string value))
		{
			SetTextureByPath(value, GetTexture(0));
		}
		if (TypeToEmojiPath.TryGetValue(MatchType, out string value2))
		{
			SetSpriteByPath(value2, GetSprite(1), setSize: false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), MatchData.Name);
		List<RacingBetsLegMatchData> legMatchList = MatchData.GetLegMatchList();
		RacingBetsLegMatchData racingBetsLegMatchData = legMatchList[0];
		RacingBetsLegMatchData racingBetsLegMatchData2 = ((legMatchList.Count > 1) ? legMatchList[1] : null);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(racingBetsLegMatchData2 == null);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(racingBetsLegMatchData2 != null);
		}
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText(TimeUtil.Instance.DateFormat6String(racingBetsLegMatchData.MatchStartTime), true);
		}
		UUIText? text2 = GetText(15);
		if (text2 != null)
		{
			text2.SetText(TimeUtil.Instance.DateFormat6String(racingBetsLegMatchData.MatchStartTime), true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), racingBetsLegMatchData.SimpleName);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), racingBetsLegMatchData.SimpleName);
		if (racingBetsLegMatchData2 != null)
		{
			UUIText? text3 = GetText(18);
			if (text3 != null)
			{
				text3.SetText(TimeUtil.Instance.DateFormat6String(racingBetsLegMatchData2.MatchStartTime), true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(17), racingBetsLegMatchData2.SimpleName);
		}
		RefreshStatus();
	}

	public void RefreshStatus()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		List<RacingBetsLegMatchData> legMatchList = MatchData.GetLegMatchList();
		RacingBetsLegMatchData racingBetsLegMatchData = legMatchList[0];
		RacingBetsLegMatchData racingBetsLegMatchData2 = ((legMatchList.Count > 1) ? legMatchList[1] : null);
		RacingBetsLegMatchData curLegMatchData = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurLegMatchData();
		if (curLegMatchData != null)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(curLegMatchData.Id == racingBetsLegMatchData.Id);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(curLegMatchData.Id == racingBetsLegMatchData.Id);
			}
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(racingBetsLegMatchData2 != null && curLegMatchData.Id == racingBetsLegMatchData2.Id);
			}
		}
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(racingBetsLegMatchData.IsLegMatchFinished());
		}
		UUIButtonComponent? button2 = GetButton(13);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(racingBetsLegMatchData.IsLegMatchFinished());
		}
		UUIButtonComponent? button3 = GetButton(16);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(racingBetsLegMatchData2?.IsLegMatchFinished() ?? false);
		}
	}

	public void SetMatchId(int matchId)
	{
		GroupMatchId = matchId;
		MatchData = RacingBetsModel.Instance.GetRacingBetsGroupMatchData(GroupMatchId);
	}

	private void OnFirstHalfMatchReplayClick()
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		RacingBetsLegMatchData racingBetsLegMatchData = MatchData.GetLegMatchList()[0];
		RacingBetsController.Instance.RacingBetMatchActionRequest(racingBetsSeasonData.Id, racingBetsLegMatchData.Id);
	}

	private void OnSecondHalfMatchReplayClick()
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		List<RacingBetsLegMatchData> legMatchList = MatchData.GetLegMatchList();
		if (legMatchList.Count > 1)
		{
			RacingBetsLegMatchData racingBetsLegMatchData = legMatchList[1];
			RacingBetsController.Instance.RacingBetMatchActionRequest(racingBetsSeasonData.Id, racingBetsLegMatchData.Id);
		}
	}
}
