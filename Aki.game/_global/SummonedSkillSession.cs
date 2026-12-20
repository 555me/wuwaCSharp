using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class SummonedSkillSession
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConfirmSimulatedSkillStartNextFrame_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonedSkillSession _003C_003E4__this;

		private long? _003CpreviousMessageId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SummonedSkillSession summonedSkillSession = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CpreviousMessageId_003E5__2 = summonedSkillSession.SkillMessageId;
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CConfirmSimulatedSkillStartNextFrame_003Ed__94>(ref val2, ref this);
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
				if (summonedSkillSession.PresentationOnly && summonedSkillSession.IsCurrent())
				{
					Skill skill = summonedSkillSession.Skills.GetSkill(summonedSkillSession.SkillId);
					if (skill != null && skill.Active)
					{
						if (_003CpreviousMessageId_003E5__2.HasValue && skill.CombatMessageId != _003CpreviousMessageId_003E5__2)
						{
							summonedSkillSession.Clear();
						}
						else
						{
							summonedSkillSession.SkillMessageId = skill.CombatMessageId;
							summonedSkillSession.AcceptSimulatedSkillStart();
						}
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
	private struct _003CEndSimulatedPresentation_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonedSkillSession previous;

		public SummonedSkillSession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SummonedSkillSession summonedSkillSession = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						if (previous == null)
						{
							goto IL_0083;
						}
						UniTask val = previous.WaitForCompletionBeforePresentationEnd();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndSimulatedPresentation_003Ed__82>(ref val2, ref this);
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
					goto IL_0083;
					IL_0083:
					if (!summonedSkillSession.IsCurrent() || !((ObjectBase)summonedSkillSession.Entity).Valid || !((ObjectBase)summonedSkillSession.Summoner).Valid)
					{
						summonedSkillSession.Clear();
					}
					else
					{
						summonedSkillSession.StartSkillTakeoverListeners();
						summonedSkillSession.Started = true;
						summonedSkillSession.ScheduleHide();
						Log instance = Log.Instance;
						string text = summonedSkillSession.Config.Reason + ".模拟端表现执行成功";
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("伴生物Id", ((ObjectBase)summonedSkillSession.Entity).Id);
						buffer[1] = ("召唤者Id", ((ObjectBase)summonedSkillSession.Summoner).Id);
						buffer[2] = ("技能Id", summonedSkillSession.SkillId);
						buffer[3] = ("延迟隐藏时间", summonedSkillSession.Config.SkillEndHideDelay);
						instance.Info((ELogModule)35, (ELogAuthor)115, text, (ReadOnlySpan<(string, object)>)buffer);
					}
				}
				catch (Exception ex)
				{
					Log instance2 = Log.Instance;
					string text2 = summonedSkillSession.Config.Reason + ".模拟端退场表现异常";
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("伴生物Id", ((ObjectBase)summonedSkillSession.Entity).Id);
					buffer2[1] = ("技能Id", summonedSkillSession.SkillId);
					instance2.ErrorWithStack((ELogModule)35, (ELogAuthor)115, text2, ex, (ReadOnlySpan<(string, object)>)buffer2);
					summonedSkillSession.Clear();
				}
				finally
				{
					if (num < 0)
					{
						summonedSkillSession.Completion.TrySetResult();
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
	private struct _003CEndSummon_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonedSkillSession _003C_003E4__this;

		public SummonedSkillSession previous;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SummonedSkillSession summonedSkillSession = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fd;
					}
					if (summonedSkillSession.IsCurrent() && ((ObjectBase)summonedSkillSession.Entity).Valid && ((ObjectBase)summonedSkillSession.Summoner).Valid)
					{
						summonedSkillSession.Skills.StopSkillsByIds(new int[2]
						{
							summonedSkillSession.SkillId,
							previous?.SkillId ?? summonedSkillSession.SkillId
						}, summonedSkillSession.Config.Reason + ".EndSkill");
						if (previous != null)
						{
							UniTask task = previous.Completion.Task;
							val = task.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndSummon_003Ed__83>(ref val, ref this);
								return;
							}
							goto IL_00fd;
						}
						goto IL_01fb;
					}
					summonedSkillSession.Clear();
					goto end_IL_0011;
					IL_00fd:
					val.GetResult();
					summonedSkillSession.PreviousSkillId = (previous.Started ? previous.SkillId : previous.PreviousSkillId);
					summonedSkillSession.PreviousSkillMessageId = (previous.Started ? previous.SkillMessageId : previous.PreviousSkillMessageId);
					if (summonedSkillSession.PreviousSkillMessageId.HasValue && summonedSkillSession.IsCurrent() && ((ObjectBase)summonedSkillSession.Entity).Valid && ((ObjectBase)summonedSkillSession.Summoner).Valid)
					{
						Skill skill = summonedSkillSession.Skills.GetSkill(summonedSkillSession.PreviousSkillId);
						if (skill != null && skill.Active && skill.CombatMessageId == summonedSkillSession.PreviousSkillMessageId)
						{
							summonedSkillSession.SkillId = summonedSkillSession.PreviousSkillId;
							summonedSkillSession.SkillMessageId = summonedSkillSession.PreviousSkillMessageId;
						}
					}
					goto IL_01fb;
					IL_01fb:
					if (!summonedSkillSession.IsCurrent() || !((ObjectBase)summonedSkillSession.Entity).Valid || !((ObjectBase)summonedSkillSession.Summoner).Valid)
					{
						summonedSkillSession.Clear();
					}
					else if (summonedSkillSession.IsSkillReplaced())
					{
						summonedSkillSession.Clear();
					}
					else
					{
						summonedSkillSession.StartSkillTakeoverListeners();
						summonedSkillSession.Skills.StopSkillsByIds(new int[1] { summonedSkillSession.SkillId }, summonedSkillSession.Config.Reason + ".EndSkill");
						if (summonedSkillSession.IsCurrent())
						{
							if (!summonedSkillSession.PresentationOnly && summonedSkillSession.IsSkillReplaced())
							{
								summonedSkillSession.Clear();
							}
							else
							{
								summonedSkillSession.EntityEnableBeforeStart = null;
								summonedSkillSession.EntityEnableDuringStart = null;
								if (!summonedSkillSession.Entity.Active)
								{
									summonedSkillSession.Clear();
									if (summonedSkillSession.GetSession() == null && !summonedSkillSession.IsSkillReplaced())
									{
										CreatureController.Instance.SetEntityEnable(summonedSkillSession.Entity, enable: false, summonedSkillSession.Config.Reason, sync: true);
									}
								}
								else
								{
									summonedSkillSession.Started = true;
									summonedSkillSession.ScheduleHide();
									Log instance = Log.Instance;
									string text = summonedSkillSession.Config.Reason + ".执行成功";
									_003C_003Ey__InlineArray4<(string, object)> buffer = default;
									buffer[0] = ("伴生物Id", ((ObjectBase)summonedSkillSession.Entity).Id);
									buffer[1] = ("召唤者Id", ((ObjectBase)summonedSkillSession.Summoner).Id);
									buffer[2] = ("技能Id", summonedSkillSession.SkillId);
									buffer[3] = ("延迟隐藏时间", summonedSkillSession.Config.SkillEndHideDelay);
									instance.Info((ELogModule)35, (ELogAuthor)115, text, (ReadOnlySpan<(string, object)>)buffer);
								}
							}
						}
					}
					end_IL_0011:;
				}
				catch (Exception ex)
				{
					Log instance2 = Log.Instance;
					string text2 = summonedSkillSession.Config.Reason + ".结束技能异常";
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("伴生物Id", ((ObjectBase)summonedSkillSession.Entity).Id);
					buffer2[1] = ("技能Id", summonedSkillSession.SkillId);
					instance2.ErrorWithStack((ELogModule)35, (ELogAuthor)115, text2, ex, (ReadOnlySpan<(string, object)>)buffer2);
					summonedSkillSession.Clear();
				}
				finally
				{
					if (num < 0)
					{
						summonedSkillSession.Completion.TrySetResult();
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
	private struct _003CHideSummon_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonedSkillSession _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SummonedSkillSession summonedSkillSession = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0115;
					}
					if (summonedSkillSession.CheckActive())
					{
						if (!summonedSkillSession.PresentationOnly && summonedSkillSession.IsSkillReplaced())
						{
							summonedSkillSession.Clear();
						}
						else
						{
							summonedSkillSession.SkillEnded = true;
							summonedSkillSession.StopConditionListeners();
							summonedSkillSession.StopMontageListener();
							summonedSkillSession.StopBlend();
							summonedSkillSession.StopHitStopSync();
							if (summonedSkillSession.CheckActive())
							{
								if (summonedSkillSession.PresentationOnly)
								{
									goto IL_00b3;
								}
								summonedSkillSession.Skills.StopSkillsByIds(new int[1] { summonedSkillSession.SkillId }, "SummonedSkillUtil.Hide");
								if (summonedSkillSession.CheckActive())
								{
									if (!summonedSkillSession.IsSkillReplaced())
									{
										goto IL_00b3;
									}
									summonedSkillSession.Clear();
								}
							}
						}
					}
					goto end_IL_0011;
					IL_0115:
					if (val.GetResult() && summonedSkillSession.CheckActive())
					{
						if (!summonedSkillSession.PresentationOnly && summonedSkillSession.IsSkillReplaced())
						{
							summonedSkillSession.Clear();
						}
						else
						{
							summonedSkillSession.PlayPresentationEffect(ending: true);
							if (summonedSkillSession.IsCurrent())
							{
								int effectHandle = summonedSkillSession.EffectHandle;
								summonedSkillSession.EffectHandle = 0;
								summonedSkillSession.Clear();
								if (!summonedSkillSession.PresentationOnly)
								{
									if (summonedSkillSession.GetSession() == null && ((ObjectBase)summonedSkillSession.Entity).Valid && !summonedSkillSession.IsSkillReplaced())
									{
										CreatureController.Instance.SetEntityEnable(summonedSkillSession.Entity, enable: false, "SummonedSkillUtil.Hide", sync: true);
									}
									else if (effectHandle != 0)
									{
										EffectSystem.Instance.StopEffectById(effectHandle, "SummonedSkillUtil.CancelHide", immediately: true, true);
									}
								}
							}
						}
					}
					goto end_IL_0011;
					IL_00b3:
					summonedSkillSession.PlayPresentation(ending: true);
					val = summonedSkillSession.WaitEndMaterial().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideSummon_003Ed__84>(ref val, ref this);
						return;
					}
					goto IL_0115;
					end_IL_0011:;
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("伴生物Id", ((ObjectBase)summonedSkillSession.Entity).Id);
					buffer[1] = ("技能Id", summonedSkillSession.SkillId);
					instance.ErrorWithStack((ELogModule)35, (ELogAuthor)115, "SummonedSkillUtil.退场异常", ex, (ReadOnlySpan<(string, object)>)buffer);
					summonedSkillSession.Clear();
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
	private struct _003CPrepareStartEffect_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonedSkillSession _003C_003E4__this;

		private string _003Cpath_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SummonedSkillSession summonedSkillSession = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019d;
				}
				TSoftObjectPtr<UEffectModelBase>? startEffect = summonedSkillSession.Config.StartEffect;
				_003Cpath_003E5__2 = ((startEffect != null) ? ((FSoftObjectPtr)startEffect).ToAssetPathName() : null);
				if (!string.IsNullOrEmpty(_003Cpath_003E5__2) && !(_003Cpath_003E5__2 == "None"))
				{
					CharacterActorComponent actor = summonedSkillSession.Actor;
					USkeletalMeshComponent skeletalMesh = actor.SkeletalMesh;
					if (skeletalMesh != null && ((UnrealObject)skeletalMesh).IsValid())
					{
						UniTaskCompletionSource<bool> completion = new UniTaskCompletionSource<bool>();
						summonedSkillSession.PreparedEffectCompletion = completion;
						SkeletalMeshEffectContext context = new SkeletalMeshEffectContext(((ObjectBase)summonedSkillSession.Entity).Id)
						{
							SkeletalMeshComp = skeletalMesh
						};
						summonedSkillSession.PreparedEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)skeletalMesh, new Nullable(summonedSkillSession.GetEffectTransform(skeletalMesh)), actor.GetReplaceEffect(_003Cpath_003E5__2) ?? _003Cpath_003E5__2, "SummonedSkillUtil.PrepareStartEffect", context, EEffectType.Scene, null, (ELoadEffectResult eLoadEffectResult, int _) =>
						{
							completion.TrySetResult(eLoadEffectResult == ELoadEffectResult.Success);
						}, null, prepare: true, forceCreateActor: true);
						if (summonedSkillSession.IsCurrent())
						{
							if (!EffectSystem.Instance.IsValid(summonedSkillSession.PreparedEffectHandle))
							{
								completion.TrySetResult(false);
							}
							val = completion.Task.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareStartEffect_003Ed__114>(ref val, ref this);
								return;
							}
							goto IL_019d;
						}
						summonedSkillSession.ClearPresentation();
					}
				}
				goto end_IL_000e;
				IL_019d:
				bool result = val.GetResult();
				summonedSkillSession.PreparedEffectCompletion = null;
				if (summonedSkillSession.IsCurrent() && !result)
				{
					summonedSkillSession.LogSummonWarning("出生特效准备失败", _003Cpath_003E5__2);
					summonedSkillSession.ClearPresentation();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpath_003E5__2 = null;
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
	private struct _003CStartSimulatedPresentation_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonedSkillSession _003C_003E4__this;

		public bool resummon;

		private SummonedSkillConfig _003Cconfig_003E5__2;

		private bool _003CplayStartPresentation_003E5__3;

		private UniTaskCompletionSource<bool> _003CstartCompletion_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SummonedSkillSession summonedSkillSession = _003C_003E4__this;
			try
			{
				_ = 1;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0162;
					}
					Awaiter val2;
					if (num == 1)
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0282;
					}
					if (summonedSkillSession.IsCurrent() && ((ObjectBase)summonedSkillSession.Entity).Valid && ((ObjectBase)summonedSkillSession.Summoner).Valid)
					{
						_003Cconfig_003E5__2 = summonedSkillSession.Config;
						_003CplayStartPresentation_003E5__3 = summonedSkillSession.ShouldPlayStartPresentation(resummon);
						_003CstartCompletion_003E5__4 = new UniTaskCompletionSource<bool>();
						summonedSkillSession.SimulatedSkillStartCompletion = _003CstartCompletion_003E5__4;
						summonedSkillSession.StartSummonerSkillEndListener();
						summonedSkillSession.StartSkillTakeoverListeners();
						Skill skill = summonedSkillSession.Skills.GetSkill(summonedSkillSession.SkillId);
						if (skill != null && skill.Active && (!summonedSkillSession.PreviousSkillMessageId.HasValue || skill.CombatMessageId != summonedSkillSession.PreviousSkillMessageId))
						{
							summonedSkillSession.SkillMessageId = skill.CombatMessageId;
							summonedSkillSession.AcceptSimulatedSkillStart();
						}
						val = _003CstartCompletion_003E5__4.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartSimulatedPresentation_003Ed__81>(ref val, ref this);
							return;
						}
						goto IL_0162;
					}
					summonedSkillSession.Clear();
					goto end_IL_0013;
					IL_0282:
					val2.GetResult();
					goto IL_0289;
					IL_0289:
					if (summonedSkillSession.IsCurrent())
					{
						if (summonedSkillSession.SkillEnded)
						{
							summonedSkillSession.ReleasePendingActor();
							if (summonedSkillSession.HideScheduled)
							{
								summonedSkillSession.StartHideTimer();
							}
						}
						else
						{
							if (_003CplayStartPresentation_003E5__3)
							{
								summonedSkillSession.PlayPresentation(ending: false);
							}
							summonedSkillSession.ReleasePendingActor();
							summonedSkillSession.StartHideConditions();
							Log instance = Log.Instance;
							string text = _003Cconfig_003E5__2.Reason + ".模拟端表现执行成功";
							_003C_003Ey__InlineArray4<(string, object)> buffer = default;
							buffer[0] = ("伴生物Id", ((ObjectBase)summonedSkillSession.Entity).Id);
							buffer[1] = ("召唤者Id", ((ObjectBase)summonedSkillSession.Summoner).Id);
							buffer[2] = ("技能Id", summonedSkillSession.SkillId);
							buffer[3] = ("技能消息Id", summonedSkillSession.SkillMessageId);
							instance.Info((ELogModule)35, (ELogAuthor)115, text, (ReadOnlySpan<(string, object)>)buffer);
							_003Cconfig_003E5__2 = null;
							_003CstartCompletion_003E5__4 = null;
						}
					}
					goto end_IL_0013;
					IL_021f:
					if (_003CplayStartPresentation_003E5__3)
					{
						UniTask val3 = summonedSkillSession.PrepareStartEffect();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSimulatedPresentation_003Ed__81>(ref val2, ref this);
							return;
						}
						goto IL_0282;
					}
					goto IL_0289;
					IL_0162:
					bool result = val.GetResult();
					if (summonedSkillSession.SimulatedSkillStartCompletion == _003CstartCompletion_003E5__4)
					{
						summonedSkillSession.SimulatedSkillStartCompletion = null;
					}
					if (!result || !summonedSkillSession.IsCurrent() || !((ObjectBase)summonedSkillSession.Entity).Valid || !((ObjectBase)summonedSkillSession.Summoner).Valid)
					{
						summonedSkillSession.Clear();
					}
					else if (!_003CplayStartPresentation_003E5__3 || (!((AActor)summonedSkillSession.Actor.Actor).bHidden && !summonedSkillSession.Entity.HasDisableKey((EEntityDisableKey)2)) || summonedSkillSession.HoldPendingActor())
					{
						if (!resummon || !_003Cconfig_003E5__2.HideOnResummon)
						{
							goto IL_021f;
						}
						summonedSkillSession.PlayPresentationEffect(ending: true);
						if (summonedSkillSession.HoldPendingActor())
						{
							summonedSkillSession.EffectHandle = 0;
							summonedSkillSession.ClearPresentation();
							summonedSkillSession.EndPresentationStarted = false;
							goto IL_021f;
						}
					}
					end_IL_0013:;
				}
				catch (Exception ex)
				{
					Log instance2 = Log.Instance;
					string text2 = summonedSkillSession.Config.Reason + ".模拟端表现异常";
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("伴生物Id", ((ObjectBase)summonedSkillSession.Entity).Id);
					buffer2[1] = ("召唤者Id", ((ObjectBase)summonedSkillSession.Summoner).Id);
					buffer2[2] = ("技能Id", summonedSkillSession.SkillId);
					instance2.ErrorWithStack((ELogModule)35, (ELogAuthor)115, text2, ex, (ReadOnlySpan<(string, object)>)buffer2);
					summonedSkillSession.Clear();
				}
				finally
				{
					if (num < 0)
					{
						summonedSkillSession.Completion.TrySetResult();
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
	private struct _003CStartSummon_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonedSkillSession previous;

		public SummonedSkillSession _003C_003E4__this;

		private SummonedSkillConfig _003Cconfig_003E5__2;

		private CharacterSkillComponent _003Cskills_003E5__3;

		private bool _003CplayStartPresentation_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04af: Unknown result type (might be due to invalid IL or missing references)
			//IL_058c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0591: Unknown result type (might be due to invalid IL or missing references)
			//IL_0599: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_054e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0553: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			//IL_046d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_0487: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_043a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0440: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SummonedSkillSession CS_0024_003C_003E8__locals111 = _003C_003E4__this;
			try
			{
				_ = 2;
				try
				{
					UniTask val3;
					Awaiter val2;
					Awaiter<bool> val;
					CharacterActorComponent actor;
					switch (num)
					{
					default:
						if (previous != null)
						{
							val3 = previous.Completion.Task;
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSummon_003Ed__80>(ref val2, ref this);
								return;
							}
							goto IL_0095;
						}
						goto IL_00f2;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0095;
					case 1:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04be;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_04be:
						val2.GetResult();
						goto IL_04c5;
						IL_03e1:
						if (_003Cconfig_003E5__2.EnableEntity)
						{
							CS_0024_003C_003E8__locals111.SetStartingEntityEnable(enable: true, "SummonedSkillUtil");
						}
						if (CS_0024_003C_003E8__locals111.IsCurrent())
						{
							if (CS_0024_003C_003E8__locals111.BlendTime <= 0f && !CS_0024_003C_003E8__locals111.IsActorAttached() && !CS_0024_003C_003E8__locals111.Location.Equals(ref Vector.ZeroVectorDouble, 9.999999747378752E-05))
							{
								actor.SetActorLocationAndRotation(CS_0024_003C_003E8__locals111.Location, CS_0024_003C_003E8__locals111.Rotation, "SummonedSkillUtil");
							}
							if (_003CplayStartPresentation_003E5__4)
							{
								val3 = CS_0024_003C_003E8__locals111.PrepareStartEffect();
								val2 = val3.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSummon_003Ed__80>(ref val2, ref this);
									return;
								}
								goto IL_04be;
							}
							goto IL_04c5;
						}
						goto end_IL_0013;
						IL_0095:
						val2.GetResult();
						CS_0024_003C_003E8__locals111.PreviousSkillId = (previous.Started ? previous.SkillId : previous.PreviousSkillId);
						CS_0024_003C_003E8__locals111.PreviousSkillMessageId = (previous.Started ? previous.SkillMessageId : previous.PreviousSkillMessageId);
						goto IL_00f2;
						IL_00f2:
						if (!CS_0024_003C_003E8__locals111.IsCurrent() || !((ObjectBase)CS_0024_003C_003E8__locals111.Entity).Valid || !((ObjectBase)CS_0024_003C_003E8__locals111.Summoner).Valid)
						{
							CS_0024_003C_003E8__locals111.Clear();
						}
						else
						{
							_003Cconfig_003E5__2 = CS_0024_003C_003E8__locals111.Config;
							actor = CS_0024_003C_003E8__locals111.Actor;
							_003Cskills_003E5__3 = CS_0024_003C_003E8__locals111.Skills;
							Skill? currentSkill = _003Cskills_003E5__3.CurrentSkill;
							if (currentSkill != null && currentSkill.Active)
							{
								CS_0024_003C_003E8__locals111.PreviousSkillId = _003Cskills_003E5__3.CurrentSkill.SkillId;
								CS_0024_003C_003E8__locals111.PreviousSkillMessageId = _003Cskills_003E5__3.CurrentSkill.CombatMessageId;
							}
							Skill? skill = _003Cskills_003E5__3.GetSkill(CS_0024_003C_003E8__locals111.PreviousSkillId);
							bool flag = (skill != null && skill.Active) || (_003Cskills_003E5__3.GetSkill(CS_0024_003C_003E8__locals111.SkillId)?.Active ?? false);
							_003CplayStartPresentation_003E5__4 = CS_0024_003C_003E8__locals111.ShouldPlayStartPresentation(flag);
							if (!_003CplayStartPresentation_003E5__4 || (!((AActor)actor.Actor).bHidden && !CS_0024_003C_003E8__locals111.Entity.HasDisableKey((EEntityDisableKey)2)) || CS_0024_003C_003E8__locals111.HoldPendingActor())
							{
								CS_0024_003C_003E8__locals111.StartLocation = actor.ActorLocation;
								CS_0024_003C_003E8__locals111.StartRotation = actor.ActorRotation;
								CS_0024_003C_003E8__locals111.BlendTime = ((flag && !_003Cconfig_003E5__2.HideOnResummon && _003Cconfig_003E5__2.BlendOnResummon) ? Math.Max(0f, _003Cconfig_003E5__2.ResummonBlendTime) : 0f);
								CS_0024_003C_003E8__locals111.AnimInstance = ((CS_0024_003C_003E8__locals111.BlendTime > 0f) ? _003Cskills_003E5__3.GetMainAnimInstance() : null);
								_003Cskills_003E5__3.StopSkillsByIds(new int[2] { CS_0024_003C_003E8__locals111.PreviousSkillId, CS_0024_003C_003E8__locals111.SkillId }, "SummonedSkillUtil.RestartSummonSkill");
								if (CS_0024_003C_003E8__locals111.IsCurrent())
								{
									if (CS_0024_003C_003E8__locals111.BlendTime > 0f)
									{
										SummonedSkillSession summonedSkillSession = CS_0024_003C_003E8__locals111;
										float blendTime = CS_0024_003C_003E8__locals111.BlendTime;
										UAnimInstance? animInstance = CS_0024_003C_003E8__locals111.AnimInstance;
										if (animInstance != null)
										{
											animInstance.ForceSetCurrentMontageBlendTime(CS_0024_003C_003E8__locals111.BlendTime, (UAnimMontage)null);
										}
										CS_0024_003C_003E8__locals111.MontageStartedCallback = (UAnimMontage? _) =>
										{
											if (summonedSkillSession.IsCurrent() && !summonedSkillSession.SkillEnded)
											{
												UAnimInstance? animInstance3 = summonedSkillSession.AnimInstance;
												if (animInstance3 != null)
												{
													animInstance3.ForceSetCurrentMontageBlendTime(blendTime, (UAnimMontage)null);
												}
												summonedSkillSession.StopMontageListener();
											}
										};
										UAnimInstance? animInstance2 = CS_0024_003C_003E8__locals111.AnimInstance;
										if (animInstance2 != null)
										{
											animInstance2.OnMontageStarted.Add(CS_0024_003C_003E8__locals111.MontageStartedCallback);
										}
									}
									if (!flag || !_003Cconfig_003E5__2.HideOnResummon)
									{
										goto IL_03e1;
									}
									if (!CS_0024_003C_003E8__locals111.IsCurrent() || !((ObjectBase)CS_0024_003C_003E8__locals111.Entity).Valid || !((ObjectBase)CS_0024_003C_003E8__locals111.Summoner).Valid)
									{
										goto IL_0395;
									}
									Skill? currentSkill2 = _003Cskills_003E5__3.CurrentSkill;
									if (currentSkill2 != null && currentSkill2.Active)
									{
										goto IL_0395;
									}
									Skill? skill2 = _003Cskills_003E5__3.GetSkill(CS_0024_003C_003E8__locals111.SkillId);
									if (skill2 != null && skill2.Active)
									{
										goto IL_0395;
									}
									CS_0024_003C_003E8__locals111.PlayPresentationEffect(ending: true);
									if (CS_0024_003C_003E8__locals111.HoldPendingActor())
									{
										CS_0024_003C_003E8__locals111.SetStartingEntityEnable(enable: false, "SummonedSkillUtil.ResummonHide");
										if (CS_0024_003C_003E8__locals111.IsCurrent())
										{
											CS_0024_003C_003E8__locals111.EffectHandle = 0;
											CS_0024_003C_003E8__locals111.ClearPresentation();
											CS_0024_003C_003E8__locals111.EndPresentationStarted = false;
											goto IL_03e1;
										}
									}
								}
							}
						}
						goto end_IL_0013;
						IL_0395:
						CS_0024_003C_003E8__locals111.Clear();
						goto end_IL_0013;
						IL_04c5:
						if (!CS_0024_003C_003E8__locals111.IsCurrent() || !((ObjectBase)CS_0024_003C_003E8__locals111.Entity).Valid || !((ObjectBase)CS_0024_003C_003E8__locals111.Summoner).Valid || !CS_0024_003C_003E8__locals111.Entity.Active)
						{
							CS_0024_003C_003E8__locals111.Clear();
						}
						else
						{
							CS_0024_003C_003E8__locals111.StartSkillListeners();
							CS_0024_003C_003E8__locals111.StartHitStopSync();
							if (CS_0024_003C_003E8__locals111.IsCurrent() && !CS_0024_003C_003E8__locals111.SkillEnded)
							{
								val = _003Cskills_003E5__3.BeginSkillAsync(CS_0024_003C_003E8__locals111.SkillId, new SkillParam
								{
									Target = CS_0024_003C_003E8__locals111.Target,
									Reason = "SummonedSkillUtil.UseSummonSkill"
								}).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartSummon_003Ed__80>(ref val, ref this);
									return;
								}
								break;
							}
							CS_0024_003C_003E8__locals111.Clear();
						}
						goto end_IL_0013;
					}
					bool flag2 = (CS_0024_003C_003E8__locals111.Started = val.GetResult());
					if (flag2)
					{
						long? skillMessageId = CS_0024_003C_003E8__locals111.SkillMessageId;
						if (!skillMessageId.HasValue)
						{
							CS_0024_003C_003E8__locals111.SkillMessageId = _003Cskills_003E5__3.GetSkill(CS_0024_003C_003E8__locals111.SkillId)?.CombatMessageId;
						}
					}
					if (CS_0024_003C_003E8__locals111.IsCurrent())
					{
						if (!flag2)
						{
							CS_0024_003C_003E8__locals111.LogSummonWarning("技能释放失败", "BeginSkillAsync返回失败");
							CS_0024_003C_003E8__locals111.Clear();
						}
						else if (!CS_0024_003C_003E8__locals111.CheckActive() || CS_0024_003C_003E8__locals111.IsSkillReplaced())
						{
							CS_0024_003C_003E8__locals111.Clear();
						}
						else
						{
							CS_0024_003C_003E8__locals111.Entity.GetComponent<UeSkeletalTickManageComponent>()?.RequestSkillStartCatchUpTick();
							if (!CS_0024_003C_003E8__locals111.SkillEnded)
							{
								Skill? skill3 = _003Cskills_003E5__3.GetSkill(CS_0024_003C_003E8__locals111.SkillId);
								if (skill3 == null || !skill3.Active)
								{
									CS_0024_003C_003E8__locals111.SummonSkillEnded(CS_0024_003C_003E8__locals111.IsNaturalSkillEnd());
								}
							}
							if (CS_0024_003C_003E8__locals111.IsCurrent())
							{
								Skill summonerSkill = CS_0024_003C_003E8__locals111.SummonerSkill;
								if (summonerSkill != null && (!summonerSkill.Active || summonerSkill.CombatMessageId != CS_0024_003C_003E8__locals111.SummonerMessageId))
								{
									CS_0024_003C_003E8__locals111.OnSummonerSkillEnded();
								}
								Log instance = Log.Instance;
								string text = _003Cconfig_003E5__2.Reason + ".执行成功";
								_003C_003Ey__InlineArray4<(string, object)> buffer = default;
								buffer[0] = ("伴生物Id", ((ObjectBase)CS_0024_003C_003E8__locals111.Entity).Id);
								buffer[1] = ("召唤者Id", ((ObjectBase)CS_0024_003C_003E8__locals111.Summoner).Id);
								buffer[2] = ("技能Id", CS_0024_003C_003E8__locals111.SkillId);
								buffer[3] = ("技能消息Id", CS_0024_003C_003E8__locals111.SkillMessageId);
								instance.Info((ELogModule)35, (ELogAuthor)115, text, (ReadOnlySpan<(string, object)>)buffer);
								if ((!CS_0024_003C_003E8__locals111.SkillEnded && !CS_0024_003C_003E8__locals111.EndPresentationStarted) & _003CplayStartPresentation_003E5__4)
								{
									CS_0024_003C_003E8__locals111.PlayPresentation(ending: false);
								}
								if (CS_0024_003C_003E8__locals111.IsCurrent())
								{
									if (CS_0024_003C_003E8__locals111.PendingActorHandle.HasValue && (CS_0024_003C_003E8__locals111.SkillEnded || CS_0024_003C_003E8__locals111.EndPresentationStarted))
									{
										CS_0024_003C_003E8__locals111.Clear();
									}
									else
									{
										CS_0024_003C_003E8__locals111.EntityEnableBeforeStart = null;
										CS_0024_003C_003E8__locals111.EntityEnableDuringStart = null;
										CS_0024_003C_003E8__locals111.ReleasePendingActor();
										if (CS_0024_003C_003E8__locals111.IsCurrent())
										{
											CS_0024_003C_003E8__locals111.StartHideConditions();
											if (!CS_0024_003C_003E8__locals111.SkillEnded && CS_0024_003C_003E8__locals111.BlendTime > 0f && !CS_0024_003C_003E8__locals111.IsActorAttached() && !CS_0024_003C_003E8__locals111.Location.Equals(ref Vector.ZeroVectorDouble, 9.999999747378752E-05))
											{
												CS_0024_003C_003E8__locals111.BlendTicker = TickSystem.Instance.Add((Action<float>)((float delta) =>
												{
													CS_0024_003C_003E8__locals111.TickBlend(delta);
												}), "SummonedSkillUtil.Blend", (ETickingGroup)0, false, 0, false);
											}
											_003Cconfig_003E5__2 = null;
											_003Cskills_003E5__3 = null;
										}
									}
								}
							}
						}
					}
					end_IL_0013:;
				}
				catch (Exception ex)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("伴生物Id", ((ObjectBase)CS_0024_003C_003E8__locals111.Entity).Id);
					buffer2[1] = ("召唤者Id", ((ObjectBase)CS_0024_003C_003E8__locals111.Summoner).Id);
					buffer2[2] = ("技能Id", CS_0024_003C_003E8__locals111.SkillId);
					instance2.ErrorWithStack((ELogModule)35, (ELogAuthor)115, "SummonedSkillUtil.技能释放异常", ex, (ReadOnlySpan<(string, object)>)buffer2);
					CS_0024_003C_003E8__locals111.Clear();
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals111.Completion.TrySetResult();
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

	private const string CONTEXT = "SummonedSkillUtil";

	private const float DISTANCE_CHECK_INTERVAL = 100f;

	private readonly SummonedSkillConfig Config;

	private readonly Entity Summoner;

	private Skill? SummonerSkill;

	private long? SummonerMessageId;

	private readonly FVectorDouble Location;

	private readonly FRotator Rotation;

	private Entity? Target;

	private int PreviousSkillId;

	private long? PreviousSkillMessageId;

	private readonly CharacterActorComponent Actor;

	private readonly CharacterSkillComponent Skills;

	private readonly BaseActorComponent SummonerActor;

	private readonly bool PresentationOnly;

	private IReadOnlyList<int> Tags = Array.Empty<int>();

	private readonly UniTaskCompletionSource Completion = new UniTaskCompletionSource();

	private bool Started;

	private bool SkillEnded;

	private bool SummonerEnded;

	private bool TagTriggered;

	private long? SkillMessageId;

	private bool HideScheduled;

	private TimerHandle? HideTimer;

	private TimerHandle? DistanceTimer;

	private float BlendTime;

	private double BlendElapsed;

	private FVectorDouble StartLocation;

	private FRotator StartRotation;

	private Ticker? BlendTicker;

	private bool SkillInterrupted;

	private Action<int, int>? SkillInterruptCallback;

	private Action<int, int>? SkillEndCallback;

	private Action<int, int>? SummonerEndCallback;

	private Action<int, int, bool>? SkillStartCallback;

	private Action<int, int>? RemoteSkillStartCallback;

	private Action<int, int>? RemoteSkillInterruptCallback;

	private Action<bool>? PauseCallback;

	private UAnimInstance? AnimInstance;

	private Action<UAnimMontage?>? MontageStartedCallback;

	private CharRenderingComponent? PresentationRenderComp;

	private int MaterialHandle;

	private Action<int>? EndMaterialCallback;

	private UniTaskCompletionSource<bool>? EndMaterialCompletion;

	private int EffectHandle;

	private int PreparedEffectHandle;

	private UniTaskCompletionSource<bool>? PreparedEffectCompletion;

	private UniTaskCompletionSource<bool>? SimulatedSkillStartCompletion;

	private CharacterActorComponent? PendingActorComp;

	private int? PendingActorHandle;

	private bool PendingActorIsSilentTransition;

	private bool? EntityEnableBeforeStart;

	private bool? EntityEnableDuringStart;

	private bool EndPresentationStarted;

	private CharacterBuffComponent? HitStopBuffComp;

	private int HitStopBuffHandle = -1;

	private Action<int>? HitStopDeathCallback;

	private Action<ERemoveEntityType, EntityHandle>? RemoveCallback;

	private Action? LeaveCallback;

	private BaseTagComponent.TTagSwitchedCallback? TagCallback;

	internal Entity Entity { get; }

	internal int SkillId { get; private set; }

	internal SummonedSkillSession(SummonedSkillConfig config, Entity entity, Entity summoner, CharacterActorComponent actor, CharacterSkillComponent skills, BaseActorComponent summonerActor, bool presentationOnly = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		Entity = entity;
		Summoner = summoner;
		SkillId = config.SkillId;
		Location = config.Location;
		Rotation = config.Rotation;
		Actor = actor;
		Skills = skills;
		SummonerActor = summonerActor;
		PresentationOnly = presentationOnly;
	}

	internal void Start(SummonedSkillSession? previous, Entity? target, Skill? summonerSkill)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SummonerSkill = summonerSkill;
		SummonerMessageId = summonerSkill?.CombatMessageId;
		Target = target;
		PreviousSkillId = previous?.SkillId ?? SkillId;
		Tags = new List<int>(Config.Tags);
		Register(previous);
		TakeSlotAttachTransition();
		UniTaskExtensions.Forget(StartSummon(previous));
	}

	internal void StartPresentation(SummonedSkillSession? previous, Skill? summonerSkill)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		SummonerSkill = summonerSkill;
		SummonerMessageId = summonerSkill?.CombatMessageId;
		PreviousSkillId = previous?.SkillId ?? SkillId;
		PreviousSkillMessageId = previous?.SkillMessageId;
		Tags = new List<int>(Config.Tags);
		bool resummon = previous != null;
		Register(previous);
		TakeSlotAttachTransition();
		UniTaskExtensions.Forget(StartSimulatedPresentation(resummon));
	}

	internal void End(SummonedSkillSession? previous, Skill? skill)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		SkillMessageId = skill?.CombatMessageId ?? previous?.SkillMessageId;
		PreviousSkillId = SkillId;
		SkillEnded = true;
		Register(previous, keepPresentation: true);
		UniTaskExtensions.Forget(EndSummon(previous));
	}

	internal void EndPresentation(SummonedSkillSession? previous, Skill? skill)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		SkillMessageId = skill?.CombatMessageId ?? previous?.SkillMessageId;
		PreviousSkillId = SkillId;
		SkillEnded = true;
		Register(previous, keepPresentation: true);
		UniTaskExtensions.Forget(EndSimulatedPresentation(previous));
	}

	internal UniTask WaitForCompletionBeforePresentationEnd()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!PresentationOnly || SimulatedSkillStartCompletion == null)
		{
			return UniTask.CompletedTask;
		}
		UniTaskCompletionSource<bool>? simulatedSkillStartCompletion = SimulatedSkillStartCompletion;
		SimulatedSkillStartCompletion = null;
		simulatedSkillStartCompletion.TrySetResult(false);
		return Completion.Task;
	}

	internal void Clear()
	{
		bool flag = IsCurrent();
		if (flag)
		{
			SummonedSkillUtil.RemoveSession(this);
		}
		StopConditionListeners();
		StopMontageListener();
		if (RemoveCallback != null)
		{
			EventSystem.Instance.Remove(EEventName.RemoveEntity, RemoveCallback);
			RemoveCallback = null;
		}
		if (LeaveCallback != null)
		{
			EventSystem.Instance.Remove(EEventName.DoLeaveLevel, LeaveCallback);
			LeaveCallback = null;
		}
		if (SkillStartCallback != null)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharUseSkill, SkillStartCallback);
			SkillStartCallback = null;
		}
		if (RemoteSkillInterruptCallback != null)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharUseSkillRemote, RemoteSkillInterruptCallback);
			RemoteSkillInterruptCallback = null;
		}
		if (RemoteSkillStartCallback != null)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharUseSkillRemote, RemoteSkillStartCallback);
			RemoteSkillStartCallback = null;
		}
		if (PauseCallback != null)
		{
			EventSystem.Instance.Remove(EEventName.OnSetGamePaused, PauseCallback);
			PauseCallback = null;
		}
		TimerHandle? hideTimer = HideTimer;
		if (hideTimer != null)
		{
			hideTimer.Remove();
		}
		HideTimer = null;
		StopBlend();
		bool? entityEnableBeforeStart = EntityEnableBeforeStart;
		bool? entityEnableDuringStart = EntityEnableDuringStart;
		EntityEnableBeforeStart = null;
		EntityEnableDuringStart = null;
		if ((!PresentationOnly & flag) && entityEnableBeforeStart.HasValue && entityEnableDuringStart.HasValue && ((ObjectBase)Entity).Valid && GetSession() == null && !Entity.HasDisableKey((EEntityDisableKey)2) == entityEnableDuringStart.Value)
		{
			CreatureController.Instance.SetEntityEnable(Entity, entityEnableBeforeStart.Value, "SummonedSkillUtil.CancelStart", sync: true);
		}
		ReleasePendingActor();
		StopHitStopSync();
		ClearPresentation();
		UniTaskCompletionSource<bool>? simulatedSkillStartCompletion = SimulatedSkillStartCompletion;
		SimulatedSkillStartCompletion = null;
		simulatedSkillStartCompletion?.TrySetResult(false);
	}

	private void Register(SummonedSkillSession? previous, bool keepPresentation = false)
	{
		if (previous != null)
		{
			PendingActorComp = previous.PendingActorComp;
			PendingActorHandle = previous.PendingActorHandle;
			PendingActorIsSilentTransition = previous.PendingActorIsSilentTransition;
			EntityEnableBeforeStart = previous.EntityEnableBeforeStart;
			EntityEnableDuringStart = previous.EntityEnableDuringStart;
			previous.PendingActorComp = null;
			previous.PendingActorHandle = null;
			previous.PendingActorIsSilentTransition = false;
			previous.EntityEnableBeforeStart = null;
			previous.EntityEnableDuringStart = null;
		}
		SummonedSkillUtil.RegisterSession(this);
		RemoveCallback = (ERemoveEntityType _, EntityHandle handle) =>
		{
			if ((object)handle.Entity == Entity || (object)handle.Entity == Summoner)
			{
				Clear();
			}
		};
		LeaveCallback = () =>
		{
			Clear();
		};
		PauseCallback = (bool paused) =>
		{
			SetTimerPaused(HideTimer, paused);
			SetTimerPaused(DistanceTimer, paused);
		};
		EventSystem.Instance.Add(EEventName.RemoveEntity, RemoveCallback);
		EventSystem.Instance.Add(EEventName.DoLeaveLevel, LeaveCallback);
		EventSystem.Instance.Add(EEventName.OnSetGamePaused, PauseCallback);
		if (previous != null)
		{
			if (previous.EndPresentationStarted && !keepPresentation)
			{
				HoldPendingActor();
			}
			if (keepPresentation)
			{
				PresentationRenderComp = previous.PresentationRenderComp;
				MaterialHandle = previous.MaterialHandle;
				EffectHandle = previous.EffectHandle;
				EndPresentationStarted = previous.EndPresentationStarted;
				previous.MaterialHandle = 0;
				previous.EffectHandle = 0;
			}
			previous.Clear();
		}
	}

	private SummonedSkillSession? GetSession()
	{
		return SummonedSkillUtil.GetSession(Entity);
	}

	private bool IsCurrent()
	{
		return GetSession() == this;
	}

	private bool CheckActive()
	{
		if (!IsCurrent())
		{
			return false;
		}
		if (!((ObjectBase)Entity).Valid || !((ObjectBase)Summoner).Valid || (!PresentationOnly && !Entity.Active))
		{
			Clear();
			return false;
		}
		return true;
	}

	private bool IsSkillReplaced()
	{
		Skill skill = Skills.GetSkill(SkillId);
		if (!SkillMessageId.HasValue || skill == null || !skill.Active || skill.CombatMessageId == SkillMessageId)
		{
			if (Skills.CurrentSkill != null)
			{
				return Skills.CurrentSkill.SkillId != SkillId;
			}
			return false;
		}
		return true;
	}

	private bool ShouldPlayStartPresentation(bool resummon)
	{
		if (PendingActorHandle.HasValue && PendingActorIsSilentTransition)
		{
			if (resummon)
			{
				return Config.HideOnResummon;
			}
			return false;
		}
		if (!PendingActorHandle.HasValue && !((AActor)Actor.Actor).bHidden && !Entity.HasDisableKey((EEntityDisableKey)2))
		{
			if (resummon)
			{
				return Config.HideOnResummon;
			}
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CStartSummon_003Ed__80))]
	private UniTask StartSummon(SummonedSkillSession? previous)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartSummon_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.previous = previous;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartSummon_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartSimulatedPresentation_003Ed__81))]
	private UniTask StartSimulatedPresentation(bool resummon)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartSimulatedPresentation_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resummon = resummon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartSimulatedPresentation_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndSimulatedPresentation_003Ed__82))]
	private UniTask EndSimulatedPresentation(SummonedSkillSession? previous)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEndSimulatedPresentation_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.previous = previous;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndSimulatedPresentation_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndSummon_003Ed__83))]
	private UniTask EndSummon(SummonedSkillSession? previous)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEndSummon_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.previous = previous;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndSummon_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideSummon_003Ed__84))]
	private UniTask HideSummon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideSummon_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideSummon_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StartHitStopSync()
	{
		if (PresentationOnly || !Config.SyncHitStop)
		{
			return;
		}
		CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
		CharacterBuffComponent component2 = Summoner.GetComponent<CharacterBuffComponent>();
		if (Entity != Summoner && component != null && ((EntityComponent)component).Valid && component2 != null && ((EntityComponent)component2).Valid)
		{
			CharacterTimeScaleComponent component3 = Entity.GetComponent<CharacterTimeScaleComponent>();
			if (component3 != null && ((EntityComponent)component3).Valid)
			{
				CharacterTimeScaleComponent component4 = Summoner.GetComponent<CharacterTimeScaleComponent>();
				if (component4 != null && ((EntityComponent)component4).Valid)
				{
					if (component.BuffEffectManager?.FilterFirstById<SyncTimeScaleEffect>(EExtraEffectId.SyncTimeScaleEffect) != null || component2.BuffEffectManager?.FilterFirstById<SyncTimeScaleEffect>(EExtraEffectId.SyncTimeScaleEffect) != null)
					{
						return;
					}
					BuffDefinition buffDefinition = BuffController.Instance.CreateDynamicBuffRef();
					buffDefinition.Desc = "SummonedSkillUtil.HitStopSync";
					buffDefinition.OnlyLocalAdd = true;
					buffDefinition.HasBuffEffect = true;
					buffDefinition.EffectInfos = new ExtraEffectParameters[1]
					{
						new ExtraEffectParameters
						{
							ExtraEffectId = EExtraEffectId.SyncTimeScaleEffect
						}
					};
					HitStopBuffHandle = component.AddBuffInner(-3L, buffDefinition, component2.CreatureDataId, 1, null, (ApplyGEType)0, null, null, ActiveBuffConfigs.USE_INTERNAL_DURATION, null, -1, buffDefinition.Desc, fromServer: false, isIterable: true, isServerOrder: false, null);
					HitStopBuffComp = component;
					if (!IsCurrent() || SkillEnded)
					{
						StopHitStopSync();
						return;
					}
					if (HitStopBuffHandle == -1)
					{
						HitStopBuffComp = null;
						LogSummonWarning("顿帧同步创建失败", "动态Buff未添加成功");
						return;
					}
					HitStopDeathCallback = (int entityId) =>
					{
						if (entityId == ((ObjectBase)Entity).Id || entityId == ((ObjectBase)Summoner).Id)
						{
							StopHitStopSync();
						}
					};
					EventSystem.Instance.Add(EEventName.CharOnRoleDead, HitStopDeathCallback);
					return;
				}
			}
		}
		LogSummonWarning("跳过顿帧同步", "实体相同或缺少有效的Buff、顿帧组件");
	}

	private void StopHitStopSync()
	{
		if (HitStopDeathCallback != null)
		{
			EventSystem.Instance.Remove(EEventName.CharOnRoleDead, HitStopDeathCallback);
			HitStopDeathCallback = null;
		}
		int hitStopBuffHandle = HitStopBuffHandle;
		CharacterBuffComponent hitStopBuffComp = HitStopBuffComp;
		HitStopBuffHandle = -1;
		HitStopBuffComp = null;
		if (hitStopBuffHandle != -1 && hitStopBuffComp != null && ((EntityComponent)hitStopBuffComp).Valid && hitStopBuffComp.GetBuffByHandle(hitStopBuffHandle) != null)
		{
			hitStopBuffComp.RemoveBuffByHandle(hitStopBuffHandle, -1, "SummonedSkillUtil.StopHitStopSync");
		}
	}

	private void LogSummonWarning(string stage, string reason)
	{
		Log instance = Log.Instance;
		string text = Config.Reason + "." + stage;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("伴生物Id", ((ObjectBase)Entity).Id);
		buffer[1] = ("召唤者Id", ((ObjectBase)Summoner).Id);
		buffer[2] = ("技能Id", SkillId);
		buffer[3] = ("技能消息Id", SkillMessageId);
		buffer[4] = ("原因", reason);
		instance.Warn((ELogModule)35, (ELogAuthor)115, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	private void StartSkillListeners()
	{
		StartSkillEndListener();
		StartSummonerSkillEndListener();
		StartSkillTakeoverListeners();
	}

	private void StartSkillEndListener()
	{
		if (SkillEndCallback != null)
		{
			return;
		}
		if (Config.HideOnSkillEnd)
		{
			SkillInterruptCallback = (int entityId, int skillId) =>
			{
				if (IsCurrent() && entityId == ((ObjectBase)Entity).Id && skillId == SkillId && !SkillEnded)
				{
					SkillInterrupted = true;
				}
			};
			EventSystem.Instance.AddWithTarget(Entity, EEventName.CharInterruptSkill, SkillInterruptCallback);
		}
		SkillEndCallback = (int entityId, int skillId) =>
		{
			if (entityId == ((ObjectBase)Entity).Id && skillId == SkillId && !SkillEnded && CheckActive())
			{
				if (IsSkillReplaced())
				{
					Clear();
				}
				else
				{
					Skill? skill = Skills.GetSkill(SkillId);
					if (skill == null || !skill.Active)
					{
						SummonSkillEnded(IsNaturalSkillEnd());
					}
				}
			}
		};
		EventSystem.Instance.AddWithTarget(Entity, EEventName.OnSkillEnd, SkillEndCallback);
	}

	private bool IsNaturalSkillEnd()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!SkillInterrupted)
		{
			Skill? skill = Skills.GetSkill(SkillId);
			if (skill == null)
			{
				return false;
			}
			return skill.EndSkillInfo?.Reason == (Nullable)0;
		}
		return false;
	}

	private void StartSummonerSkillEndListener()
	{
		if (SummonerSkill == null || SummonerEndCallback != null)
		{
			return;
		}
		SummonerEndCallback = (int entityId, int skillId) =>
		{
			if (IsCurrent() && entityId == ((ObjectBase)Summoner).Id && skillId == SummonerSkill.SkillId)
			{
				OnSummonerSkillEnded();
			}
		};
		EventSystem.Instance.AddWithTarget(Summoner, EEventName.OnSkillEnd, SummonerEndCallback);
	}

	private void StartSkillTakeoverListeners()
	{
		if (SkillStartCallback != null || RemoteSkillStartCallback != null || RemoteSkillInterruptCallback != null)
		{
			return;
		}
		SkillStartCallback = (int entityId, int skillId, bool _) =>
		{
			OnSkillStarted(entityId, skillId);
		};
		RemoteSkillStartCallback = (int entityId, int skillId) =>
		{
			OnSkillStarted(entityId, skillId);
		};
		EventSystem.Instance.AddWithTarget(Entity, EEventName.CharUseSkill, SkillStartCallback);
		if (PresentationOnly && Config.HideOnSkillEnd)
		{
			RemoteSkillInterruptCallback = (int entityId, int _) =>
			{
				if (IsCurrent() && Started && !SkillEnded && entityId == ((ObjectBase)Entity).Id)
				{
					Skill? skill = Skills.GetSkill(SkillId);
					if (skill != null && skill.Active)
					{
						SkillInterrupted = true;
					}
				}
			};
			EventSystem.Instance.AddWithTarget(Entity, EEventName.CharUseSkillRemote, RemoteSkillInterruptCallback);
		}
		EventSystem.Instance.AddWithTarget(Entity, EEventName.CharUseSkillRemote, RemoteSkillStartCallback);
	}

	private void OnSkillStarted(int entityId, int skillId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (entityId != ((ObjectBase)Entity).Id)
		{
			return;
		}
		bool num;
		if (!PresentationOnly)
		{
			num = !CheckActive();
		}
		else
		{
			if (!IsCurrent() || !((ObjectBase)Entity).Valid)
			{
				return;
			}
			num = !((ObjectBase)Summoner).Valid;
		}
		if (num)
		{
			return;
		}
		if (PresentationOnly && Actor.IsAutonomousProxy)
		{
			Clear();
		}
		else if (PresentationOnly)
		{
			if (skillId == SkillId)
			{
				UniTaskExtensions.Forget(ConfirmSimulatedSkillStartNextFrame());
			}
			else
			{
				Clear();
			}
		}
		else if (IsSkillReplaced())
		{
			Clear();
		}
		else if (skillId == SkillId)
		{
			long? skillMessageId = SkillMessageId;
			if (!skillMessageId.HasValue)
			{
				SkillMessageId = Skills.GetSkill(SkillId)?.CombatMessageId;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CConfirmSimulatedSkillStartNextFrame_003Ed__94))]
	private UniTask ConfirmSimulatedSkillStartNextFrame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CConfirmSimulatedSkillStartNextFrame_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConfirmSimulatedSkillStartNextFrame_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AcceptSimulatedSkillStart()
	{
		if (PresentationOnly && !Started && IsCurrent())
		{
			Skills.GetSkill(SkillId)?.EndSkillInfo?.Reset();
			Started = true;
			StartSkillEndListener();
			SimulatedSkillStartCompletion?.TrySetResult(true);
		}
	}

	private void SummonSkillEnded(bool naturalEnd)
	{
		SkillEnded = true;
		StopHitStopSync();
		StopBlend();
		if (Config.HideOnSkillEnd & naturalEnd)
		{
			ScheduleHide();
		}
		bool flag = !HideScheduled && Config.HideOnSummonerSkillEnd && SummonerEndCallback != null;
		StopConditionListeners(flag);
		StopMontageListener();
		if (!HideScheduled && !flag)
		{
			Clear();
		}
	}

	private void OnSummonerSkillEnded()
	{
		if (PresentationOnly && !Started && Config.HideOnSummonerSkillEnd)
		{
			Clear();
		}
		else if (!SummonerEnded && Config.HideOnSummonerSkillEnd)
		{
			SummonerEnded = true;
			ScheduleHide();
		}
	}

	private void CheckTags()
	{
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (IsCurrent() && Started && !SkillEnded && !TagTriggered && component != null && (Config.AnyTag ? component.HasAnyTag(Tags) : component.HasAllTag(Tags)) != Config.ReverseTagCondition)
		{
			TagTriggered = true;
			ScheduleHide();
		}
	}

	private void CheckDistance()
	{
		if (CheckActive() && Started && !SkillEnded && !HideScheduled)
		{
			SummonedSkillConfig config = Config;
			double num = (config.IgnoreZ ? Vector.Dist2D(Actor.ActorLocationProxy, SummonerActor.ActorLocationProxy) : Vector.Distance(Actor.ActorLocationProxy, SummonerActor.ActorLocationProxy));
			if (SkillBehaviorMisc.Compare(config.DistanceComparison, (float)num, config.Distance, config.DistanceRangeMin, config.DistanceRangeMax) != config.ReverseDistanceCondition)
			{
				ScheduleHide();
			}
		}
	}

	private void StartHideConditions()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		if (HideScheduled)
		{
			StartHideTimer();
		}
		if (!SkillEnded && Config.HideOnTagCondition && Tags.Count > 0)
		{
			TagCallback = (int _, bool _) =>
			{
				CheckTags();
			};
			BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
			foreach (int tag in Tags)
			{
				component?.AddTagAddOrRemoveListener(tag, TagCallback);
			}
			CheckTags();
		}
		if (!IsCurrent() || SkillEnded || !Config.HideOnDistanceCondition || HideScheduled)
		{
			return;
		}
		CheckDistance();
		if (IsCurrent() && !HideScheduled && !SkillEnded)
		{
			DistanceTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				CheckDistance();
			}), 100f, 1f, (Stat)null, "SummonedSkillUtil.Distance", true);
			SetTimerPaused(DistanceTimer, TickSystem.Instance.IsSetPaused);
		}
	}

	private void StopDistanceCheck()
	{
		TimerHandle? distanceTimer = DistanceTimer;
		if (distanceTimer != null)
		{
			distanceTimer.Remove();
		}
		DistanceTimer = null;
	}

	private void ScheduleHide()
	{
		if (IsCurrent() && !HideScheduled)
		{
			HideScheduled = true;
			StopDistanceCheck();
			if (Started)
			{
				StartHideTimer();
			}
		}
	}

	private void StartHideTimer()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		if (HideTimer == null && IsCurrent())
		{
			float num = Config.SkillEndHideDelay * 1000f;
			HideTimer = ((num <= 0f) ? TimerSystem.Instance.Next((TTimerAction)Hide, (Stat)null, "SummonedSkillUtil.Hide") : TimerSystem.Instance.Delay((TTimerAction)Hide, Math.Max(20f, num), (Stat)null, "SummonedSkillUtil.Hide", false, 1f));
			SetTimerPaused(HideTimer, TickSystem.Instance.IsSetPaused);
		}
		void Hide(float _)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			HideTimer = null;
			UniTaskExtensions.Forget(HideSummon());
		}
	}

	private void SetTimerPaused(TimerHandle? timer, bool paused)
	{
		if (timer != null && timer.Valid() && timer.IsPause() != paused)
		{
			if (paused)
			{
				timer.Pause();
			}
			else
			{
				timer.Resume();
			}
		}
	}

	private void StopConditionListeners(bool keepSummonerListener = false)
	{
		if (SkillInterruptCallback != null)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharInterruptSkill, SkillInterruptCallback);
			SkillInterruptCallback = null;
		}
		if (SkillEndCallback != null)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.OnSkillEnd, SkillEndCallback);
			SkillEndCallback = null;
		}
		if (!keepSummonerListener && SummonerEndCallback != null)
		{
			EventSystem.Instance.RemoveWithTarget(Summoner, EEventName.OnSkillEnd, SummonerEndCallback);
			SummonerEndCallback = null;
		}
		StopDistanceCheck();
		if (TagCallback == null)
		{
			return;
		}
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		foreach (int tag in Tags)
		{
			component?.RemoveTagAddOrRemoveListener(tag, TagCallback);
		}
		TagCallback = null;
	}

	private void TickBlend(float delta)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckActive())
		{
			return;
		}
		if (IsActorAttached())
		{
			StopBlend();
			return;
		}
		BlendElapsed += (double)delta / 1000.0;
		float num = (float)Math.Clamp(BlendElapsed / (double)BlendTime, 0.0, 1.0);
		Actor.SetActorLocationAndRotation(UKismetMathLibrary.D_VLerp(StartLocation, Location, (double)num), UKismetMathLibrary.RLerp(StartRotation, Rotation, num, true), "SummonedSkillUtil");
		if (num >= 1f)
		{
			StopBlend();
		}
	}

	private bool IsActorAttached()
	{
		USceneComponent rootComponent = ((AActor)Actor.Actor).RootComponent;
		if (rootComponent == null)
		{
			return false;
		}
		USceneComponent attachParent = rootComponent.GetAttachParent();
		return ((attachParent != null) ? new bool?(((UnrealObject)attachParent).IsValid()) : ((bool?)null)) == true;
	}

	private void StopBlend()
	{
		BlendTime = 0f;
		if (BlendTicker != null)
		{
			TickSystem.Instance.Remove(BlendTicker.Id);
			BlendTicker = null;
		}
	}

	private void StopMontageListener()
	{
		if (MontageStartedCallback != null)
		{
			UAnimInstance? animInstance = AnimInstance;
			if (animInstance != null)
			{
				animInstance.OnMontageStarted.Remove(MontageStartedCallback);
			}
			MontageStartedCallback = null;
		}
	}

	private void TakeSlotAttachTransition()
	{
		if (SummonedSkillUtil.TryTakeSlotAttachTransition(Entity, Actor, out var handle))
		{
			if (PendingActorHandle.HasValue)
			{
				Actor.EnableActor(handle);
				return;
			}
			PendingActorComp = Actor;
			PendingActorHandle = handle;
			PendingActorIsSilentTransition = true;
		}
	}

	private bool HoldPendingActor()
	{
		if (!IsCurrent())
		{
			return false;
		}
		if (!PendingActorHandle.HasValue)
		{
			CharacterActorComponent actor = Actor;
			PendingActorHandle = actor.DisableActor("SummonedSkillUtil.WaitSkillStart");
			PendingActorComp = actor;
			if (!IsCurrent())
			{
				SummonedSkillSession session = GetSession();
				if (session != null && !session.PendingActorHandle.HasValue)
				{
					session.PendingActorComp = actor;
					session.PendingActorHandle = PendingActorHandle;
					session.PendingActorIsSilentTransition = PendingActorIsSilentTransition;
					PendingActorComp = null;
					PendingActorHandle = null;
					PendingActorIsSilentTransition = false;
				}
				ReleasePendingActor();
				return false;
			}
		}
		return true;
	}

	private void SetStartingEntityEnable(bool enable, string reason)
	{
		if (IsCurrent())
		{
			bool valueOrDefault = EntityEnableBeforeStart == true;
			if (!EntityEnableBeforeStart.HasValue)
			{
				valueOrDefault = !Entity.HasDisableKey((EEntityDisableKey)2);
				EntityEnableBeforeStart = valueOrDefault;
			}
			EntityEnableDuringStart = enable;
			CreatureController.Instance.SetEntityEnable(Entity, enable, reason, sync: true);
		}
	}

	private void ReleasePendingActor()
	{
		CharacterActorComponent pendingActorComp = PendingActorComp;
		int? pendingActorHandle = PendingActorHandle;
		PendingActorComp = null;
		PendingActorHandle = null;
		PendingActorIsSilentTransition = false;
		if (pendingActorComp != null && ((EntityComponent)pendingActorComp).Valid && pendingActorHandle.HasValue)
		{
			pendingActorComp.EnableActor(pendingActorHandle.Value);
		}
	}

	[AsyncStateMachine(typeof(_003CPrepareStartEffect_003Ed__114))]
	private UniTask PrepareStartEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareStartEffect_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareStartEffect_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FTransformDouble GetEffectTransform(USkeletalMeshComponent mesh)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble result = ((USceneComponent)mesh).D_K2_GetComponentToWorld();
		FVectorDouble val = UKismetMathLibrary.Conv_VectorToVectorDouble(Config.EffectLocationOffset);
		FVectorDouble val2 = result.TransformPosition(ref val);
		result.SetLocation(ref val2);
		return result;
	}

	private void PlayPresentation(bool ending)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCurrent() || !((ObjectBase)Entity).Valid)
		{
			return;
		}
		int effectHandle = ((!ending) ? PreparedEffectHandle : 0);
		if (!ending)
		{
			PreparedEffectHandle = 0;
		}
		EndPresentationStarted = ending;
		ClearPresentation();
		EffectHandle = effectHandle;
		if (!IsCurrent())
		{
			ClearPresentation();
			return;
		}
		SummonedSkillConfig config = Config;
		PD_CharacterControllerData_C pD_CharacterControllerData_C = (ending ? config.EndMaterial : config.StartMaterial);
		try
		{
			CharacterActorComponent actor = Actor;
			USkeletalMeshComponent skeletalMesh = actor.SkeletalMesh;
			PresentationRenderComp = actor.Actor.CharRenderingComponent;
			if (pD_CharacterControllerData_C != null && ((UnrealObject)pD_CharacterControllerData_C).IsValid())
			{
				if (ending && (pD_CharacterControllerData_C.DataType == TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Runtime) || pD_CharacterControllerData_C.DataType == TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Manual)))
				{
					LogSummonWarning("结束材质配置错误", "EndMaterial需使用Timeline类型，Runtime/Manual不会自动结束，本轮跳过结束材质");
				}
				else
				{
					MaterialHandle = (int)(PresentationRenderComp?.AddMaterialControllerDataWithAnimObject((UObject?)(object)pD_CharacterControllerData_C, skeletalMesh) ?? 0f);
				}
			}
			if (!IsCurrent())
			{
				ClearPresentation();
			}
			else if (!ending)
			{
				PlayPresentationEffect(ending: false);
			}
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("伴生物Id", ((ObjectBase)Entity).Id);
			buffer[1] = ("技能Id", SkillId);
			buffer[2] = ("结束表现", ending);
			instance.ErrorWithStack((ELogModule)35, (ELogAuthor)115, "SummonedSkillUtil.播放材质失败", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void PlayPresentationEffect(bool ending)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCurrent() || !((ObjectBase)Entity).Valid)
		{
			return;
		}
		TSoftObjectPtr<UEffectModelBase>? val = (ending ? Config.EndEffect : Config.StartEffect);
		string text = ((val != null) ? ((FSoftObjectPtr)val).ToAssetPathName() : null);
		try
		{
			CharacterActorComponent actor = Actor;
			USkeletalMeshComponent skeletalMesh = actor.SkeletalMesh;
			if (skeletalMesh == null || !((UnrealObject)skeletalMesh).IsValid() || string.IsNullOrEmpty(text) || !(text != "None"))
			{
				return;
			}
			SkeletalMeshEffectContext context = new SkeletalMeshEffectContext(((ObjectBase)Entity).Id)
			{
				SkeletalMeshComp = skeletalMesh
			};
			string path = actor.GetReplaceEffect(text) ?? text;
			EffectHandle = (ending ? EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)skeletalMesh, new Nullable(GetEffectTransform(skeletalMesh)), path, "SummonedSkillUtil", context, EEffectType.Scene, null, null, null, prepare: false, forceCreateActor: true) : EffectHandle);
			if (!IsCurrent())
			{
				ClearPresentation();
			}
			else if (EffectHandle != 0 && EffectSystem.Instance.IsValid(EffectHandle))
			{
				if (!ending)
				{
					EffectSystem.Instance.ReplayEffect(EffectHandle, "SummonedSkillUtil.StartPresentation", new Nullable(GetEffectTransform(skeletalMesh)));
					EffectSystem.Instance.GetEffectActor(EffectHandle).K2_AttachToComponent((USceneComponent?)(object)skeletalMesh, FNameUtil.NONE, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
				}
				EffectSystem.Instance.ForceCheckPendingInit(EffectHandle);
			}
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("伴生物Id", ((ObjectBase)Entity).Id);
			buffer[1] = ("技能Id", SkillId);
			buffer[2] = ("结束表现", ending);
			buffer[3] = ("特效", text);
			instance.ErrorWithStack((ELogModule)35, (ELogAuthor)115, "SummonedSkillUtil.播放特效失败", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private UniTask<bool> WaitEndMaterial()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCurrent())
		{
			return UniTask.FromResult<bool>(false);
		}
		CharRenderingComponent presentationRenderComp = PresentationRenderComp;
		int materialHandle = MaterialHandle;
		if (materialHandle <= 0 || presentationRenderComp == null || !((UnrealObject)presentationRenderComp).IsValid() || !Entity.Active || ((AActor)Actor.Actor).bHidden)
		{
			return UniTask.FromResult<bool>(true);
		}
		UniTaskCompletionSource<bool> completion = new UniTaskCompletionSource<bool>();
		EndMaterialCompletion = completion;
		EndMaterialCallback = (int handle) =>
		{
			if (handle == materialHandle && EndMaterialCompletion == completion)
			{
				StopEndMaterialListener();
				MaterialHandle = 0;
				EndMaterialCompletion = null;
				completion.TrySetResult(true);
			}
		};
		EventSystem.Instance.AddWithTarget(presentationRenderComp, EEventName.OnRemoveMaterialController, EndMaterialCallback);
		if (!presentationRenderComp.IsMaterialControllerDataValid(materialHandle))
		{
			EndMaterialCallback?.Invoke(materialHandle);
		}
		return completion.Task;
	}

	private void StopEndMaterialListener()
	{
		if (EndMaterialCallback != null && PresentationRenderComp != null)
		{
			EventSystem.Instance.RemoveWithTarget(PresentationRenderComp, EEventName.OnRemoveMaterialController, EndMaterialCallback);
		}
		EndMaterialCallback = null;
	}

	private void ClearPresentation()
	{
		UniTaskCompletionSource<bool>? endMaterialCompletion = EndMaterialCompletion;
		EndMaterialCompletion = null;
		StopEndMaterialListener();
		UniTaskCompletionSource<bool>? preparedEffectCompletion = PreparedEffectCompletion;
		PreparedEffectCompletion = null;
		int preparedEffectHandle = PreparedEffectHandle;
		PreparedEffectHandle = 0;
		if (preparedEffectHandle != 0)
		{
			EffectSystem.Instance.StopEffectById(preparedEffectHandle, "SummonedSkillUtil.ClearPreparedEffect", immediately: true, true);
		}
		if (MaterialHandle != 0)
		{
			CharRenderingComponent? presentationRenderComp = PresentationRenderComp;
			if (presentationRenderComp != null && ((UnrealObject)presentationRenderComp).IsValid())
			{
				PresentationRenderComp.RemoveMaterialControllerData(MaterialHandle);
			}
			MaterialHandle = 0;
		}
		PresentationRenderComp = null;
		if (EffectHandle != 0)
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "SummonedSkillUtil.ClearPresentation", immediately: true, true);
			EffectHandle = 0;
		}
		preparedEffectCompletion?.TrySetResult(false);
		endMaterialCompletion?.TrySetResult(false);
	}
}
