using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RacingBets.View.Item.RacingBetsMatchTable;

public class RacingBetsFinalMatchPanel : UiPanelBase
{
	private class EComponent
	{
		public const int ItemLine1 = 0;

		public const int ItemLine2 = 1;

		public const int ItemLine3 = 2;

		public const int ItemLine4 = 3;

		public const int ItemLine5 = 4;

		public const int ItemLine6 = 5;

		public const int ItemLineMid = 6;

		public const int LayoutDango = 7;

		public const int ItemDango = 8;

		public const int ItemWinnerPanel = 9;

		public const int TextureIcon = 10;

		public const int SpriteEmpty = 11;

		public const int ItemRacing = 12;

		public const int BtnReplay = 13;

		public const int TextDate = 14;

		public const int TextLegMatchName = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsFinalMatchPanel _003C_003E4__this;

		private List<int> _003CdangoList_003E5__2;

		private List<int> _003CpromoteDangoList_003E5__3;

		private bool _003CisFinished_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsFinalMatchPanel racingBetsFinalMatchPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RacingBetsMatch value = RacingBetsConfig.Instance.GetMatchTableConfigById(3).Value;
					int[] groupMatchListArray = value.GetGroupMatchListArray();
					racingBetsFinalMatchPanel.MatchData = RacingBetsModel.Instance.GetRacingBetsGroupMatchData(groupMatchListArray[0]);
					racingBetsFinalMatchPanel.DangoLayout = new GenericLayout<RacingBetsMatchTableDangoItem, IRacingBetsMatchTableDangoItemData>((UUILayoutBase)(object)racingBetsFinalMatchPanel.GetHorizontalLayout(7), () => new RacingBetsMatchTableDangoItem());
					_003CdangoList_003E5__2 = racingBetsFinalMatchPanel.MatchData.GetInGameDangoList();
					_003CpromoteDangoList_003E5__3 = racingBetsFinalMatchPanel.MatchData.GetPromoteDangoList();
					_003CisFinished_003E5__4 = racingBetsFinalMatchPanel.MatchData.IsGroupMatchFinished();
					bool flag = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurLegMatchData()?.ParentGroupMatchData == racingBetsFinalMatchPanel.MatchData;
					List<IRacingBetsMatchTableDangoItemData> list = new List<IRacingBetsMatchTableDangoItemData>();
					for (int num2 = 0; num2 < 6; num2++)
					{
						int num3 = ((num2 < _003CdangoList_003E5__2.Count) ? _003CdangoList_003E5__2[num2] : 0);
						list.Add(new RacingBetsMatchTableDangoItemData
						{
							DangoId = num3,
							IsNeedCheer = false,
							IsMatchFinished = _003CisFinished_003E5__4,
							IsPromote = _003CpromoteDangoList_003E5__3.Contains(num3),
							IsNeedPlayLevelSequence = (flag && !_003CisFinished_003E5__4),
							IsCurMatch = flag
						});
					}
					UniTask val = racingBetsFinalMatchPanel.DangoLayout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				UUIItem? item = racingBetsFinalMatchPanel.GetItem(9);
				if (item != null)
				{
					item.SetUIActive(_003CisFinished_003E5__4);
				}
				UUISprite? sprite = racingBetsFinalMatchPanel.GetSprite(11);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(!_003CisFinished_003E5__4);
				}
				UUIItem? item2 = racingBetsFinalMatchPanel.GetItem(6);
				if (item2 != null)
				{
					item2.SetUIActive(_003CisFinished_003E5__4);
				}
				if (_003CisFinished_003E5__4 && _003CpromoteDangoList_003E5__3.Count > 0)
				{
					int promoteDangoId = _003CpromoteDangoList_003E5__3[0];
					Nullable dangoById = DangoConfig.Instance.GetDangoById(promoteDangoId);
					Dango value2 = dangoById.Value;
					racingBetsFinalMatchPanel.SetTextureByPath(value2.IconAttack, racingBetsFinalMatchPanel.GetTexture(10));
					int num4 = _003CdangoList_003E5__2.FindIndex((int id) => id == promoteDangoId);
					if (num4 >= 0)
					{
						UUIItem? item3 = racingBetsFinalMatchPanel.GetItem(num4);
						if (item3 != null)
						{
							item3.SetUIActive(true);
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdangoList_003E5__2 = null;
				_003CpromoteDangoList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdangoList_003E5__2 = null;
			_003CpromoteDangoList_003E5__3 = null;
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

	private RacingBetsGroupMatchData MatchData;

	private GenericLayout<RacingBetsMatchTableDangoItem, IRacingBetsMatchTableDangoItemData>? DangoLayout;

	public UiBehaviorLevelSequence? UiLevelSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUITexture)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIText)),
			(15, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (13, new Action(OnReplayClick)) };
	}

	protected override void OnBeforeCreate()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsLegMatchData racingBetsLegMatchData = MatchData.GetLegMatchList()[0];
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(racingBetsLegMatchData.IsLegMatchFinished());
		}
		UUIText? text = GetText(14);
		if (text != null)
		{
			text.SetText(TimeUtil.Instance.DateFormat6String(racingBetsLegMatchData.MatchStartTime), true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(15), racingBetsLegMatchData.Name);
		RacingBetsLegMatchData curLegMatchData = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurLegMatchData();
		if (curLegMatchData != null)
		{
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(curLegMatchData.Id == racingBetsLegMatchData.Id);
			}
		}
	}

	private void OnReplayClick()
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		RacingBetsLegMatchData racingBetsLegMatchData = MatchData.GetLegMatchList()[0];
		RacingBetsController.Instance.RacingBetMatchActionRequest(racingBetsSeasonData.Id, racingBetsLegMatchData.Id);
	}

	public void PlayAnim()
	{
		UiLevelSequence?.PlaySequence("Start");
		DangoLayout?.PlayGridAnim();
	}
}
