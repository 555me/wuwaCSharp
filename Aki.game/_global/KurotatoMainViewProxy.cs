using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class KurotatoMainViewProxy : GameMainViewProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAttrChangePanel_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoAttrChangePanel _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cpanel_003E5__2 = new KurotatoAttrChangePanel();
					UniTask val = _003Cpanel_003E5__2.CreateByResourceIdAsync("UiItem_KurotatoAttriChange", kurotatoMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAttrChangePanel_003Ed__31>(ref val2, ref this);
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
				kurotatoMainViewProxy.AttrChangePanel = _003Cpanel_003E5__2;
				kurotatoMainViewProxy.PanelResIdMap["UiItem_KurotatoAttriChange"] = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CCreateBossSpawnTipsPanel_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoBossSpawnTipsPanel _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cpanel_003E5__2 = new KurotatoBossSpawnTipsPanel();
					UniTask val = _003Cpanel_003E5__2.CreateByResourceIdAsync("UiItem_KurotatoEnemy", kurotatoMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBossSpawnTipsPanel_003Ed__33>(ref val2, ref this);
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
				kurotatoMainViewProxy.BossSpawnTipsPanel = _003Cpanel_003E5__2;
				kurotatoMainViewProxy.PanelResIdMap["UiItem_KurotatoEnemy"] = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CCreateCountDownTipsPanel_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoCountDownTipsPanel _003CcountDownTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CcountDownTips_003E5__2 = new KurotatoCountDownTipsPanel();
					UniTask val = _003CcountDownTips_003E5__2.CreateByResourceIdAsync("UiItem_KurotatoCountdown", kurotatoMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCountDownTipsPanel_003Ed__28>(ref val2, ref this);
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
				kurotatoMainViewProxy.CountDownTips = _003CcountDownTips_003E5__2;
				kurotatoMainViewProxy.PanelResIdMap["UiItem_KurotatoCountdown"] = _003CcountDownTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcountDownTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcountDownTips_003E5__2 = null;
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
	private struct _003CCreateEliteWaveTipsPanel_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoEliteWaveTipsPanel _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cpanel_003E5__2 = new KurotatoEliteWaveTipsPanel();
					UniTask val = _003Cpanel_003E5__2.CreateByResourceIdAsync("UiItem_KurotatoEnemy1", kurotatoMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEliteWaveTipsPanel_003Ed__34>(ref val2, ref this);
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
				kurotatoMainViewProxy.EliteWaveTipsPanel = _003Cpanel_003E5__2;
				kurotatoMainViewProxy.PanelResIdMap["UiItem_KurotatoEnemy1"] = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CCreateKurotatoBossTrackedMarkerPanel_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int entityId;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoBossTrackedMarker _003CtrackedMarkerPanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0123;
					}
					_003CtrackedMarkerPanel_003E5__2 = new KurotatoBossTrackedMarker(entityId);
					kurotatoMainViewProxy.KurotatoBossTrackedMarkerMap[entityId] = _003CtrackedMarkerPanel_003E5__2;
					UniTask val2 = _003CtrackedMarkerPanel_003E5__2.CreateByPoolResourceIdAsync("UiItem_KurotatoMonsterPos", UiLayer.Instance.GetBattleViewUnit(1));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateKurotatoBossTrackedMarkerPanel_003Ed__50>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (kurotatoMainViewProxy.KurotatoBossTrackedMarkerMap.ContainsKey(entityId))
				{
					val = _003CtrackedMarkerPanel_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateKurotatoBossTrackedMarkerPanel_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_0123;
				}
				_003CtrackedMarkerPanel_003E5__2.Destroy();
				goto end_IL_000e;
				IL_0123:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtrackedMarkerPanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtrackedMarkerPanel_003E5__2 = null;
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
	private struct _003CCreateKurotatoChildPanel_003Ed__26<T> : IAsyncStateMachine where T : notnull, UiPanelBase, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public bool bShow;

		public string resourceId;

		public UUIItem parentItem;

		public KurotatoMainViewProxy _003C_003E4__this;

		private T _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						_003Cpanel_003E5__2 = new T();
						UniTask val;
						if (bShow)
						{
							val = _003Cpanel_003E5__2.CreateThenShowByResourceIdAsync(resourceId, parentItem);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateKurotatoChildPanel_003Ed__26<T>>(ref val2, ref this);
								return;
							}
							goto IL_009a;
						}
						val = _003Cpanel_003E5__2.CreateByResourceIdAsync(resourceId, parentItem);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateKurotatoChildPanel_003Ed__26<T>>(ref val2, ref this);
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
					goto IL_0119;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_009a;
				IL_009a:
				val2.GetResult();
				goto IL_0119;
				IL_0119:
				kurotatoMainViewProxy.KurotatoChildPanelMap[typeof(T)] = _003Cpanel_003E5__2;
				kurotatoMainViewProxy.PanelResIdMap[resourceId] = _003Cpanel_003E5__2;
				result = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CCreateKurotatoTreasureBoxTrackedMarkerPanel_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int entityId;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoTreasureBoxTrackedMarker _003CtrackedMarkerPanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0123;
					}
					_003CtrackedMarkerPanel_003E5__2 = new KurotatoTreasureBoxTrackedMarker(entityId);
					kurotatoMainViewProxy.KurotatoTreasureBoxTrackedMarkerMap[entityId] = _003CtrackedMarkerPanel_003E5__2;
					UniTask val2 = _003CtrackedMarkerPanel_003E5__2.CreateByPoolResourceIdAsync("UiItem_KurotatoChestPos", UiLayer.Instance.GetBattleViewUnit(1));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateKurotatoTreasureBoxTrackedMarkerPanel_003Ed__53>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (kurotatoMainViewProxy.KurotatoTreasureBoxTrackedMarkerMap.ContainsKey(entityId))
				{
					val = _003CtrackedMarkerPanel_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateKurotatoTreasureBoxTrackedMarkerPanel_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_0123;
				}
				_003CtrackedMarkerPanel_003E5__2.Destroy();
				goto end_IL_000e;
				IL_0123:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtrackedMarkerPanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtrackedMarkerPanel_003E5__2 = null;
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
	private struct _003CCreateMainPanel_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private Awaiter<KurotatoMainPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<KurotatoMainPanel> val;
				if (num != 0)
				{
					val = kurotatoMainViewProxy.CreateKurotatoChildPanel<KurotatoMainPanel>("DynKurotatoInfo", kurotatoMainViewProxy.View.GetContentPanel()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<KurotatoMainPanel>, _003CCreateMainPanel_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KurotatoMainPanel result = val.GetResult();
				kurotatoMainViewProxy.MainPanel = result;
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
	private struct _003CCreatePlayerTrackedMarkerPanel_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private Awaiter<SurvivorsRoguePlayerTrackerMarker> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter<SurvivorsRoguePlayerTrackerMarker> val;
				if (num != 0)
				{
					val = kurotatoMainViewProxy.CreateKurotatoChildPanel<SurvivorsRoguePlayerTrackerMarker>("DynRolePos", UiLayer.Instance.GetBattleViewUnit(1), bShow: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsRoguePlayerTrackerMarker>, _003CCreatePlayerTrackedMarkerPanel_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsRoguePlayerTrackerMarker result = val.GetResult();
				kurotatoMainViewProxy.PlayerTrackedMarker = result;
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
	private struct _003CCreateResidentWaveTipsPanel_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoResidentWaveTipsPanel _003CnormalWaveTips_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CnormalWaveTips_003E5__2 = new KurotatoResidentWaveTipsPanel();
					UniTask val = _003CnormalWaveTips_003E5__2.CreateByResourceIdAsync("UiItem_KurotatoWave", kurotatoMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateResidentWaveTipsPanel_003Ed__27>(ref val2, ref this);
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
				kurotatoMainViewProxy.ResidentWaveTips = _003CnormalWaveTips_003E5__2;
				kurotatoMainViewProxy.PanelResIdMap["UiItem_KurotatoWave"] = _003CnormalWaveTips_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnormalWaveTips_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnormalWaveTips_003E5__2 = null;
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
	private struct _003CCreateWaveTipsPanel_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private KurotatoWaveTipsPanel _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cpanel_003E5__2 = new KurotatoWaveTipsPanel();
					UniTask val = _003Cpanel_003E5__2.CreateByResourceIdAsync("UiItem_KurotatoWaveTips", kurotatoMainViewProxy.View.GetContentPanel());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWaveTipsPanel_003Ed__32>(ref val2, ref this);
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
				_003Cpanel_003E5__2.SetFinishCb(kurotatoMainViewProxy.OnWaveTipsFinish);
				kurotatoMainViewProxy.WaveTipsPanel = _003Cpanel_003E5__2;
				kurotatoMainViewProxy.PanelResIdMap["UiItem_KurotatoWaveTips"] = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainViewProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainViewProxy kurotatoMainViewProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoMainViewProxy.AddScreenEffectFightRoot();
					UniTask val = UniTask.WhenAll(new UniTask[8]
					{
						kurotatoMainViewProxy.CreateResidentWaveTipsPanel(),
						kurotatoMainViewProxy.CreateCountDownTipsPanel(),
						kurotatoMainViewProxy.CreatePlayerTrackedMarkerPanel(),
						kurotatoMainViewProxy.CreateMainPanel(),
						kurotatoMainViewProxy.CreateAttrChangePanel(),
						kurotatoMainViewProxy.CreateWaveTipsPanel(),
						kurotatoMainViewProxy.CreateBossSpawnTipsPanel(),
						kurotatoMainViewProxy.CreateEliteWaveTipsPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	private const float STEP_ADVANCE_FALLBACK_MS = 3000f;

	protected Dictionary<Type, UiPanelBase> KurotatoChildPanelMap = new Dictionary<Type, UiPanelBase>();

	public KurotatoResidentWaveTipsPanel ResidentWaveTips;

	public KurotatoCountDownTipsPanel CountDownTips;

	private SurvivorsRoguePlayerTrackerMarker PlayerTrackedMarker;

	public KurotatoMainPanel MainPanel;

	public KurotatoAttrChangePanel AttrChangePanel;

	public KurotatoWaveTipsPanel WaveTipsPanel;

	public KurotatoBossSpawnTipsPanel BossSpawnTipsPanel;

	public KurotatoEliteWaveTipsPanel EliteWaveTipsPanel;

	private AUIContainerActor? ScreenEffectFightRoot;

	private readonly Dictionary<int, KurotatoBossTrackedMarker> KurotatoBossTrackedMarkerMap = new Dictionary<int, KurotatoBossTrackedMarker>();

	private readonly Dictionary<int, KurotatoTreasureBoxTrackedMarker> KurotatoTreasureBoxTrackedMarkerMap = new Dictionary<int, KurotatoTreasureBoxTrackedMarker>();

	private EKurotatoStep CurStep = EKurotatoStep.None;

	private TimerHandle? StepAdvanceTimer;

	protected override EBattleUiCommonChildVisibleReason? BattleUiCommonChildVisibleReason => EBattleUiCommonChildVisibleReason.Kurotato;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		ClearStepAdvanceTimer();
		KurotatoCleanAllBossTrackedMarker();
		KurotatoCleanAllTreasureBoxTrackedMarker();
		foreach (UiPanelBase value in KurotatoChildPanelMap.Values)
		{
			value.Destroy();
		}
		KurotatoChildPanelMap.Clear();
	}

	protected override void OnStart()
	{
		AttrChangePanel.SetUiActive(visibility: false);
	}

	protected override void OnAfterShow()
	{
		foreach (UiPanelBase value in KurotatoChildPanelMap.Values)
		{
			value.Show();
		}
		foreach (KurotatoBossTrackedMarker value2 in KurotatoBossTrackedMarkerMap.Values)
		{
			value2.Show();
		}
		foreach (KurotatoTreasureBoxTrackedMarker value3 in KurotatoTreasureBoxTrackedMarkerMap.Values)
		{
			value3.Show();
		}
		BattleUiModel.Instance.ChildViewData.AddBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.Kurotato);
		if (CurStep != KurotatoModel.Instance.GetStep())
		{
			UpdateTipsByState(KurotatoModel.Instance.GetStep());
		}
	}

	protected override void OnAfterHide()
	{
		foreach (UiPanelBase value in KurotatoChildPanelMap.Values)
		{
			value.Hide();
		}
		foreach (KurotatoBossTrackedMarker value2 in KurotatoBossTrackedMarkerMap.Values)
		{
			value2.Hide();
		}
		foreach (KurotatoTreasureBoxTrackedMarker value3 in KurotatoTreasureBoxTrackedMarkerMap.Values)
		{
			value3.Hide();
		}
		BattleUiModel.Instance.ChildViewData.RemoveBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.Kurotato);
	}

	protected override void OnTick(float delta)
	{
		if (CurStep == EKurotatoStep.Combat)
		{
			CountDownTips.OnTick(delta);
		}
		ResidentWaveTips.OnTick(delta);
		PlayerTrackedMarker.OnTick(delta);
		MainPanel.OnTick(delta);
		foreach (KeyValuePair<int, KurotatoBossTrackedMarker> item in KurotatoBossTrackedMarkerMap)
		{
			item.Value.OnTick(delta);
		}
		foreach (KeyValuePair<int, KurotatoTreasureBoxTrackedMarker> item2 in KurotatoTreasureBoxTrackedMarkerMap)
		{
			item2.Value.OnTick(delta);
		}
		AttrChangePanel.OnTick(delta);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EKurotatoStep>(EEventName.KurotatoOnStepChanged, OnStepChanged);
		EventSystem.Instance.Add<IDictionary<int, int>>(EEventName.KurotatoOnPropertyUpdate, OnPropertyUpdate);
		EventSystem.Instance.Add<int, bool>(EEventName.KurotatoBossTrackedMarkerUpdate, OnKurotatoBossTrackedMarkerUpdate);
		EventSystem.Instance.Add<int, bool>(EEventName.KurotatoTreasureBoxTrackedMarkerUpdate, OnKurotatoTreasureBoxTrackedMarkerUpdate);
		EventSystem.Instance.Add(EEventName.KurotatoOnPlayerDie, (Action)OnPlayerDie);
		BehaviorTreeUpdateDelegateProxy behaviorDelegate = KurotatoModel.Instance.BattleData.BehaviorDelegate;
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.Gold.ToEnumString(), OnCurrencyUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.SpareGold.ToEnumString(), OnSpareGoldUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.TreasureBoxCount.ToEnumString(), OnChestUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.UpgradeCount.ToEnumString(), OnUpgradeCountUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.TotalRoleExp.ToEnumString(), OnExpUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.ConsecutiveKillCount.ToEnumString(), OnComboUpdate);
		behaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.RoleLevel.ToEnumString(), OnRoleLevelUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EKurotatoStep>(EEventName.KurotatoOnStepChanged, OnStepChanged);
		EventSystem.Instance.Remove<IDictionary<int, int>>(EEventName.KurotatoOnPropertyUpdate, OnPropertyUpdate);
		EventSystem.Instance.Remove<int, bool>(EEventName.KurotatoBossTrackedMarkerUpdate, OnKurotatoBossTrackedMarkerUpdate);
		EventSystem.Instance.Remove<int, bool>(EEventName.KurotatoTreasureBoxTrackedMarkerUpdate, OnKurotatoTreasureBoxTrackedMarkerUpdate);
		EventSystem.Instance.Remove(EEventName.KurotatoOnPlayerDie, (Action)OnPlayerDie);
	}

	private void AddScreenEffectFightRoot()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		if (instance != null && ((UnrealObject)instance).IsValid())
		{
			AUIContainerActor ScreenEffectFightRoot = null;
			instance.GetScreenEffectFightRoot(ref ScreenEffectFightRoot);
			this.ScreenEffectFightRoot = ScreenEffectFightRoot;
			AUIContainerActor? screenEffectFightRoot = this.ScreenEffectFightRoot;
			if (screenEffectFightRoot != null)
			{
				((AActor)screenEffectFightRoot).K2_AttachRootComponentTo((USceneComponent)(object)View.GetContentPanel(), default(FName), (EAttachLocation)0, true);
			}
			ScreenEffectModel.Instance.SetFightRootInited(isInit: true);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateKurotatoChildPanel_003Ed__26<>))]
	protected unsafe UniTask<T> CreateKurotatoChildPanel<T>(string resourceId, UUIItem parentItem, bool bShow = true) where T : UiPanelBase, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateKurotatoChildPanel_003Ed__26<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CCreateKurotatoChildPanel_003Ed__26<T>>*)(&obj._003C_003Et__builder))->Start<_003CCreateKurotatoChildPanel_003Ed__26<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateResidentWaveTipsPanel_003Ed__27))]
	private UniTask CreateResidentWaveTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateResidentWaveTipsPanel_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateResidentWaveTipsPanel_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCountDownTipsPanel_003Ed__28))]
	private UniTask CreateCountDownTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCountDownTipsPanel_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCountDownTipsPanel_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePlayerTrackedMarkerPanel_003Ed__29))]
	private UniTask CreatePlayerTrackedMarkerPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePlayerTrackedMarkerPanel_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePlayerTrackedMarkerPanel_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMainPanel_003Ed__30))]
	private UniTask CreateMainPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMainPanel_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMainPanel_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateAttrChangePanel_003Ed__31))]
	private UniTask CreateAttrChangePanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAttrChangePanel_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAttrChangePanel_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateWaveTipsPanel_003Ed__32))]
	private UniTask CreateWaveTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWaveTipsPanel_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWaveTipsPanel_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBossSpawnTipsPanel_003Ed__33))]
	private UniTask CreateBossSpawnTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBossSpawnTipsPanel_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBossSpawnTipsPanel_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEliteWaveTipsPanel_003Ed__34))]
	private UniTask CreateEliteWaveTipsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEliteWaveTipsPanel_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEliteWaveTipsPanel_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateTipsByState(EKurotatoStep state)
	{
		CurStep = state;
		KurotatoModel instance = KurotatoModel.Instance;
		switch (state)
		{
		case EKurotatoStep.Combat:
			if (instance.GetIsStepStart())
			{
				CountDownTips.InitCountDown(instance.GetWaveDuration());
				ResidentWaveTips.ShowTips();
				CountDownTips.ShowTips();
				MainPanel.RefreshExp();
				if (instance.GetIsCurWaveBoss())
				{
					BossSpawnTipsPanel.PlayBossSpawn();
				}
				else if (instance.GetIsCurWaveElite())
				{
					EliteWaveTipsPanel.PlayEliteWave();
				}
			}
			break;
		case EKurotatoStep.End:
			if (instance.GetIsStepStart())
			{
				CountDownTips.HideTips();
				WaveTipsPanel.PlaySuccess("Kurotato_LevelSucceed");
				StartStepAdvanceWatch();
			}
			break;
		case EKurotatoStep.ChestReward:
		case EKurotatoStep.Shop:
		case EKurotatoStep.WaveUpdate:
		case EKurotatoStep.UpgradeReward:
		case EKurotatoStep.Prepare:
			break;
		}
	}

	private void OnStepChanged(EKurotatoStep step)
	{
		UpdateTipsByState(step);
	}

	private void OnPropertyUpdate(IDictionary<int, int> propertyValues)
	{
		AttrChangePanel.ShowAttrChange(propertyValues);
	}

	private void OnCurrencyUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		int increment = ((lastVarDefine != null) ? (num - (int)MathUtils.Instance.LongToNumber(lastVarDefine.Int)) : 0);
		MainPanel.RefreshCurrencyNum(num, increment);
	}

	private void OnSpareGoldUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		int increment = ((lastVarDefine != null) ? (num - (int)MathUtils.Instance.LongToNumber(lastVarDefine.Int)) : 0);
		MainPanel.RefreshSpareGold(num, increment);
	}

	private void OnChestUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		bool bPlayAcquireAnim = lastVarDefine != null && num > (int)MathUtils.Instance.LongToNumber(lastVarDefine.Int);
		MainPanel.RefreshChestCount(num, bPlayAcquireAnim);
	}

	private void OnUpgradeCountUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		bool bPlayAcquireAnim = lastVarDefine != null && num > (int)MathUtils.Instance.LongToNumber(lastVarDefine.Int);
		MainPanel.RefreshLevelUpCount(num, bPlayAcquireAnim);
	}

	private void OnExpUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		MainPanel.RefreshExp();
	}

	private void OnComboUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int comboNum = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		MainPanel.RefreshComboNum(comboNum);
	}

	private void OnRoleLevelUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)((lastVarDefine != null) ? MathUtils.Instance.LongToNumber(lastVarDefine.Int) : 0);
		int num2 = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		if (num > 0 && num2 > num)
		{
			AttrChangePanel.ShowLevelUp();
			MainPanel.PlayLvUpAnim();
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "KurotatoRoleLevelUp");
		}
	}

	private void OnPlayerDie()
	{
		WaveTipsPanel.PlayFail("Kurotato_LevelFail");
		foreach (KurotatoBossTrackedMarker value in KurotatoBossTrackedMarkerMap.Values)
		{
			value.DelayRecycle();
		}
		KurotatoBossTrackedMarkerMap.Clear();
		foreach (KurotatoTreasureBoxTrackedMarker value2 in KurotatoTreasureBoxTrackedMarkerMap.Values)
		{
			value2.DelayRecycle();
		}
		KurotatoTreasureBoxTrackedMarkerMap.Clear();
	}

	private void StartStepAdvanceWatch()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearStepAdvanceTimer();
		StepAdvanceTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			TriggerStepAdvance();
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnWaveTipsFinish()
	{
		TriggerStepAdvance();
	}

	private void TriggerStepAdvance()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		TimerHandle? stepAdvanceTimer = StepAdvanceTimer;
		if (stepAdvanceTimer != null && stepAdvanceTimer.Valid())
		{
			StepAdvanceTimer.Remove();
		}
		StepAdvanceTimer = null;
		if (KurotatoModel.Instance.GetStep() == EKurotatoStep.End)
		{
			UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoStepAdvance());
		}
	}

	private void ClearStepAdvanceTimer()
	{
		if (StepAdvanceTimer != null)
		{
			StepAdvanceTimer.Remove();
			StepAdvanceTimer = null;
		}
	}

	[AsyncStateMachine(typeof(_003CCreateKurotatoBossTrackedMarkerPanel_003Ed__50))]
	private UniTask CreateKurotatoBossTrackedMarkerPanel(int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateKurotatoBossTrackedMarkerPanel_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entityId = entityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateKurotatoBossTrackedMarkerPanel_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnKurotatoBossTrackedMarkerUpdate(int entityId, bool isAdd)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		KurotatoBossTrackedMarker value;
		if (isAdd)
		{
			UniTaskExtensions.Forget(CreateKurotatoBossTrackedMarkerPanel(entityId));
		}
		else if (KurotatoBossTrackedMarkerMap.TryGetValue(entityId, out value))
		{
			KurotatoBossTrackedMarkerMap.Remove(entityId);
			value.DelayRecycle();
		}
	}

	private void KurotatoCleanAllBossTrackedMarker()
	{
		if (KurotatoBossTrackedMarkerMap.Count == 0)
		{
			return;
		}
		Log.Instance.Warn((ELogModule)350, (ELogAuthor)87, "结束战斗阶段时有BOSS追踪图标残留, 强制清除", default(ReadOnlySpan<(string, object)>));
		foreach (KurotatoBossTrackedMarker value in KurotatoBossTrackedMarkerMap.Values)
		{
			value.Recycle();
		}
		KurotatoBossTrackedMarkerMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CCreateKurotatoTreasureBoxTrackedMarkerPanel_003Ed__53))]
	private UniTask CreateKurotatoTreasureBoxTrackedMarkerPanel(int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateKurotatoTreasureBoxTrackedMarkerPanel_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entityId = entityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateKurotatoTreasureBoxTrackedMarkerPanel_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnKurotatoTreasureBoxTrackedMarkerUpdate(int entityId, bool isAdd)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		KurotatoTreasureBoxTrackedMarker value;
		if (isAdd)
		{
			UniTaskExtensions.Forget(CreateKurotatoTreasureBoxTrackedMarkerPanel(entityId));
		}
		else if (KurotatoTreasureBoxTrackedMarkerMap.TryGetValue(entityId, out value))
		{
			KurotatoTreasureBoxTrackedMarkerMap.Remove(entityId);
			value.DelayRecycle();
		}
	}

	private void KurotatoCleanAllTreasureBoxTrackedMarker()
	{
		if (KurotatoTreasureBoxTrackedMarkerMap.Count == 0)
		{
			return;
		}
		Log.Instance.Warn((ELogModule)350, (ELogAuthor)87, "结束战斗阶段时有宝箱追踪图标残留, 强制清除", default(ReadOnlySpan<(string, object)>));
		foreach (KurotatoTreasureBoxTrackedMarker value in KurotatoTreasureBoxTrackedMarkerMap.Values)
		{
			value.Recycle();
		}
		KurotatoTreasureBoxTrackedMarkerMap.Clear();
	}
}
