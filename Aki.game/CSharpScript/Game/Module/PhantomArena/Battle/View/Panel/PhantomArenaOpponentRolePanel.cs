using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.PhantomArena.Battle.Area.Hand;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.Opponent;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Field;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaOpponentRolePanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int RoleItem = 0;

		public const int GamepadSkillItem = 1;

		public const int GamepadFieldItem = 2;

		public const int SkillItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGamepadSkillItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

		public IPhantomArenaSkillData skillData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0161;
				}
				if (!Info.Instance.IsInTouch())
				{
					phantomArenaOpponentRolePanel.GamepadSkillItem = new PhantomArenaSkill();
					phantomArenaOpponentRolePanel.GamepadSkillItem.ViewProxy = phantomArenaOpponentRolePanel.ParentArea.ViewProxy;
					phantomArenaOpponentRolePanel.ParentArea.ViewProxy.CanvasManager.AddAreaCanvas(phantomArenaOpponentRolePanel.GamepadSkillItem);
					UniTask val2;
					if (Info.Instance.IsInGamepad())
					{
						val2 = phantomArenaOpponentRolePanel.GamepadSkillItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaOpponentRolePanel.GetItem(1)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGamepadSkillItem_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00f1;
					}
					val2 = phantomArenaOpponentRolePanel.GamepadSkillItem.CreateByActorAsync(((UActorComponent)phantomArenaOpponentRolePanel.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGamepadSkillItem_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0161;
				}
				UUIItem? item = phantomArenaOpponentRolePanel.GetItem(1);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_0168:
				phantomArenaOpponentRolePanel.GamepadSkillItem.Refresh(skillData);
				goto end_IL_000e;
				IL_00f1:
				val.GetResult();
				goto IL_0168;
				IL_0161:
				val.GetResult();
				goto IL_0168;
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
	private struct _003CCreateSkillItem_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

		public IPhantomArenaSkillData skillData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						phantomArenaOpponentRolePanel.SkillItem = new PhantomArenaSkill();
						phantomArenaOpponentRolePanel.SkillItem.ViewProxy = phantomArenaOpponentRolePanel.ParentArea.ViewProxy;
						phantomArenaOpponentRolePanel.ParentArea.ViewProxy.CanvasManager.AddAreaCanvas(phantomArenaOpponentRolePanel.SkillItem);
						UniTask val;
						if (!Info.Instance.IsInGamepad())
						{
							val = phantomArenaOpponentRolePanel.SkillItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaOpponentRolePanel.GetItem(3)).GetOwner());
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillItem_003Ed__10>(ref val2, ref this);
								return;
							}
							goto IL_00cd;
						}
						val = phantomArenaOpponentRolePanel.SkillItem.CreateByActorAsync(((UActorComponent)phantomArenaOpponentRolePanel.GetItem(3)).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillItem_003Ed__10>(ref val2, ref this);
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
					goto IL_0144;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00cd;
				IL_00cd:
				val2.GetResult();
				goto IL_0144;
				IL_0144:
				phantomArenaOpponentRolePanel.SkillItem.Refresh(skillData);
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
	private struct _003CInitGamepadFieldItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				if (!PhantomArenaBattleModel.Instance.IsOldBvb)
				{
					if (!Info.Instance.IsInTouch())
					{
						phantomArenaOpponentRolePanel.GamepadFieldItem = new PhantomArenaFieldItem();
						phantomArenaOpponentRolePanel.GamepadFieldItem.SetPointerEnterCallback(phantomArenaOpponentRolePanel.FieldPointerEnter);
						phantomArenaOpponentRolePanel.GamepadFieldItem.SetPointerExitCallback(phantomArenaOpponentRolePanel.ParentArea.ViewProxy.FieldPointerExit);
						UniTask val2 = phantomArenaOpponentRolePanel.GamepadFieldItem.CreateByActorAsync(((UActorComponent)phantomArenaOpponentRolePanel.GetItem(2)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGamepadFieldItem_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00dc;
					}
					phantomArenaOpponentRolePanel.GetItem(2).SetUIActive(false);
				}
				else
				{
					phantomArenaOpponentRolePanel.GetItem(2).SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00dc:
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
	private struct _003CInitRoleHpTween_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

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
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaOpponentRolePanel.RoleHpTween = new PhantomArenaRoleHpTween();
					UniTask val = phantomArenaOpponentRolePanel.RoleHpTween.InitCurveDamage();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleHpTween_003Ed__14>(ref val2, ref this);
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
	private struct _003CInitRoleItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaOpponentRolePanel.RoleItem = new PhantomArenaRoleItem();
					phantomArenaOpponentRolePanel.RoleItem.IsOwn = false;
					phantomArenaOpponentRolePanel.RoleItem.RegisterViewProxy(phantomArenaOpponentRolePanel.ParentArea.ViewProxy);
					UniTask val = phantomArenaOpponentRolePanel.RoleItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaOpponentRolePanel.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleItem_003Ed__13>(ref val2, ref this);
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
				int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
				PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(challengeId);
				phantomArenaOpponentRolePanel.RoleItem.RefreshHeadIcon(phantomBattleChallengeConfig.NpcHead);
				phantomArenaOpponentRolePanel.RoleItem.SetBarActive(isOwn: false);
				phantomArenaOpponentRolePanel.InitLifeNum();
				phantomArenaOpponentRolePanel.RefreshTask();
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
	private struct _003CInitSkillItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f3;
				}
				int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
				PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
				List<IPhantomArenaSkillData> list = new List<IPhantomArenaSkillData>();
				for (int i = 0; i < phantomBattleChallenge.GetNpcChallengeSkillIdBytes().Length; i++)
				{
					int skillId = phantomBattleChallenge.GetNpcChallengeSkillIdBytes()[i];
					PhantomArenaSkillData item = new PhantomArenaSkillData
					{
						IsOwn = false,
						SkillId = skillId,
						IsPassive = true,
						Icon = ((i < phantomBattleChallenge.NpcSkillIconList().Length) ? phantomBattleChallenge.NpcSkillIconList()[i] : string.Empty),
						SkillName = ((i < phantomBattleChallenge.NpcSkillNameList().Length) ? phantomBattleChallenge.NpcSkillNameList()[i] : string.Empty),
						SkillDesc = ((i < phantomBattleChallenge.NpcSkillDescList().Length) ? phantomBattleChallenge.NpcSkillDescList()[i] : string.Empty),
						SkillDescParams = ((i < phantomBattleChallenge.NpcSkillDescParamsList().Length) ? new List<string>(phantomBattleChallenge.NpcSkillDescParamsList()[i].ArrayString()) : new List<string>()),
						CostConsume = 0
					};
					list.Add(item);
				}
				if (list.Count > 0)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaOpponentRolePanel.CreateSkillItem(list[0]),
						phantomArenaOpponentRolePanel.CreateGamepadSkillItem(list[0])
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillItem_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_01f3;
				}
				UUIItem? item2 = phantomArenaOpponentRolePanel.GetItem(3);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				UUIItem? item3 = phantomArenaOpponentRolePanel.GetItem(1);
				if (item3 != null)
				{
					item3.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_01f3:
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						phantomArenaOpponentRolePanel.InitRoleItem(),
						phantomArenaOpponentRolePanel.InitSkillItem(),
						phantomArenaOpponentRolePanel.InitGamepadFieldItem(),
						phantomArenaOpponentRolePanel.InitRoleHpTween()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
	private struct _003CPlayBeHitEffect_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOpponentRolePanel _003C_003E4__this;

		public int damage;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOpponentRolePanel phantomArenaOpponentRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaOpponentRolePanel.PlayHpTween();
					UniTask val = phantomArenaOpponentRolePanel.RoleItem.PlayBeHitEffect(damage);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBeHitEffect_003Ed__25>(ref val2, ref this);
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

	protected OpponentArea ParentArea;

	protected PhantomArenaRoleItem RoleItem;

	protected PhantomArenaSkill SkillItem;

	protected PhantomArenaSkill GamepadSkillItem;

	protected PhantomArenaFieldItem GamepadFieldItem;

	protected PhantomArenaRoleHpTween RoleHpTween;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CInitGamepadFieldItem_003Ed__8))]
	protected UniTask InitGamepadFieldItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGamepadFieldItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGamepadFieldItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FieldPointerEnter(PhantomArenaFieldData fieldData, UUIItem attachItem)
	{
		ParentArea.ViewProxy.FieldPointerEnter(fieldData, attachItem, isGamepad: true);
	}

	[AsyncStateMachine(typeof(_003CCreateSkillItem_003Ed__10))]
	protected UniTask CreateSkillItem(IPhantomArenaSkillData skillData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSkillItem_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.skillData = skillData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSkillItem_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateGamepadSkillItem_003Ed__11))]
	protected UniTask CreateGamepadSkillItem(IPhantomArenaSkillData skillData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGamepadSkillItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.skillData = skillData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGamepadSkillItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSkillItem_003Ed__12))]
	protected UniTask InitSkillItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleItem_003Ed__13))]
	private UniTask InitRoleItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleHpTween_003Ed__14))]
	private UniTask InitRoleHpTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleHpTween_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleHpTween_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoleHpTween.SetRoleItem(RoleItem);
		RoleItem.SetBarActive(isOwn: true);
	}

	protected override void OnBeforeDestroy()
	{
		RoleHpTween.Clear();
	}

	private void InitLifeNum()
	{
		int battleStatusValue = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		int battleStatusValue2 = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		PhantomArenaBattleModel.Instance.OpponentData.SetPrevShowLife(battleStatusValue);
		RoleItem.RefreshLifeNum(battleStatusValue, battleStatusValue2);
	}

	public void RefreshAll(bool isFromWorldDone)
	{
		if (isFromWorldDone)
		{
			InitLifeNum();
		}
		else
		{
			RefreshShieldNum();
			TryDoLifeChangeShow();
		}
		RefreshTask();
	}

	public void RefreshLifeNumWithEffect()
	{
		int battleStatusValue = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		int battleStatusValue2 = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		PhantomArenaBattleModel.Instance.OpponentData.SetPrevShowLife(battleStatusValue);
		RoleItem.PlayHpEffect(battleStatusValue);
		RoleItem.RefreshLifeNum(battleStatusValue, battleStatusValue2);
	}

	public void TryDoLifeChangeShow()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		int oldLife = PhantomArenaBattleModel.Instance.OpponentData.PrevShowLife;
		int lifeNum = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		if (oldLife == lifeNum)
		{
			return;
		}
		int maxLifeNum = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		PhantomArenaBattleModel.Instance.OpponentData.SetPrevShowLife(lifeNum);
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RoleHpTween.PlayHpTween(oldLife, lifeNum, maxLifeNum);
			if (oldLife > lifeNum)
			{
				RoleItem.PlayHitAnim();
			}
		}), 300f, (Stat)null, (string)null, true, 1f);
	}

	public void PlayHpTween()
	{
		int prevShowLife = PhantomArenaBattleModel.Instance.OpponentData.PrevShowLife;
		int battleStatusValue = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		if (prevShowLife != battleStatusValue)
		{
			int battleStatusValue2 = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
			PhantomArenaBattleModel.Instance.OpponentData.SetPrevShowLife(battleStatusValue);
			RoleHpTween.PlayHpTween(prevShowLife, battleStatusValue, battleStatusValue2);
		}
	}

	public void RefreshShieldNum()
	{
		int battleBattleAttr = PhantomArenaBattleModel.Instance.OpponentData.GetBattleBattleAttr((PhantomBattleCardAttr)5);
		RoleItem.RefreshShieldNum(battleBattleAttr);
	}

	public void RefreshTask()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaCardTaskData taskData = PhantomArenaBattleModel.Instance.OpponentData.TaskData;
		if (taskData == null || taskData.IsAllFinish)
		{
			RoleItem.SetPhantomBtnActive(isActive: false);
			return;
		}
		RoleItem.SetPhantomBtnActive(isActive: true);
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(taskData.TaskCardConfigId);
		RoleItem.RefreshMonsterIcon(phantomBattleCardConfig.TaskBg);
	}

	[AsyncStateMachine(typeof(_003CPlayBeHitEffect_003Ed__25))]
	public UniTask PlayBeHitEffect(int damage)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBeHitEffect_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.damage = damage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBeHitEffect_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegisterBattleArea(OpponentArea area)
	{
		ParentArea = area;
	}

	public void SwitchFieldState(bool active)
	{
		GamepadFieldItem?.SetFieldItemActive(active);
	}

	public void RefreshSkillState()
	{
		SkillItem?.SetActive(!Info.Instance.IsInGamepad());
		GamepadSkillItem?.SetActive(Info.Instance.IsInGamepad());
	}

	public void RefreshField()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaFieldItem gamepadFieldItem = GamepadFieldItem;
		if (gamepadFieldItem != null)
		{
			UniTaskExtensions.Forget(gamepadFieldItem.Refresh(PhantomArenaBattleModel.Instance.OpponentData.FieldData));
		}
	}

	public UUIItem GetRoleRootItem()
	{
		return RoleItem.GetRootItem();
	}
}
