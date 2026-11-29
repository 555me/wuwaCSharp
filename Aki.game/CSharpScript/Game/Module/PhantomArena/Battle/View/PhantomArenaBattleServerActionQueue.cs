using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.Guide;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Choose;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Discard;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class PhantomArenaBattleServerActionQueue
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CPushFieldSkillEffectAction_003Eb__15_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleServerActionQueue phantomArenaBattleServerActionQueue = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器领域技能效果行为开始", default(ReadOnlySpan<(string, object)>));
					UniTask val = phantomArenaBattleServerActionQueue.Proxy.OwnArea.ShowField();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushFieldSkillEffectAction_003Eb__15_0_003Ed>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器领域技能效果行为完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003C_003CPushSkillEffectAction_003Eb__14_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleServerActionQueue phantomArenaBattleServerActionQueue = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器技能效果行为开始", default(ReadOnlySpan<(string, object)>));
					UniTask val = phantomArenaBattleServerActionQueue.Proxy.BuffEffectManager.ShowSkillEffect();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushSkillEffectAction_003Eb__14_0_003Ed>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器技能效果行为完成", default(ReadOnlySpan<(string, object)>));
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushBattleCallCardAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass10_1 _003C_003E8__1;

			private Awaiter<List<PhantomBattleFighterInfo>> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0158: Unknown result type (might be due to invalid IL or missing references)
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0165: Unknown result type (might be due to invalid IL or missing references)
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_011f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0123: Unknown result type (might be due to invalid IL or missing references)
				//IL_0128: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_013d: Unknown result type (might be due to invalid IL or missing references)
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<List<PhantomBattleFighterInfo>> val;
					if (num != 0)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass10_1();
						_003C_003E8__1.CS_0024_003C_003E8__locals1 = obj;
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器召唤卡行为开始", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1.customPromise = new CustomPromise<List<PhantomBattleFighterInfo>>();
						int canSelectNum = obj.data.CanSelectNum;
						List<PhantomCardData> cardDataList = PhantomArenaModel.Instance.CreateCardDataList((IReadOnlyList<PhantomBattleHandCardInfo>)obj.data.SelectedCardList);
						_003C_003E8__1.type = obj.data.CardFrom;
						DiscardCardPanelData discardCardData = new DiscardCardPanelData
						{
							CardDataList = cardDataList,
							LimitCount = canSelectNum,
							ConfirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_1._003C_003CPushBattleCallCardAction_003Eb__1_003Ed))] (List<int> selectIdList) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0039: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass10_1._003C_003CPushBattleCallCardAction_003Eb__1_003Ed obj2 = default;
								obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj2._003C_003E4__this = _003C_003E8__1;
								obj2.selectIdList = selectIdList;
								obj2._003C_003E1__state = -1;
								obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_1._003C_003CPushBattleCallCardAction_003Eb__1_003Ed>(ref obj2);
								return obj2._003C_003Et__builder.Task;
							},
							TitleTips = "PhantomBattle_1167",
							SelectedTips = "PhantomBattle_1169",
							GuideType = (EBvbPlayerOperationType)9
						};
						obj._003C_003E4__this.Proxy.DiscardPanel.SetDiscardCardData(discardCardData);
						obj._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: true);
						val = _003C_003E8__1.customPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<PhantomBattleFighterInfo>>, _003C_003CPushBattleCallCardAction_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					List<PhantomBattleFighterInfo> result = val.GetResult();
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器召唤卡行为完成", default(ReadOnlySpan<(string, object)>));
					obj._003C_003E4__this.PushBattleCallCardShowAction(_003C_003E8__1.type, result);
					obj._003C_003E4__this.TryFinishGuide(obj.data.OwnerCardUid);
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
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

		public PhantomBattleCallCardNotify data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushBattleCallCardAction_003Eb__0_003Ed))]
		internal UniTask _003CPushBattleCallCardAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushBattleCallCardAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushBattleCallCardAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushBattleCallCardAction_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_1 _003C_003E4__this;

			public List<int> selectIdList;

			private Awaiter<List<PhantomBattleFighterInfo>> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_1 obj = _003C_003E4__this;
				try
				{
					Awaiter<List<PhantomBattleFighterInfo>> val;
					if (num != 0)
					{
						val = PhantomArenaBattleController.RequestPhantomBattleCallCard(obj.CS_0024_003C_003E8__locals1.data.EffectUid, selectIdList, obj.type).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<PhantomBattleFighterInfo>>, _003C_003CPushBattleCallCardAction_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					List<PhantomBattleFighterInfo> result = val.GetResult();
					obj.CS_0024_003C_003E8__locals1._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: false);
					obj.customPromise.SetResult(result);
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

		public PhantomBattleSelectedCardFromType type;

		public CustomPromise<List<PhantomBattleFighterInfo>> customPromise;

		public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CPushBattleCallCardAction_003Eb__1_003Ed))]
		internal UniTask _003CPushBattleCallCardAction_003Eb__1(List<int> selectIdList)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushBattleCallCardAction_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.selectIdList = selectIdList;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushBattleCallCardAction_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass11_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_0115: Unknown result type (might be due to invalid IL or missing references)
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0121: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Invalid comparison between Unknown and I4
				//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00de: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass11_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						if (num != 1)
						{
							Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器召唤卡展示行为开始", default(ReadOnlySpan<(string, object)>));
							UniTask val;
							if ((int)obj.type == 1)
							{
								val = obj._003C_003E4__this.Proxy.OwnArea.CallLibraryCardListToFight(obj.resultList.ToArray());
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_00b5;
							}
							val = obj._003C_003E4__this.Proxy.OwnArea.CallHandCardListToFight(obj.resultList.ToArray());
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed>(ref val2, ref this);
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
						goto IL_0137;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
					IL_00b5:
					val2.GetResult();
					goto IL_0137;
					IL_0137:
					PhantomArenaBattleModel.Instance.RemoveWaitCallCardIdList(obj.cardIdList);
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器召唤卡展示行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomBattleSelectedCardFromType type;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		public List<PhantomBattleFighterInfo> resultList;

		public List<int> cardIdList;

		[AsyncStateMachine(typeof(_003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed))]
		internal UniTask _003CPushBattleCallCardShowAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushReconstructCardAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter<List<int>> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_0125: Unknown result type (might be due to invalid IL or missing references)
				//IL_012a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0132: Unknown result type (might be due to invalid IL or missing references)
				//IL_0161: Unknown result type (might be due to invalid IL or missing references)
				//IL_0166: Unknown result type (might be due to invalid IL or missing references)
				//IL_016a: Unknown result type (might be due to invalid IL or missing references)
				//IL_016f: Unknown result type (might be due to invalid IL or missing references)
				//IL_019f: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0184: Unknown result type (might be due to invalid IL or missing references)
				//IL_0186: Unknown result type (might be due to invalid IL or missing references)
				//IL_010a: Unknown result type (might be due to invalid IL or missing references)
				//IL_010c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					Awaiter<List<int>> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01bb;
						}
						_003C_003Ec__DisplayClass12_1 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass12_1();
						CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = obj;
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器重构卡牌行为开始", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals4.customPromise = new CustomPromise<List<int>>();
						int canSelectNum = obj.data.CanSelectNum;
						List<PhantomCardData> cardDataList = PhantomArenaModel.Instance.CreateCardDataList((IReadOnlyList<PhantomBattleHandCardInfo>)obj.data.SelectedCardList);
						DiscardCardPanelData discardCardData = new DiscardCardPanelData
						{
							CardDataList = cardDataList,
							LimitCount = canSelectNum,
							ConfirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_1._003C_003CPushReconstructCardAction_003Eb__1_003Ed))] (List<int> selectIdList) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0039: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass12_1._003C_003CPushReconstructCardAction_003Eb__1_003Ed obj2 = default;
								obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj2._003C_003E4__this = CS_0024_003C_003E8__locals4;
								obj2.selectIdList = selectIdList;
								obj2._003C_003E1__state = -1;
								obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_1._003C_003CPushReconstructCardAction_003Eb__1_003Ed>(ref obj2);
								return obj2._003C_003Et__builder.Task;
							},
							TitleTips = "PhantomBattle_1173",
							SelectedTips = "PhantomBattle_1174"
						};
						obj._003C_003E4__this.Proxy.DiscardPanel.SetDiscardCardData(discardCardData);
						obj._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: true);
						val2 = CS_0024_003C_003E8__locals4.customPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<int>>, _003C_003CPushReconstructCardAction_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					List<int> result = val2.GetResult();
					UniTask val3 = obj._003C_003E4__this.Proxy.OwnArea.HandArea.ReconstructHandCardToRecycle(result);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushReconstructCardAction_003Eb__0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_01bb;
					IL_01bb:
					val.GetResult();
					obj._003C_003E4__this.TryFinishGuide(obj.data.OwnerCardUid);
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器重构卡牌行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomBattleReconstructCardNotify data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushReconstructCardAction_003Eb__0_003Ed))]
		internal UniTask _003CPushReconstructCardAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushReconstructCardAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushReconstructCardAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushReconstructCardAction_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_1 _003C_003E4__this;

			public List<int> selectIdList;

			private Awaiter<List<int>> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_1 obj = _003C_003E4__this;
				try
				{
					Awaiter<List<int>> val;
					if (num != 0)
					{
						val = PhantomArenaBattleController.RequestPhantomBattleReconstructCard(obj.CS_0024_003C_003E8__locals1.data.EffectUid, selectIdList).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<int>>, _003C_003CPushReconstructCardAction_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					List<int> result = val.GetResult();
					obj.CS_0024_003C_003E8__locals1._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: false);
					obj.customPromise.SetResult(result);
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

		public CustomPromise<List<int>> customPromise;

		public _003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CPushReconstructCardAction_003Eb__1_003Ed))]
		internal UniTask _003CPushReconstructCardAction_003Eb__1(List<int> selectIdList)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushReconstructCardAction_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.selectIdList = selectIdList;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushReconstructCardAction_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass13_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器被动技能选择行为开始", default(ReadOnlySpan<(string, object)>));
						UniTask val = new PhantomArenaPassiveSkillTriggerLogic(obj.data, obj._003C_003E4__this.Proxy).Execute();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器被动技能选择行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomBattleSelectTargetEffectNotify data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed))]
		internal UniTask _003CPushTriggerPassiveSkillInteractAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass16_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_0180: Unknown result type (might be due to invalid IL or missing references)
				//IL_0185: Unknown result type (might be due to invalid IL or missing references)
				//IL_018d: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_010b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0111: Invalid comparison between Unknown and I4
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_0142: Unknown result type (might be due to invalid IL or missing references)
				//IL_0147: Unknown result type (might be due to invalid IL or missing references)
				//IL_014b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0150: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0165: Unknown result type (might be due to invalid IL or missing references)
				//IL_0167: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass16_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						if (num != 1)
						{
							Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器卡牌耐久空通知行为开始", default(ReadOnlySpan<(string, object)>));
							PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
							PhantomCardData battleCardByCardId = ownData.GetBattleCardByCardId(obj.data.CardUid);
							UniTask val;
							if ((int)obj.data.DealType == 0)
							{
								ownData.RemoveCardToLibrary(obj.data.CardUid, obj.data.CardHeapSize);
								val = obj._003C_003E4__this.Proxy.OwnArea.FunctionalArea.RemoveCardToLibrary(battleCardByCardId.Index);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_00f9;
							}
							if ((int)obj.data.DealType != 1)
							{
								goto IL_01a3;
							}
							ownData.DestroyFightCard(obj.data.CardUid);
							val = obj._003C_003E4__this.Proxy.OwnArea.FunctionalArea.DestroyCardByLibrary(battleCardByCardId.Index);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed>(ref val2, ref this);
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
						goto IL_01a3;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
					IL_01a3:
					PhantomArenaBattleModel.Instance.RemoveWaitReconstructCardIdList(new List<int> { obj.data.CardUid });
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器卡牌耐久空通知行为完成", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
					IL_00f9:
					val2.GetResult();
					goto IL_01a3;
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

		public PhantomBattleCardDurableEmptyNotify data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed))]
		internal UniTask _003CPushCardDurableEmptyAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushCountSkillEffectAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass17_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0096: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0074: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass17_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器卡牌计数表现行为开始", default(ReadOnlySpan<(string, object)>));
						UniTask val = obj._003C_003E4__this.Proxy.OwnArea.FunctionalArea.RefreshEffect(obj.cardId, obj.curEffectCount);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushCountSkillEffectAction_003Eb__0_003Ed>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器卡牌计数表现行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		public int cardId;

		public int curEffectCount;

		[AsyncStateMachine(typeof(_003C_003CPushCountSkillEffectAction_003Eb__0_003Ed))]
		internal UniTask _003CPushCountSkillEffectAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushCountSkillEffectAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushCountSkillEffectAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushFourTaskAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass6_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Expected Obj, but got Unknown
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_0086: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass6_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num != 0)
					{
						_003C_003Ec__DisplayClass6_0 obj2 = obj;
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器4c任务行为开始", default(ReadOnlySpan<(string, object)>));
						PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
						ownData.AddFourCostCard(obj.data);
						UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
						PhantomArenaBattleController.OpenPhantomArenaCoreCardView(() =>
						{
							//IL_003c: Unknown result type (might be due to invalid IL or missing references)
							ownData.CanShowFourCostView = false;
							UniTaskExtensions.Forget(obj2._003C_003E4__this.Proxy.OwnArea.HandArea.AddCard(new List<int> { ownData.CoreCardId }));
							customPromise.TrySetResult();
						});
						UniTask task = customPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushFourTaskAction_003Eb__0_003Ed>(ref val, ref this);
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
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器4c任务行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomBattleHandCardInfo data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushFourTaskAction_003Eb__0_003Ed))]
		internal UniTask _003CPushFourTaskAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushFourTaskAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushFourTaskAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushChooseCardAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass7_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_012e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0133: Unknown result type (might be due to invalid IL or missing references)
				//IL_013b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Expected Obj, but got Unknown
				//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0101: Unknown result type (might be due to invalid IL or missing references)
				//IL_0116: Unknown result type (might be due to invalid IL or missing references)
				//IL_0118: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass7_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num != 0)
					{
						_003C_003Ec__DisplayClass7_1 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass7_1();
						CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = obj;
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器抽卡行为开始", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals4.customPromise = new UniTaskCompletionSource();
						PhantomArenaSelectCardData selectCardData = PhantomArenaBattleModel.Instance.SelectCardData;
						selectCardData.SelectNum = obj.data.SelectCount;
						selectCardData.SetSelectCardDataList((IReadOnlyList<PhantomBattleHandCardInfo>)obj.data.PhantomBattleHandCardInfos);
						ChooseCardPanelData chooseCardData = new ChooseCardPanelData
						{
							ConfirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass7_1._003C_003CPushChooseCardAction_003Eb__1_003Ed))] (List<int> selectIdList) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0039: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass7_1._003C_003CPushChooseCardAction_003Eb__1_003Ed obj2 = default;
								obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj2._003C_003E4__this = CS_0024_003C_003E8__locals4;
								obj2.selectIdList = selectIdList;
								obj2._003C_003E1__state = -1;
								obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass7_1._003C_003CPushChooseCardAction_003Eb__1_003Ed>(ref obj2);
								return obj2._003C_003Et__builder.Task;
							},
							CardDataList = selectCardData.GetSelectCardDataList(),
							LimitCount = PhantomArenaBattleModel.Instance.SelectCardData.SelectNum,
							GuideType = (EBvbPlayerOperationType)9
						};
						obj._003C_003E4__this.Proxy.ChooseCardPanel.SetChooseCardData(chooseCardData);
						obj._003C_003E4__this.Proxy.ChooseCardPanel.SetActive(visibility: true);
						UniTask task = CS_0024_003C_003E8__locals4.customPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushChooseCardAction_003Eb__0_003Ed>(ref val, ref this);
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
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器抽卡行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomBattleCardSelectEffectCtx data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushChooseCardAction_003Eb__0_003Ed))]
		internal UniTask _003CPushChooseCardAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushChooseCardAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushChooseCardAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushChooseCardAction_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public List<int> selectIdList;

			public _003C_003Ec__DisplayClass7_1 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass7_1 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = PhantomArenaBattleController.RequestPhantomBattleCardSelect(selectIdList).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CPushChooseCardAction_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (val.GetResult())
					{
						obj.customPromise.TrySetResult();
						obj.CS_0024_003C_003E8__locals1._003C_003E4__this.Proxy.ChooseCardPanel.SetActive(visibility: false);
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

		public UniTaskCompletionSource customPromise;

		public _003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CPushChooseCardAction_003Eb__1_003Ed))]
		internal UniTask _003CPushChooseCardAction_003Eb__1(List<int> selectIdList)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushChooseCardAction_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.selectIdList = selectIdList;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushChooseCardAction_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushDiscardCardAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass8_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_019d: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Expected Obj, but got Unknown
				//IL_0162: Unknown result type (might be due to invalid IL or missing references)
				//IL_0167: Unknown result type (might be due to invalid IL or missing references)
				//IL_016b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0170: Unknown result type (might be due to invalid IL or missing references)
				//IL_0185: Unknown result type (might be due to invalid IL or missing references)
				//IL_0187: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass8_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num != 0)
					{
						_003C_003Ec__DisplayClass8_1 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass8_1();
						CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = obj;
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器弃牌行为开始", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals4.customPromise = new UniTaskCompletionSource();
						PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
						ownData.DiscardCardNum = obj.data.DiscardCardNum;
						PhantomBattleHandCardInfo[] array = new PhantomBattleHandCardInfo[obj.data.PhantomBattleHandCardInfos.Count];
						obj.data.PhantomBattleHandCardInfos.CopyTo(array, 0);
						ownData.RefreshHandData(array);
						List<PhantomCardData> list = new List<PhantomCardData>();
						List<PhantomCardData>.Enumerator enumerator = ownData.GetHandCardDataList().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								PhantomCardData current = enumerator.Current;
								if (!current.IsNoAllowDiscard)
								{
									list.Add(current);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						DiscardCardPanelData discardCardData = new DiscardCardPanelData
						{
							CardDataList = list,
							LimitCount = PhantomArenaBattleModel.Instance.OwnData.DiscardCardNum,
							ConfirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass8_1._003C_003CPushDiscardCardAction_003Eb__1_003Ed))] (List<int> selectIdList) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0039: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass8_1._003C_003CPushDiscardCardAction_003Eb__1_003Ed obj2 = default;
								obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj2._003C_003E4__this = CS_0024_003C_003E8__locals4;
								obj2.selectIdList = selectIdList;
								obj2._003C_003E1__state = -1;
								obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass8_1._003C_003CPushDiscardCardAction_003Eb__1_003Ed>(ref obj2);
								return obj2._003C_003Et__builder.Task;
							},
							TitleTips = "PhantomBattle_1168",
							SelectedTips = "PhantomBattle_1170"
						};
						obj._003C_003E4__this.Proxy.DiscardPanel.SetDiscardCardData(discardCardData);
						obj._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: true);
						UniTask task = CS_0024_003C_003E8__locals4.customPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushDiscardCardAction_003Eb__0_003Ed>(ref val, ref this);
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
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器弃牌行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomBattleDiscardCardNotify data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushDiscardCardAction_003Eb__0_003Ed))]
		internal UniTask _003CPushDiscardCardAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushDiscardCardAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushDiscardCardAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushDiscardCardAction_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public List<int> selectIdList;

			public _003C_003Ec__DisplayClass8_1 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass8_1 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = PhantomArenaBattleController.RequestPhantomBattleDiscardCard(selectIdList).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CPushDiscardCardAction_003Eb__1_003Ed>(ref val, ref this);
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
					obj.CS_0024_003C_003E8__locals1._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: false);
					obj.customPromise.TrySetResult();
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

		public UniTaskCompletionSource customPromise;

		public _003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CPushDiscardCardAction_003Eb__1_003Ed))]
		internal UniTask _003CPushDiscardCardAction_003Eb__1(List<int> selectIdList)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushDiscardCardAction_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.selectIdList = selectIdList;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushDiscardCardAction_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushReserveCardAction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass9_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_011b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0120: Unknown result type (might be due to invalid IL or missing references)
				//IL_0128: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Expected Obj, but got Unknown
				//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
				//IL_0103: Unknown result type (might be due to invalid IL or missing references)
				//IL_0105: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass9_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num != 0)
					{
						_003C_003Ec__DisplayClass9_1 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass9_1();
						CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = obj;
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器保留卡行为开始", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals4.customPromise = new UniTaskCompletionSource();
						int reserveCardNum = obj.data.ReserveCardNum;
						List<PhantomCardData> cardDataList = PhantomArenaModel.Instance.CreateCardDataList((IReadOnlyList<PhantomBattleHandCardInfo>)obj.data.PhantomBattleHandCardInfos);
						DiscardCardPanelData discardCardData = new DiscardCardPanelData
						{
							CardDataList = cardDataList,
							LimitCount = reserveCardNum,
							ConfirmFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass9_1._003C_003CPushReserveCardAction_003Eb__1_003Ed))] (List<int> selectIdList) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0039: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass9_1._003C_003CPushReserveCardAction_003Eb__1_003Ed obj2 = default;
								obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj2._003C_003E4__this = CS_0024_003C_003E8__locals4;
								obj2.selectIdList = selectIdList;
								obj2._003C_003E1__state = -1;
								obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass9_1._003C_003CPushReserveCardAction_003Eb__1_003Ed>(ref obj2);
								return obj2._003C_003Et__builder.Task;
							},
							TitleTips = "PhantomBattle_1171",
							SelectedTips = "PhantomBattle_1172"
						};
						obj._003C_003E4__this.Proxy.DiscardPanel.SetDiscardCardData(discardCardData);
						obj._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: true);
						UniTask task = CS_0024_003C_003E8__locals4.customPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushReserveCardAction_003Eb__0_003Ed>(ref val, ref this);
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
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器保留卡行为完成", default(ReadOnlySpan<(string, object)>));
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

		public PhantomBattleSelectReserveCardNotify data;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CPushReserveCardAction_003Eb__0_003Ed))]
		internal UniTask _003CPushReserveCardAction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushReserveCardAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushReserveCardAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPushReserveCardAction_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public List<int> selectIdList;

			public _003C_003Ec__DisplayClass9_1 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00da: Unknown result type (might be due to invalid IL or missing references)
				//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass9_1 obj = _003C_003E4__this;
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
							goto IL_010e;
						}
						val2 = PhantomArenaBattleController.RequestPhantomBattleSelectReserveCard(selectIdList).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CPushReserveCardAction_003Eb__1_003Ed>(ref val2, ref this);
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
					obj.CS_0024_003C_003E8__locals1._003C_003E4__this.Proxy.DiscardPanel.SetActive(visibility: false);
					UniTask val3 = obj.CS_0024_003C_003E8__locals1._003C_003E4__this.Proxy.OwnArea.HandArea.RecycleCard(selectIdList);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPushReserveCardAction_003Eb__1_003Ed>(ref val, ref this);
						return;
					}
					goto IL_010e;
					IL_010e:
					val.GetResult();
					obj.customPromise.TrySetResult();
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

		public UniTaskCompletionSource customPromise;

		public _003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CPushReserveCardAction_003Eb__1_003Ed))]
		internal UniTask _003CPushReserveCardAction_003Eb__1(List<int> selectIdList)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushReserveCardAction_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.selectIdList = selectIdList;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushReserveCardAction_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleAction_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleServerActionQueue phantomArenaBattleServerActionQueue = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_007a;
				}
				Awaiter val;
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c1;
				}
				IServerAction serverAction = default;
				if (!phantomArenaBattleServerActionQueue.IsInAction && !phantomArenaBattleServerActionQueue.IsInPause)
				{
					if (phantomArenaBattleServerActionQueue.ActionQueue.Size != 0)
					{
						phantomArenaBattleServerActionQueue.IsInAction = true;
						serverAction = phantomArenaBattleServerActionQueue.ActionQueue.Pop();
						if (serverAction != null)
						{
							goto IL_007a;
						}
						goto IL_0162;
					}
					phantomArenaBattleServerActionQueue.IsInAction = false;
					if (phantomArenaBattleServerActionQueue.HandleActionPromise != null)
					{
						phantomArenaBattleServerActionQueue.HandleActionPromise.SetResult();
						phantomArenaBattleServerActionQueue.HandleActionPromise = null;
					}
				}
				goto end_IL_000e;
				IL_007a:
				UniTask val2;
				try
				{
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>();
						List<TServerAction>.Enumerator enumerator = serverAction.ActionList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								TServerAction current = enumerator.Current;
								list.Add(current());
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleAction_003Ed__23>(ref val, ref this);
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
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)272, (ELogAuthor)10, "执行服务器行为队列异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
				goto IL_0162;
				IL_01c1:
				val.GetResult();
				goto end_IL_000e;
				IL_0162:
				phantomArenaBattleServerActionQueue.IsInAction = false;
				val2 = phantomArenaBattleServerActionQueue.HandleAction();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleAction_003Ed__23>(ref val, ref this);
					return;
				}
				goto IL_01c1;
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
	private struct _003CResumeAction_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleServerActionQueue phantomArenaBattleServerActionQueue = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器行为恢复", default(ReadOnlySpan<(string, object)>));
					phantomArenaBattleServerActionQueue.IsInPause = false;
					UniTask val = phantomArenaBattleServerActionQueue.HandleAction();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResumeAction_003Ed__20>(ref val2, ref this);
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
	private struct _003CWaitHandleFinish_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleServerActionQueue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleServerActionQueue phantomArenaBattleServerActionQueue = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (phantomArenaBattleServerActionQueue.HandleActionPromise != null)
				{
					UniTask promise = phantomArenaBattleServerActionQueue.HandleActionPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitHandleFinish_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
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

	protected Queue<IServerAction> ActionQueue = new Queue<IServerAction>(4);

	protected bool IsInAction;

	protected bool IsInPause;

	protected CustomPromise? HandleActionPromise;

	protected PhantomArenaBattleProxy Proxy;

	public PhantomArenaBattleServerActionQueue(PhantomArenaBattleProxy proxy)
	{
		Proxy = proxy;
	}

	public void PushFourTaskAction(PhantomBattleHandCardInfo data)
	{
		_003C_003Ec__DisplayClass6_0 obj = new _003C_003Ec__DisplayClass6_0();
		obj.data = data;
		obj._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送4c任务,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass6_0._003C_003CPushFourTaskAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass6_0._003C_003CPushFourTaskAction_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass6_0._003C_003CPushFourTaskAction_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.FourTask
		};
		AddActionQueue(serverAction);
	}

	public void PushChooseCardAction(PhantomBattleCardSelectEffectCtx data)
	{
		_003C_003Ec__DisplayClass7_0 obj = new _003C_003Ec__DisplayClass7_0();
		obj.data = data;
		obj._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送抽卡行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass7_0._003C_003CPushChooseCardAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass7_0._003C_003CPushChooseCardAction_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass7_0._003C_003CPushChooseCardAction_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.ChooseCard
		};
		AddActionQueue(serverAction);
	}

	public void PushDiscardCardAction(PhantomBattleDiscardCardNotify data)
	{
		_003C_003Ec__DisplayClass8_0 obj = new _003C_003Ec__DisplayClass8_0();
		obj.data = data;
		obj._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送弃牌行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass8_0._003C_003CPushDiscardCardAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass8_0._003C_003CPushDiscardCardAction_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass8_0._003C_003CPushDiscardCardAction_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.DiscardCard
		};
		AddActionQueue(serverAction);
	}

	public void PushReserveCardAction(PhantomBattleSelectReserveCardNotify data)
	{
		_003C_003Ec__DisplayClass9_0 obj = new _003C_003Ec__DisplayClass9_0();
		obj.data = data;
		obj._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送保留卡行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass9_0._003C_003CPushReserveCardAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass9_0._003C_003CPushReserveCardAction_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass9_0._003C_003CPushReserveCardAction_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.ReserveCard
		};
		AddActionQueue(serverAction);
	}

	public void PushBattleCallCardAction(PhantomBattleCallCardNotify data)
	{
		_003C_003Ec__DisplayClass10_0 obj = new _003C_003Ec__DisplayClass10_0();
		obj.data = data;
		obj._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送召唤卡行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CPushBattleCallCardAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass10_0._003C_003CPushBattleCallCardAction_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CPushBattleCallCardAction_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.BattleCallCard
		};
		AddActionQueue(serverAction);
	}

	public void PushBattleCallCardShowAction(PhantomBattleSelectedCardFromType type, List<PhantomBattleFighterInfo> resultList)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals8.type = type;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.resultList = resultList;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送召唤卡展示行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		CS_0024_003C_003E8__locals8.cardIdList = new List<int>();
		foreach (PhantomBattleFighterInfo item2 in CS_0024_003C_003E8__locals8.resultList)
		{
			CS_0024_003C_003E8__locals8.cardIdList.Add(item2.UId);
		}
		PhantomArenaBattleModel.Instance.AddWaitCallCardIdList(CS_0024_003C_003E8__locals8.cardIdList);
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass11_0._003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass11_0._003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass11_0._003C_003CPushBattleCallCardShowAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.BattleCallCardShow
		};
		AddActionQueue(serverAction);
	}

	public void PushReconstructCardAction(PhantomBattleReconstructCardNotify data)
	{
		_003C_003Ec__DisplayClass12_0 obj = new _003C_003Ec__DisplayClass12_0();
		obj.data = data;
		obj._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送重构卡牌行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CPushReconstructCardAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass12_0._003C_003CPushReconstructCardAction_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CPushReconstructCardAction_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.ReconstructCard
		};
		AddActionQueue(serverAction);
	}

	public void PushTriggerPassiveSkillInteractAction(PhantomBattleSelectTargetEffectNotify data)
	{
		_003C_003Ec__DisplayClass13_0 obj = new _003C_003Ec__DisplayClass13_0();
		obj.data = data;
		obj._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送被动技能选择行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass13_0._003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass13_0._003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass13_0._003C_003CPushTriggerPassiveSkillInteractAction_003Eb__0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.TriggerPassiveSkillInteract
		};
		AddActionQueue(serverAction);
	}

	public void PushSkillEffectAction()
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送技能效果行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003CPushSkillEffectAction_003Eb__14_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushSkillEffectAction_003Eb__14_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushSkillEffectAction_003Eb__14_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.SkillEffect
		};
		AddActionQueue(serverAction);
	}

	public void PushFieldSkillEffectAction()
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "推送领域技能效果行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003CPushFieldSkillEffectAction_003Eb__15_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPushFieldSkillEffectAction_003Eb__15_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPushFieldSkillEffectAction_003Eb__15_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.FieldSkillEffect
		};
		AddActionQueue(serverAction);
	}

	public void PushCardDurableEmptyAction(PhantomBattleCardDurableEmptyNotify data)
	{
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals4.data = data;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送卡牌耐久空通知,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		PhantomArenaBattleModel.Instance.AddWaitReconstructCardIdList(new List<int> { CS_0024_003C_003E8__locals4.data.CardUid });
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass16_0._003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass16_0._003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass16_0._003C_003CPushCardDurableEmptyAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.CardDurableEmpty
		};
		AddActionQueue(serverAction);
	}

	public void PushCountSkillEffectAction(int cardId, int curEffectCount)
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.cardId = cardId;
		CS_0024_003C_003E8__locals7.curEffectCount = curEffectCount;
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服推送卡牌计数表现,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass17_0._003C_003CPushCountSkillEffectAction_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass17_0._003C_003CPushCountSkillEffectAction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals7;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass17_0._003C_003CPushCountSkillEffectAction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		if (ActionQueue.Size > 0)
		{
			IServerAction serverAction = ActionQueue.Get(ActionQueue.Size - 1);
			if (serverAction != null && serverAction.Type == EServerActionType.CountSkillEffect)
			{
				CountEffectServerActionList countEffectServerActionList = (CountEffectServerActionList)serverAction;
				if (countEffectServerActionList != null)
				{
					foreach (int cardId2 in countEffectServerActionList.CardIdList)
					{
						if (CS_0024_003C_003E8__locals7.cardId == cardId2)
						{
							CountEffectServerActionList serverAction2 = new CountEffectServerActionList
							{
								ActionList = new List<TServerAction> { item },
								Type = EServerActionType.CountSkillEffect,
								CardIdList = new List<int> { CS_0024_003C_003E8__locals7.cardId }
							};
							AddActionQueue(serverAction2);
							return;
						}
					}
					countEffectServerActionList.ActionList.Add(item);
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器卡牌计数表现插入到最尾部已存在的行为列表中", default(ReadOnlySpan<(string, object)>));
					return;
				}
			}
		}
		CountEffectServerActionList serverAction3 = new CountEffectServerActionList
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.CountSkillEffect,
			CardIdList = new List<int> { CS_0024_003C_003E8__locals7.cardId }
		};
		AddActionQueue(serverAction3);
	}

	public void PushBattleResultAction(PhantomBattleBoardSettleNotify data)
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "服务器推送战斗结果行为,推送到行为队列中", default(ReadOnlySpan<(string, object)>));
		TServerAction item = () =>
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器战斗结果行为开始", default(ReadOnlySpan<(string, object)>));
			PhantomArenaBattleController.Instance.TriggerPhantomBattleResultShow(data);
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器战斗结果行为完成", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		};
		ServerAction serverAction = new ServerAction
		{
			ActionList = new List<TServerAction> { item },
			Type = EServerActionType.BattleResult
		};
		AddActionQueue(serverAction);
	}

	public void PauseAction()
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行服务器行为暂停", default(ReadOnlySpan<(string, object)>));
		IsInPause = true;
	}

	[AsyncStateMachine(typeof(_003CResumeAction_003Ed__20))]
	public UniTask ResumeAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResumeAction_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResumeAction_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool InAction()
	{
		return IsInAction;
	}

	[AsyncStateMachine(typeof(_003CWaitHandleFinish_003Ed__22))]
	public UniTask WaitHandleFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitHandleFinish_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitHandleFinish_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleAction_003Ed__23))]
	protected UniTask HandleAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleAction_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleAction_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void AddActionQueue(IServerAction serverAction)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (HandleActionPromise == null)
		{
			HandleActionPromise = new CustomPromise();
		}
		ActionQueue.Push(serverAction);
		UniTaskExtensions.Forget(HandleAction());
	}

	protected void TryFinishGuide(int cardId, int? skillId = null)
	{
		PhantomArenaGuideCardSkillData phantomArenaGuideCardSkillData = new PhantomArenaGuideCardSkillData
		{
			CardId = cardId
		};
		Proxy.GuideManager.TryFinishGuideByType((EBvbPlayerOperationType)7, phantomArenaGuideCardSkillData);
		Proxy.GuideManager.TryFinishGuideByType((EBvbPlayerOperationType)8, phantomArenaGuideCardSkillData);
	}
}
