using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonMedalView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COpenShareView_003Eb__34_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = wheelTowerSeasonMedalView.OpenShareViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COpenShareView_003Eb__34_0_003Ed>(ref val2, ref this);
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
	private struct _003CLoadSeasonBgItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(wheelTowerSeasonMedalView.GetSeasonId());
				if (seasonConfig.HasValue)
				{
					NewTowerSeason value = seasonConfig.Value;
					string bossBgPrefab = value.BossBgPrefab;
					if (!string.IsNullOrEmpty(bossBgPrefab))
					{
						wheelTowerSeasonMedalView.SeasonBgItem = new WheelTowerSeasonBgItem();
						UniTask val2 = wheelTowerSeasonMedalView.SeasonBgItem.CreateThenShowByPathAsync(bossBgPrefab, wheelTowerSeasonMedalView.GetItem(0));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSeasonBgItem_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00c2;
					}
				}
				goto end_IL_000e;
				IL_00c2:
				val.GetResult();
				wheelTowerSeasonMedalView.SeasonBgItem.GetSequencePlayer().PlayOrReplaySequenceByName("SpineStart");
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					wheelTowerSeasonMedalView.CaptionItem = new PopupCaptionItem();
					val2 = wheelTowerSeasonMedalView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonMedalView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011b:
					val.GetResult();
					wheelTowerSeasonMedalView.MedalLayout = new GenericLayout<WheelTowerSeasonMedalItem, IWheelTowerMedalItemData>((UUILayoutBase)(object)wheelTowerSeasonMedalView.GetHorizontalLayout(8), wheelTowerSeasonMedalView.CreateMedalItem);
					wheelTowerSeasonMedalView.ScoreLayout = new GenericLayout<WheelTowerStageMedalItem, IWheelTowerMedalItemData>((UUILayoutBase)(object)wheelTowerSeasonMedalView.GetHorizontalLayout(10), wheelTowerSeasonMedalView.CreateScoreMedalItem);
					val2 = wheelTowerSeasonMedalView.RefreshMedalLayoutAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01bc;
					IL_009a:
					val.GetResult();
					wheelTowerSeasonMedalView.CaptionItem.SetHelpBtnActive(state: false);
					wheelTowerSeasonMedalView.CaptionItem.SetCloseCallBack(wheelTowerSeasonMedalView.OnCloseBtnClick);
					val2 = wheelTowerSeasonMedalView.LoadSeasonBgItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_011b;
					IL_01bc:
					val.GetResult();
					val2 = wheelTowerSeasonMedalView.RefreshScoreLayoutAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				wheelTowerSeasonMedalView.SnapshotOldMedalIds();
				wheelTowerSeasonMedalView.ApplyPreviewMedalIds();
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				if (wheelTowerSeasonMedalView.SeasonBgItem != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = wheelTowerSeasonMedalView.SeasonBgItem.GetSequencePlayer().PlaySequenceAsync("Close", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private List<WheelTowerSeasonMedalItem> _003CmedalItems_003E5__2;

		private List<WheelTowerStageMedalItem> _003CscoreItems_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				List<WheelTowerSeasonMedalItem>.Enumerator enumerator;
				List<WheelTowerStageMedalItem>.Enumerator enumerator2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0273;
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask item = ((wheelTowerSeasonMedalView.SeasonBgItem != null) ? wheelTowerSeasonMedalView.SeasonBgItem.GetSequencePlayer().PlaySequenceAsync("Start", stopPromise) : UniTask.CompletedTask);
					_003CmedalItems_003E5__2 = wheelTowerSeasonMedalView.MedalLayout?.GetLayoutItemList() ?? new List<WheelTowerSeasonMedalItem>();
					_003CscoreItems_003E5__3 = wheelTowerSeasonMedalView.ScoreLayout?.GetLayoutItemList() ?? new List<WheelTowerStageMedalItem>();
					List<UniTask> list = new List<UniTask>();
					enumerator = _003CmedalItems_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							WheelTowerSeasonMedalItem current = enumerator.Current;
							list.Add(current.PlayProgressTweenAsync());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					enumerator2 = _003CscoreItems_003E5__3.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							WheelTowerStageMedalItem current2 = enumerator2.Current;
							list.Add(current2.PlayScoreTweenAsync());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					list.Add(item);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__13>(ref val, ref this);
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
				List<UniTask> list2 = new List<UniTask>();
				enumerator = _003CmedalItems_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						WheelTowerSeasonMedalItem current3 = enumerator.Current;
						list2.Add(current3.PlayUnlockAsync());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				enumerator2 = _003CscoreItems_003E5__3.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						WheelTowerStageMedalItem current4 = enumerator2.Current;
						list2.Add(current4.PlayUnlockAsync());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_0273;
				IL_0273:
				val.GetResult();
				wheelTowerSeasonMedalView.MarkSeasonMedalsRead();
				wheelTowerSeasonMedalView.TryAutoShare();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmedalItems_003E5__2 = null;
				_003CscoreItems_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmedalItems_003E5__2 = null;
			_003CscoreItems_003E5__3 = null;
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
	private struct _003COpenShareViewAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private UUIButtonComponent _003CshareBtn_003E5__2;

		private UUIButtonComponent _003CallSeasonBtn_003E5__3;

		private UUIItem _003ChotKeyPnl_003E5__4;

		private bool _003CallSeasonBtnVisible_003E5__5;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private Awaiter<int?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
				}
				try
				{
					Awaiter val3;
					Awaiter<UTexture2D> val2;
					Awaiter<int?> val;
					UTexture2D result;
					PhotoSaveViewParam param;
					UUIItem rootComponent;
					UUIItem rootComponent2;
					UUIItem val5;
					switch (num)
					{
					default:
					{
						UniTask val4 = wheelTowerSeasonMedalView.WaitFrame();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenShareViewAsync_003Ed__37>(ref val3, ref this);
							return;
						}
						goto IL_0091;
					}
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0091;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a1;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01a1:
						result = val2.GetResult();
						param = new PhotoSaveViewParam
						{
							ScreenShot = false,
							IsHiddenBattleView = false,
							HandBookPhotoData = null,
							BabelTowerSettlementViewData = null,
							PrepareFullScreenShot = true,
							GachaData = null,
							FragmentMemory = null,
							RoleSkinData = null,
							ExternalTexture = result,
							ShareId = 10
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PhotoSaveView, param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShareViewAsync_003Ed__37>(ref val, ref this);
							return;
						}
						break;
						IL_0091:
						val3.GetResult();
						_003CshareBtn_003E5__2 = wheelTowerSeasonMedalView.GetButton(12);
						_003CallSeasonBtn_003E5__3 = wheelTowerSeasonMedalView.GetButton(6);
						_003ChotKeyPnl_003E5__4 = wheelTowerSeasonMedalView.GetItem(15);
						_003CallSeasonBtnVisible_003E5__5 = !((wheelTowerSeasonMedalView.OpenParam as WheelTowerSeasonMedalViewData)?.HideAllSeasonBtn ?? false);
						rootComponent = ((ULGUIBehaviour)_003CshareBtn_003E5__2).GetRootComponent();
						if (rootComponent != null)
						{
							rootComponent.SetUIActive(false);
						}
						rootComponent2 = ((ULGUIBehaviour)_003CallSeasonBtn_003E5__3).GetRootComponent();
						if (rootComponent2 != null)
						{
							rootComponent2.SetUIActive(false);
						}
						wheelTowerSeasonMedalView.CaptionItem?.SetCloseBtnShowState(state: false);
						wheelTowerSeasonMedalView.CaptionItem?.SetHomeBtnShowState(state: false);
						val5 = _003ChotKeyPnl_003E5__4;
						if (val5 != null)
						{
							val5.SetUIActive(false);
						}
						val2 = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003COpenShareViewAsync_003Ed__37>(ref val2, ref this);
							return;
						}
						goto IL_01a1;
					}
					val.GetResult();
					UUIItem rootComponent3 = ((ULGUIBehaviour)_003CshareBtn_003E5__2).GetRootComponent();
					if (rootComponent3 != null)
					{
						rootComponent3.SetUIActive(true);
					}
					UUIItem rootComponent4 = ((ULGUIBehaviour)_003CallSeasonBtn_003E5__3).GetRootComponent();
					if (rootComponent4 != null)
					{
						rootComponent4.SetUIActive(_003CallSeasonBtnVisible_003E5__5);
					}
					wheelTowerSeasonMedalView.CaptionItem?.SetCloseBtnShowState(state: true);
					wheelTowerSeasonMedalView.CaptionItem?.SetHomeBtnShowState(state: true);
					UUIItem val6 = _003ChotKeyPnl_003E5__4;
					if (val6 != null)
					{
						val6.SetUIActive(true);
					}
					_003CshareBtn_003E5__2 = null;
					_003CallSeasonBtn_003E5__3 = null;
					_003ChotKeyPnl_003E5__4 = null;
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)17, (ELogAuthor)98, "打开分享界面异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
					}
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
	private struct _003CRefreshMedalLayoutAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private List<IWheelTowerMedalItemData> _003CitemDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0120;
				}
				int seasonId = wheelTowerSeasonMedalView.GetSeasonId();
				List<IWheelTowerMedalGroupData> seasonMedalGroupList = WheelTowerModel.Instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Season);
				UUIItem? item = wheelTowerSeasonMedalView.GetItem(7);
				if (item != null)
				{
					item.SetUIActive(seasonMedalGroupList.Count > 0);
				}
				if (seasonMedalGroupList.Count != 0)
				{
					_003CitemDataList_003E5__2 = new List<IWheelTowerMedalItemData>();
					for (int i = 0; i < seasonMedalGroupList.Count; i++)
					{
						_003CitemDataList_003E5__2.Add(new WheelTowerMedalItemData
						{
							GroupId = seasonMedalGroupList[i].GroupId,
							IsLast = (i == seasonMedalGroupList.Count - 1)
						});
					}
					if (wheelTowerSeasonMedalView.MedalLayout != null)
					{
						UniTask val2 = wheelTowerSeasonMedalView.MedalLayout.RefreshByDataAsync(_003CitemDataList_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMedalLayoutAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0120;
					}
					goto IL_0127;
				}
				goto end_IL_000e;
				IL_0127:
				wheelTowerSeasonMedalView.MedalItemDataList = _003CitemDataList_003E5__2;
				goto end_IL_000e;
				IL_0120:
				val.GetResult();
				goto IL_0127;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemDataList_003E5__2 = null;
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
	private struct _003CRefreshScoreLayoutAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalView _003C_003E4__this;

		private List<IWheelTowerMedalItemData> _003CitemDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalView wheelTowerSeasonMedalView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int seasonId = wheelTowerSeasonMedalView.GetSeasonId();
					List<IWheelTowerMedalGroupData> seasonMedalGroupList = WheelTowerModel.Instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Stage);
					_003CitemDataList_003E5__2 = new List<IWheelTowerMedalItemData>();
					for (int i = 0; i < seasonMedalGroupList.Count; i++)
					{
						_003CitemDataList_003E5__2.Add(new WheelTowerMedalItemData
						{
							GroupId = seasonMedalGroupList[i].GroupId,
							IsLast = (i == seasonMedalGroupList.Count - 1)
						});
					}
					if (wheelTowerSeasonMedalView.ScoreLayout == null)
					{
						goto IL_00ff;
					}
					UniTask val = wheelTowerSeasonMedalView.ScoreLayout.RefreshByDataAsync(_003CitemDataList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshScoreLayoutAsync_003Ed__26>(ref val2, ref this);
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
				goto IL_00ff;
				IL_00ff:
				wheelTowerSeasonMedalView.ScoreItemDataList = _003CitemDataList_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemDataList_003E5__2 = null;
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
	private struct _003CWaitFrame_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
					{
						tcs.TrySetResult();
					}), (Stat)null, (string)null);
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFrame_003Ed__36>(ref val, ref this);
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

	private GenericLayout<WheelTowerSeasonMedalItem, IWheelTowerMedalItemData>? MedalLayout;

	private GenericLayout<WheelTowerStageMedalItem, IWheelTowerMedalItemData>? ScoreLayout;

	private WheelTowerSeasonBgItem? SeasonBgItem;

	private List<IWheelTowerMedalItemData> MedalItemDataList = new List<IWheelTowerMedalItemData>();

	private List<IWheelTowerMedalItemData> ScoreItemDataList = new List<IWheelTowerMedalItemData>();

	private bool IsFirstShow = true;

	private readonly Dictionary<int, int> OldMedalIdMap = new Dictionary<int, int>();

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnAllSeasonBtnClick));
		num++;
		span2[num] = (12, new Action(OnShareBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSeasonBgItem_003Ed__11))]
	private UniTask LoadSeasonBgItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSeasonBgItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSeasonBgItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ReportEnterMedalEvent();
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__13))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__14))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (!IsFirstShow)
		{
			RefreshMedalLayout();
			RefreshScoreLayout();
		}
		else
		{
			IsFirstShow = false;
		}
		RefreshSeasonInfo();
		RefreshAllSeasonBtn();
	}

	private void ReportEnterMedalEvent()
	{
		NewTowerEnterMedalEvent newTowerEnterMedalEvent = new NewTowerEnterMedalEvent();
		newTowerEnterMedalEvent.i_activity_id = WheelTowerModel.Instance.ActivityData.Id;
		newTowerEnterMedalEvent.i_season_id = GetSeasonId();
		LogReportController.Instance.LogReport(newTowerEnterMedalEvent);
	}

	private void MarkSeasonMedalsRead()
	{
		int seasonId = GetSeasonId();
		WheelTowerModel.Instance.MarkSeasonMedalsRead(seasonId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, WheelTowerModel.Instance.ActivityData.Id);
	}

	private void SnapshotOldMedalIds()
	{
		OldMedalIdMap.Clear();
		WheelTowerModel instance = WheelTowerModel.Instance;
		foreach (IWheelTowerMedalItemData medalItemData in MedalItemDataList)
		{
			int seasonMedalReadId = instance.GetSeasonMedalReadId(medalItemData.GroupId);
			if (seasonMedalReadId != 0)
			{
				OldMedalIdMap[medalItemData.GroupId] = seasonMedalReadId;
			}
		}
		foreach (IWheelTowerMedalItemData scoreItemData in ScoreItemDataList)
		{
			int seasonMedalReadId2 = instance.GetSeasonMedalReadId(scoreItemData.GroupId);
			if (seasonMedalReadId2 != 0)
			{
				OldMedalIdMap[scoreItemData.GroupId] = seasonMedalReadId2;
			}
		}
	}

	private void ApplyPreviewMedalIds()
	{
		foreach (WheelTowerSeasonMedalItem item in MedalLayout?.GetLayoutItemList() ?? new List<WheelTowerSeasonMedalItem>())
		{
			if (item.GridIndex >= 0 && item.GridIndex < MedalItemDataList.Count)
			{
				IWheelTowerMedalItemData wheelTowerMedalItemData = MedalItemDataList[item.GridIndex];
				OldMedalIdMap.TryGetValue(wheelTowerMedalItemData.GroupId, out var value);
				item.SetPreviewMedalId(value);
			}
		}
		foreach (WheelTowerStageMedalItem item2 in ScoreLayout?.GetLayoutItemList() ?? new List<WheelTowerStageMedalItem>())
		{
			if (item2.GridIndex >= 0 && item2.GridIndex < ScoreItemDataList.Count)
			{
				IWheelTowerMedalItemData wheelTowerMedalItemData2 = ScoreItemDataList[item2.GridIndex];
				OldMedalIdMap.TryGetValue(wheelTowerMedalItemData2.GroupId, out var value2);
				item2.SetPreviewMedalId(value2);
			}
		}
	}

	private void TryAutoShare()
	{
		if (OpenParam is WheelTowerSeasonMedalViewData { AutoShare: not false })
		{
			OpenShareView();
		}
	}

	private void RefreshAllSeasonBtn()
	{
		bool flag = (OpenParam as WheelTowerSeasonMedalViewData)?.HideAllSeasonBtn ?? false;
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(!flag);
			}
		}
	}

	private void RefreshSeasonInfo()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		int seasonId = GetSeasonId();
		if (seasonId == 0)
		{
			return;
		}
		Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(seasonId);
		if (seasonConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			NewTowerSeason value = seasonConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = seasonConfig.Value;
			SetTextureByPath(value.VersionIconMain, GetTexture(4));
			UUISprite? sprite = GetSprite(14);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(IsCurrentSeason());
			}
			int num = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
			UUIText text2 = GetText(5);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(seasonId <= num);
			}
			if (seasonId < num)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				object[] array = new object[2];
				value = seasonConfig.Value;
				array[0] = value.StartVersionId;
				value = seasonConfig.Value;
				array[1] = value.EndVersionId;
				instance2.SetLocalTextNew(text2, "NewTower_HistorySeason", new _003C_003Ez__ReadOnlyArray<object>(array));
			}
			else if (seasonId == num)
			{
				LguiUtil instance3 = LguiUtil.Instance;
				value = seasonConfig.Value;
				instance3.SetLocalTextNew(text2, "WheelTower_SeasonReward_EndVersion", new _003C_003Ez__ReadOnlySingleElementList<object>(value.EndVersionId));
			}
		}
	}

	private void RefreshMedalLayout()
	{
		if (MedalItemDataList.Count != 0)
		{
			MedalLayout?.RefreshWithoutDataSync();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshMedalLayoutAsync_003Ed__24))]
	private UniTask RefreshMedalLayoutAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMedalLayoutAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMedalLayoutAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshScoreLayout()
	{
		if (ScoreItemDataList.Count != 0)
		{
			ScoreLayout?.RefreshWithoutDataSync();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshScoreLayoutAsync_003Ed__26))]
	private UniTask RefreshScoreLayoutAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshScoreLayoutAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshScoreLayoutAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetSeasonId()
	{
		return (OpenParam as WheelTowerSeasonMedalViewData)?.SeasonId ?? WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
	}

	private bool IsCurrentSeason()
	{
		return GetSeasonId() == (WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0);
	}

	private WheelTowerSeasonMedalItem CreateMedalItem()
	{
		return new WheelTowerSeasonMedalItem();
	}

	private WheelTowerStageMedalItem CreateScoreMedalItem()
	{
		return new WheelTowerStageMedalItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnAllSeasonBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerSeasonOverviewView);
	}

	private void OnShareBtnClick()
	{
		OpenShareView();
	}

	private void OpenShareView()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ReportShareEvent();
		UiAsyncTask task = new UiAsyncTask("OpenShareView", [AsyncStateMachine(typeof(_003C_003COpenShareView_003Eb__34_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenShareView_003Eb__34_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenShareView_003Eb__34_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private void ReportShareEvent()
	{
		int seasonId = GetSeasonId();
		WheelTowerModel instance = WheelTowerModel.Instance;
		List<IWheelTowerMedalGroupData> seasonMedalGroupList = instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Season);
		List<IWheelTowerMedalGroupData> seasonMedalGroupList2 = instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Stage);
		List<int> list = new List<int>(seasonMedalGroupList.Count + seasonMedalGroupList2.Count);
		foreach (IWheelTowerMedalGroupData item in seasonMedalGroupList)
		{
			list.Add((item.CurrentMedalId != 0) ? item.CurrentMedalId : item.NextMedalId);
		}
		foreach (IWheelTowerMedalGroupData item2 in seasonMedalGroupList2)
		{
			list.Add((item2.CurrentMedalId != 0) ? item2.CurrentMedalId : item2.NextMedalId);
		}
		NewTowerMedalShareEvent newTowerMedalShareEvent = new NewTowerMedalShareEvent();
		newTowerMedalShareEvent.i_season_id = seasonId;
		newTowerMedalShareEvent.s_item_id = string.Join(",", list);
		LogReportController.Instance.LogReport(newTowerMedalShareEvent);
	}

	[AsyncStateMachine(typeof(_003CWaitFrame_003Ed__36))]
	private UniTask WaitFrame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFrame_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFrame_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenShareViewAsync_003Ed__37))]
	private UniTask OpenShareViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShareViewAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShareViewAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
