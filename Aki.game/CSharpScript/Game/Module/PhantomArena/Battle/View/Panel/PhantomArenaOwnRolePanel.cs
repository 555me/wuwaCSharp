using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.PhantomArena.Battle.Area;
using CSharpScript.Game.Module.PhantomArena.Battle.Area.Hand;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Field;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaOwnRolePanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int RoleItem = 0;

		public const int SkillItemTwo = 1;

		public const int SkillItemOne = 2;

		public const int GamepadFieldItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitGamepadFieldItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOwnRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOwnRolePanel phantomArenaOwnRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011e;
				}
				if (!PhantomArenaBattleModel.Instance.IsOldBvb)
				{
					if (!Info.Instance.IsInTouch())
					{
						phantomArenaOwnRolePanel.GamepadFieldItem = new PhantomArenaFieldItem();
						phantomArenaOwnRolePanel.GamepadFieldItem.SetInteractClickCallback(phantomArenaOwnRolePanel.ParentArea.ViewProxy.FieldInteractClick);
						phantomArenaOwnRolePanel.GamepadFieldItem.SetFinishSkillInteractCallback(phantomArenaOwnRolePanel.ParentArea.ViewProxy.FieldFinishSkillInteract);
						phantomArenaOwnRolePanel.GamepadFieldItem.SetPointerEnterCallback(phantomArenaOwnRolePanel.FieldPointerEnter);
						phantomArenaOwnRolePanel.GamepadFieldItem.SetPointerExitCallback(phantomArenaOwnRolePanel.ParentArea.ViewProxy.FieldPointerExit);
						UniTask val2 = phantomArenaOwnRolePanel.GamepadFieldItem.CreateByActorAsync(((UActorComponent)phantomArenaOwnRolePanel.GetItem(3)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGamepadFieldItem_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_011e;
					}
					phantomArenaOwnRolePanel.GetItem(3).SetUIActive(false);
				}
				else
				{
					phantomArenaOwnRolePanel.GetItem(3).SetUIActive(false);
				}
				goto end_IL_000e;
				IL_011e:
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
	private struct _003CInitRoleHpTween_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOwnRolePanel _003C_003E4__this;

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
			PhantomArenaOwnRolePanel phantomArenaOwnRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaOwnRolePanel.RoleHpTween = new PhantomArenaRoleHpTween();
					UniTask val = phantomArenaOwnRolePanel.RoleHpTween.InitCurveDamage();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleHpTween_003Ed__10>(ref val2, ref this);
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
	private struct _003CInitRoleItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOwnRolePanel _003C_003E4__this;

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
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOwnRolePanel phantomArenaOwnRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaOwnRolePanel.RoleItem = new PhantomArenaRoleItem();
					phantomArenaOwnRolePanel.RoleItem.IsOwn = true;
					phantomArenaOwnRolePanel.RoleItem.RegisterViewProxy(phantomArenaOwnRolePanel.ParentArea.ViewProxy);
					UniTask val = phantomArenaOwnRolePanel.RoleItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaOwnRolePanel.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleItem_003Ed__11>(ref val2, ref this);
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
				int roleId = PhantomArenaBattleModel.Instance.OwnData.RoleId;
				PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
				phantomArenaOwnRolePanel.RoleItem.RefreshHeadIcon(phantomBattleCardRole.RoleHeadTexture);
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

		public PhantomArenaOwnRolePanel _003C_003E4__this;

		public bool needShow;

		public UUIItem uiItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOwnRolePanel phantomArenaOwnRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				if (num != 1)
				{
					PhantomArenaSkill phantomArenaSkill = new PhantomArenaSkill
					{
						ViewProxy = phantomArenaOwnRolePanel.ParentArea.ViewProxy
					};
					phantomArenaOwnRolePanel.ParentArea.ViewProxy.CanvasManager.AddAreaCanvas(phantomArenaSkill);
					phantomArenaOwnRolePanel.SkillList.Add(phantomArenaSkill);
					UniTask val2;
					if (needShow)
					{
						val2 = phantomArenaSkill.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillItem_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00c1;
					}
					val2 = phantomArenaSkill.CreateByActorAsync(((UActorComponent)uiItem).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillItem_003Ed__12>(ref val, ref this);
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
				goto end_IL_000e;
				IL_00c1:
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
	private struct _003CInitSkillList_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOwnRolePanel _003C_003E4__this;

		private List<IPhantomArenaSkillData> _003CskillDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaOwnRolePanel phantomArenaOwnRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int roleId = PhantomArenaBattleModel.Instance.OwnData.RoleId;
					PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
					_003CskillDataList_003E5__2 = new List<IPhantomArenaSkillData>();
					Span<int> passiveSkillIdBytes = phantomBattleCardRole.GetPassiveSkillIdBytes();
					for (int i = 0; i < passiveSkillIdBytes.Length; i++)
					{
						int skillId = passiveSkillIdBytes[i];
						PhantomArenaSkillData item = new PhantomArenaSkillData
						{
							IsOwn = true,
							SkillId = skillId,
							IsPassive = true,
							Icon = ((i < phantomBattleCardRole.PassiveSkillIconList().Length) ? phantomBattleCardRole.PassiveSkillIconList()[i] : string.Empty),
							SkillName = ((i < phantomBattleCardRole.PassiveSkillNameList().Length) ? phantomBattleCardRole.PassiveSkillNameList()[i] : string.Empty),
							SkillDesc = ((i < phantomBattleCardRole.PassiveSkillDescList().Length) ? phantomBattleCardRole.PassiveSkillDescList()[i] : string.Empty),
							SkillDescParams = ((phantomBattleCardRole.PassiveSkillDescParamsList() != null && phantomBattleCardRole.PassiveSkillDescParamsList().Length > i) ? new List<string>(phantomBattleCardRole.PassiveSkillDescParamsList()[i].ArrayString()) : new List<string>()),
							CostConsume = 0
						};
						_003CskillDataList_003E5__2.Add(item);
					}
					Span<int> activeSkillIdBytes = phantomBattleCardRole.GetActiveSkillIdBytes();
					for (int j = 0; j < activeSkillIdBytes.Length; j++)
					{
						int num2 = activeSkillIdBytes[j];
						PhantomBattleSkill phantomBattleSkillConfig = PhantomArenaConfig.Instance.GetPhantomBattleSkillConfig(num2);
						PhantomArenaSkillData item2 = new PhantomArenaSkillData
						{
							IsOwn = true,
							SkillId = num2,
							IsPassive = false,
							Icon = ((j < phantomBattleCardRole.SkillIconList().Length) ? phantomBattleCardRole.SkillIconList()[j] : string.Empty),
							SkillName = ((j < phantomBattleCardRole.SkillNameList().Length) ? phantomBattleCardRole.SkillNameList()[j] : string.Empty),
							SkillDesc = ((j < phantomBattleCardRole.SkillDescList().Length) ? phantomBattleCardRole.SkillDescList()[j] : string.Empty),
							SkillDescParams = ((phantomBattleCardRole.SkillDescParamsList() != null && phantomBattleCardRole.SkillDescParamsList().Length > j) ? new List<string>(phantomBattleCardRole.SkillDescParamsList()[j].ArrayString()) : new List<string>()),
							CostConsume = phantomBattleSkillConfig.CostConsume
						};
						_003CskillDataList_003E5__2.Add(item2);
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaOwnRolePanel.InitSkillItem(phantomArenaOwnRolePanel.GetItem(2), _003CskillDataList_003E5__2.Count > 0),
						phantomArenaOwnRolePanel.InitSkillItem(phantomArenaOwnRolePanel.GetItem(1), _003CskillDataList_003E5__2.Count > 1)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillList_003Ed__13>(ref val2, ref this);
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
				if (_003CskillDataList_003E5__2.Count > 0)
				{
					phantomArenaOwnRolePanel.SkillList[0].Refresh(_003CskillDataList_003E5__2[0]);
				}
				if (_003CskillDataList_003E5__2.Count > 1)
				{
					phantomArenaOwnRolePanel.SkillList[1].Refresh(_003CskillDataList_003E5__2[1]);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskillDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskillDataList_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaOwnRolePanel _003C_003E4__this;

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
			PhantomArenaOwnRolePanel phantomArenaOwnRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						phantomArenaOwnRolePanel.InitRoleItem(),
						phantomArenaOwnRolePanel.InitSkillList(),
						phantomArenaOwnRolePanel.InitRoleHpTween(),
						phantomArenaOwnRolePanel.InitGamepadFieldItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

		public PhantomArenaOwnRolePanel _003C_003E4__this;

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
			PhantomArenaOwnRolePanel phantomArenaOwnRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaOwnRolePanel.PlayHpTween();
					UniTask val = phantomArenaOwnRolePanel.RoleItem.PlayBeHitEffect(damage);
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

	protected PhantomArenaOwnArea ParentArea;

	protected PhantomArenaRoleItem RoleItem;

	protected bool IsFourCostShowInFirstTime;

	protected PhantomArenaRoleHpTween RoleHpTween;

	protected List<PhantomArenaSkill> SkillList = new List<PhantomArenaSkill>();

	protected PhantomArenaFieldItem GamepadFieldItem;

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

	[AsyncStateMachine(typeof(_003CInitRoleHpTween_003Ed__10))]
	protected UniTask InitRoleHpTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleHpTween_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleHpTween_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleItem_003Ed__11))]
	protected UniTask InitRoleItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSkillItem_003Ed__12))]
	protected UniTask InitSkillItem(UUIItem uiItem, bool needShow)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.needShow = needShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSkillList_003Ed__13))]
	protected UniTask InitSkillList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillList_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillList_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoleHpTween.SetRoleItem(RoleItem);
		RoleItem.SetBarActive(isOwn: true);
		InitAll();
	}

	protected override void OnBeforeDestroy()
	{
		RoleHpTween.Clear();
	}

	private void InitAll()
	{
		InitLifeNum();
		RefreshTask();
		RefreshSkillEffect();
	}

	private void InitLifeNum()
	{
		int battleStatusValue = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		int battleStatusValue2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		PhantomArenaBattleModel.Instance.OwnData.SetPrevShowLife(battleStatusValue);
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
		RefreshSkillEffect();
	}

	public void RefreshLifeNumWithEffect()
	{
		int battleStatusValue = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		int battleStatusValue2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		RoleItem.PlayHpEffect(battleStatusValue);
		RoleItem.RefreshLifeNum(battleStatusValue, battleStatusValue2);
	}

	public void TryDoLifeChangeShow()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		int oldLife = PhantomArenaBattleModel.Instance.OwnData.PrevShowLife;
		int lifeNum = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		if (oldLife == lifeNum)
		{
			return;
		}
		int maxLifeNum = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		PhantomArenaBattleModel.Instance.OwnData.SetPrevShowLife(lifeNum);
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
		int prevShowLife = PhantomArenaBattleModel.Instance.OwnData.PrevShowLife;
		int battleStatusValue = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		if (prevShowLife != battleStatusValue)
		{
			int battleStatusValue2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
			PhantomArenaBattleModel.Instance.OwnData.SetPrevShowLife(battleStatusValue);
			RoleHpTween.PlayHpTween(prevShowLife, battleStatusValue, battleStatusValue2);
		}
	}

	public void RefreshShieldNum()
	{
		int battleBattleAttr = PhantomArenaBattleModel.Instance.OwnData.GetBattleBattleAttr((PhantomBattleCardAttr)5);
		RoleItem.RefreshShieldNum(battleBattleAttr);
	}

	public void RefreshTask()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaCardTaskData taskData = PhantomArenaBattleModel.Instance.OwnData.TaskData;
		if (taskData == null || taskData.IsAllFinish)
		{
			RoleItem.SetPhantomBtnActive(isActive: false);
			return;
		}
		RoleItem.SetPhantomBtnActive(IsFourCostShowInFirstTime);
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

	public void ActiveIsFourCostShowInFirstTime()
	{
		IsFourCostShowInFirstTime = true;
		RoleItem.ShowPhantomBtn();
	}

	public void RefreshSkillEffect()
	{
		foreach (PhantomArenaSkill skill in SkillList)
		{
			skill.RefreshSkillEffect();
		}
	}

	public void RegisterBattleArea(PhantomArenaOwnArea area)
	{
		ParentArea = area;
	}

	public void SwitchFieldState(bool active)
	{
		GamepadFieldItem?.SetFieldItemActive(active);
	}

	public void RefreshField()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaFieldItem gamepadFieldItem = GamepadFieldItem;
		if (gamepadFieldItem != null)
		{
			UniTaskExtensions.Forget(gamepadFieldItem.Refresh(PhantomArenaBattleModel.Instance.OwnData.FieldData));
		}
	}

	public UUIItem GetRoleRootItem()
	{
		return RoleItem.GetRootItem();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "Task")
		{
			return RoleItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
