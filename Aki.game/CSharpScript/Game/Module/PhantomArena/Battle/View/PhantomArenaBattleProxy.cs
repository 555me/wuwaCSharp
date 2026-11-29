using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.PhantomArena.Battle.Area;
using CSharpScript.Game.Module.PhantomArena.Battle.Canvas;
using CSharpScript.Game.Module.PhantomArena.Battle.Dialog;
using CSharpScript.Game.Module.PhantomArena.Battle.Gamepad;
using CSharpScript.Game.Module.PhantomArena.Battle.Guide;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.Opponent;
using CSharpScript.Game.Module.PhantomArena.Battle.Process;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using CSharpScript.Game.Module.PhantomArena.Battle.View.BuffEffect;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Choose;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Discard;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Field;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class PhantomArenaBattleProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndTimeDiscardCardTween_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaBattleProxy.OwnArea.HandArea.EndTimeDiscardCard(phantomArenaBattleProxy.View.GetOwnCardLibraryItem()),
						phantomArenaBattleProxy.OpponentArea.HandArea.EndTimeDiscardCard(phantomArenaBattleProxy.View.GetOpponentCardLibraryItem())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndTimeDiscardCardTween_003Ed__94>(ref val2, ref this);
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
	private struct _003COnHandleFiledClick_003Ed__107 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		public PhantomArenaFieldData fieldData;

		public PhantomArenaFieldItem fieldItem;

		private ISkillTriggerInfo _003CskillTriggerInfo_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<EPhantomArenaSkillInteractExecuteResult> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					phantomArenaBattleProxy.RegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteFiledSkill);
				}
				try
				{
					Awaiter<bool> val3;
					Awaiter val2;
					Awaiter<EPhantomArenaSkillInteractExecuteResult> val;
					switch (num)
					{
					default:
						val3 = PhantomArenaBattleController.RequestPhantomBattleCardTargetInfo(fieldData.CardData.CardId, fieldData.ClickActiveSkillId, isFight: true, isClickInteract: true).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleFiledClick_003Ed__107>(ref val3, ref this);
							return;
						}
						goto IL_00a3;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a3;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018b;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0192:
						val = PhantomArenaSkillInteractFactory.GetSkillInteract((int)_003CskillTriggerInfo_003E5__2.InteractType).Execute(phantomArenaBattleProxy, fieldItem).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPhantomArenaSkillInteractExecuteResult>, _003COnHandleFiledClick_003Ed__107>(ref val, ref this);
							return;
						}
						break;
						IL_00a3:
						if (!val3.GetResult())
						{
							phantomArenaBattleProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteFiledSkill);
						}
						else
						{
							_003CskillTriggerInfo_003E5__2 = PhantomArenaBattleModel.Instance.BuffEffectData.CardSkillTriggerInfo;
							if (_003CskillTriggerInfo_003E5__2 != null)
							{
								Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行领域技能", new ReadOnlySpan<(string, object)>(("领域", (object)fieldData.CardConfigId)));
								if (phantomArenaBattleProxy.OwnArea.FiledArea != null)
								{
									UniTask val4 = phantomArenaBattleProxy.OwnArea.FiledArea.TriggerSkill();
									val2 = val4.GetAwaiter();
									if (!val2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = val2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandleFiledClick_003Ed__107>(ref val2, ref this);
										return;
									}
									goto IL_018b;
								}
								goto IL_0192;
							}
							phantomArenaBattleProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteFiledSkill);
						}
						goto end_IL_001a;
						IL_018b:
						val2.GetResult();
						goto IL_0192;
					}
					if (val.GetResult() != EPhantomArenaSkillInteractExecuteResult.Fail)
					{
						phantomArenaBattleProxy.GuideManager.FinishCurrentGuide();
					}
					else
					{
						phantomArenaBattleProxy.OwnArea.FiledArea?.ResetSkillTrigger();
					}
					phantomArenaBattleProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteFiledSkill);
					_003CskillTriggerInfo_003E5__2 = null;
					end_IL_001a:;
				}
				catch
				{
					phantomArenaBattleProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteFiledSkill);
					Log.Instance.Error((ELogModule)272, (ELogAuthor)10, "使用领域失败", new ReadOnlySpan<(string, object)>(("领域", (object)fieldData.CardConfigId)));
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
	private struct _003CPlayShowFieldEffect_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaBattleProxy.View.PlayShowFieldEffect();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShowFieldEffect_003Ed__33>(ref val2, ref this);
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
	private struct _003CRoundOver_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					phantomArenaBattleProxy.RegisterCantDragReason(EPhantomArenaCantDragReason.EndTime);
					phantomArenaBattleProxy.View.SetTimeEndBtnInteractive(bInteractive: false);
					phantomArenaBattleProxy.RoundOverCheck.Clear();
					phantomArenaBattleProxy.ServerActionQueue.PauseAction();
					val2 = PhantomArenaBattleController.RequestPhantomBattleRoundOver().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRoundOver_003Ed__57>(ref val2, ref this);
						return;
					}
					goto IL_00a3;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0172;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_010b:
					val.GetResult();
					val3 = phantomArenaBattleProxy.ServerActionQueue.WaitHandleFinish();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRoundOver_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_0172;
					IL_00a3:
					val2.GetResult();
					val3 = phantomArenaBattleProxy.ServerActionQueue.ResumeAction();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRoundOver_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_010b;
					IL_0172:
					val.GetResult();
					phantomArenaBattleProxy.OwnArea.HideCardList();
					val3 = phantomArenaBattleProxy.EndTimeDiscardCardTween();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRoundOver_003Ed__57>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				phantomArenaBattleProxy.ProcessManager.SetState(EPlayingCardProcessState.JumpLoading);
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
	private struct _003CShowBothDrawCard_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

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
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaBattleProxy.StartTimeDrawCardTween();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowBothDrawCard_003Ed__50>(ref val2, ref this);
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
				phantomArenaBattleProxy.ProcessManager.SetState(EPlayingCardProcessState.OpponentTimeStart);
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
	private struct _003CShowNpcFieldSealEffect_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleProxy.View.LockNpcField();
					UniTask val = phantomArenaBattleProxy.OpponentArea.LockFiledArea();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNpcFieldSealEffect_003Ed__101>(ref val2, ref this);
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
	private struct _003CShowNpcFieldUnlockEffect_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleProxy.View.UnlockNpcField();
					UniTask val = phantomArenaBattleProxy.OpponentArea.UnlockFiledArea();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNpcFieldUnlockEffect_003Ed__102>(ref val2, ref this);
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
	private struct _003CShowOwnFieldSealEffect_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaBattleProxy.OwnArea.ShowFiledArea();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowOwnFieldSealEffect_003Ed__103>(ref val2, ref this);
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
	private struct _003CShowOwnFieldUnlockEffect_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaBattleProxy.OwnArea.UnlockFiledArea();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowOwnFieldUnlockEffect_003Ed__104>(ref val2, ref this);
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
	private struct _003CStartAiOperation_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaBattleProxy.OpponentArea.StartAiOperation();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAiOperation_003Ed__52>(ref val2, ref this);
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
				if (PhantomArenaBattleModel.Instance.GetPhantomBattleSettleNotify() != null)
				{
					phantomArenaBattleProxy.ProcessManager.SetState(EPlayingCardProcessState.GameOverByOpponent);
				}
				else
				{
					phantomArenaBattleProxy.ProcessManager.SetState(EPlayingCardProcessState.OwnTimeStart);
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
	private struct _003CStartTimeDrawCardTween_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleProxy phantomArenaBattleProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaBattleProxy.OpponentArea.HandArea.StartTimeDrawCard(phantomArenaBattleProxy.View.GetOpponentCardLibraryItem()),
						phantomArenaBattleProxy.OwnArea.HandArea.StartTimeDrawCard(phantomArenaBattleProxy.View.GetOwnCardLibraryItem())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartTimeDrawCardTween_003Ed__93>(ref val2, ref this);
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

	private PhantomArenaBattleView View;

	private int SelectedCardId = -1;

	private EPhantomArenaCardClickFromType SelectedFrom;

	public PopupCaptionItem CaptionItem;

	public PhantomArenaOwnArea OwnArea;

	public OpponentArea OpponentArea;

	public PhantomArenaCardRecycle CardRecycle;

	public PhantomArenaDiscardCardPanel DiscardPanel;

	public PhantomArenaChooseCardPanel ChooseCardPanel;

	public PhantomArenaSkillTriggerMask SkillTriggerMask;

	public PhantomArenaCanvasManager CanvasManager = new PhantomArenaCanvasManager();

	public PhantomArenaProcessManager ProcessManager;

	public PhantomArenaBuffEffectManager BuffEffectManager;

	public PhantomArenaBattleGuideManager GuideManager;

	public PhantomArenaBattleDialog DialogManager = new PhantomArenaBattleDialog();

	public PhantomArenaRoundOverCheck RoundOverCheck;

	public PhantomArenaBattleViewGamepadLogic GamepadLogic;

	public PhantomArenaBattleServerActionQueue ServerActionQueue;

	public PhantomArenaBanButtonFunctionModule BanButtonClickModule = new PhantomArenaBanButtonFunctionModule();

	protected HashSet<EPhantomArenaCantDragReason> InCantDragStateSet = new HashSet<EPhantomArenaCantDragReason>();

	public PhantomArenaBattleTips TipsItem;

	public PhantomArenaBattleDetailsTips DetailsTipsItem;

	public PhantomArenaBattleSkillTips SkillTipsItem;

	public EPhantomArenaBattlePanelInteractType InPanelInteractType;

	private bool IsMainInVisibleInternal;

	public bool IsInPanelInteract => InPanelInteractType != EPhantomArenaBattlePanelInteractType.MainView;

	public bool IsMainInVisible => IsMainInVisibleInternal;

	public PhantomArenaBattleProxy()
	{
		ProcessManager = new PhantomArenaProcessManager(this);
		BuffEffectManager = new PhantomArenaBuffEffectManager(this);
		GuideManager = new PhantomArenaBattleGuideManager(this);
		RoundOverCheck = new PhantomArenaRoundOverCheck(this);
		GamepadLogic = new PhantomArenaBattleViewGamepadLogic(this);
		ServerActionQueue = new PhantomArenaBattleServerActionQueue(this);
	}

	public void RegisterView(PhantomArenaBattleView view)
	{
		View = view;
	}

	public void RefreshByWorldDone()
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "世界加载完成,刷新界面", default(ReadOnlySpan<(string, object)>));
		PhantomArenaBattleController.RequestPhantomBattleStart();
		Show(isFromWorldDone: true);
	}

	public void Show(bool isFromWorldDone)
	{
		View.SetTimeEndBtnInteractive(bInteractive: false);
		View.RefreshOwnCardLibraryNum();
		View.RefreshOpponentCardLibraryNum();
		View.RefreshRoundNum();
		View.RefreshLimitText();
		OwnArea.RefreshAll(isFromWorldDone);
		OpponentArea.RefreshAll(isFromWorldDone);
		CardRecycle.RefreshCostNum();
	}

	public void Destroy()
	{
		ProcessManager.Clear();
		CanvasManager.ClearAreaCanvas();
		OpponentArea.Clear();
		DialogManager.Clear();
		PhantomArenaBattleModel.Instance.ClearWaitBattleData();
	}

	public UUIItem GetDragRootItem()
	{
		return View.GetDragRootItem();
	}

	public UUIItem GetOpponentCardLibraryItem()
	{
		return View.GetOpponentCardLibraryItem();
	}

	public UUIItem GetSkillTriggerAttachItem()
	{
		return View.GetSkillTriggerAttachItem();
	}

	[AsyncStateMachine(typeof(_003CPlayShowFieldEffect_003Ed__33))]
	public UniTask PlayShowFieldEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayShowFieldEffect_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayShowFieldEffect_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowLine()
	{
	}

	public void HideLine()
	{
	}

	public void SetCaptionItemActive(bool bActive)
	{
		View.SetCaptionItemActive(bActive);
	}

	public void ShowAddBuffEffect(EBuffShowType buffShowType, List<int> fightIdList)
	{
		OwnArea.FunctionalArea.ShowAddBuffEffect(buffShowType, fightIdList);
		OpponentArea.FunctionalArea.ShowAddBuffEffect(buffShowType, fightIdList);
	}

	public void RegisterCantDragReason(EPhantomArenaCantDragReason reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("状态", reason);
		buffer[1] = ("状态集合", InCantDragStateSet);
		instance.Info((ELogModule)272, (ELogAuthor)10, "添加不可拖动状态", (ReadOnlySpan<(string, object)>)buffer);
		InCantDragStateSet.Add(reason);
	}

	public void UnRegisterCantDragReason(EPhantomArenaCantDragReason reason)
	{
		InCantDragStateSet.Remove(reason);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("状态", reason);
		buffer[1] = ("状态集合", InCantDragStateSet);
		instance.Info((ELogModule)272, (ELogAuthor)10, "删除不可拖动状态", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool InCantDragState()
	{
		return InCantDragStateSet.Count > 0;
	}

	public void SetSelectedCardId(int cardId, EPhantomArenaCardClickFromType fromType)
	{
		if (SelectedCardId != cardId || SelectedFrom != fromType)
		{
			if (SelectedCardId != -1)
			{
				SetSelectedCardState(value: false);
			}
			SelectedCardId = cardId;
			SelectedFrom = fromType;
			SetSelectedCardState(value: true);
		}
	}

	public void CancelSelectedCard()
	{
		if (SelectedCardId != -1)
		{
			SetSelectedCardState(value: false);
		}
		SelectedCardId = -1;
		SelectedFrom = EPhantomArenaCardClickFromType.None;
	}

	private void SetSelectedCardState(bool value)
	{
		if (SelectedFrom == EPhantomArenaCardClickFromType.OwnHand)
		{
			OwnArea.HandArea.GetCardProxy(SelectedCardId)?.SetCardSelectedState(value);
		}
		else if (SelectedFrom == EPhantomArenaCardClickFromType.OwnFunctional)
		{
			OwnArea.FunctionalArea.GetCardProxyByCardId(SelectedCardId)?.SetCardSelectedState(value);
		}
		else if (SelectedFrom == EPhantomArenaCardClickFromType.OpponentFunctional)
		{
			OpponentArea.FunctionalArea.GetCardProxyByCardId(SelectedCardId)?.SetCardSelectedState(value);
		}
	}

	public void PlayRoundOverEffect()
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "播放回合结束扫光效果", default(ReadOnlySpan<(string, object)>));
		View.SetRoundEffectActive(bActive: true);
	}

	public void HideRoundOverEffect()
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "隐藏回合结束扫光效果", default(ReadOnlySpan<(string, object)>));
		View.SetRoundEffectActive(bActive: false);
	}

	public bool CheckRepeatCondition()
	{
		PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
		if (ownData.GetBattleStatusValue((PhantomBattleRoleStatus)2) == 0 && !ownData.HasFourCostInHand())
		{
			return false;
		}
		if (ownData.GetHandCardIdList().Count == 0)
		{
			return false;
		}
		return true;
	}

	public UUIItem GetOwnCardLibraryItem()
	{
		return View.GetOwnCardLibraryItem();
	}

	public void ShowTimeStart()
	{
		UnRegisterCantDragReason(EPhantomArenaCantDragReason.EndTime);
		ServerActionQueue.PauseAction();
		RegisterCantDragReason(EPhantomArenaCantDragReason.NotInOwnTime);
		int round = PhantomArenaBattleModel.Instance.Round;
		int replaceNum = PhantomArenaBattleModel.Instance.ReplaceCardData.ReplaceNum;
		if (round == 1 && replaceNum != 0)
		{
			ProcessManager.SetState(EPlayingCardProcessState.OwnChangeCard);
		}
		else
		{
			ProcessManager.SetState(EPlayingCardProcessState.BothDrawCard);
		}
	}

	public void ShowOwnChangeCard()
	{
		PhantomArenaBattleController.OpenPhantomArenaChangeCardView();
	}

	[AsyncStateMachine(typeof(_003CShowBothDrawCard_003Ed__50))]
	public UniTask ShowBothDrawCard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowBothDrawCard_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowBothDrawCard_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowOpponentStartPanel()
	{
		PhantomArenaBattleController.OpenPhantomArenaStartView(new PhantomArenaStartViewData
		{
			ContentTextId = "PhantomBattle_1044",
			IsOwn = false,
			Callback = () =>
			{
				ProcessManager.SetState(EPlayingCardProcessState.OpponentPlaying);
			}
		});
	}

	[AsyncStateMachine(typeof(_003CStartAiOperation_003Ed__52))]
	public UniTask StartAiOperation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAiOperation_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAiOperation_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowGameOver()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaBattleController.TriggerPhantomBattleBoardSettle();
		UniTaskExtensions.Forget(ServerActionQueue.ResumeAction());
	}

	public void ShowOwnStartPanel()
	{
		PhantomArenaBattleController.OpenPhantomArenaStartView(new PhantomArenaStartViewData
		{
			ContentTextId = "PhantomBattle_1045",
			IsOwn = true,
			Callback = () =>
			{
				ProcessManager.SetState(EPlayingCardProcessState.ShowOwnCoreCard);
			}
		});
	}

	public void ShowOwnCoreCard()
	{
		int round = PhantomArenaBattleModel.Instance.Round;
		PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
		if (round == 1 && ownData.TaskData != null)
		{
			PhantomArenaBattleController.OpenPhantomArenaCoreCardView(() =>
			{
				OwnArea.RolePanel.ActiveIsFourCostShowInFirstTime();
				ProcessManager.SetState(EPlayingCardProcessState.OwnPlaying);
			});
		}
		else if (ownData.CanShowFourCostView)
		{
			PhantomArenaBattleController.OpenPhantomArenaCoreCardView(() =>
			{
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				ownData.CanShowFourCostView = false;
				UniTaskExtensions.Forget(OwnArea.HandArea.AddCard(new List<int> { ownData.CoreCardId }));
				ProcessManager.SetState(EPlayingCardProcessState.OwnPlaying);
			});
		}
		else
		{
			ProcessManager.SetState(EPlayingCardProcessState.OwnPlaying);
		}
	}

	public void ShowOwnPlaying()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ServerActionQueue.ResumeAction());
		RoundOverCheck.StartCheck();
		View.SetTimeEndBtnInteractive(bInteractive: true);
		UnRegisterCantDragReason(EPhantomArenaCantDragReason.NotInOwnTime);
	}

	[AsyncStateMachine(typeof(_003CRoundOver_003Ed__57))]
	public UniTask RoundOver()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoundOver_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoundOver_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void JumpLoading()
	{
		PhantomArenaBattleController.OpenPhantomArenaBattleLoading();
	}

	public void HideLayoutClick()
	{
		SetTipsActive(EPhantomArenaBattleShowTipsType.None);
		OwnArea.HideCardList();
	}

	public void CloseClick()
	{
		if (!InCantDragStateSet.Contains(EPhantomArenaCantDragReason.EndTime))
		{
			InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton(() =>
			{
				GuideManager.TryExitCurrentGuide();
				PhantomArenaBattleModel.Instance.OnClickExitButtonConfirm();
			});
		}
	}

	public void HelpClick()
	{
		if (!InCantDragStateSet.Contains(EPhantomArenaCantDragReason.EndTime))
		{
			if (PhantomArenaBattleModel.Instance.IsOldBvb)
			{
				TutorialController.Instance.OpenExclusiveTutorial(EExclusiveTutorialType.PhantomArena);
			}
			else
			{
				TutorialController.Instance.OpenExclusiveTutorial(EExclusiveTutorialType.PhantomArenaNew);
			}
		}
	}

	public void TimeEndClick()
	{
		if (InCantDragState() || !GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)6))
		{
			return;
		}
		if (ServerActionQueue.InAction())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1189");
			return;
		}
		Action action = () =>
		{
			GuideManager.FinishCurrentGuide();
			ProcessManager.SetState(EPlayingCardProcessState.TimeEnd);
		};
		if (!RoundOverCheck.HasAnyOperation && PhantomArenaBattleModel.Instance.IsNeedShowTimeEndConfirm)
		{
			PhantomArenaBattleController.Instance.ShowTimeEndConfirm(action);
		}
		else
		{
			action();
		}
	}

	public void OnOwnBattleStatusChange(IReadOnlyList<PhantomBattleRoleStatus> statusList)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		foreach (PhantomBattleRoleStatus status in statusList)
		{
			if ((int)status == 0 || (int)status == 1)
			{
				OwnArea.RolePanel.RefreshLifeNumWithEffect();
			}
			else if ((int)status == 2)
			{
				RoundOverCheck.RepeatCheck();
				CardRecycle.RefreshCostNum();
				OwnArea.HandArea.RefreshHandCardSequence();
				OwnArea.RolePanel.RefreshSkillEffect();
			}
		}
	}

	public void OnOpponentBattleStatusChange(IReadOnlyList<PhantomBattleRoleStatus> statusList)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		foreach (PhantomBattleRoleStatus status in statusList)
		{
			if ((int)status == 0 || (int)status == 1)
			{
				OpponentArea.RefreshLifeNumWithEffect();
			}
		}
	}

	public void OnOwnCardLibraryChange()
	{
		View.RefreshOwnCardLibraryNum();
	}

	public void OnOpponentHandCardChange()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int handCardNum = PhantomArenaBattleModel.Instance.OpponentData.HandCardNum;
		UniTaskExtensions.Forget(OpponentArea.HandArea.RefreshHandCardNum(handCardNum));
	}

	public void OnOpponentCardLibraryChange()
	{
		View.RefreshOpponentCardLibraryNum();
	}

	public void OnOwnHandCardAdd(IReadOnlyList<int> addCardList)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "刷新手牌", default(ReadOnlySpan<(string, object)>));
		UniTaskExtensions.Forget(OwnArea.HandArea.AddCard(new List<int>(addCardList)));
	}

	public void OnTriggerSkillEffect()
	{
		ServerActionQueue.PushSkillEffectAction();
	}

	public void OnNotifyCardTaskData(bool isOwn)
	{
		if (isOwn)
		{
			OwnArea.RolePanel.RefreshTask();
		}
		else
		{
			OpponentArea.RolePanel.RefreshTask();
		}
	}

	public void OnOwnHandCardRemove(IReadOnlyList<int> discardIdList)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OwnArea.HandArea.DiscardCard(View.GetOwnCardLibraryItem(), new List<int>(discardIdList)));
	}

	public void OnCardAttrRefresh(int cardId)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (TipsItem.IsInActive && TipsItem.GetCardId() == cardId)
		{
			TipsItem.RefreshContent();
		}
		OpponentArea.FunctionalArea.RefreshBattleCard(cardId);
		OwnArea.FunctionalArea.RefreshBattleCard(cardId);
		if (cardId == PhantomArenaBattleModel.Instance.OwnData.FieldData?.CardData?.CardId)
		{
			UniTaskExtensions.Forget(OwnArea.RefreshFiledArea());
		}
		else if (cardId == PhantomArenaBattleModel.Instance.OpponentData.FieldData?.CardData?.CardId)
		{
			UniTaskExtensions.Forget(OpponentArea.RefreshFiledArea());
		}
	}

	public void OnCardFactorsRefresh(int cardId)
	{
		if (TipsItem.IsInActive && TipsItem.GetCardId() == cardId)
		{
			TipsItem.RefreshContent();
		}
		OpponentArea.FunctionalArea.RefreshBattleCard(cardId);
		OwnArea.FunctionalArea.RefreshBattleCard(cardId);
	}

	public void OnNotifyBattleCardChange(bool isOwn, int indexA, int indexB)
	{
		if (isOwn)
		{
			OwnArea.FunctionalArea.RefreshBattleCard(indexA);
			OwnArea.FunctionalArea.RefreshBattleCard(indexB);
		}
		else
		{
			OpponentArea.FunctionalArea.RefreshBattleCard(indexA);
			OpponentArea.FunctionalArea.RefreshBattleCard(indexB);
		}
	}

	public void OnOwnBattleAttrChange(IReadOnlyList<PhantomBattleCardAttr> attrList)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		bool flag = false;
		for (int i = 0; i < attrList.Count; i++)
		{
			if ((int)attrList[i] == 5)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			OwnArea.RolePanel.RefreshShieldNum();
		}
	}

	public void OnOpponentBattleAttrChange(IReadOnlyList<PhantomBattleCardAttr> attrList)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		bool flag = false;
		for (int i = 0; i < attrList.Count; i++)
		{
			if ((int)attrList[i] == 5)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			OpponentArea.RolePanel.RefreshShieldNum();
		}
	}

	public void OnRefreshRound()
	{
		View.RefreshRoundNum();
	}

	public void OnRefreshBattleCardNum()
	{
		View.RefreshLimitText();
	}

	public void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)last == 2)
		{
			GamepadLogic.ResetGamepadOperation();
		}
		bool isGamepad = (int)now == 2;
		OpponentArea.SwitchFieldState(isGamepad);
		OpponentArea.RolePanel.RefreshSkillState();
		OwnArea.SwitchFieldState(isGamepad);
	}

	public void OnRefreshHandCardState()
	{
		OwnArea.HandArea.RefreshHandCardSequence();
	}

	public void OnPhantomBattleBoardSettleNotify()
	{
		if (!ProcessManager.IsNotInOwnPlaying)
		{
			PhantomArenaBattleController.TriggerPhantomBattleBoardSettle();
		}
	}

	public void OnOpponentSealFieldChange(int remainRound)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpponentArea.RefreshFiledArea());
	}

	public void OnOwnSealRecycleChange(int remainRound)
	{
	}

	private void SetTipsActive(EPhantomArenaBattleShowTipsType showTipsType)
	{
		TipsItem.SetTipsActive(showTipsType == EPhantomArenaBattleShowTipsType.CardTips);
		DetailsTipsItem.SetTipsActive(showTipsType);
		SkillTipsItem.SetTipsActive(showTipsType == EPhantomArenaBattleShowTipsType.SkillTips);
	}

	public void HideCardTips()
	{
		SetTipsActive(EPhantomArenaBattleShowTipsType.None);
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardDetailShowHideChange, p1: false);
	}

	public void ShowCardTips(PhantomCardData cardData, bool isCardItemShow)
	{
		TipsItem.RefreshTips(cardData, isCardItemShow);
		SetTipsActive(EPhantomArenaBattleShowTipsType.CardTips);
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardDetailShowHideChange, p1: true);
	}

	public bool SwitchCardTips(PhantomCardData cardData)
	{
		if (TipsItem.IsInActive)
		{
			HideCardTips();
			return false;
		}
		ShowCardTips(cardData, isCardItemShow: true);
		return true;
	}

	public void SwitchFourCostTips(bool isOwn, UUIItem triggerItem)
	{
		EPhantomArenaBattleDetailsTipsShowType ePhantomArenaBattleDetailsTipsShowType = (isOwn ? EPhantomArenaBattleDetailsTipsShowType.OwnFourCost : EPhantomArenaBattleDetailsTipsShowType.OpponentFourCost);
		if (DetailsTipsItem.IsInActive && ePhantomArenaBattleDetailsTipsShowType == DetailsTipsItem.ShowType)
		{
			SetTipsActive(EPhantomArenaBattleShowTipsType.None);
			return;
		}
		EPhantomArenaBattleDetailsPositionType positionType = (isOwn ? EPhantomArenaBattleDetailsPositionType.RightBottom : EPhantomArenaBattleDetailsPositionType.LeftTop);
		PhantomArenaBattleDetailsTipsData tipsPositionByTriggerItem = new PhantomArenaBattleDetailsTipsData
		{
			TriggerItem = triggerItem,
			PositionType = positionType,
			ShowType = ePhantomArenaBattleDetailsTipsShowType
		};
		PhantomArenaCardTaskData taskData = (isOwn ? PhantomArenaBattleModel.Instance.OwnData.TaskData : PhantomArenaBattleModel.Instance.OpponentData.TaskData);
		DetailsTipsItem.RefreshByTaskData(taskData);
		DetailsTipsItem.SetTipsPositionByTriggerItem(tipsPositionByTriggerItem);
		SetTipsActive(EPhantomArenaBattleShowTipsType.DetailsTips);
	}

	public void ShowSkillTips(IPhantomArenaSkillData data, UUIItem attachItem)
	{
		SkillTipsItem.Refresh(data);
		SkillTipsItem.SetTipsPosition(attachItem, data.IsOwn);
		SetTipsActive(EPhantomArenaBattleShowTipsType.SkillTips);
	}

	public void HideSkillTips()
	{
		SetTipsActive(EPhantomArenaBattleShowTipsType.None);
	}

	public void ShowFiledTips(PhantomArenaFieldData fieldData, UUIItem triggerItem, bool isGamepad)
	{
		EPhantomArenaBattleDetailsTipsShowType ePhantomArenaBattleDetailsTipsShowType = (fieldData.IsOwn ? EPhantomArenaBattleDetailsTipsShowType.OwnField : EPhantomArenaBattleDetailsTipsShowType.OpponentField);
		if (DetailsTipsItem.IsInActive && ePhantomArenaBattleDetailsTipsShowType == DetailsTipsItem.ShowType)
		{
			SetTipsActive(EPhantomArenaBattleShowTipsType.None);
			return;
		}
		EPhantomArenaBattleDetailsPositionType positionType = ((!isGamepad) ? ((!fieldData.IsOwn) ? EPhantomArenaBattleDetailsPositionType.RightTop : EPhantomArenaBattleDetailsPositionType.LeftBottom) : (fieldData.IsOwn ? EPhantomArenaBattleDetailsPositionType.RightBottom : EPhantomArenaBattleDetailsPositionType.LeftTop));
		PhantomArenaBattleDetailsTipsData tipsPositionByTriggerItem = new PhantomArenaBattleDetailsTipsData
		{
			TriggerItem = triggerItem,
			PositionType = positionType,
			ShowType = ePhantomArenaBattleDetailsTipsShowType
		};
		DetailsTipsItem.RefreshByCardData(fieldData.CardData);
		DetailsTipsItem.SetTipsPositionByTriggerItem(tipsPositionByTriggerItem);
		SetTipsActive(EPhantomArenaBattleShowTipsType.FieldDetailsTips);
	}

	public void HideFiledTips()
	{
		SetTipsActive(EPhantomArenaBattleShowTipsType.None);
	}

	[AsyncStateMachine(typeof(_003CStartTimeDrawCardTween_003Ed__93))]
	public UniTask StartTimeDrawCardTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartTimeDrawCardTween_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartTimeDrawCardTween_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndTimeDiscardCardTween_003Ed__94))]
	public UniTask EndTimeDiscardCardTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEndTimeDiscardCardTween_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndTimeDiscardCardTween_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetInPanelInteractType(EPhantomArenaBattlePanelInteractType type)
	{
		InPanelInteractType = type;
		View.RefreshUiBlurBehaviour();
	}

	public void SetIsMainInVisible(bool value)
	{
		IsMainInVisibleInternal = value;
		View.RefreshUiBlurBehaviour();
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirtyByGroupItem(View.GetRootItem());
	}

	[AsyncStateMachine(typeof(_003CShowNpcFieldSealEffect_003Ed__101))]
	public UniTask ShowNpcFieldSealEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNpcFieldSealEffect_003Ed__101 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNpcFieldSealEffect_003Ed__101>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowNpcFieldUnlockEffect_003Ed__102))]
	public UniTask ShowNpcFieldUnlockEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNpcFieldUnlockEffect_003Ed__102 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNpcFieldUnlockEffect_003Ed__102>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowOwnFieldSealEffect_003Ed__103))]
	public UniTask ShowOwnFieldSealEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowOwnFieldSealEffect_003Ed__103 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowOwnFieldSealEffect_003Ed__103>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowOwnFieldUnlockEffect_003Ed__104))]
	public UniTask ShowOwnFieldUnlockEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowOwnFieldUnlockEffect_003Ed__104 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowOwnFieldUnlockEffect_003Ed__104>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FieldInteractClick(PhantomArenaFieldData fieldData, PhantomArenaFieldItem fieldItem)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData cardData = fieldData.CardData;
		if ((cardData == null || !cardData.IsNpcCard) && !InCantDragState() && GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)8))
		{
			if (fieldData.IsInSeal)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1133");
			}
			else if (!fieldData.HasClickActiveSkill)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1132");
			}
			else if (fieldData.IsCanInteractive)
			{
				Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "使用领域", new ReadOnlySpan<(string, object)>(("领域", (object)fieldData.CardConfigId)));
				UniTaskExtensions.Forget(OnHandleFiledClick(fieldData, fieldItem));
			}
		}
	}

	public void FieldFinishSkillInteract(PhantomArenaFieldData fieldData)
	{
		PhantomArenaGuideCardSkillData phantomArenaGuideCardSkillData = new PhantomArenaGuideCardSkillData
		{
			CardId = fieldData.CardData.CardId
		};
		GuideManager.TryFinishGuideByType((EBvbPlayerOperationType)8, EPhantomArenaSkillInteractExecuteResult.Success, phantomArenaGuideCardSkillData);
	}

	[AsyncStateMachine(typeof(_003COnHandleFiledClick_003Ed__107))]
	protected UniTask OnHandleFiledClick(PhantomArenaFieldData fieldData, PhantomArenaFieldItem fieldItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleFiledClick_003Ed__107 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fieldData = fieldData;
		obj.fieldItem = fieldItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleFiledClick_003Ed__107>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FieldPointerEnter(PhantomArenaFieldData fieldData, UUIItem attachItem, bool isGamepad)
	{
		ShowFiledTips(fieldData, attachItem, isGamepad);
	}

	public void FieldPointerExit()
	{
		HideFiledTips();
	}
}
