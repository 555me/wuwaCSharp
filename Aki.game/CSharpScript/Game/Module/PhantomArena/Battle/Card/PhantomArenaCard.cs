using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component.Bvb;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card;

public class PhantomArenaCard : CommonBaseCardItem<PhantomCardData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDissolve_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "Card Dissolve Start", default(ReadOnlySpan<(string, object)>));
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = phantomArenaCard.Sequence.PlaySequenceAsync("Dissolve", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDissolve_003Ed__55>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "Card Dissolve End", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CInitializePhantomArenaCard_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		public PhantomCardData cardData;

		public UUIItem rootItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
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
						goto IL_00f9;
					}
					phantomArenaCard.SetCardData(cardData);
					string resourceId = (PhantomArenaBattleModel.Instance.IsOldBvb ? "UiItem_SoundRemnantItem" : "UiItem_SoundRemnantItemNew");
					val2 = phantomArenaCard.CreateByResourceIdAsync(resourceId, rootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializePhantomArenaCard_003Ed__40>(ref val, ref this);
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
				val2 = phantomArenaCard.RefreshSelfAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializePhantomArenaCard_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_00f9;
				IL_00f9:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMagicUse_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "Card Magic Use Start", default(ReadOnlySpan<(string, object)>));
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = phantomArenaCard.Sequence.PlaySequenceAsync("MagicUse", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMagicUse_003Ed__56>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "Card Magic Use End", default(ReadOnlySpan<(string, object)>));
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
	private struct _003COnBeforeChildStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		private IBattleCardComponent _003CbattleCardComponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fc;
				}
				_003CbattleCardComponent_003E5__2 = phantomArenaCard.GetBattleCardComponent();
				UniTask val2;
				if (phantomArenaCard.Data != null)
				{
					_003CbattleCardComponent_003E5__2.SetCardData(phantomArenaCard.Data);
					val2 = _003CbattleCardComponent_003E5__2.InitSpine();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeChildStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_00fc:
				val.GetResult();
				goto end_IL_000e;
				IL_009c:
				val.GetResult();
				val2 = _003CbattleCardComponent_003E5__2.InitEffect();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeChildStartAsync_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_00fc;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleCardComponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleCardComponent_003E5__2 = null;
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
	private struct _003CPlayHitEffect_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		public UUIItem toItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AudioSystem.Instance.PostEvent("play_ui_phantomarena_missile_shot_cardskill");
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaCard.PlaySequenceAsync("CardHit"),
						phantomArenaCard.GetBattleCardComponent()?.PlayHitEffect?.Invoke(toItem) ?? UniTask.CompletedTask
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHitEffect_003Ed__69>(ref val2, ref this);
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
	private struct _003CPlaySequenceAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		public string sequenceName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = phantomArenaCard.Sequence.PlaySequenceAsync(sequenceName, stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsync_003Ed__62>(ref val2, ref this);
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
	private struct _003CRefreshAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		public PhantomCardData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaCard.SetCardData(data);
					UniTask val = phantomArenaCard.RefreshSelfAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__43>(ref val2, ref this);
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
	private struct _003CRefreshEffect_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		public int curEffectCount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaCard.CardLogic.RefreshEffect(curEffectCount);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEffect_003Ed__67>(ref val2, ref this);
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
	private struct _003CRefreshSelfAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaCard.CardLogic?.Refresh(phantomArenaCard.Data);
					UniTask val = phantomArenaCard.GetBattleCardComponent().RefreshAsync(phantomArenaCard.Data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSelfAsync_003Ed__44>(ref val2, ref this);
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
	private struct _003CShowCopyEffect_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCard phantomArenaCard = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0131;
					}
					if (phantomArenaCard.CopyEffect != null)
					{
						goto IL_009e;
					}
					val2 = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_CardTemporary", phantomArenaCard.GetSpineRootItem(), null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CShowCopyEffect_003Ed__68>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				phantomArenaCard.CopyEffect = result;
				goto IL_009e;
				IL_0131:
				val.GetResult();
				goto end_IL_000e;
				IL_009e:
				UniTask val3 = UniTask.WhenAll(new UniTask[3]
				{
					UniTask<bool>.op_Implicit(phantomArenaCard.ShowAsync()),
					phantomArenaCard.PlaySequenceAsync("Copy"),
					phantomArenaCard.PlaySequenceAsync("PutDownHandtoTable")
				});
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCopyEffect_003Ed__68>(ref val, ref this);
					return;
				}
				goto IL_0131;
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

	private const int TICK_DURATION = 1000;

	private readonly Vector2D LastDragPos = Vector2D.Create();

	private readonly Vector2D CurDragPos = Vector2D.Create();

	private readonly Vector2D TempAnchorOffset = Vector2D.Create();

	private readonly Vector WorldLocation = Vector.Create();

	protected readonly Transform ItemWorldTrans = Transform.Create();

	protected readonly Vector TempWorldPos = Vector.Create();

	private IPhantomCardProxyBase? CardProxy;

	private bool IsPress;

	private bool IsTriggerDragging;

	private bool IsCanTick;

	private bool IsProxyChange;

	private int TickId = -1;

	private float TickTime;

	protected UiSequencePlayer Sequence;

	protected PhantomArenaCardTweenLogic TweenLogic;

	public PhantomArenaCardLogic CardLogic;

	private readonly List<Tuple<ECardItemComponent, string>> ComponentsDataList = new List<Tuple<ECardItemComponent, string>>();

	public PhantomCardData Data;

	public float HalfWidth;

	public float HalfHeight;

	protected AActor CopyEffect;

	protected override void OnRegisterCardComponent()
	{
		if (PhantomArenaBattleModel.Instance.IsOldBvb)
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.BattleCardComponent, GetCardRootItem())
			};
		}
		else
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.NewBattleCardComponent, GetCardRootItem())
			};
		}
		ComponentsRegisterInfoByResourceId = new List<TCardComponentsRegisterInfoByResourceId>
		{
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardSelectedComponent, "PnlStateChoose1", GetCardRootItem())
		};
		ECardItemComponent componentType;
		string resourceId;
		foreach (Tuple<ECardItemComponent, string> componentsData in ComponentsDataList)
		{
			componentsData.Deconstruct(out componentType, out resourceId);
			ECardItemComponent componentType2 = componentType;
			string resourceId2 = resourceId;
			ComponentsRegisterInfoByResourceId.Add(new TCardComponentsRegisterInfoByResourceId(componentType2, resourceId2, GetCardRootItem()));
		}
		if (CardLogic == null)
		{
			return;
		}
		foreach (TCardComponentsRegisterInfoByResourceId componentsData2 in CardLogic.GetComponentsDataList())
		{
			componentsData2.Deconstruct(out componentType, out resourceId, out UUIItem parentItem);
			ECardItemComponent componentType3 = componentType;
			string resourceId3 = resourceId;
			UUIItem parentItem2 = parentItem;
			ComponentsRegisterInfoByResourceId.Add(new TCardComponentsRegisterInfoByResourceId(componentType3, resourceId3, parentItem2));
		}
	}

	private void CardClick(EToggleState state)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (IsTriggerDragging)
		{
			IsTriggerDragging = false;
			SetToggleState((EToggleState)0, bFireEvent: false);
		}
		else
		{
			GetSubProxy<IPhantomCardProxy>()?.PointerClickCard(Data.CardId, state);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeChildStartAsync_003Ed__24))]
	protected override UniTask OnBeforeChildStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeChildStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeChildStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(GetCardRootItem());
		Sequence.BindOnEndSequenceEvent(OnEndSequenceEvent);
		IBattleCardComponent battleCardComponent = GetBattleCardComponent();
		battleCardComponent.RootUiSequencePlayer = Sequence;
		battleCardComponent.CardClickCallback = CardClick;
		UUIExtendToggle cardToggle = battleCardComponent.GetCardToggle();
		cardToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPointerEnter);
		cardToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnPointerDown);
		cardToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointerUp);
		cardToggle.OnPointCancelCallBack.Bind((Action<EToggleState>)OnPointerCancel);
		cardToggle.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerBeginDrag);
		cardToggle.OnPointerDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerDrag);
		cardToggle.OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerEndDrag);
		CardLogic?.BeforeStart();
		Ticker val = TickSystem.Instance.Add((Action<float>)Tick, "LongPressComponent", (ETickingGroup)0, true, 0, true);
		if (val != null)
		{
			TickId = val.Id;
		}
		HalfWidth = GetCardRootItem().Width / 2f;
		HalfHeight = GetCardRootItem().Height / 2f;
		TweenLogic = new PhantomArenaCardTweenLogic();
		TweenLogic.Init(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		if (CopyEffect != null)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(CopyEffect, true);
			CopyEffect = null;
		}
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
		Sequence.Clear();
		TweenLogic.Destroy();
	}

	private void OnEndSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Dissolve".ToString() || sequenceName == "MagicUse".ToString())
		{
			Destroy();
		}
	}

	private void Tick(float delta)
	{
		if (IsCanTick)
		{
			if (TickTime < 1000f)
			{
				TickTime += delta;
				return;
			}
			SetPress(value: false);
			GetSubProxy<IPhantomCardLongPressProxy>()?.PointerLongPressCard(Data.CardId);
		}
	}

	private void SetPress(bool value)
	{
		if (value != IsPress)
		{
			TickTime = 0f;
			IsCanTick = value;
			IsPress = value;
		}
	}

	private IBattleCardComponent GetBattleCardComponent()
	{
		if (PhantomArenaBattleModel.Instance.IsOldBvb)
		{
			return GetComponent<BattleCardComponent>(ECardItemComponent.BattleCardComponent);
		}
		return GetComponent<NewBattleCardComponent>(ECardItemComponent.NewBattleCardComponent);
	}

	private void SetCardData(PhantomCardData data)
	{
		Data = data;
	}

	private T? GetSubProxy<T>() where T : class
	{
		if (IsProxyChange)
		{
			IsProxyChange = false;
			return null;
		}
		return CardProxy as T;
	}

	private void OnPointerEnter(EToggleState _)
	{
		GetSubProxy<IPhantomCardProxy>()?.PointerEnterCard(Data.CardId);
	}

	private void OnPointerDown(EToggleState _)
	{
		SetPress(value: true);
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		if (pointerEventData != null)
		{
			GetSubProxy<IPhantomCardProxy>()?.PointerDownCard(Data.CardId, pointerEventData);
		}
	}

	private void OnPointerUp(EToggleState _)
	{
		SetPress(value: false);
	}

	private void OnPointerCancel(EToggleState _)
	{
		SetPress(value: false);
		IsTriggerDragging = false;
		SetToggleState((EToggleState)0, bFireEvent: false);
	}

	private bool OnPointerBeginDrag(ULGUIPointerEventData eventData)
	{
		IsTriggerDragging = true;
		if (eventData != null)
		{
			GetSubProxy<IPhantomCardDragProxy>()?.PointerBeginDrag(Data.CardId, eventData);
		}
		return true;
	}

	private bool OnPointerDrag(ULGUIPointerEventData eventData)
	{
		if (eventData != null)
		{
			GetSubProxy<IPhantomCardDragProxy>()?.PointerDragCard(Data.CardId, eventData);
		}
		return true;
	}

	private bool OnPointerEndDrag(ULGUIPointerEventData eventData)
	{
		if (eventData != null)
		{
			GetSubProxy<IPhantomCardDragProxy>()?.PointerEndDrag(Data.CardId, eventData);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CInitializePhantomArenaCard_003Ed__40))]
	public UniTask InitializePhantomArenaCard(PhantomCardData cardData, UUIItem rootItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializePhantomArenaCard_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cardData = cardData;
		obj.rootItem = rootItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializePhantomArenaCard_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddComponentsRegisterInfoByResourceId(Tuple<ECardItemComponent, string> data)
	{
		ComponentsDataList.Add(data);
	}

	public override void Refresh(PhantomCardData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshAsync(data));
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__43))]
	public UniTask RefreshAsync(PhantomCardData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSelfAsync_003Ed__44))]
	public UniTask RefreshSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSelfAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSelfAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegisterCardLogic(PhantomArenaCardLogic logic)
	{
		CardLogic = logic;
	}

	public void SetCardProxy(IPhantomCardProxyBase? proxy)
	{
		if (CardProxy != proxy)
		{
			if (IsTriggerDragging)
			{
				IsProxyChange = true;
			}
			CardProxy = proxy;
		}
	}

	public void RecordLastDragPos(FVector position)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.ConvertPointerPositionToLguiPosition(position, LastDragPos);
	}

	public void MoveCard(FVector position)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			LguiUtil.Instance.ConvertPointerPositionToLguiPosition(position, CurDragPos);
			if (!Vector2D.Create(CurDragPos.X, CurDragPos.Y).SubtractionEqual(LastDragPos).IsNearlyZero(0.0))
			{
				double num = CurDragPos.X - LastDragPos.X;
				double num2 = CurDragPos.Y - LastDragPos.Y;
				TempAnchorOffset.FromUeVector2D((IVector2D)(object)RootItem.GetAnchorOffset());
				Vector2D tempAnchorOffset = TempAnchorOffset;
				tempAnchorOffset.X += num;
				Vector2D tempAnchorOffset2 = TempAnchorOffset;
				tempAnchorOffset2.Y += num2;
				RootItem.SetAnchorOffset(TempAnchorOffset.ToUeVector2D(false));
				LastDragPos.DeepCopy(CurDragPos);
			}
		}
	}

	public void SetUiParent(UUIItem parentItem, bool reset = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Vector tempWorldPos = TempWorldPos;
		FVectorDouble val = ((USceneComponent)RootItem).D_K2_GetComponentLocation();
		tempWorldPos.FromUeVector(ref val);
		Transform itemWorldTrans = ItemWorldTrans;
		FTransform val2 = ((USceneComponent)parentItem).K2_GetComponentToWorld();
		itemWorldTrans.FromUeTransform(ref val2);
		ItemWorldTrans.InverseTransformPosition(TempWorldPos, TempWorldPos);
		GetOriginalItem().SetUIParent(parentItem, false);
		ParentUiItem = parentItem;
		RootItem.SetUIRelativeLocation(TempWorldPos.ToUeVectorOld());
		if (reset)
		{
			RootItem.SetAnchorOffset(Vector2D.ZeroVector);
		}
	}

	public Vector GetWorldLocation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Vector worldLocation = WorldLocation;
		FVectorDouble val = ((USceneComponent)RootItem).D_K2_GetComponentLocation();
		worldLocation.FromUeVector(ref val);
		return WorldLocation;
	}

	public void SetToggleState(EToggleState state, bool bFireEvent = true)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GetBattleCardComponent().GetCardToggle().SetToggleState(state, bFireEvent, false, false);
	}

	public EToggleState GetToggleState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return GetBattleCardComponent().GetCardToggle().GetToggleState();
	}

	public void RefreshDebugText()
	{
		GetBattleCardComponent()?.SetDebugText();
	}

	public void OverrideCanvasSortOrder(bool bActive)
	{
		UUIItem? originalItem = GetOriginalItem();
		ULGUICanvas val = ((originalItem != null) ? originalItem.GetRenderCanvas() : null);
		if (val != null)
		{
			val.SetSortOrderNew(bActive ? 2 : 0, true);
		}
	}

	[AsyncStateMachine(typeof(_003CDissolve_003Ed__55))]
	public UniTask Dissolve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDissolve_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDissolve_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMagicUse_003Ed__56))]
	public UniTask MagicUse()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMagicUse_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMagicUse_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayStateSequence(string sequenceName)
	{
		GetBattleCardComponent()?.PlaySequence(sequenceName);
	}

	public void PlayLocationByItem(UUIItem fromItem, UUIItem toItem, PhantomArenaTweenLogic? data = null)
	{
		TweenLogic.PlayLocationByItem(fromItem, toItem, data);
	}

	public void StopSequence(string sequenceName)
	{
		Sequence.StopSequenceByKey(sequenceName, needEvent: false, toLastFrame: true);
	}

	public void PlaySequence(string sequenceName, bool isReverse = false)
	{
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequencePurely(sequenceName, blockClick: false, isReverse);
	}

	public void PlaySequenceWithoutStop(string sequenceName, bool isReverse = false)
	{
		Sequence.PlaySequencePurely(sequenceName, blockClick: false, isReverse);
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsync_003Ed__62))]
	public UniTask PlaySequenceAsync(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlaySpineAnimAndEffect(string animationName, bool isLoop)
	{
		IBattleCardComponent battleCardComponent = GetBattleCardComponent();
		battleCardComponent?.PlaySpineAnim(animationName, isLoop);
		battleCardComponent?.PlayEffect();
	}

	public void SetSelectedStateWithoutSequence()
	{
		GetComponent<CardCommonComponent>(ECardItemComponent.CardSelectedComponent)?.SetComponentDisActiveWithoutSequence();
		CardLogic?.SetSelectedState(value: false);
	}

	public void SetSelectedState(bool value)
	{
		GetComponent<CardCommonComponent>(ECardItemComponent.CardSelectedComponent)?.SetComponentActive(value);
		CardLogic?.SetSelectedState(value);
	}

	public void SetSelectedStateByGamepad(bool value)
	{
		CardLogic?.SetSelectedState(value);
	}

	[AsyncStateMachine(typeof(_003CRefreshEffect_003Ed__67))]
	public UniTask RefreshEffect(int curEffectCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEffect_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curEffectCount = curEffectCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEffect_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowCopyEffect_003Ed__68))]
	public UniTask ShowCopyEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCopyEffect_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCopyEffect_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHitEffect_003Ed__69))]
	public UniTask PlayHitEffect(UUIItem toItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHitEffect_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.toItem = toItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHitEffect_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem GetPhantomArenaCardRootItem()
	{
		return GetCardRootItem();
	}

	public UUIItem GetPhantomArenaCardSpineRootItem()
	{
		return GetSpineRootItem();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BattleCardSkillById")
		{
			CardSkillComponent? component = GetComponent<CardSkillComponent>(ECardItemComponent.CardSkillComponent);
			UUIItem val = component?.GetGuideUiItem("T_技能按钮");
			UUIItem val2 = component?.GetGuideUiItem("V_技能按钮");
			if (val != null && val2 != null)
			{
				return new UUIItem[2] { val, val2 };
			}
			return null;
		}
		UUIItem val3 = GetBattleCardComponent()?.GetRootItem();
		if (val3 != null)
		{
			return new UUIItem[2] { val3, val3 };
		}
		return null;
	}
}
