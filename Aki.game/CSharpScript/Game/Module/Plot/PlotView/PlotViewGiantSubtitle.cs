using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotViewGiantSubtitle : PlotViewHud
{
	private enum EGiantCompDefine
	{
		NpcName = 0,
		NpcTitle = 1,
		ContentWhite = 2,
		LineItem = 3,
		GiantTips = 13,
		ContentRed = 14
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewGiantSubtitle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewGiantSubtitle plotViewGiantSubtitle = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0116;
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					plotViewGiantSubtitle.GiantSeqPlayer?.StopPlayingSequence();
					if (plotViewGiantSubtitle.GiantSeqPlayer == null)
					{
						goto IL_00c1;
					}
					val2 = plotViewGiantSubtitle.GiantSeqPlayer.PlaySequenceAsync(closeSeqByStyle[plotViewGiantSubtitle.GetGiantStyle()], stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__11>(ref val, ref this);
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
				goto IL_00c1;
				IL_00c1:
				val2 = ((PlotViewHud)plotViewGiantSubtitle).OnPlayingCloseSequenceAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0116;
				IL_0116:
				val.GetResult();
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

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EGiantSubtitleStyle, string> startSeqByStyle = new Dictionary<EGiantSubtitleStyle, string>
	{
		{
			(EGiantSubtitleStyle)3,
			"Start01"
		},
		{
			(EGiantSubtitleStyle)1,
			"Start02"
		},
		{
			(EGiantSubtitleStyle)2,
			"Start03"
		},
		{
			(EGiantSubtitleStyle)4,
			"Start04"
		},
		{
			(EGiantSubtitleStyle)0,
			"Start05"
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EGiantSubtitleStyle, string> closeSeqByStyle = new Dictionary<EGiantSubtitleStyle, string>
	{
		{
			(EGiantSubtitleStyle)3,
			"Close01"
		},
		{
			(EGiantSubtitleStyle)1,
			"Close02"
		},
		{
			(EGiantSubtitleStyle)2,
			"Close03"
		},
		{
			(EGiantSubtitleStyle)4,
			"Close04"
		},
		{
			(EGiantSubtitleStyle)0,
			"Close05"
		}
	};

	private LevelSequencePlayer? GiantSeqPlayer;

	private EGiantSubtitleStyle LastGiantStyle;

	public PlotViewGiantSubtitle(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((13, typeof(UUIItem)));
		ComponentRegisterInfos.Add((14, typeof(UUIText)));
	}

	protected override void OnStart()
	{
		base.OnStart();
		GiantSeqPlayer = new LevelSequencePlayer(GetItem(13));
		UUIText? text = GetText(14);
		if (text != null)
		{
			text.SetGameRichText(true);
		}
		UUIText? text2 = GetText(14);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<ITalkItem>(EEventName.UpdatePlotSubtitle, PlayGiantStartAnim);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove<ITalkItem>(EEventName.UpdatePlotSubtitle, PlayGiantStartAnim);
	}

	private void PlayGiantStartAnim(ITalkItem inPlotSubtitleInfo)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		GiantSeqPlayer?.StopPlayingSequence();
		GiantSeqPlayer?.PlayLevelSequenceByName(startSeqByStyle[GetGiantStyle()]);
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__11))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private EGiantSubtitleStyle GetGiantStyle()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		IPlotModeUiStyleLevelD? plotModeUiStyle = PlotModel.Instance.PlotConfig.PlotModeUiStyle;
		IUiStyleBaseOfLevelD obj = ((plotModeUiStyle != null) ? plotModeUiStyle.UiStyle : null);
		IUiStyleGiantSubtitleOfLevelD val = (IUiStyleGiantSubtitleOfLevelD)(object)((obj is IUiStyleGiantSubtitleOfLevelD) ? obj : null);
		if (val != null && (int)((IUiStyleBaseOfLevelD)val).Type == 0)
		{
			LastGiantStyle = val.Style;
		}
		return LastGiantStyle;
	}

	private bool IsRedStyle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)GetGiantStyle() == 3;
	}

	protected override void OnPlotContentUpdated(string text)
	{
		if (IsRedStyle())
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIText? text3 = GetText(14);
			if (text3 != null)
			{
				text3.SetText(text, true);
			}
			UUIText? text4 = GetText(14);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(true);
			}
		}
		else
		{
			UUIText? text5 = GetText(14);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(false);
			}
			UUIText? text6 = GetText(2);
			if (text6 != null)
			{
				((UUIItem)text6).SetUIActive(true);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		GiantSeqPlayer?.Clear();
		GiantSeqPlayer = null;
		base.OnBeforeDestroy();
	}
}
