using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeAreaDetailView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitStrongholdViewAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeAreaDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeAreaDetailView flagChallengeAreaDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				if (num != 1)
				{
					UniTask val2;
					if (flagChallengeAreaDetailView.AreaDataList.Count > 1)
					{
						val2 = flagChallengeAreaDetailView.SwitchAreaAsync(flagChallengeAreaDetailView.AreaId);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitStrongholdViewAsync_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_0083;
					}
					val2 = flagChallengeAreaDetailView.RefreshStrongholdViewAsync(flagChallengeAreaDetailView.AreaId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitStrongholdViewAsync_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto end_IL_000e;
				IL_0083:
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeAreaDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeAreaDetailView flagChallengeAreaDetailView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					flagChallengeAreaDetailView.InitViewData();
					flagChallengeAreaDetailView.SequencePlayer = new UiSequencePlayer(flagChallengeAreaDetailView.RootItem);
					flagChallengeAreaDetailView.CaptionItem = new PopupCaptionItem();
					val2 = flagChallengeAreaDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeAreaDetailView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00b2;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0136;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b9;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0136:
					val.GetResult();
					flagChallengeAreaDetailView.StrongholdPanel = new FlagChallengeAreaStrongholdPanel(flagChallengeAreaDetailView.ActivityId);
					val2 = flagChallengeAreaDetailView.StrongholdPanel.CreateThenShowByActorAsync(((UActorComponent)flagChallengeAreaDetailView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_01b9;
					IL_00b2:
					val.GetResult();
					flagChallengeAreaDetailView.LevelInfoItem = new FlagChallengeLevelInfoItem(flagChallengeAreaDetailView.ActivityId);
					val2 = flagChallengeAreaDetailView.LevelInfoItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeAreaDetailView.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0136;
					IL_01b9:
					val.GetResult();
					flagChallengeAreaDetailView.InitPageView();
					val2 = flagChallengeAreaDetailView.InitStrongholdViewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				flagChallengeAreaDetailView.CaptionItem = new PopupCaptionItem(flagChallengeAreaDetailView.GetItem(0));
				flagChallengeAreaDetailView.CaptionItem.SetCloseCallBack(flagChallengeAreaDetailView.OnCloseClick);
				FlagChallengeConfig.Instance.GetAreaDetailViewHelpId();
				flagChallengeAreaDetailView.CaptionItem.SetHelpBtnActive(state: true);
				flagChallengeAreaDetailView.CaptionItem.SetHelpCallBack(flagChallengeAreaDetailView.OnHelpClick);
				bool flag = UiManager.Instance.GetViewByName(EUiViewName.FlagChallengeSettleView) != null;
				if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon & flag)
				{
					flagChallengeAreaDetailView.UiBehaviourHomeBtn?.AddExtraCallback(() =>
					{
						FlagChallengeBattleController.Instance.OpenSettleView();
					});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshStrongholdViewAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeAreaDetailView _003C_003E4__this;

		public int areaId;

		private int _003CuiPos_003E5__2;

		private FlagChallengeAreaStrongholdContainer _003Ccontainer_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeAreaDetailView flagChallengeAreaDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					flagChallengeAreaDetailView.AreaId = areaId;
					FlagChallengeAreaData areaData = flagChallengeAreaDetailView.Data.GetAreaData(flagChallengeAreaDetailView.AreaId);
					_003CuiPos_003E5__2 = areaData.Config.UiPos;
					if (flagChallengeAreaDetailView.AreaId2StrongholdContainer.TryGetValue(areaId, out _003Ccontainer_003E5__3))
					{
						goto IL_012c;
					}
					_003Ccontainer_003E5__3 = new FlagChallengeAreaStrongholdContainer(flagChallengeAreaDetailView.ActivityId, flagChallengeAreaDetailView.LevelId, flagChallengeAreaDetailView.AreaId);
					UniTask val = _003Ccontainer_003E5__3.CreateThenShowByResourceIdAsync("UiItem_MapDetail", flagChallengeAreaDetailView.GetItem(flagChallengeAreaDetailView.strongholdItemList[_003CuiPos_003E5__2 - 1]));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshStrongholdViewAsync_003Ed__31>(ref val2, ref this);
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
				_003Ccontainer_003E5__3.SetItemSelectChangeCallback(flagChallengeAreaDetailView.OnItemSelectChangeCallback);
				flagChallengeAreaDetailView.AreaId2StrongholdContainer.Add(areaId, _003Ccontainer_003E5__3);
				goto IL_012c;
				IL_012c:
				for (int i = 0; i < flagChallengeAreaDetailView.strongholdItemList.Length; i++)
				{
					flagChallengeAreaDetailView.GetItem(flagChallengeAreaDetailView.strongholdItemList[i]).SetUIActive(i == _003CuiPos_003E5__2 - 1);
				}
				flagChallengeAreaDetailView.StrongholdContainer = _003Ccontainer_003E5__3;
				flagChallengeAreaDetailView.SetTextureByPath(UiResourceConfig.Instance.GetResourcePath($"T_MoraleLevel{_003CuiPos_003E5__2}"), flagChallengeAreaDetailView.GetTexture(8));
				UUITexture texture = flagChallengeAreaDetailView.GetTexture(9);
				if (flagChallengeAreaDetailView.frameBgStretch.TryGetValue(_003CuiPos_003E5__2, out (int, int) value))
				{
					((UUIItem)texture).SetStretchLeft((float)value.Item1);
					((UUIItem)texture).SetStretchTop((float)value.Item2);
				}
				else
				{
					((UUIItem)texture).SetStretchLeft(0f);
					((UUIItem)texture).SetStretchTop(0f);
				}
				((UUIItem)texture).SetStretchRight(0f);
				((UUIItem)texture).SetStretchBottom(0f);
				string resourcePath = UiResourceConfig.Instance.GetResourcePath((_003CuiPos_003E5__2 == 1) ? "T_GridLine1" : "T_GridLine0");
				flagChallengeAreaDetailView.SetTextureByPath(resourcePath, texture);
				EFlagChallengeUiStyleType uiStyle = flagChallengeAreaDetailView.Data.GetLevelData(flagChallengeAreaDetailView.LevelId).GetUiStyle();
				flagChallengeAreaDetailView.GetItem(22).SetUIActive(uiStyle == EFlagChallengeUiStyleType.Green);
				flagChallengeAreaDetailView.GetItem(23).SetUIActive(uiStyle == EFlagChallengeUiStyleType.Yellow);
				flagChallengeAreaDetailView.GetItem(24).SetUIActive(uiStyle == EFlagChallengeUiStyleType.Red || uiStyle == EFlagChallengeUiStyleType.Hidden);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontainer_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontainer_003E5__3 = null;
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
	private struct _003CSwitchAreaAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeAreaDetailView _003C_003E4__this;

		public int areaId;

		private int _003CstrongholdId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeAreaDetailView flagChallengeAreaDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FlagChallengeAreaData areaData = flagChallengeAreaDetailView.Data.GetAreaData(areaId);
					_003CstrongholdId_003E5__2 = FlagChallengeModel.Instance.GetAreaRecommendStrongholdId(flagChallengeAreaDetailView.ActivityId, areaId);
					flagChallengeAreaDetailView.SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath($"SP_MoraleRome{areaData.Config.UiPos}"), flagChallengeAreaDetailView.GetSprite(21), setSize: false);
					UniTask val = flagChallengeAreaDetailView.RefreshStrongholdViewAsync(areaId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchAreaAsync_003Ed__33>(ref val2, ref this);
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
				flagChallengeAreaDetailView.SetStrongholdSelect(_003CstrongholdId_003E5__2);
				flagChallengeAreaDetailView.RefreshPageView(areaId);
				flagChallengeAreaDetailView.SequencePlayer.StopCurrentSequenceByName("SwitchZ", needEvent: false);
				flagChallengeAreaDetailView.SequencePlayer.PlayOrReplaySequenceByName("SwitchZ");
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

	private PopupCaptionItem CaptionItem;

	private int ActivityId;

	private int LevelId;

	private int AreaId;

	private int? SelectStrongholdId;

	private FlagChallengeData Data;

	private List<FlagChallengeAreaData> AreaDataList;

	private FlagChallengeLevelInfoItem LevelInfoItem;

	private FlagChallengeAreaStrongholdPanel StrongholdPanel;

	private FlagChallengeAreaStrongholdContainer StrongholdContainer;

	private readonly Dictionary<int, FlagChallengeAreaStrongholdContainer> AreaId2StrongholdContainer = new Dictionary<int, FlagChallengeAreaStrongholdContainer>();

	private GenericLayout<FlagChallengeAreaPageDotItem, IFlagChallengeAreaPageDotItemData> DotLayout;

	private UiSequencePlayer? SequencePlayer;

	private readonly int[] strongholdItemList = new int[5] { 3, 4, 5, 6, 7 };

	private readonly Dictionary<EFlagChallengeUiStyleType, string> bgColor = new Dictionary<EFlagChallengeUiStyleType, string>
	{
		{
			EFlagChallengeUiStyleType.Green,
			"#040811"
		},
		{
			EFlagChallengeUiStyleType.Yellow,
			"#090709"
		},
		{
			EFlagChallengeUiStyleType.Red,
			"#0A0510"
		},
		{
			EFlagChallengeUiStyleType.Hidden,
			"#0A0510"
		}
	};

	private readonly Dictionary<EFlagChallengeUiStyleType, string> centerBgColor = new Dictionary<EFlagChallengeUiStyleType, string>
	{
		{
			EFlagChallengeUiStyleType.Green,
			"#6AD6ED"
		},
		{
			EFlagChallengeUiStyleType.Yellow,
			"#E2B083"
		},
		{
			EFlagChallengeUiStyleType.Red,
			"#FF83E9"
		},
		{
			EFlagChallengeUiStyleType.Hidden,
			"#FF83E9"
		}
	};

	private readonly Dictionary<EFlagChallengeUiStyleType, string> gridColor = new Dictionary<EFlagChallengeUiStyleType, string>
	{
		{
			EFlagChallengeUiStyleType.Green,
			"#DAE6FE"
		},
		{
			EFlagChallengeUiStyleType.Yellow,
			"#FEF9DA"
		},
		{
			EFlagChallengeUiStyleType.Red,
			"#FEDAF9"
		},
		{
			EFlagChallengeUiStyleType.Hidden,
			"#FEDAF9"
		}
	};

	private readonly Dictionary<int, (int Left, int Top)> frameBgStretch = new Dictionary<int, (int, int)>
	{
		{
			1,
			(-38, -16)
		},
		{
			2,
			(-14, -8)
		},
		{
			3,
			(-14, -26)
		},
		{
			4,
			(-50, -90)
		},
		{
			5,
			(-57, -43)
		}
	};

	public new FlagChallengeAreaDetailViewParams? OpenParam => base.OpenParam as FlagChallengeAreaDetailViewParams;

	public FlagChallengeAreaDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIHorizontalLayout)),
			(20, typeof(UUIItem)),
			(21, typeof(UUISprite)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIText)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(11, new Action(OnBuffButtonClick)),
			(12, new Action(OnTaskButtonClick)),
			(17, new Action(OnLeftPageButtonClick)),
			(18, new Action(OnRightPageButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		EFlagChallengeUiStyleType uiStyle = Data.GetLevelData(LevelId).GetUiStyle();
		((UUIItem)GetTexture(9)).SetColor(FColor.FromHex(gridColor[uiStyle]));
		((UUIItem)GetTexture(8)).SetColor(FColor.FromHex(centerBgColor[uiStyle]));
		((UUIItem)GetTexture(14)).SetColor(FColor.FromHex(bgColor[uiStyle]));
		if (FlagChallengeDefine.Instance.flagChallengeStyleRes.TryGetValue(uiStyle, out Dictionary<string, string> value))
		{
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(value["LevelSetOffLight"]), GetTexture(15));
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(value["MaskBg"]), GetTexture(1));
			SetStrongholdSelect(SelectStrongholdId);
			LevelInfoItem.RefreshView();
			RefreshTaskView();
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotFlagChallengeActivityReward, GetItem(26), null, ActivityId);
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked, GetItem(27), null, ActivityId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotFlagChallengeActivityReward, GetItem(26), ActivityId);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked, GetItem(27), ActivityId);
	}

	private void InitViewData()
	{
		FlagChallengeAreaDetailViewParams openParam = OpenParam;
		ActivityId = openParam.ActivityId;
		LevelId = openParam.LevelId;
		AreaId = openParam.AreaId;
		Data = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId);
		AreaDataList = Data.GetLevelAreaDataList(LevelId);
		SelectStrongholdId = openParam.StrongholdId;
	}

	[AsyncStateMachine(typeof(_003CInitStrongholdViewAsync_003Ed__26))]
	private UniTask InitStrongholdViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitStrongholdViewAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitStrongholdViewAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitPageView()
	{
		if (AreaDataList.Count <= 1)
		{
			GetItem(16).SetUIActive(false);
			return;
		}
		GetItem(16).SetUIActive(true);
		DotLayout = new GenericLayout<FlagChallengeAreaPageDotItem, IFlagChallengeAreaPageDotItemData>((UUILayoutBase)(object)GetHorizontalLayout(19), CreatePageDotItem);
	}

	private void RefreshTaskView()
	{
		UUIText? text = GetText(25);
		if (text != null)
		{
			text.SetText(Data.GetTaskProgressText(), true);
		}
	}

	private void RefreshStrongholdPanel(int id)
	{
		StrongholdPanel.SetUiActive(visibility: true);
		StrongholdPanel.RefreshView(id);
		FlagChallengeStrongholdData strongholdData = FlagChallengeModel.Instance.GetStrongholdData(id);
		int totalLevel = FlagChallengeModel.Instance.GetTotalLevel(ActivityId);
		GetItem(13).SetUIActive(!strongholdData.IsPass && totalLevel < strongholdData.StrongholdConfig.RecommendLevel);
		SequencePlayer.StopCurrentSequenceByName("Switch", needEvent: false, toLastFrame: true);
		SequencePlayer.PlayOrReplaySequenceByName("Switch");
	}

	private void SetStrongholdSelect(int? strongholdId)
	{
		if (strongholdId.HasValue)
		{
			StrongholdContainer.SetItemSelect(strongholdId.Value);
		}
		else
		{
			StrongholdPanel.SetUiActive(visibility: false);
		}
		SelectStrongholdId = strongholdId;
	}

	[AsyncStateMachine(typeof(_003CRefreshStrongholdViewAsync_003Ed__31))]
	private UniTask RefreshStrongholdViewAsync(int areaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshStrongholdViewAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.areaId = areaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshStrongholdViewAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshPageView(int areaId)
	{
		if (DotLayout == null)
		{
			return;
		}
		List<IFlagChallengeAreaPageDotItemData> list = new List<IFlagChallengeAreaPageDotItemData>();
		foreach (FlagChallengeAreaData areaData in AreaDataList)
		{
			list.Add(new FlagChallengeAreaPageDotItemData
			{
				IsHighlight = (areaData.Id == areaId)
			});
		}
		DotLayout.RefreshByData(list);
	}

	[AsyncStateMachine(typeof(_003CSwitchAreaAsync_003Ed__33))]
	private UniTask SwitchAreaAsync(int areaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchAreaAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.areaId = areaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchAreaAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FlagChallengeAreaPageDotItem CreatePageDotItem()
	{
		return new FlagChallengeAreaPageDotItem();
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void OnHelpClick()
	{
		int areaDetailViewHelpId = FlagChallengeConfig.Instance.GetAreaDetailViewHelpId();
		HelpController.Instance.OpenHelpById(areaDetailViewHelpId);
	}

	private void OnBuffButtonClick()
	{
		FlagChallengeController.Instance.OpenFlagChallengeBuffView(ActivityId);
	}

	private void OnTaskButtonClick()
	{
		FlagChallengeController.Instance.OpenFlagChallengeTaskView(ActivityId);
	}

	private void OnLeftPageButtonClick()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		List<FlagChallengeAreaData> areaDataList = AreaDataList;
		int count = areaDataList.Count;
		int num = -1;
		for (int i = 0; i < areaDataList.Count; i++)
		{
			if (areaDataList[i].Id == AreaId)
			{
				num = i;
				break;
			}
		}
		int index = (num - 1 + count) % count;
		int id = areaDataList[index].Id;
		SwitchAreaAsync(id);
	}

	private void OnRightPageButtonClick()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		List<FlagChallengeAreaData> areaDataList = AreaDataList;
		int count = areaDataList.Count;
		int num = -1;
		for (int i = 0; i < areaDataList.Count; i++)
		{
			if (areaDataList[i].Id == AreaId)
			{
				num = i;
				break;
			}
		}
		int index = (num + 1) % count;
		int id = areaDataList[index].Id;
		SwitchAreaAsync(id);
	}

	private void OnItemSelectChangeCallback(int id)
	{
		RefreshStrongholdPanel(id);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Boss")
		{
			UUIItem val = StrongholdContainer?.GetBossStrongholdItem()?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
