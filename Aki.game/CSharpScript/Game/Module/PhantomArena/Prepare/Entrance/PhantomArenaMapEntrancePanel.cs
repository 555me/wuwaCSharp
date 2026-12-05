using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaMapEntrancePanel : WorldMapExtraUiPanel
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int ScaleSlider = 1;

		public const int ZoomIn = 2;

		public const int ZoomOut = 3;

		public const int PnlInfo = 4;

		public const int ToggleNpcList = 5;

		public const int TextLv = 6;

		public const int TextExp = 7;

		public const int TextTitle = 8;

		public const int BtnReward = 9;

		public const int TextRewardProgress = 10;

		public const int BtnMenuCard = 11;

		public const int BtnMenuRole = 12;

		public const int BtnMenuCollect = 13;

		public const int TextRewardNum = 14;

		public const int SpriteExp = 15;

		public const int RewardBtnRoot = 16;

		public const int PnlNpcList = 17;

		public const int DifficultTabList = 18;

		public const int DifficultTabItem = 19;

		public const int NpcList = 20;

		public const int NpcListItem = 21;

		public const int ItemRedDotCard = 22;

		public const int ItemRedDotRole = 23;

		public const int ItemRedDotCollect = 24;

		public const int RightButtonsRoot = 25;

		public const int ChallengeProgress = 26;

		public const int ItemRedDotTask = 27;

		public const int HomeBtnRoot = 28;

		public const int DropDownItem = 29;

		public const int DropDownRedDot = 30;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDetailPanel_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMapEntrancePanel phantomArenaMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaMapEntrancePanel.DetailPanel = new PhantomArenaMapEntranceDetailPanel();
					UniTask val = phantomArenaMapEntrancePanel.DetailPanel.CreateThenShowByResourceIdAsync("UiItem_SoundRemnantArenaMapTips", phantomArenaMapEntrancePanel.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDetailPanel_003Ed__32>(ref val2, ref this);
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
				phantomArenaMapEntrancePanel.DetailPanel.BaseCloseCallBack = phantomArenaMapEntrancePanel.OnCloseDetailPanel;
				phantomArenaMapEntrancePanel.DetailPanel.Close(null, playSequence: false);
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
	private struct _003CInitDifficultTabLayout_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMapEntrancePanel CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals6.DifficultTabLayout == null)
					{
						CS_0024_003C_003E8__locals6.DifficultTabLayout = new GenericLayout<PhantomArenaMapEntranceDifficultItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals6.GetVerticalLayout(18), () => new PhantomArenaMapEntranceDifficultItem
						{
							SelectCallBack = CS_0024_003C_003E8__locals6.OnSelectDifficultItem,
							GetCurrentMapId = CS_0024_003C_003E8__locals6.GetCurrentMapId
						});
					}
					UniTask val = CS_0024_003C_003E8__locals6.RefreshDifficultTabLayout();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDifficultTabLayout_003Ed__28>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDropDownList_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMapEntrancePanel phantomArenaMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaMapEntrancePanel.DropDown = new CommonDropDown<int, int>(phantomArenaMapEntrancePanel.GetItem(29), phantomArenaMapEntrancePanel.CreateDropDownItem, phantomArenaMapEntrancePanel.CreateTitleItem);
					UniTask val = phantomArenaMapEntrancePanel.DropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDropDownList_003Ed__35>(ref val2, ref this);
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
				phantomArenaMapEntrancePanel.DropDown.SetOnSelectCall(phantomArenaMapEntrancePanel.OnDropDownSelectCall);
				phantomArenaMapEntrancePanel.DropDown.SetOnCanChangeCall(phantomArenaMapEntrancePanel.OnCheckCanChange);
				phantomArenaMapEntrancePanel.DropDown.SetShowType(ECommonDropDownShowType.Down);
				IReadOnlyList<PhantomBattleMapParam> allPhantomBattleMapParams = PhantomArenaConfig.Instance.GetAllPhantomBattleMapParams();
				if (allPhantomBattleMapParams != null)
				{
					IEnumerator<PhantomBattleMapParam> enumerator = allPhantomBattleMapParams.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomBattleMapParam current = enumerator.Current;
							phantomArenaMapEntrancePanel.MapIdList.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					phantomArenaMapEntrancePanel.DropDown.InitScroll(phantomArenaMapEntrancePanel.MapIdList, phantomArenaMapEntrancePanel.GetLevelDropDownTextId, phantomArenaMapEntrancePanel.MapIdList.IndexOf(phantomArenaMapEntrancePanel.CurrentMapId));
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMapEntrancePanel phantomArenaMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaMapEntrancePanel.InitNpcListView();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						phantomArenaMapEntrancePanel.CreateDetailPanel(),
						phantomArenaMapEntrancePanel.InitDifficultTabLayout(),
						phantomArenaMapEntrancePanel.InitDropDownList()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDifficultTabLayout_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMapEntrancePanel phantomArenaMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				}
				phantomArenaMapEntrancePanel.DifficultTabLayout?.DeselectCurrentGridProxy();
				Dictionary<int, List<int>> dictionary = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(phantomArenaMapEntrancePanel.CurrentMapId);
				if (dictionary != null)
				{
					phantomArenaMapEntrancePanel.RefreshChallengeProgress();
					List<int> list = new List<int>(dictionary.Keys);
					list.Sort((int a, int b) => a.CompareTo(b));
					UniTask val2 = phantomArenaMapEntrancePanel.DifficultTabLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDifficultTabLayout_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_010a;
				}
				Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "difficultChallengeIdsMap为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_010a:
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
	private struct _003CSelectChallenge_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaMapEntrancePanel _003C_003E4__this;

		public int challengeId;

		public bool isNeedSelect;

		private int _003Cdifficult_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaMapEntrancePanel phantomArenaMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				if (phantomArenaMapEntrancePanel.CurrentSelectedChallengeId != challengeId)
				{
					PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
					if (isNeedSelect)
					{
						phantomArenaMapEntrancePanel.TargetChallengeId = challengeId;
					}
					int mapIdByChallengeId = phantomArenaMapEntrancePanel.GetMapIdByChallengeId(challengeId);
					_003Cdifficult_003E5__2 = phantomBattleChallenge.Difficult;
					if (phantomArenaMapEntrancePanel.CurrentMapId != mapIdByChallengeId)
					{
						phantomArenaMapEntrancePanel.CurrentMapId = mapIdByChallengeId;
						phantomArenaMapEntrancePanel.ExtraUiPanelComponent.RefreshDragAndScaleParam();
						UniTask val2 = phantomArenaMapEntrancePanel.RefreshDifficultTabLayout();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectChallenge_003Ed__63>(ref val, ref this);
							return;
						}
						goto IL_00df;
					}
					if (phantomArenaMapEntrancePanel.CurrentSelectedDifficult != _003Cdifficult_003E5__2)
					{
						phantomArenaMapEntrancePanel.DifficultTabLayout?.SelectGridProxyByKey(_003Cdifficult_003E5__2, fireEvent: true);
					}
					else
					{
						Dictionary<int, List<int>> dictionary = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(phantomArenaMapEntrancePanel.CurrentMapId);
						if (dictionary == null || !dictionary.TryGetValue(_003Cdifficult_003E5__2, out var value))
						{
							Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "SelectChallenge:当前难度对应的ChallengeIdList为空", new ReadOnlySpan<(string, object)>(("difficult", (object)_003Cdifficult_003E5__2)));
						}
						else
						{
							int num2 = value.IndexOf(challengeId);
							if ((num2 != -1) & isNeedSelect)
							{
								phantomArenaMapEntrancePanel.NpcListView?.SelectGridProxy(num2, fireEvent: true);
								LoopScrollView<PhantomArenaMapEntranceNpcListItem, int>? npcListView = phantomArenaMapEntrancePanel.NpcListView;
								if (npcListView == null || !npcListView.IsGridDisplaying(num2))
								{
									phantomArenaMapEntrancePanel.NpcListView?.ScrollToGridIndexWithTween(num2);
								}
							}
						}
					}
				}
				goto end_IL_000e;
				IL_00df:
				val.GetResult();
				phantomArenaMapEntrancePanel.DifficultTabLayout?.SelectGridProxyByKey(_003Cdifficult_003E5__2, fireEvent: true);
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

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<PhantomArenaMapEntranceNpcListItem, int>? NpcListView;

	private GenericLayout<PhantomArenaMapEntranceDifficultItem, int>? DifficultTabLayout;

	private PhantomArenaMapEntranceDetailPanel? DetailPanel;

	private UiSequencePlayer? NpcListSequencePlayer;

	private LongPressButton? ZoomInButton;

	private LongPressButton? ZoomOutButton;

	private int CurrentSelectedDifficult = -1;

	private int TargetChallengeId;

	private int CurrentSelectedChallengeId;

	private bool IsShowNpcList;

	private UiSequencePlayer? RewardBtnSequencePlayer;

	private UiSequencePlayer? RightBtnRootSequencePlayer;

	private CommonDropDown<int, int>? DropDown;

	private readonly List<int> MapIdList = new List<int>();

	private int CurrentMapId;

	public new PhantomArenaMapEntrancePanelParam? OpenParam => base.OpenParam as PhantomArenaMapEntrancePanelParam;

	private bool IsSecondaryUiOpening
	{
		get
		{
			PhantomArenaMapEntranceDetailPanel? detailPanel = DetailPanel;
			if (detailPanel != null && detailPanel.IsUiCloseComplete)
			{
				return false;
			}
			return true;
		}
	}

	public PhantomArenaMapEntrancePanel(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent extraUiPanelComponent)
		: base(panelName, extraUiPanelComponent)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISliderComponent)),
			(3, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIText)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIText)),
			(15, typeof(UUISprite)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIVerticalLayout)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIText)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem)),
			(30, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnClickBtnReward)),
			(11, new Action(OnClickCard)),
			(12, new Action(OnClickRole)),
			(13, new Action(OnClickCollect)),
			(5, new Action<EToggleState>(OnClickToggleNpcList))
		};
	}

	private int GetMapIdByChallengeId(int challengeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		return phantomBattleChallenge.MapId;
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
		InitCaptionItem();
		InitZoomButton();
		InitSequencePlayer();
		BindRedDot();
	}

	private void InitZoomButton()
	{
		UUIButtonComponent button = GetButton(2);
		if (button != null)
		{
			ZoomInButton = new LongPressButton(button, (float delta) =>
			{
				OnZoomIn();
			});
		}
		UUIButtonComponent button2 = GetButton(3);
		if (button2 != null)
		{
			ZoomOutButton = new LongPressButton(button2, (float delta) =>
			{
				OnZoomOut();
			});
		}
	}

	private void InitNpcListView()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		NpcListSequencePlayer = new UiSequencePlayer(GetItem(17));
		NpcListSequencePlayer.BindOnEndSequenceEvent(OnNpcListSequenceEnd);
		UUIItem? item2 = GetItem(20);
		AActor obj = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			((AUIBaseActor)obj2).OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		}
		UActorComponent obj3 = ((obj2 != null) ? obj2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILoopScrollViewComponent.StaticClass())) : null);
		UUILoopScrollViewComponent scrollView = (UUILoopScrollViewComponent)(object)((obj3 is UUILoopScrollViewComponent) ? obj3 : null);
		UUIItem? item3 = GetItem(21);
		AActor obj4 = ((item3 != null) ? ((UActorComponent)item3).GetOwner() : null);
		NpcListView = new LoopScrollView<PhantomArenaMapEntranceNpcListItem, int>(scrollView, (AUIBaseActor?)(object)((obj4 is AUIBaseActor) ? obj4 : null), () => new PhantomArenaMapEntranceNpcListItem
		{
			SelectCallBack = OnSelectNpcListItem
		});
		UUIItem? item4 = GetItem(21);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
	}

	private void InitSequencePlayer()
	{
		RewardBtnSequencePlayer = new UiSequencePlayer(GetItem(16));
		RewardBtnSequencePlayer.BindOnEndSequenceEvent(OnRewardBtnSequenceEnd);
		RightBtnRootSequencePlayer = new UiSequencePlayer(GetItem(25));
		RightBtnRootSequencePlayer.BindOnEndSequenceEvent(OnRightBtnRootSequenceEnd);
	}

	private void OnSelectNpcListItem(int challengeId)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectedChallengeId != challengeId)
		{
			CurrentSelectedChallengeId = challengeId;
			RightBtnRootSequencePlayer?.PlaySequence("Hide");
			DetailPanel?.ShowPanel(challengeId);
			CaptionItem?.SetUiActive(visibility: false);
			DropDown?.SetActive(visibility: false);
			PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
			int markId = phantomBattleChallenge.MarkId;
			if (!WorldMapModel.Instance.GetIsMarkFocal(markId, EMarkType.PhantomArenaNpc))
			{
				EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
				{
					MarkId = markId,
					MarkType = EMarkType.PhantomArenaNpc,
					Focal = true
				});
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitDifficultTabLayout_003Ed__28))]
	private UniTask InitDifficultTabLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDifficultTabLayout_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDifficultTabLayout_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshDifficultTabLayout_003Ed__29))]
	private UniTask RefreshDifficultTabLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDifficultTabLayout_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDifficultTabLayout_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetCurrentMapId()
	{
		return CurrentMapId;
	}

	private void OnSelectDifficultItem(int difficult)
	{
		CurrentSelectedDifficult = difficult;
		NpcListSequencePlayer?.PlayOrReplaySequenceByName("Switch");
	}

	[AsyncStateMachine(typeof(_003CCreateDetailPanel_003Ed__32))]
	private UniTask CreateDetailPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDetailPanel_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDetailPanel_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseDetailPanel()
	{
		CancelSelectNpc();
		CaptionItem?.SetUiActive(visibility: true);
	}

	private void CancelSelectNpc()
	{
		CurrentSelectedChallengeId = 0;
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		RightBtnRootSequencePlayer?.PlaySequence("Show");
		NpcListView?.DeselectCurrentGridProxy(fireEvent: true);
		ExtraUiPanelComponent.ClearClickItem();
		DropDown?.SetActive(visibility: true);
	}

	[AsyncStateMachine(typeof(_003CInitDropDownList_003Ed__35))]
	private UniTask InitDropDownList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDropDownList_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDropDownList_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PhantomArenaMapDropDownTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new PhantomArenaMapDropDownTitleItem(uiItem);
	}

	private PhantomArenaMapDropDownItem CreateDropDownItem(UUIItem uiItem, int data)
	{
		return new PhantomArenaMapDropDownItem(uiItem);
	}

	private void OnDropDownSelectCall(int index, int data)
	{
		PhantomArenaModel.Instance?.SaveMapUnlockRedDotById(data, isUnlock: false);
		(int, int)? permanentDefaultChallengeIdAndMarkId = PhantomArenaModel.Instance.GetPermanentDefaultChallengeIdAndMarkId(data);
		if (!permanentDefaultChallengeIdAndMarkId.HasValue)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "找不到对应地图的默认挑战数据", new ReadOnlySpan<(string, object)>(("mapId", (object)data)));
		}
		else
		{
			PhantomArenaBattleController.OpenPhantomArenaMapEntrance(permanentDefaultChallengeIdAndMarkId.Value.Item1);
		}
	}

	private bool OnCheckCanChange(int oldIndex, int newIndex)
	{
		if (oldIndex == newIndex)
		{
			return false;
		}
		return true;
	}

	private int GetLevelDropDownTextId(int data)
	{
		return data;
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(CloseCallBack);
		CaptionItem.SetTitleLocalText(EPhantomArenaTextId.TextEntranceTitle.ToString());
		HomeBtnController.Instance.CreateHomeBtnFromUiItem(GetItem(28), EUiViewName.WorldMapView);
	}

	private void CloseCallBack()
	{
		CloseMe();
	}

	private void OnClickCard()
	{
		PhantomArenaActivityData permanentPhantomArenaActivityData = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData();
		if (permanentPhantomArenaActivityData != null)
		{
			PhantomArenaMainViewOpenParam param = new PhantomArenaMainViewOpenParam
			{
				ChallengeId = 0,
				OpenView = EPhantomArenaChildViewName.PhantomArenaDeckOverviewTabView,
				ActivityId = permanentPhantomArenaActivityData.Id
			};
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaMainView, param);
		}
	}

	private void OnClickRole()
	{
		PhantomArenaActivityData permanentPhantomArenaActivityData = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData();
		if (permanentPhantomArenaActivityData != null)
		{
			PhantomArenaMainViewOpenParam param = new PhantomArenaMainViewOpenParam
			{
				ChallengeId = 0,
				OpenView = EPhantomArenaChildViewName.PhantomArenaRoleSelectTabView,
				ActivityId = permanentPhantomArenaActivityData.Id
			};
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaMainView, param);
		}
	}

	private void OnClickCollect()
	{
		PhantomArenaActivityData permanentPhantomArenaActivityData = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData();
		if (permanentPhantomArenaActivityData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaCollectViewNew, permanentPhantomArenaActivityData.Id);
		}
	}

	private void OnClickBtnReward()
	{
		PhantomArenaActivityData permanentPhantomArenaActivityData = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData();
		if (permanentPhantomArenaActivityData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaRewardView, permanentPhantomArenaActivityData.Id);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshInfo();
		RefreshBtnReward();
		RefreshRightDownBtns();
		ExtraUiPanelComponent.WorldMapUiComponent?.MultiFloorComponent.DeSelectMultiMapFloor();
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "BvbMapPanelShow");
	}

	private void RefreshInfo()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaActivityData permanentPhantomArenaActivityData = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData();
		if (permanentPhantomArenaActivityData == null)
		{
			return;
		}
		int? num = PhantomArenaModel.Instance?.GetMasterLevel(permanentPhantomArenaActivityData.Id);
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
		int? num2 = PhantomArenaModel.Instance?.GetMasterExpNow(permanentPhantomArenaActivityData.Id);
		Nullable val = PhantomArenaModel.Instance?.GetMasterLevelConfig(num.Value, permanentPhantomArenaActivityData.Id);
		if (val.HasValue)
		{
			int? num3 = num2;
			PhantomBattleMasterLevel value = val.Value;
			int? num4 = num3 - value.ExpNeed;
			value = val.Value;
			int expNext = value.ExpNext;
			LguiUtil.Instance.TrySetLocalTextNew(GetText(7), EPhantomArenaTextId.TextExp.ToString(), new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num4, expNext }));
			value = val.Value;
			int titleId = value.TitleId;
			Nullable val2 = PhantomArenaConfig.Instance?.GetPhantomBattleMasterTitleById(titleId);
			float? num5 = (float?)num4 / (float)expNext;
			GetSprite(15).SetFillAmount(num5.Value);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(8);
			object textStringId;
			if (!val2.HasValue)
			{
				textStringId = null;
			}
			else
			{
				PhantomBattleMasterTitle valueOrDefault = val2.GetValueOrDefault();
				textStringId = valueOrDefault.Name;
			}
			instance.TrySetLocalTextNew(text2, (string?)textStringId);
		}
	}

	private void RefreshChallengeProgress()
	{
		int? num = PhantomArenaModel.Instance?.GetPermanentFinishedChallengeCount(CurrentMapId);
		int? num2 = PhantomArenaModel.Instance?.GetPermanentAllChallengeCount(CurrentMapId);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(26), IsShowNpcList ? EPhantomArenaTextId.TextChallengeProgressSelect.ToString() : EPhantomArenaTextId.TextChallengeProgressNormal.ToString(), new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}

	private void RefreshBtnReward()
	{
		PhantomArenaActivityData permanentPhantomArenaActivityData = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData();
		if (permanentPhantomArenaActivityData == null)
		{
			return;
		}
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		(int, int)? tuple = PhantomArenaModel.Instance?.GetAllTaskProgress(permanentPhantomArenaActivityData.Id);
		int? num = PhantomArenaModel.Instance?.GetAllTaskSecondCurrencyNum(permanentPhantomArenaActivityData.Id);
		UUIText? text = GetText(14);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(10), EPhantomArenaTextId.TextRewardProgress.ToString(), new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			tuple.Value.Item1,
			tuple.Value.Item2
		}));
		RewardBtnSequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
		if (IsShowNpcList)
		{
			RewardBtnSequencePlayer?.PlaySequence("Hide");
			return;
		}
		UUIItem? item2 = GetItem(16);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		RewardBtnSequencePlayer?.PlaySequence("Show");
	}

	private void RefreshRightDownBtns()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(FunctionModel.Instance.IsOpen(EFunctionType.PermanentPhantomArenaCard));
		}
		UUIButtonComponent? button2 = GetButton(12);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(FunctionModel.Instance.IsOpen(EFunctionType.PermanentPhantomArenaRole));
		}
		UUIButtonComponent? button3 = GetButton(13);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(FunctionModel.Instance.IsOpen(EFunctionType.PermanentPhantomAreaCollect));
		}
	}

	private void OnClickToggleNpcList(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		EToggleState toggleState2 = GetExtendToggle(5).GetToggleState();
		IsShowNpcList = (int)toggleState2 == 1;
		RefreshBtnReward();
		if (IsShowNpcList)
		{
			UUIItem? item = GetItem(17);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			NpcListSequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
			NpcListSequencePlayer?.PlaySequence("Show");
		}
		else
		{
			NpcListSequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
			NpcListSequencePlayer?.PlaySequence("Hide");
		}
		if (CurrentSelectedChallengeId == 0)
		{
			List<int> permanentSortedDifficultList = PhantomArenaModel.Instance.GetPermanentSortedDifficultList(CurrentMapId);
			if (permanentSortedDifficultList == null)
			{
				Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "difficultList为空", default(ReadOnlySpan<(string, object)>));
				return;
			}
			int num = -1;
			foreach (int item2 in permanentSortedDifficultList)
			{
				num = item2;
				if (!PhantomArenaModel.Instance.GetPermanentIsDifficultCompleted(CurrentMapId, item2))
				{
					break;
				}
			}
			if (num != -1)
			{
				DifficultTabLayout?.SelectGridProxyByKey(num, fireEvent: true);
			}
		}
		RefreshChallengeProgress();
	}

	private void OnNpcListSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Hide")
		{
			UUIItem? item = GetItem(17);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void OnRewardBtnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Hide")
		{
			UUIItem? item = GetItem(16);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void OnRightBtnRootSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Hide")
		{
			UUIItem? item = GetItem(25);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (sequenceName == "Switch" && eventName == "Switch")
		{
			RefreshNpcList();
		}
	}

	private void RefreshNpcList()
	{
		Dictionary<int, List<int>> dictionary = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(CurrentMapId);
		if (dictionary == null || !dictionary.TryGetValue(CurrentSelectedDifficult, out var value))
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "RefreshNpcList:当前难度对应的ChallengeIdList为空", new ReadOnlySpan<(string, object)>(("difficult", (object)CurrentSelectedDifficult)));
			return;
		}
		int index = -1;
		bool isSelectFireEvent = false;
		if (TargetChallengeId == 0)
		{
			index = value.IndexOf(CurrentSelectedChallengeId);
		}
		else
		{
			index = value.IndexOf(TargetChallengeId);
			TargetChallengeId = 0;
			isSelectFireEvent = true;
		}
		NpcListView?.DeselectCurrentGridProxy();
		NpcListView?.RefreshByData(value, keepContentPosition: false, () =>
		{
			if (index != -1)
			{
				NpcListView?.SelectGridProxy(index, isSelectFireEvent);
				LoopScrollView<PhantomArenaMapEntranceNpcListItem, int>? npcListView = NpcListView;
				if (npcListView == null || !npcListView.IsGridDisplaying(index))
				{
					NpcListView?.ScrollToGridIndex(index);
				}
			}
		});
	}

	private void BindRedDot()
	{
		PhantomArenaActivityData permanentPhantomArenaActivityData = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData();
		if (permanentPhantomArenaActivityData != null)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotPhantomArenaCollect, GetItem(24), null, permanentPhantomArenaActivityData.Id);
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotPhantomArenaRole, GetItem(23), null, permanentPhantomArenaActivityData.Id);
			GetItem(22).SetUIActive(false);
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotPhantomArenaTaskReward, GetItem(27), null, permanentPhantomArenaActivityData.Id);
			UUIItem? item = GetItem(30);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPhantomArenaCollect, GetItem(24));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPhantomArenaRole, GetItem(23));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPhantomArenaTaskReward, GetItem(27));
	}

	protected override void OnBeforeDestroy()
	{
		ZoomInButton?.OnDestroy();
		ZoomOutButton?.OnDestroy();
		UnBindRedDot();
	}

	public override UUISliderComponent? GetScaleSlider()
	{
		return GetSlider(1);
	}

	public override void OnHandleShowParam(object? param = null)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		base.OpenParam = param as PhantomArenaMapEntrancePanelParam;
		if (OpenParam == null || OpenParam.ChallengeId == 0)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "PhantomArenaMapEntrancePanel:OnHandleShowParam challengeId undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)269, (ELogAuthor)88, "PhantomArenaMapEntrancePanel:OnHandleShowParam", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)OpenParam.ChallengeId)));
		SelectChallenge(OpenParam.ChallengeId, OpenParam.IsNeedSelect == true);
	}

	[AsyncStateMachine(typeof(_003CSelectChallenge_003Ed__63))]
	private UniTask SelectChallenge(int challengeId, bool isNeedSelect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectChallenge_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.challengeId = challengeId;
		obj.isNeedSelect = isNeedSelect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectChallenge_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnZoomOut()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, -0.1f, EMapScaleSetType.ZoomButton);
	}

	private void OnZoomIn()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, 0.1f, EMapScaleSetType.ZoomButton);
	}

	public override bool OnClickEmpty(Vector2D clickedPosition)
	{
		if (IsSecondaryUiOpening)
		{
			CloseSecondaryUi();
		}
		return true;
	}

	public override ClickMarkItemRet OnClickMarkItem(MarkItem markItem)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		ClickMarkItemRetData.IsExtraUiLogic = true;
		int markId = markItem.MarkId;
		if (markId == 0)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "markItem.MarkId为空", default(ReadOnlySpan<(string, object)>));
			return ClickMarkItemRetData;
		}
		Nullable phantomBattleChallengeByMarkId = PhantomArenaConfig.Instance.GetPhantomBattleChallengeByMarkId(markId);
		if (!phantomBattleChallengeByMarkId.HasValue)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "对应markId的Challenge为空", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
			return ClickMarkItemRetData;
		}
		PhantomBattleChallenge value = phantomBattleChallengeByMarkId.Value;
		SelectChallenge(value.Id, isNeedSelect: true);
		return ClickMarkItemRetData;
	}

	public override bool OnClickMarks(List<MarkItem> clickedItems, Vector2D clickedPosition)
	{
		CloseSecondaryUi(() =>
		{
			AudioSystem.Instance.PostEvent("play_ui_ia_spl_map_click_com");
		});
		return true;
	}

	private void CloseSecondaryUi(Action? onClosed = null, bool playSequence = true)
	{
		if (!IsSecondaryUiOpening)
		{
			onClosed?.Invoke();
		}
		else
		{
			DetailPanel?.Close(onClosed, playSequence);
		}
	}

	public override bool GetIsEnableMapScale()
	{
		return !IsSecondaryUiOpening;
	}

	public override bool GetIsEnableMapCursorButton()
	{
		return !IsSecondaryUiOpening;
	}

	public override bool OnPointerDrag(Vector2D delta)
	{
		if (IsSecondaryUiOpening)
		{
			CloseSecondaryUi();
		}
		return true;
	}

	public override float GetDefaultMapScale()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhantomArenaConfig.Instance?.GetPhantomBattleMapParamById(CurrentMapId);
		int num;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			PhantomBattleMapParam valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.BigMapDefaultScale;
		}
		return num;
	}

	public override float GetMaxMapScale()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhantomArenaConfig.Instance?.GetPhantomBattleMapParamById(CurrentMapId);
		int num;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			PhantomBattleMapParam valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.BigMapMaxScale;
		}
		return num;
	}

	public override float GetMinMapScale()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhantomArenaConfig.Instance?.GetPhantomBattleMapParamById(CurrentMapId);
		int num;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			PhantomBattleMapParam valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.BigMapMinScale;
		}
		return num;
	}

	public override EMarkType[] GetExtraMarkTypes()
	{
		return new EMarkType[2]
		{
			EMarkType.PhantomArenaNpc,
			EMarkType.AreaMark
		};
	}

	public override void SetOpenParam(object? openParam)
	{
		base.OpenParam = openParam;
		int challengeId = ((PhantomArenaMapEntrancePanelParam)openParam).ChallengeId;
		CurrentMapId = GetMapIdByChallengeId(challengeId);
	}
}
