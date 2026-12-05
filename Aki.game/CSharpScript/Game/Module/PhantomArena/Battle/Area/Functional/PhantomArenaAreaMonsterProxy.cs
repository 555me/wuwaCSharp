using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Canvas;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;

public class PhantomArenaAreaMonsterProxy : PhantomArenaAreaProxyBase, IPhantomCardProxy, IPhantomCardProxyBase, IPhantomCardDragProxy, IAreaCanvas, ISkillInteractMainInterface
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCopyCard_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomCardData cardData;

		public PhantomArenaAreaMonsterProxy _003C_003E4__this;

		private PhantomArenaCard _003Ccard_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Ccard_003E5__2 = new PhantomArenaCard();
					_003Ccard_003E5__2.RegisterCardLogic(PhantomArenaLogicFactory.CreateLogic(_003Ccard_003E5__2, cardData.GetCardType(), phantomArenaAreaMonsterProxy.ParentArea.ParentArea.ViewProxy));
					val2 = _003Ccard_003E5__2.InitializePhantomArenaCard(cardData, phantomArenaAreaMonsterProxy.AreaItem.GetRootItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCopyCard_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00c9;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012d:
					val.GetResult();
					val2 = _003Ccard_003E5__2.ShowCopyEffect();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCopyCard_003Ed__19>(ref val, ref this);
						return;
					}
					break;
					IL_00c9:
					val.GetResult();
					val2 = phantomArenaAreaMonsterProxy.SetCard(_003Ccard_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCopyCard_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_012d;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccard_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccard_003E5__2 = null;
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
	private struct _003COnHandleAreaByEvolve_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaAreaMonsterProxy _003C_003E4__this;

		public PhantomArenaCard card;

		private PhantomArenaCard _003ClastCard_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					phantomArenaAreaMonsterProxy.SetCardResetPosition(card);
					val = PhantomArenaBattleController.RequestPhantomBattleEvolve(card.Data.CardId, phantomArenaAreaMonsterProxy.Index).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleAreaByEvolve_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_009c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c1;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0263;
					}
					IL_01c1:
					val2.GetResult();
					EventSystem.Instance.Emit(EEventName.RefreshHandCardState);
					if (_003ClastCard_003E5__2 == null)
					{
						break;
					}
					Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "LastCard Destroy Start", default(ReadOnlySpan<(string, object)>));
					val = _003ClastCard_003E5__2.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleAreaByEvolve_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0263;
					IL_009c:
					if (val.GetResult())
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("被继承卡牌", phantomArenaAreaMonsterProxy.Card?.Data.CardId);
						buffer[1] = ("继承卡牌", card?.Data.CardId);
						instance.Info((ELogModule)269, (ELogAuthor)10, "执行因子继承", (ReadOnlySpan<(string, object)>)buffer);
						_003ClastCard_003E5__2 = phantomArenaAreaMonsterProxy.Card;
						UniTask val3 = phantomArenaAreaMonsterProxy.SetCard(card);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandleAreaByEvolve_003Ed__14>(ref val2, ref this);
							return;
						}
						goto IL_01c1;
					}
					result = false;
					goto end_IL_000e;
					IL_0263:
					val.GetResult();
					Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "LastCard Destroy End", default(ReadOnlySpan<(string, object)>));
					break;
				}
				UniTaskExtensions.Forget(phantomArenaAreaMonsterProxy.AreaItem.SetEvolveActive(isActive: true));
				phantomArenaAreaMonsterProxy.ParentArea.ParentArea.ViewProxy.GuideManager.FinishCurrentGuide();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClastCard_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClastCard_003E5__2 = null;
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
	private struct _003COnHandleAreaBySetCard_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaAreaMonsterProxy _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ff;
					}
					phantomArenaAreaMonsterProxy.SetCardResetPosition(card);
					val2 = PhantomArenaBattleController.RequestPhantomBattleEnterSlot(card.Data.CardId, phantomArenaAreaMonsterProxy.Index).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleAreaBySetCard_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val2.GetResult())
				{
					UniTask val3 = phantomArenaAreaMonsterProxy.SetCard(card);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandleAreaBySetCard_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00ff;
				}
				result = false;
				goto end_IL_000e;
				IL_00ff:
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.RefreshHandCardState);
				phantomArenaAreaMonsterProxy.ParentArea.ParentArea.ViewProxy.GuideManager.FinishCurrentGuide();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003COnHandleCardSetting_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaAreaMonsterProxy _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (num != 1)
				{
					if (phantomArenaAreaMonsterProxy.Card != null && card != null && phantomArenaAreaMonsterProxy.Card != card)
					{
						val = phantomArenaAreaMonsterProxy.OnHandleAreaByEvolve(card).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleCardSetting_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0094;
					}
					val = phantomArenaAreaMonsterProxy.OnHandleAreaBySetCard(card).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleCardSetting_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
				goto end_IL_000e;
				IL_0094:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CSetCard_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard card;

		public PhantomArenaAreaMonsterProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int? num2 = card?.Data.ConfigId;
					int? num3 = phantomArenaAreaMonsterProxy.Card?.Data.ConfigId;
					if (num2 != num3)
					{
						if (num3.HasValue)
						{
							PhantomArenaCard? phantomArenaCard = phantomArenaAreaMonsterProxy.Card;
							if (phantomArenaCard != null && phantomArenaCard.Data.IsNormal)
							{
								PhantomArenaAssetManager.RemovePhantomArenaAssetByCardConfigId(num3.Value);
							}
						}
						if (num2.HasValue)
						{
							PhantomArenaCard phantomArenaCard2 = card;
							if (phantomArenaCard2 != null && phantomArenaCard2.Data.IsNormal)
							{
								PhantomArenaAssetManager.PreloadPhantomArenaAssetByCardConfigId(num2.Value);
							}
						}
					}
					UniTask val = ((PhantomArenaAreaProxyBase)phantomArenaAreaMonsterProxy).SetCard(card);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCard_003Ed__18>(ref val2, ref this);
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
	private struct _003CStartSkillInteract_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaMonsterProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaAreaMonsterProxy.AreaItem.SetIncreaseActive(isActive: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSkillInteract_003Ed__31>(ref val2, ref this);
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

	private ISkillInteractMainUiInteract? UiInteract;

	private bool IsCanDrag;

	private bool IsInSkillPoint;

	public bool IsInSkillInteract;

	public new PhantomArenaAreaMonsterItem AreaItem
	{
		get
		{
			return base.AreaItem as PhantomArenaAreaMonsterItem;
		}
		set
		{
			base.AreaItem = value;
		}
	}

	public override EPhantomArenaCardAreaType AreaType => EPhantomArenaCardAreaType.Monster;

	public PhantomArenaAreaMonsterProxy(int index, PhantomArenaFunctionalArea area)
		: base(index, area)
	{
	}

	protected bool CheckEvolveGuideCondition(int cardId, int battleIndex)
	{
		if (battleIndex == -1)
		{
			int handIndexByCardId = PhantomArenaBattleModel.Instance.OwnData.GetHandIndexByCardId(cardId);
			return ParentArea.ParentArea.ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)1, handIndexByCardId, Index);
		}
		return true;
	}

	protected bool CheckSettingGuideCondition(int cardId, int battleIndex)
	{
		if (battleIndex == -1)
		{
			int handIndexByCardId = PhantomArenaBattleModel.Instance.OwnData.GetHandIndexByCardId(cardId);
			return ParentArea.ParentArea.ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)0, handIndexByCardId, Index);
		}
		return true;
	}

	public override bool CheckGuideCondition(PhantomArenaCard card)
	{
		if (Card != null && card != null && Card != card)
		{
			return CheckEvolveGuideCondition(card.Data.CardId, card.Data.Index);
		}
		return CheckSettingGuideCondition(card.Data.CardId, card.Data.Index);
	}

	public override bool CheckSettingCardCondition(PhantomArenaCard card)
	{
		var (result, settingFailReason) = card.CardLogic.CheckMonsterSettingCondition(Card);
		SettingFailReason = settingFailReason;
		return result;
	}

	[AsyncStateMachine(typeof(_003COnHandleAreaByEvolve_003Ed__14))]
	protected UniTask<bool> OnHandleAreaByEvolve(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleAreaByEvolve_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleAreaByEvolve_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHandleAreaBySetCard_003Ed__15))]
	protected UniTask<bool> OnHandleAreaBySetCard(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleAreaBySetCard_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleAreaBySetCard_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHandleCardSetting_003Ed__16))]
	protected override UniTask<bool> OnHandleCardSetting(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleCardSetting_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleCardSetting_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UUIItem GetCardRootItem()
	{
		return AreaItem.GetCardRootItem();
	}

	[AsyncStateMachine(typeof(_003CSetCard_003Ed__18))]
	public override UniTask SetCard(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCard_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCard_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCopyCard_003Ed__19))]
	public UniTask CopyCard(PhantomCardData cardData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCopyCard_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cardData = cardData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCopyCard_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PointerClickCard(int id, EToggleState state)
	{
		if (UiInteract != null)
		{
			bool flag = !IsInSkillPoint;
			if (!UiInteract.ReceiveClickData(ESkillInteractMainUiInteractType.MonsterBattleCard, id, Index, flag))
			{
				Card?.SetToggleState((EToggleState)0, bFireEvent: false);
			}
			else if (flag)
			{
				IsInSkillPoint = true;
				Card?.PlaySequence("Point");
			}
			else
			{
				IsInSkillPoint = false;
				Card?.PlaySequence("PointClose");
			}
		}
		else if (Card != null)
		{
			ParentArea.ParentArea.ViewProxy.ShowCardTips(Card.Data, isCardItemShow: true);
			ParentArea.ParentArea.ViewProxy.SetSelectedCardId(id, EPhantomArenaCardClickFromType.OwnFunctional);
		}
	}

	public void PointerEnterCard(int id)
	{
	}

	public void PointerDownCard(int id, ULGUIPointerEventData eventData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		IsCanDrag = IsCanDragCard(id);
		if (IsCanDrag)
		{
			Card?.RecordLastDragPos(eventData.pointerPosition);
		}
	}

	private bool IsCanDragCard(int id)
	{
		if (IsInCardTween)
		{
			return false;
		}
		if (PhantomArenaBattleModel.Instance.InWaitReconstructCardIdList(id))
		{
			return false;
		}
		return ParentArea.ParentArea.IsCanDragCard(id);
	}

	public void PointerBeginDrag(int id, ULGUIPointerEventData eventData)
	{
		if (Card != null && IsCanDrag)
		{
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "开始拖动手牌", default(ReadOnlySpan<(string, object)>));
			Card?.PlayStateSequence("SeleStart");
			ParentArea.ParentArea.CardBeginDragByFunctional(Card);
			Card.PlaySequence("DragUpTabletoHand");
		}
	}

	public void PointerDragCard(int id, ULGUIPointerEventData eventData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Card != null && IsCanDrag)
		{
			FVector pointerPosition = eventData.pointerPosition;
			Card.MoveCard(pointerPosition);
			ParentArea.ParentArea.CardDraggingByFunctional(this);
		}
	}

	public void PointerEndDrag(int id, ULGUIPointerEventData eventData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (Card != null && IsCanDrag)
		{
			UniTaskExtensions.Forget<bool>(ParentArea.ParentArea.CardEndDragByFunctional(Card, Index));
		}
	}

	public bool CheckCanvasSortOrder(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo)
	{
		if (Card == null)
		{
			return false;
		}
		if (!skillTriggerInfo.SelectFightIdList.Contains(Card.Data.FightId))
		{
			return false;
		}
		if (!tagList.Contains(EPhantomArenaInteractTag.OwnMonster))
		{
			return false;
		}
		return true;
	}

	public void HandleSortOrder()
	{
		if (Card != null)
		{
			Card.OverrideCanvasSortOrder(bActive: true);
			Card.PlayStateSequence("PointStart");
			IsInSkillInteract = true;
		}
	}

	public void CancelSortOrder()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (Card != null)
		{
			Card.OverrideCanvasSortOrder(bActive: false);
			Card.PlayStateSequence("PointClose");
			if ((int)Card.GetToggleState() == 1)
			{
				Card.SetToggleState((EToggleState)0, bFireEvent: false);
			}
			if (IsInSkillPoint)
			{
				Card.PlaySequence("PointClose");
			}
			IsInSkillPoint = false;
			IsInSkillInteract = false;
		}
	}

	public void ReceiveUiInteract(ISkillInteractMainUiInteract? uiInteract)
	{
		UiInteract = uiInteract;
	}

	[AsyncStateMachine(typeof(_003CStartSkillInteract_003Ed__31))]
	public UniTask StartSkillInteract()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartSkillInteract_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartSkillInteract_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CancelSkillInteract()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(AreaItem.SetIncreaseActive(isActive: false));
	}

	public void FinishSkillInteract()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(AreaItem.SetIncreaseActive(isActive: false));
		Card?.CardLogic?.TryFinishCurrentGuide();
	}

	public ISkillTriggerInfo GetData()
	{
		return PhantomArenaBattleModel.Instance.BuffEffectData.CardSkillTriggerInfo;
	}
}
