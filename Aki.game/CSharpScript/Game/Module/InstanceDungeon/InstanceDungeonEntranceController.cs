using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.MechaSync;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonEntranceController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterEntrance_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int entranceId;

		public int entranceEntityId;

		public Action cb;

		public InstanceDungeonEntranceController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceController instanceDungeonEntranceController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (entranceId == 0)
					{
						Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "副本入口打开错误", new ReadOnlySpan<(string, object)>(("entranceId", (object)entranceId)));
						result = false;
					}
					else
					{
						int instanceDungeonEntranceFlowId = InstanceDungeonEntranceConfig.Instance.GetInstanceDungeonEntranceFlowId(entranceId);
						InstanceDungeonEntranceModel.Instance.EntranceEntityId = entranceEntityId;
						if (cb != null)
						{
							instanceDungeonEntranceController.RegisterDungeonEntranceRestoreCb(cb);
						}
						if (instanceDungeonEntranceFlowId == 3)
						{
							result = false;
						}
						else
						{
							if (instanceDungeonEntranceFlowId != 4)
							{
								if (instanceDungeonEntranceFlowId == 7)
								{
									val = BossRushController.Instance.OpenDefaultBossRushView().GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterEntrance_003Ed__31>(ref val, ref this);
										return;
									}
									goto IL_0112;
								}
								if (instanceDungeonEntranceFlowId == 5)
								{
									val = TowerController.Instance.OpenTowerView().GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterEntrance_003Ed__31>(ref val, ref this);
										return;
									}
									goto IL_0183;
								}
								if ((instanceDungeonEntranceFlowId == 10 || instanceDungeonEntranceFlowId == 13) ? true : false)
								{
									InstanceDungeonEntranceModel.Instance.EntranceId = entranceId;
									val = instanceDungeonEntranceController.StartEntranceFlow().GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterEntrance_003Ed__31>(ref val, ref this);
										return;
									}
									goto IL_0211;
								}
								InstanceDungeonEntranceModel.Instance.EntranceId = entranceId;
								val = instanceDungeonEntranceController.StartEntranceFlow().GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterEntrance_003Ed__31>(ref val, ref this);
									return;
								}
								break;
							}
							result = false;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0112;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0183;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0211;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0183:
					result = val.GetResult();
					goto end_IL_000e;
					IL_0112:
					result = val.GetResult();
					goto end_IL_000e;
					IL_0211:
					result = val.GetResult();
					goto end_IL_000e;
				}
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
	private struct _003CEnterInstanceDungeon_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool useLastEnterRoleList;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
				if (instanceId != 0)
				{
					val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, useLastEnterRoleList ? InstanceDungeonModel.Instance.LastEnterRoleList : BattleTeamModel.Instance.OwnRoleConfigIdList.Item1, InstanceDungeonEntranceModel.Instance.EntranceId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterInstanceDungeon_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00dc;
				}
				Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "进入副本失败，副本Id不存在", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
				result = false;
				goto end_IL_0007;
				IL_00dc:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CEnterInstanceDungeonByAutoRole_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033a;
				}
				int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
				if (instanceId == 0)
				{
					Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "请求进入副本失败，副本Id不存在", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
					result = false;
				}
				else
				{
					Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
					if (!config.HasValue)
					{
						Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "请求进入副本失败，副本不存在", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
						result = false;
					}
					else
					{
						bool flag = false;
						InstanceDungeon value = config.Value;
						int trialRoleFormation = value.TrialRoleFormation;
						if (trialRoleFormation != 0)
						{
							Nullable trialRoleConfig = InstanceDungeonConfig.Instance.GetTrialRoleConfig(trialRoleFormation);
							if (trialRoleConfig.HasValue)
							{
								InstanceTrialRoleConfig value2 = trialRoleConfig.Value;
								int num2;
								if (value2.MaleFormationLength > 0)
								{
									value2 = trialRoleConfig.Value;
									num2 = ((value2.FemaleFormationLength > 0) ? 1 : 0);
								}
								else
								{
									num2 = 0;
								}
								bool flag2 = (byte)num2 != 0;
								value2 = trialRoleConfig.Value;
								flag = value2.OnlyTrial & flag2;
							}
						}
						int entranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
						if (flag)
						{
							val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, new List<int>(1) { 0 }, entranceId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterInstanceDungeonByAutoRole_003Ed__38>(ref val, ref this);
								return;
							}
							goto IL_0194;
						}
						value = config.Value;
						int fightFormationId = value.FightFormationId;
						Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
						if (!fightFormationConfig.HasValue)
						{
							Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "副本没有编队配置", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
							result = false;
						}
						else
						{
							FightFormation value3 = fightFormationConfig.Value;
							int[] array = value3.AutoRole();
							if (array.Length != 0)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("instanceId", instanceId);
								buffer[1] = ("autoRoleGroupIdList", array);
								instance.Info((ELogModule)105, (ELogAuthor)16, "请求进入副本跳过编队，并且配置了自动上阵角色", (ReadOnlySpan<(string, object)>)buffer);
								List<int> list = new List<int>();
								int[] array2 = array;
								foreach (int id in array2)
								{
									list.Add(RoleConfig.Instance.GetTrialRoleIdConfigByGroupId(id));
								}
								val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, list, entranceId).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterInstanceDungeonByAutoRole_003Ed__38>(ref val, ref this);
									return;
								}
								goto IL_033a;
							}
							Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "请求进入副本失败，自动上阵角色列表为空", new ReadOnlySpan<(string, object)>(("autoRoleGroupIdList", (object)array)));
							result = false;
						}
					}
				}
				goto end_IL_0007;
				IL_033a:
				result = val.GetResult();
				goto end_IL_0007;
				IL_0194:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CEnterMatchInstRequest_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					EnterMatchInstRequest val = new EnterMatchInstRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)23906, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CEnterMatchInstRequest_003Ed__56>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EnterMatchInstResponse val3 = (EnterMatchInstResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)24150, null, showToScreen: true, InstanceDungeonEntranceModel.Instance.IsNeedErrorCodeForEnterInstance);
					result = false;
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.OnLeaveTeam);
					result = true;
				}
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
	private struct _003CInstEntranceDetailRequest_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int entranceId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected I4, but got Unknown
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					InstEntranceDetailRequest val = new InstEntranceDetailRequest();
					val.EntranceId = entranceId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)21268, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CInstEntranceDetailRequest_003Ed__50>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				InstEntranceDetailResponse val3 = (InstEntranceDetailResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)25046);
					result = false;
				}
				else
				{
					InstanceDungeonEntranceModel.Instance.EntranceInstanceIdList.Clear();
					InstanceDungeonEntranceModel.Instance.ClearDungeonArchiveInfo();
					IEnumerator<InstDetailEntry> enumerator = val3.InstDetailEntryList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							InstDetailEntry current = enumerator.Current;
							InstanceDungeonEntranceModel.Instance.EntranceInstanceIdList.Add(current.InstId);
							InstanceDungeonEntranceModel.Instance.SetInstanceResetTime(current.InstId, current.ResetTime);
							InstanceDungeonEntranceModel.Instance.SetDungeonArchiveInfo(current.InstId, (int)current.ArchiveType);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					InstanceDungeonEntranceModel.Instance.EntranceEndTime = val3.LimitEndTime;
					result = true;
				}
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
	private struct _003CKickMatchTeamPlayerRequest_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int playerId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					KickMatchTeamPlayerRequest val = new KickMatchTeamPlayerRequest();
					val.PlayerId = playerId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22595, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CKickMatchTeamPlayerRequest_003Ed__54>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				KickMatchTeamPlayerResponse val3 = (KickMatchTeamPlayerResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)25493);
					result = false;
				}
				else
				{
					result = true;
				}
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
	private struct _003CLeaveInstanceDungeon_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public InstanceDungeonEntranceController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceController instanceDungeonEntranceController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = instanceDungeonEntranceController.LeaveInstanceDungeonRequest((LeaveInstWay)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveInstanceDungeon_003Ed__39>(ref val, ref this);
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
	private struct _003CLeaveInstanceDungeonRequest_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LeaveInstWay leaveWay;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LeaveInstRequest val = LeaveInstRequest.Create();
					val.Way = leaveWay;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28048, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CLeaveInstanceDungeonRequest_003Ed__40>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LeaveInstResponse val3 = (LeaveInstResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)22285);
					result = false;
				}
				else
				{
					InstanceDungeonModel.Instance.LastEnterRoleList = null;
					result = true;
				}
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
	private struct _003CLeaveMatchTeamRequest_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LeaveMatchTeamRequest val = new LeaveMatchTeamRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)23480, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CLeaveMatchTeamRequest_003Ed__53>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LeaveMatchTeamResponse val3 = (LeaveMatchTeamResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)18300);
					result = false;
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.OnLeaveTeam);
					result = true;
				}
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
	private struct _003CMatchChangeReadyRequest_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isReady;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MatchChangeReadyRequest val = new MatchChangeReadyRequest();
					val.IsReady = isReady;
					val2 = Net.Instance.CallAsync((ERequestMessageId)15187, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CMatchChangeReadyRequest_003Ed__52>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchChangeReadyResponse val3 = (MatchChangeReadyResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)15341);
					result = false;
				}
				else
				{
					int value = PlayerInfoModel.Instance.GetId().Value;
					InstanceDungeonModel.Instance.SetPrewarPlayerReadyState(value, isReady);
					EventSystem.Instance.Emit(EEventName.PrewarReadyChanged, value, isReady);
					result = true;
				}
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
	private struct _003CMatchChangeRoleRequest_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<int> roleId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected Obj, but got Unknown
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected Obj, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MatchChangeRoleRequest val = new MatchChangeRoleRequest();
					val.RoleId.Add((IEnumerable<int>)roleId);
					val.TowerDefencePhantomId.Add((IEnumerable<int>)TowerDefenseController.Instance.BuildPhantomIdListByOwnRoleCfgIdList(roleId));
					List<int>.Enumerator enumerator = roleId.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							val.SkillBranchId.Add(RoleModel.Instance.GetRoleCurrentBranchId(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val.RoleContext = new MatchChangeRoleContext();
					val.RoleContext.AbyssCtx = DangoAbyssModel.Instance.GetMatchDangoRoleOwnData(PlayerInfoModel.Instance.GetId().Value, roleId);
					val2 = Net.Instance.CallAsync((ERequestMessageId)27819, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CMatchChangeRoleRequest_003Ed__51>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchChangeRoleResponse val3 = (MatchChangeRoleResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)24141);
					result = false;
				}
				else
				{
					result = true;
				}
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
	private struct _003COpenInstanceDungeonFailView_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public InstanceDungeonEntranceController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceController instanceDungeonEntranceController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015d;
				}
				if (!GameModeController.Instance.IsInInstance())
				{
					result = false;
				}
				else if (RoguelikeModel.Instance.CheckInRoguelike())
				{
					result = false;
				}
				else if (LordGymController.Instance.IsInLordGymDungeon())
				{
					result = false;
				}
				else if (ActivityMechaSyncController.Instance.IsInMechaSyncDungeon())
				{
					result = false;
				}
				else if (AdamSmasherController.Instance.IsInAdamSmasherDungeon())
				{
					result = false;
				}
				else
				{
					List<IRewardExploreConfirmButton> buttonInfoList = instanceDungeonEntranceController.InitSettleViewButtonList(isSuccess: false);
					if (!UiManager.Instance.IsViewShow(EUiViewName.InstanceDungeonFailView) && !GameModeModel.Instance.IsMulti)
					{
						List<IRewardExploreBar> exploreBarDataList = instanceDungeonEntranceController.InitBarData();
						CustomPromise<bool> customPromise = new CustomPromise<bool>();
						ItemRewardController.Instance.OpenExploreRewardView(3005, isSuccess: false, null, null, exploreBarDataList, buttonInfoList, null, instanceDungeonEntranceController.BuildRechallengeToggleData(isSuccess: false, 0), null, null, (bool isSuccess) =>
						{
							customPromise.SetResult(isSuccess);
						});
						val = customPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenInstanceDungeonFailView_003Ed__78>(ref val, ref this);
							return;
						}
						goto IL_015d;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_015d:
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
	private struct _003COpenThirdPartyMessageBox_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ESdkPrivilege privilege;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = KuroSdkController.Instance.OpenMessageBox(PlayerInfoModel.Instance.GetThirdPartyUserId(), (ESdkMessageBoxMode)3, (ESdkMessageBoxType)6, privilege).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenThirdPartyMessageBox_003Ed__97>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRestartInstanceDungeon_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool rechallengeInInst;

		public InstanceDungeonEntranceController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceController instanceDungeonEntranceController = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = InstanceDungeonController.Instance.SingleInstReChallengeRequest(rechallengeInInst).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRestartInstanceDungeon_003Ed__41>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (result)
				{
					instanceDungeonEntranceController.OnRestartInstanceDungeonSuccess();
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CSetMatchTeamMatchFlagRequest_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isMatch;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SetMatchTeamMatchFlagRequest val = new SetMatchTeamMatchFlagRequest();
					val.IsMatch = isMatch;
					val2 = Net.Instance.CallAsync((ERequestMessageId)15851, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSetMatchTeamMatchFlagRequest_003Ed__55>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SetMatchTeamMatchFlagResponse val3 = (SetMatchTeamMatchFlagResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)22359);
					result = false;
				}
				else
				{
					result = true;
				}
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
	private struct _003CStartEntranceFlow_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public InstanceDungeonEntranceController _003C_003E4__this;

		private InstanceDungeonEntranceFlowBase _003Cflow_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceController instanceDungeonEntranceController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				int entranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
				_003Cflow_003E5__2 = InstanceDungeonEntranceConfig.Instance.GetInstanceDungeonEntranceFlow(entranceId);
				if (_003Cflow_003E5__2 != null)
				{
					val = instanceDungeonEntranceController.InstEntranceDetailRequest(entranceId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartEntranceFlow_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				result = false;
				goto end_IL_000e;
				IL_0095:
				bool result2 = val.GetResult();
				_003Cflow_003E5__2.Start();
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cflow_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cflow_003E5__2 = null;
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
	private struct _003CStartMatchRequestAsync_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public InstanceDungeonEntranceController _003C_003E4__this;

		public bool checkSubpack;

		public int instanceId;

		public bool inviteTeamWorld;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Invalid comparison between Unknown and I4
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			InstanceDungeonEntranceController instanceDungeonEntranceController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				}
				if (KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Multiplayer))
				{
					val = KuroSdkController.Instance.GetCommunicationRestrictedAsync(PlayerInfoModel.Instance.GetThirdPartyAccountId()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CStartMatchRequestAsync_003Ed__60>(ref val, ref this);
						return;
					}
					goto IL_00ba;
				}
				Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "多人在线权限不足，拒绝申请", default(ReadOnlySpan<(string, object)>));
				UniTaskExtensions.Forget(instanceDungeonEntranceController.OpenThirdPartyMessageBox(ESdkPrivilege.Multiplayer));
				result = false;
				goto end_IL_000e;
				IL_00ba:
				if ((int)val.GetResult() == 1)
				{
					ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("CommunicationRectricted", (string)null));
					UniTaskExtensions.Forget(instanceDungeonEntranceController.OpenThirdPartyMessageBox(ESdkPrivilege.Communications));
					result = false;
				}
				else if (!GameModeModel.Instance.IsMulti && !OnlineController.Instance.CheckPlatformCanopen())
				{
					result = false;
				}
				else if (checkSubpack && !SubPackageDownLoadModel.Instance.CheckOnlineHaveSubPackage())
				{
					result = false;
				}
				else
				{
					StartMatchRequest val2 = new StartMatchRequest();
					val2.InstId = instanceId;
					val2.InstEnterId = InstanceDungeonEntranceModel.Instance.EntranceId;
					val2.IsInviteTeammate = inviteTeamWorld;
					InstanceDungeonEntranceModel.Instance.SetMatchingId(instanceId);
					Net.Instance.Call((ERequestMessageId)23309, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0019: Unknown result type (might be due to invalid IL or missing references)
						StartMatchResponse val3 = (StartMatchResponse)msg;
						if (val3 != null)
						{
							if ((int)val3.ErrorCode != 0)
							{
								ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)18729);
							}
							else
							{
								InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Matching);
								EventSystem.Instance.Emit(EEventName.OnMatchingBegin);
							}
						}
					}), 0);
					result = true;
				}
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

	private const int ONE_SECONDS = 1000;

	private const int INSTANCE_SUCCESS = 3004;

	private const int INSTANCE_FAIL = 3005;

	private const int INSTANCE_SUCCESS_NO_REWARD = 3007;

	private const int SETTLE_TYPE_ONETIME = 1;

	private const int SETTLE_TYPE_ROLETRIAL = 2;

	private const int SETTLE_TYPE_NONE = 3;

	public const int SETTLE_TYPE_MATERIALS = 4;

	private const int SETTLE_TYPE_CLOSE = 5;

	private InstSettleNotify? SettleCache;

	public bool LimitOpenView = true;

	private string? PowerIconPath;

	private bool IsShowSettlePower;

	private bool IsShowSettleSuccess;

	public bool IsSettleExternalProcess;

	private readonly Dictionary<EInstanceEntranceSubViewType, Func<IInstanceDungeonEntranceAbility>> InstanceSubViewCache = new Dictionary<EInstanceEntranceSubViewType, Func<IInstanceDungeonEntranceAbility>>();

	public int HandleTipsExitMatchId;

	public bool HandleExitMatch;

	private static InstanceDungeonEntranceController? _Instance;

	public static InstanceDungeonEntranceController Instance => _Instance;

	protected override bool OnInit()
	{
		PowerIconPath = InventoryConfig.Instance.GetItemConfigData(5).IconSmall;
		RegisterInstanceSubViewBuilder();
		return true;
	}

	protected override bool OnClear()
	{
		SettleCache = null;
		PowerIconPath = null;
		UnRegisterInstanceSubViewBuilder();
		return true;
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.All, OpenViewLimit, "InstanceDungeonEntranceController.OpenViewLimit");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.All, OpenViewLimit);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnline);
		EventSystem.Instance.Add(EEventName.OnPowerChanged, (Action)OnPowerChanged);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, TeleportComplete);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnline);
		EventSystem.Instance.Remove(EEventName.OnPowerChanged, (Action)OnPowerChanged);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, TeleportComplete);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28232, (Action<IMessage, CallbackStatus>)InstDataNotify);
		Net.Instance.Register((ENotifyMessageId)19538, (Action<IMessage, CallbackStatus>)InstFirstPassNotify);
		Net.Instance.Register((ENotifyMessageId)23797, (Action<IMessage, CallbackStatus>)UpdateEnterInfoNotify);
		Net.Instance.Register((ENotifyMessageId)25954, (Action<IMessage, CallbackStatus>)MatchFailNotify);
		Net.Instance.Register((ENotifyMessageId)28891, (Action<IMessage, CallbackStatus>)MatchTeamNotify);
		Net.Instance.Register((ENotifyMessageId)15710, (Action<IMessage, CallbackStatus>)MatchingNotify);
		Net.Instance.Register((ENotifyMessageId)20981, (Action<IMessage, CallbackStatus>)MatchTeamStateNotify);
		Net.Instance.Register((ENotifyMessageId)24709, (Action<IMessage, CallbackStatus>)MatchConfirmNotify);
		Net.Instance.Register((ENotifyMessageId)25188, (Action<IMessage, CallbackStatus>)MatchChangeRoleNotify);
		Net.Instance.Register((ENotifyMessageId)22176, (Action<IMessage, CallbackStatus>)MatchChangeReadyNotify);
		Net.Instance.Register((ENotifyMessageId)15526, (Action<IMessage, CallbackStatus>)LeaveMatchTeamNotify);
		Net.Instance.Register((ENotifyMessageId)19023, (Action<IMessage, CallbackStatus>)EnterMatchTeamNotify);
		Net.Instance.Register((ENotifyMessageId)25370, (Action<IMessage, CallbackStatus>)TeamMatchFlagNotify);
		Net.Instance.Register((ENotifyMessageId)22336, (Action<IMessage, CallbackStatus>)EntranceStateNotify);
		Net.Instance.Register((ENotifyMessageId)26493, (Action<IMessage, CallbackStatus>)InstSettleNotify);
		Net.Instance.Register((ENotifyMessageId)20374, (Action<IMessage, CallbackStatus>)TeamMatchInviteNotify);
		Net.Instance.Register((ENotifyMessageId)16871, (Action<IMessage, CallbackStatus>)StartMatchNotify);
		Net.Instance.Register((ENotifyMessageId)22745, (Action<IMessage, CallbackStatus>)CancelMatchNotify);
		Net.Instance.Register((ENotifyMessageId)17012, (Action<IMessage, CallbackStatus>)TeamMatchAcceptInviteNotify);
		Net.Instance.Register((ENotifyMessageId)28606, (Action<IMessage, CallbackStatus>)TeamMatchInviteRetToHostNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28232);
		Net.Instance.UnRegister((ENotifyMessageId)19538);
		Net.Instance.UnRegister((ENotifyMessageId)23797);
		Net.Instance.UnRegister((ENotifyMessageId)25954);
		Net.Instance.UnRegister((ENotifyMessageId)28891);
		Net.Instance.UnRegister((ENotifyMessageId)15710);
		Net.Instance.UnRegister((ENotifyMessageId)20981);
		Net.Instance.UnRegister((ENotifyMessageId)24709);
		Net.Instance.UnRegister((ENotifyMessageId)25188);
		Net.Instance.UnRegister((ENotifyMessageId)22176);
		Net.Instance.UnRegister((ENotifyMessageId)15526);
		Net.Instance.UnRegister((ENotifyMessageId)19023);
		Net.Instance.UnRegister((ENotifyMessageId)25370);
		Net.Instance.UnRegister((ENotifyMessageId)22336);
		Net.Instance.UnRegister((ENotifyMessageId)26493);
		Net.Instance.UnRegister((ENotifyMessageId)20374);
		Net.Instance.UnRegister((ENotifyMessageId)16871);
		Net.Instance.UnRegister((ENotifyMessageId)22745);
		Net.Instance.UnRegister((ENotifyMessageId)28606);
	}

	private void RegisterInstanceSubViewBuilder()
	{
		InstanceSubViewCache.Add(EInstanceEntranceSubViewType.MowingRisk, () => new MowingRiskInstanceView());
	}

	private void UnRegisterInstanceSubViewBuilder()
	{
		InstanceSubViewCache.Clear();
	}

	private void OnWorldDone()
	{
		IsShowSettlePower = false;
		if (SettleCache != null)
		{
			InstSettleNotify((IMessage?)(object)SettleCache, null);
			SettleCache = null;
		}
	}

	private void WorldDoneAndCloseLoading()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (HandleExitMatch)
		{
			HandleExitMatch = false;
			LeaveMatchTeamRequest();
		}
		if (HandleTipsExitMatchId != 0)
		{
			InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(HandleTipsExitMatchId).Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.MapName, (string)null);
			ScrollingTipsController.Instance.ShowTipsById("CancelMatch", (localTextNew == null) ? Array.Empty<object>() : new object[1] { localTextNew });
			HandleTipsExitMatchId = 0;
		}
	}

	private void OnPowerChanged()
	{
		if (IsShowSettlePower)
		{
			List<IRewardExploreConfirmButton> buttonList = InitSettleViewButtonList(IsShowSettleSuccess);
			ItemRewardController.Instance.SetButtonList(buttonList);
			int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
			int? instancePowerCost = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(instanceId);
			if (PowerModel.Instance.IsPowerEnough(instancePowerCost) && UiManager.Instance.IsViewOpen(EUiViewName.ConfirmBoxView))
			{
				UiManager.Instance.CloseView(EUiViewName.ConfirmBoxView);
			}
		}
	}

	private void TeleportComplete(TeleportContext? teleportContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (HandleExitMatch)
		{
			HandleExitMatch = false;
			LeaveMatchTeamRequest();
		}
	}

	private void OnLeaveOnline()
	{
		InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Default);
		EventSystem.Instance.Emit(EEventName.OnMatchingChange);
	}

	[AsyncStateMachine(typeof(_003CEnterEntrance_003Ed__31))]
	public UniTask<bool> EnterEntrance(int entranceId, int entranceEntityId = 0, Action? cb = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterEntrance_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.entranceId = entranceId;
		obj.entranceEntityId = entranceEntityId;
		obj.cb = cb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterEntrance_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartEntranceFlow_003Ed__32))]
	private UniTask<bool> StartEntranceFlow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartEntranceFlow_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartEntranceFlow_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ContinueEntranceFlow()
	{
		int entranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
		InstanceDungeonEntranceConfig.Instance.GetInstanceDungeonEntranceFlow(entranceId)?.Flow();
	}

	public void RevertEntranceFlowStep()
	{
		int entranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
		if (entranceId != 0)
		{
			InstanceDungeonEntranceConfig.Instance.GetInstanceDungeonEntranceFlow(entranceId)?.RevertStep();
		}
	}

	public void RestartEntranceFlow()
	{
		int entranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
		if (entranceId != 0)
		{
			InstanceDungeonEntranceConfig.Instance.GetInstanceDungeonEntranceFlow(entranceId)?.Start();
		}
	}

	public void OnEditBattleViewClose()
	{
		InstanceDungeonEntranceConfig.Instance.OnEditBattleViewClose();
	}

	[AsyncStateMachine(typeof(_003CEnterInstanceDungeon_003Ed__37))]
	public UniTask<bool> EnterInstanceDungeon(bool useLastEnterRoleList = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterInstanceDungeon_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.useLastEnterRoleList = useLastEnterRoleList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterInstanceDungeon_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnterInstanceDungeonByAutoRole_003Ed__38))]
	public UniTask<bool> EnterInstanceDungeonByAutoRole()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterInstanceDungeonByAutoRole_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterInstanceDungeonByAutoRole_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLeaveInstanceDungeon_003Ed__39))]
	public UniTask<bool> LeaveInstanceDungeon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveInstanceDungeon_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveInstanceDungeon_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLeaveInstanceDungeonRequest_003Ed__40))]
	public UniTask<bool> LeaveInstanceDungeonRequest(LeaveInstWay leaveWay = (LeaveInstWay)0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveInstanceDungeonRequest_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.leaveWay = leaveWay;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveInstanceDungeonRequest_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRestartInstanceDungeon_003Ed__41))]
	public UniTask<bool> RestartInstanceDungeon(bool rechallengeInInst = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRestartInstanceDungeon_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.rechallengeInInst = rechallengeInInst;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestartInstanceDungeon_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRestartInstanceDungeonSuccess()
	{
		IsShowSettlePower = false;
	}

	private bool GetRechallengeInInst(int instId)
	{
		instId = 0;
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.InstRechallengeCache);
		if (player != null && player.TryGetValue(instId, out var value))
		{
			return value;
		}
		return true;
	}

	private void SetRechallengeInInst(int instId, bool rechallengeInInst)
	{
		instId = 0;
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.InstRechallengeCache) ?? new Dictionary<int, bool>();
		dictionary[instId] = rechallengeInInst;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.InstRechallengeCache, dictionary);
	}

	private bool CanRechallengeInInst(bool isSuccess, int instId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!isSuccess || GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.CanRechallenge;
	}

	internal bool GetCurrentRechallengeInInst()
	{
		bool isSuccess = InstanceDungeonModel.Instance.InstanceFinishSuccess == EInstanceFinishState.Success;
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (!CanRechallengeInInst(isSuccess, instanceId))
		{
			return false;
		}
		return GetRechallengeInInst(instanceId);
	}

	private bool CanSettleRechallengeInInst(bool isSuccess, int settleType, int instId)
	{
		if (settleType != 4)
		{
			return false;
		}
		return CanRechallengeInInst(isSuccess, instId);
	}

	private bool GetSettleRechallengeInInst(bool isSuccess, int settleType, int instId)
	{
		if (!CanSettleRechallengeInInst(isSuccess, settleType, instId))
		{
			return false;
		}
		return GetRechallengeInInst(instId);
	}

	private IRewardExploreToggle? BuildRechallengeToggleData(bool isSuccess, int settleType)
	{
		int instId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (!CanSettleRechallengeInInst(isSuccess, settleType, instId))
		{
			return null;
		}
		return new RewardExploreToggleData
		{
			DescriptionTextId = "Istance_Loadingmode",
			DefaultOn = GetRechallengeInInst(instId),
			OnToggleClick = (EToggleState state) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				bool flag = (int)state == 1;
				SetRechallengeInInst(instId, flag);
				ScrollingTipsController.Instance.ShowTipsByTextId(flag ? "Istance_LoadingmodeOpen_tips" : "Istance_LoadingmodeClose_tips");
			}
		};
	}

	[AsyncStateMachine(typeof(_003CInstEntranceDetailRequest_003Ed__50))]
	public UniTask<bool> InstEntranceDetailRequest(int entranceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInstEntranceDetailRequest_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.entranceId = entranceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInstEntranceDetailRequest_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMatchChangeRoleRequest_003Ed__51))]
	public UniTask<bool> MatchChangeRoleRequest(List<int> roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMatchChangeRoleRequest_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMatchChangeRoleRequest_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMatchChangeReadyRequest_003Ed__52))]
	public UniTask<bool> MatchChangeReadyRequest(bool isReady)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMatchChangeReadyRequest_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.isReady = isReady;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMatchChangeReadyRequest_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLeaveMatchTeamRequest_003Ed__53))]
	public UniTask<bool> LeaveMatchTeamRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveMatchTeamRequest_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveMatchTeamRequest_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CKickMatchTeamPlayerRequest_003Ed__54))]
	public UniTask<bool> KickMatchTeamPlayerRequest(int playerId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CKickMatchTeamPlayerRequest_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.playerId = playerId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CKickMatchTeamPlayerRequest_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetMatchTeamMatchFlagRequest_003Ed__55))]
	public UniTask<bool> SetMatchTeamMatchFlagRequest(bool isMatch)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSetMatchTeamMatchFlagRequest_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.isMatch = isMatch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetMatchTeamMatchFlagRequest_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnterMatchInstRequest_003Ed__56))]
	public UniTask<bool> EnterMatchInstRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterMatchInstRequest_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterMatchInstRequest_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckInstanceShieldView(string viewName)
	{
		if (!LimitOpenView)
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId == 0)
		{
			return false;
		}
		return InstanceDungeonConfig.Instance.CheckViewShield(instanceId, (EUiViewName)viewName);
	}

	public void RestoreDungeonEntranceEntity()
	{
		int entranceEntityId = InstanceDungeonEntranceModel.Instance.EntranceEntityId;
		if (entranceEntityId != 0)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entranceEntityId);
			if (entityById != null && entityById.IsInit)
			{
				((Entity)entityById.Entity).GetComponent<DungeonEntranceComponent>()?.Restore();
			}
		}
	}

	public void RegisterDungeonEntranceRestoreCb(Action cb)
	{
		int entranceEntityId = InstanceDungeonEntranceModel.Instance.EntranceEntityId;
		if (entranceEntityId == 0)
		{
			cb();
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entranceEntityId);
		if (entityById == null || !entityById.IsInit)
		{
			cb();
			return;
		}
		DungeonEntranceComponent component = ((Entity)entityById.Entity).GetComponent<DungeonEntranceComponent>();
		if (component != null)
		{
			component.RegisterRestoreCb(cb);
		}
		else
		{
			cb();
		}
	}

	[AsyncStateMachine(typeof(_003CStartMatchRequestAsync_003Ed__60))]
	private UniTask<bool> StartMatchRequestAsync(int instanceId, bool inviteTeamWorld = false, bool checkSubpack = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartMatchRequestAsync_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.instanceId = instanceId;
		obj.inviteTeamWorld = inviteTeamWorld;
		obj.checkSubpack = checkSubpack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartMatchRequestAsync_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StartMatchRequest(int instanceId, bool inviteTeamWorld = false, bool checkSubpack = true)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		StartMatchRequestAsync(instanceId, inviteTeamWorld, checkSubpack);
	}

	public void CancelMatchRequest()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		CancelMatchRequest val = new CancelMatchRequest();
		Net.Instance.Call((ERequestMessageId)22171, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			CancelMatchResponse val2 = (CancelMatchResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)25678);
			}
			else
			{
				InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Default);
				EventSystem.Instance.Emit(EEventName.OnMatchingChange);
			}
		}), 0);
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonEntranceModel.Instance.GetMatchingId()).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.MapName, (string)null);
		ScrollingTipsController.Instance.ShowTipsById("CancelMatch", (localTextNew == null) ? Array.Empty<object>() : new object[1] { localTextNew });
		InstanceDungeonEntranceModel.Instance.SetMatchingId(0);
	}

	public void MatchConfirmRequest(bool isAccept)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		MatchConfirmRequest val = new MatchConfirmRequest();
		val.IsAccept = isAccept;
		Net.Instance.Call((ERequestMessageId)16354, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MatchConfirmResponse val2 = (MatchConfirmResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)16800);
				InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Default);
				EventSystem.Instance.Emit(EEventName.OnMatchingChange);
			}
			else
			{
				InstanceDungeonModel.Instance.SetMatchingPlayerConfirmState(CreatureModel.Instance.GetPlayerId(), confirm: true);
				if (!isAccept)
				{
					InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Default);
					EventSystem.Instance.Emit(EEventName.OnMatchingChange);
				}
				else
				{
					InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Waiting);
				}
			}
		}), 0);
	}

	public void TeamChallengeRequest(int instanceId, bool isInviteTeammate)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		TeamChallengeRequest val = new TeamChallengeRequest();
		val.InstId = instanceId;
		val.InstEnterId = InstanceDungeonEntranceModel.Instance.EntranceId;
		val.IsInviteTeammate = isInviteTeammate;
		Net.Instance.Call((ERequestMessageId)27920, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TeamChallengeResponse val2 = (TeamChallengeResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)24817);
			}
		}), 0);
	}

	public void TeamMatchAcceptInviteRequest(bool isAccept, bool isClickCancel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		TeamMatchAcceptInviteRequest val = new TeamMatchAcceptInviteRequest();
		val.InstId = InstanceDungeonModel.Instance.GetInstanceId();
		if (isAccept)
		{
			val.AcceptResult = (EMatchAcceptInviteResult)0;
		}
		else if (isClickCancel)
		{
			val.AcceptResult = (EMatchAcceptInviteResult)1;
		}
		else
		{
			val.AcceptResult = (EMatchAcceptInviteResult)2;
		}
		val.HostId = OnlineModel.Instance.OwnerId;
		Net.Instance.Call((ERequestMessageId)21369, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TeamMatchAcceptInviteResponse val2 = (TeamMatchAcceptInviteResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)23466);
			}
		}), 0);
	}

	public void TeamMatchInviteRequest()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		TeamMatchInviteRequest val = new TeamMatchInviteRequest();
		val.InstId = InstanceDungeonModel.Instance.GetInstanceId();
		Net.Instance.Call((ERequestMessageId)24763, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TeamMatchInviteResponse val2 = (TeamMatchInviteResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)18233);
			}
		}), 0);
	}

	private void MatchFailNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((MatchFailNotify)msg).Reason == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("MatchingTimeOut");
		}
		InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Default);
		EventSystem.Instance.Emit(EEventName.OnMatchingChange);
		InstanceDungeonModel.Instance.ResetData();
	}

	public void MatchTeamNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		MatchTeamNotify val = (MatchTeamNotify)msg;
		InstanceDungeonModel.Instance.SetMatchTeamInfo(val.TeamInfo);
		InstanceDungeonModel.Instance.InitMatchingTeamConfirmReadyState(val.TeamInfo.PlayerInfos);
		KuroSdkModel.Instance.OnMatchTeamNotify(val.TeamInfo);
		int matchingId = InstanceDungeonEntranceModel.Instance.GetMatchingId();
		if (InstanceDungeonEntranceConfig.Instance.CheckInstanceIdIsTowerDefense(matchingId))
		{
			TowerDefenseController.Instance.SetIsUiFlowOpen(value: true);
		}
		if (InstanceDungeonModel.Instance.GetMatchingPlayerConfirmStateByPlayerId(PlayerInfoModel.Instance.GetId().Value) == true)
		{
			InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.ConfirmToReady);
			if (!UiManager.Instance.IsViewShow(EUiViewName.InstanceDungeonEntranceView) && !UiManager.Instance.IsViewShow(EUiViewName.BattleTeam2DView))
			{
				OpenEditBattleView();
				int instanceId = InstanceDungeonModel.Instance.GetInstanceId();
				if (InstanceDungeonEntranceConfig.Instance.CheckInstanceIdIsTowerDefense(instanceId))
				{
					TowerDefenseController.Instance.SetIsUiFlowOpen(value: true);
				}
				return;
			}
		}
		else
		{
			InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.MatchConfirm);
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(matchingId);
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
			if (num == 60)
			{
				EventSystem.Instance.Emit(EEventName.OnMatchingChange);
				return;
			}
			if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineMatchSuccessView))
			{
				return;
			}
			if (!UiManager.Instance.IsViewShow(EUiViewName.InstanceDungeonEntranceView) && !UiManager.Instance.IsViewShow(EUiViewName.BattleTeam2DView) && !UiManager.Instance.IsViewShow(EUiViewName.DangoAbyssInsSelectView) && !UiManager.Instance.IsViewShow(EUiViewName.MultiMotorChoseLevelView) && !UiManager.Instance.IsViewShow(EUiViewName.TowerDefenseLevelView))
			{
				UiManager.Instance.OpenView(EUiViewName.OnlineMatchSuccessView);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnMatchingChange);
	}

	private void MatchingNotify(IMessage? msg, CallbackStatus? status)
	{
		InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Matching);
		EventSystem.Instance.Emit(EEventName.OnMatchingChange);
	}

	public void MatchTeamStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		MatchTeamStateNotify val = (MatchTeamStateNotify)msg;
		InstanceDungeonModel.Instance.SetMatchTeamState(val.TeamState);
		if ((int)val.TeamState == 1)
		{
			InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.ConfirmToReady);
			EventSystem.Instance.Emit(EEventName.OnMatchingChange);
			if (!UiManager.Instance.IsViewOpen(EUiViewName.InstanceDungeonEntranceView))
			{
				OpenEditBattleView();
				if (UiManager.Instance.IsViewShow(EUiViewName.OnlineMatchSuccessView))
				{
					UiManager.Instance.CloseView(EUiViewName.OnlineMatchSuccessView);
				}
				return;
			}
		}
		else if ((int)val.TeamState == 0)
		{
			InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Waiting);
		}
		EventSystem.Instance.Emit(EEventName.OnMatchingChange);
	}

	private void MatchConfirmNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MatchConfirmNotify val = (MatchConfirmNotify)msg;
		InstanceDungeonModel.Instance.SetMatchingPlayerConfirmState(val.ConfirmId, confirm: true);
		EventSystem.Instance.Emit(EEventName.OnMatchPlayerConfirmChanged, val.ConfirmId);
		int? id = PlayerInfoModel.Instance.GetId();
		if (val.ConfirmId != id || !InstanceDungeonModel.Instance.GetMatchingTeamReady())
		{
			return;
		}
		InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.ConfirmToReady);
		EventSystem.Instance.Emit(EEventName.OnMatchingChange);
		if (!UiManager.Instance.IsViewShow(EUiViewName.InstanceDungeonEntranceView))
		{
			OpenEditBattleView();
			if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineMatchSuccessView))
			{
				UiManager.Instance.CloseView(EUiViewName.OnlineMatchSuccessView);
			}
		}
	}

	private void MatchChangeRoleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MatchChangeRoleNotify val = (MatchChangeRoleNotify)msg;
		InstanceDungeonModel.Instance.SetMatchTeamInfoPlayerRole(val.PlayerId, val.RoleInfo);
	}

	private void MatchChangeReadyNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MatchChangeReadyNotify val = (MatchChangeReadyNotify)msg;
		InstanceDungeonModel.Instance.SetPrewarPlayerReadyState(val.PlayerId, val.IsReady);
		EventSystem.Instance.Emit(EEventName.PrewarReadyChanged, val.PlayerId, val.IsReady);
		InstanceDungeonModel.Instance.SetPlayerUiState(val.PlayerId, (EMatchPlayerUiState)(val.IsReady ? 4 : 0));
	}

	private void LeaveMatchTeamNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		LeaveMatchTeamNotify val = (LeaveMatchTeamNotify)msg;
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (val.PlayerId == playerId)
		{
			if (!InstanceDungeonModel.Instance.IsMatchTeamHost() && (int)val.LeaveReason == 4)
			{
				ScrollingTipsController.Instance.ShowTipsById("LeaderExitMatching");
			}
			if ((int)val.LeaveReason == 3)
			{
				ScrollingTipsController.Instance.ShowTipsById("MatchLeaveTeamByKickOut");
			}
			InstanceDungeonModel.Instance.ResetData();
			FormationController.Instance.ExitBattleTeam(bRequest: false);
			InstanceDungeonEntranceModel.Instance.SetMatchingState(EInstanceMatchState.Default);
			ConfirmBoxController.Instance.CloseConfirmBoxView();
			OnlineModel.Instance.ClearPlayerTeleportState();
			EventSystem.Instance.Emit(EEventName.OnMatchingChange);
			EventSystem.Instance.Emit(EEventName.OnLeaveTeam);
			HandleExitMatch = false;
		}
		else
		{
			string matchTeamName = InstanceDungeonModel.Instance.GetMatchTeamName(val.PlayerId);
			ScrollingTipsController.Instance.ShowTipsById("OthersLeaveMatchTeam", (matchTeamName == null) ? Array.Empty<object>() : new object[1] { matchTeamName });
			InstanceDungeonModel.Instance.RemovePrewarFormationDataByPlayer(val.PlayerId);
			OnlineModel.Instance.DeletePlayerTeleportState(val.PlayerId);
			EventSystem.Instance.Emit(EEventName.PrewarFormationChanged);
		}
	}

	private void EnterMatchTeamNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EnterMatchTeamNotify val = (EnterMatchTeamNotify)msg;
		InstanceDungeonModel.Instance.SetMatchingPlayerConfirmState(val.PlayerInfo.PlayerId, confirm: false);
		InstanceDungeonModel.Instance.SetPrewarPlayerReadyState(val.PlayerInfo.PlayerId, ready: false);
		InstanceDungeonModel.Instance.AddPrewarFormationDataByPlayerInfo(val.PlayerInfo);
		EventSystem.Instance.Emit(EEventName.PrewarFormationChanged);
	}

	private void TeamMatchFlagNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TeamMatchFlagNotify val = (TeamMatchFlagNotify)msg;
		MatchTeamInfo matchTeamInfo = InstanceDungeonModel.Instance.GetMatchTeamInfo();
		if (matchTeamInfo == null)
		{
			if (val.MatchFlag)
			{
				StartMatch(val.InstId);
				return;
			}
			InstanceDungeonEntranceModel.Instance.CancelMatchingTimer();
			if (!OnlineModel.Instance.GetIsMyTeam())
			{
				ScrollingTipsController.Instance.ShowTipsById("LeaderCancelMatch");
			}
		}
		else
		{
			int hostId = matchTeamInfo.HostId;
			InstanceDungeonModel.Instance.SetPlayerUiState(hostId, (EMatchPlayerUiState)(val.MatchFlag ? 3 : 0));
			InstanceDungeonEntranceModel.Instance.SetEditBattleTeamMatching(val.MatchFlag);
		}
	}

	private void InstSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Invalid comparison between Unknown and I4
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Invalid comparison between Unknown and I4
		InstSettleNotify val = (InstSettleNotify)msg;
		if (IsSettleExternalProcess)
		{
			IsSettleExternalProcess = false;
			return;
		}
		IsShowSettleSuccess = val.IsSuccess;
		if (!GameModeModel.Instance.WorldDone)
		{
			Log.Instance.Info((ELogModule)105, (ELogAuthor)5, "副本结算通知时，世界未加载完成", default(ReadOnlySpan<(string, object)>));
			SettleCache = val;
			return;
		}
		if (val.RewardFailTips)
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonRewardTimeNotEnough");
			return;
		}
		InstanceDungeonEntranceModel.Instance.SyncSettleRewardItemList(val.RewardItems);
		if (val.IsSuccess)
		{
			List<IRewardExploreConfirmButton> buttonInfoList = InitSettleViewButtonList(val.IsSuccess);
			InstanceDungeon val2 = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId()).Value;
			int settleButtonType = val2.SettleButtonType;
			if (settleButtonType == 5)
			{
				return;
			}
			List<RewardItemData> list = new List<RewardItemData>();
			MapField<int, RewardItemInfoList> rewardItems = val.RewardItems;
			foreach (int key3 in rewardItems.Keys)
			{
				RewardItemInfoList val3 = rewardItems[key3];
				RepeatedField<RewardItemInfo> val4 = ((val3 != null) ? val3.ItemList : null);
				if (val4 == null)
				{
					continue;
				}
				int dropItemType = key3;
				foreach (RewardItemInfo item2 in val4)
				{
					RewardItemData item = new RewardItemData(item2.ItemId, item2.Count, item2.IncrId, (EDropItemType)dropItemType);
					list.Add(item);
				}
			}
			bool value = false;
			int instanceId = CreatureModel.Instance.GetInstanceId();
			if (instanceId != 0)
			{
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
				int num;
				if (!config.HasValue)
				{
					num = 0;
				}
				else
				{
					val2 = config.GetValueOrDefault();
					num = val2.InstSubType;
				}
				int num2 = num;
				IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("MultiRewardLevelInstType");
				if (intArrayConfig != null)
				{
					for (int i = 0; i < intArrayConfig.Count; i++)
					{
						if (intArrayConfig[i] == num2)
						{
							value = true;
							break;
						}
					}
				}
			}
			string tip = null;
			if (val.Magnification > 1)
			{
				DoubleDropFrom val5 = val.From;
				if ((int)val5 != 1)
				{
					if ((int)val5 == 2 && instanceId != 0)
					{
						var (flag, num3, num4, key, key2) = ActivityRegressModel.Instance.GetRegressDoubleDropTuple(instanceId);
						if (flag)
						{
							string multiText = TextConfig.Instance.GetMultiText(key2);
							string multiText2 = TextConfig.Instance.GetMultiText(key, num3.ToString(), num4.ToString());
							tip = multiText + multiText2;
						}
					}
				}
				else
				{
					ActivityDoubleRewardController instance = ActivityDoubleRewardController.Instance;
					int num5 = 3;
					List<int> list2 = new List<int>(num5);
					CollectionsMarshal.SetCount(list2, num5);
					Span<int> span = CollectionsMarshal.AsSpan(list2);
					int num6 = 0;
					span[num6] = 1;
					num6++;
					span[num6] = 2;
					num6++;
					span[num6] = 6;
					tip = instance.GetDungeonUpActivityFullTip(list2);
				}
			}
			ItemRewardController.Instance.OpenExploreRewardView((list.Count > 0) ? 3004 : 3007, isSuccess: true, list, null, null, buttonInfoList, null, BuildRechallengeToggleData(isSuccess: true, settleButtonType), null, tip, null, GameModeModel.Instance.IsMulti, null, null, value);
		}
		else
		{
			OpenInstanceDungeonFailView();
		}
	}

	[AsyncStateMachine(typeof(_003COpenInstanceDungeonFailView_003Ed__78))]
	public UniTask<bool> OpenInstanceDungeonFailView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenInstanceDungeonFailView_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenInstanceDungeonFailView_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EntranceStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		EntranceStateNotify val = (EntranceStateNotify)msg;
		long id = val.Id;
		EntityHandle entity = CreatureModel.Instance.GetEntity(id);
		if (entity != null)
		{
			int? num = null;
			EntranceState state = val.State;
			num = (int)state switch
			{
				0 => (int?)GameplayTagDefine.EGameplayTagId["物体.物体阶段.不可解锁"], 
				1 => GameplayTagDefine.EGameplayTagId["物体.物体阶段.可解锁"], 
				2 => GameplayTagDefine.EGameplayTagId["物体.物体阶段.已解锁"], 
				_ => GameplayTagDefine.EGameplayTagId["物体.物体阶段.不可解锁"], 
			};
			((Entity)entity.Entity).GetComponent<LockComponent>()?.ChangeLockTag(num.Value);
		}
	}

	private void InstDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InstDataNotify val = (InstDataNotify)msg;
		InstanceDungeonEntranceModel.Instance.InitInstanceDataList((IEnumerable<InstEnterInfoPb>)val.EnterInfos);
		InstanceDungeonEntranceModel.Instance.InitPassedInstanceIds((IEnumerable<int>)val.PassedInstanceIds);
		EventSystem.Instance.Emit(EEventName.OnInstancePassedListInit);
	}

	private void InstFirstPassNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InstFirstPassNotify val = (InstFirstPassNotify)msg;
		if (InstanceDungeonEntranceModel.Instance.AddPassedInstanceId(val.PassedInstanceId))
		{
			EventSystem.Instance.Emit(EEventName.OnInstanceFirstPass, val.PassedInstanceId);
		}
	}

	private void UpdateEnterInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		UpdateEnterInfoNotify val = (UpdateEnterInfoNotify)msg;
		InstanceDungeonEntranceModel.Instance.InitInstanceDataList((IEnumerable<InstEnterInfoPb>)val.EnterInfos);
	}

	private void TeamMatchInviteNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TeamMatchInviteNotify val = (TeamMatchInviteNotify)msg;
		InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
		instance.CancelMatchingTimer();
		InstanceDungeonModel.Instance.SetInstanceId(val.InstId);
		instance.SetMatchingId(val.InstId);
		if (!PlotModel.Instance.IsInPlot)
		{
			if (UiManager.Instance.IsViewShow(EUiViewName.OnlineChallengeApplyView))
			{
				UiManager.Instance.CloseView(EUiViewName.OnlineChallengeApplyView);
			}
			UiManager.Instance.OpenView(EUiViewName.OnlineChallengeApplyView);
		}
	}

	private void TeamMatchInviteRetToHostNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TeamMatchInviteRetToHostNotify val = (TeamMatchInviteRetToHostNotify)msg;
		string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(val.ErrorCode);
		GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.FloatLinePrompt, null, null, new object[1] { textByErrorId });
	}

	private void StartMatchNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		StartMatchNotify val = (StartMatchNotify)msg;
		StartMatch(val.InstId);
	}

	private void CancelMatchNotify(IMessage? msg, CallbackStatus? status)
	{
		InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
		if (!OnlineModel.Instance.GetIsMyTeam() && instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			ScrollingTipsController.Instance.ShowTipsById("LeaderCancelMatch");
		}
		if (LoadingModel.Instance.IsLoading)
		{
			int matchingId = instance.GetMatchingId();
			if (matchingId != 0)
			{
				HandleTipsExitMatchId = matchingId;
			}
		}
		instance.CancelMatchingTimer();
	}

	private void TeamMatchAcceptInviteNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		TeamMatchAcceptInviteNotify val = (TeamMatchAcceptInviteNotify)msg;
		if ((int)val.AcceptResult != 0)
		{
			string name = OnlineModel.Instance.GetCurrentTeamListById(val.PlayerId).Name;
			ScrollingTipsController.Instance.ShowTipsById("RefuseInviteMatch", name);
		}
	}

	public bool OpenViewLimit(EUiViewName viewName, object arg)
	{
		if (CheckInstanceShieldView(viewName))
		{
			if (BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("IOSCannotUseTips");
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonShieldViewCantOpen");
			}
			return false;
		}
		return true;
	}

	public void OpenEditBattleView()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonEntranceModel.Instance.GetMatchingId();
		if (LoadingModel.Instance.IsLoading)
		{
			HandleExitMatch = true;
			return;
		}
		MatchTeamInfo? matchTeamInfo = InstanceDungeonModel.Instance.GetMatchTeamInfo();
		Vector val = ((matchTeamInfo != null) ? matchTeamInfo.Location : null);
		MatchTeamInfo? matchTeamInfo2 = InstanceDungeonModel.Instance.GetMatchTeamInfo();
		Rotator val2 = ((matchTeamInfo2 != null) ? matchTeamInfo2.Rotation : null);
		if (val != null && val2 != null)
		{
			Vector val3 = Vector.Create((IVector)(object)val);
			Rotator val4 = Rotator.Create((IRotator)(object)val2);
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			object obj;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>() : null);
			}
			CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
			if (characterDriveVehicleComponent != null)
			{
				Entity? vehicleEntity = characterDriveVehicleComponent.VehicleEntity;
				if (vehicleEntity != null && ((ObjectBase)vehicleEntity).Valid)
				{
					characterDriveVehicleComponent.VehicleEntity.GetComponent<BaseVehiclePerformComponent>()?.TryLeaveAtOnce(((EntityComponent)characterDriveVehicleComponent).Entity, ELeaveVehicleType.StandUp, "InstanceDungeonEntranceController.OpenEditBattleView");
				}
			}
			UniTaskExtensions.ContinueWith<bool>(TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
			{
				ClientReason = "InstanceDungeonEntranceController.OpenEditBattleView",
				TargetPosition = val3.ToUeVector(false),
				TargetRotation = (IRotator?)(object)val4.ToUeRotator(),
				TeleportMode = ETeleportMode.Loading
			}), (Action<bool>)((bool _) =>
			{
				BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
				FormationController.Instance.OpenBattleTeamView(instanceId, isMulti: true);
				EventSystem.Instance.Emit(EEventName.OnEnterTeam);
			}));
		}
		else
		{
			BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
			FormationController.Instance.OpenBattleTeamView(instanceId, isMulti: true);
			EventSystem.Instance.Emit(EEventName.OnEnterTeam);
		}
	}

	private List<IRewardExploreConfirmButton> InitSettleViewButtonList(bool isSuccess)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
		InstanceDungeon value = config.Value;
		int settleType = value.SettleButtonType;
		bool isMulti = GameModeModel.Instance.IsMulti;
		if (isSuccess && !isMulti)
		{
			value = config.Value;
			if (value.InstSubType == 7)
			{
				AdventureGuideModel instance = AdventureGuideModel.Instance;
				value = config.Value;
				if (instance.GetTeachingRoleIdByDungeonId(value.Id) > 0)
				{
					IsShowSettlePower = false;
					AdventureGuideController instance2 = AdventureGuideController.Instance;
					value = config.Value;
					return instance2.CreateTeachingSettleButtonList(value.Id);
				}
			}
		}
		if ((!isSuccess | isMulti) || settleType == 3 || settleType == 1 || settleType == 4)
		{
			RewardExploreConfirmButtonData rewardExploreConfirmButtonData = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_ButtonTextExit_Text",
				DescriptionTextId = "GenericPromptTypes_2_GeneralText",
				DescriptionArgs = null
			};
			value = config.Value;
			rewardExploreConfirmButtonData.TimeDown = value.AutoLeaveTime * TimeUtil.Instance.InverseMillisecond;
			rewardExploreConfirmButtonData.IsTimeDownCloseView = true;
			rewardExploreConfirmButtonData.OnTimeDownOnCallback = () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				LeaveInstanceDungeon();
			};
			rewardExploreConfirmButtonData.IsClickedCloseView = false;
			rewardExploreConfirmButtonData.OnClickedCallback = (int index) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.ContinueWith<bool>(LeaveInstanceDungeon(), (Action<bool>)((bool _) =>
				{
					if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
					{
						UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
					}
				}));
			};
			RewardExploreConfirmButtonData item = rewardExploreConfirmButtonData;
			list.Add(item);
		}
		if (isMulti)
		{
			string buttonTextId = (CreatureModel.Instance.IsMyWorld() ? "Text_ContinueChallenge_Text" : "Text_SuggestContinueChallenge_Text");
			List<object> list2 = new List<object>();
			int powerCount = PowerModel.Instance.PowerCount;
			list2.Add(powerCount);
			string item2 = "<texture=" + PowerIconPath + "/>";
			list2.Add(item2);
			RewardExploreConfirmButtonData item3 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = buttonTextId,
				DescriptionTextId = "Text_RemainText_Text",
				DescriptionArgs = list2,
				IsTimeDownCloseView = false,
				IsClickedCloseView = false,
				OnClickedCallback = SettleViewButtonSuccessOnMultiCallBack,
				ClickCd = OnlineModel.Instance.ApplyCd * TimeUtil.Instance.InverseMillisecond
			};
			list.Add(item3);
			return list;
		}
		if (!isSuccess || settleType == 4)
		{
			IsShowSettlePower = true;
			List<object> list3 = new List<object>();
			string text = PowerModel.Instance.PowerCount.ToString();
			int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
			int? instancePowerCost = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(instanceId);
			if (!PowerModel.Instance.IsPowerEnough(instancePowerCost))
			{
				text = "<color=#c25757>" + text + "</color>";
			}
			list3.Add(text);
			string item4 = "<texture=" + PowerIconPath + "/>";
			list3.Add(item4);
			RewardExploreConfirmButtonData item5 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_ChallengeAgain_Text",
				DescriptionTextId = ((instancePowerCost.HasValue && instancePowerCost.GetValueOrDefault() != 0) ? "Text_RemainText_Text" : null),
				DescriptionArgs = ((instancePowerCost.HasValue && instancePowerCost.GetValueOrDefault() != 0) ? list3 : null),
				IsTimeDownCloseView = false,
				IsClickedCloseView = false,
				OnClickedCallback = (int index) =>
				{
					//IL_0179: Unknown result type (might be due to invalid IL or missing references)
					//IL_019d: Unknown result type (might be due to invalid IL or missing references)
					int? instancePowerCost2 = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(instanceId);
					if (!PowerModel.Instance.IsPowerEnough(instancePowerCost2) && !InstanceDungeonModel.Instance.HidePowerLackConfirmBox)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstancePowerNotEnough);
						confirmBoxDataNew.ShowPowerItem = true;
						confirmBoxDataNew.SetTextArgs(instancePowerCost2.ToString(), PowerModel.Instance.PowerCount.ToString());
						confirmBoxDataNew.FunctionMap.Add(1, () =>
						{
						});
						confirmBoxDataNew.FunctionMap.Add(2, () =>
						{
							//IL_0039: Unknown result type (might be due to invalid IL or missing references)
							//IL_005d: Unknown result type (might be due to invalid IL or missing references)
							bool settleRechallengeInInst2 = GetSettleRechallengeInInst(isSuccess, settleType, instanceId);
							UniTaskExtensions.ContinueWith<bool>(RestartInstanceDungeon(settleRechallengeInInst2), (Action<bool>)((bool _) =>
							{
								if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
								{
									UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
								}
							}));
						});
						confirmBoxDataNew.HasToggle = true;
						confirmBoxDataNew.ToggleText = TextConfig.Instance.GetTextById("PlotSkipConfirmToggle");
						confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
						{
							InstanceDungeonModel.Instance.HidePowerLackConfirmBox = isSelectOn;
						});
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					}
					else if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanChallenge(instanceId))
					{
						ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonLackChallengeTimes");
					}
					else
					{
						bool settleRechallengeInInst = GetSettleRechallengeInInst(isSuccess, settleType, instanceId);
						UniTaskExtensions.ContinueWith<bool>(RestartInstanceDungeon(settleRechallengeInInst), (Action<bool>)((bool _) =>
						{
							if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
							{
								UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
							}
						}));
					}
				}
			};
			list.Add(item5);
		}
		if (isSuccess && (settleType == 2 || settleType == 3))
		{
			RewardExploreConfirmButtonData item6 = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "Text_KeepOnButton_Text",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = false,
				OnClickedCallback = (int index) =>
				{
					if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
					{
						UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
						IsShowSettlePower = false;
					}
				}
			};
			list.Add(item6);
		}
		return list;
	}

	public void SettleViewButtonSuccessOnMultiCallBack(int index)
	{
		if (!OnlineModel.Instance.AllowInitiate)
		{
			ScrollingTipsController.Instance.ShowTipsById("CannotInvite");
			return;
		}
		bool flag = CreatureModel.Instance.IsMyWorld();
		double nextInitiateLeftTime = OnlineModel.Instance.NextInitiateLeftTime;
		if (nextInitiateLeftTime > 0.0)
		{
			if (flag)
			{
				ScrollingTipsController.Instance.ShowTipsById("NextInviteTime", TimeUtil.Instance.GetCoolDown(nextInitiateLeftTime));
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("NextSuggestTime", TimeUtil.Instance.GetCoolDown(nextInitiateLeftTime));
			}
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineChallengeApplyView))
		{
			UiManager.Instance.CloseView(EUiViewName.OnlineChallengeApplyView);
		}
		if (OnlineModel.Instance.GetContinuingChallengeConfirmState(PlayerInfoModel.Instance.GetId().Value) == EContinuingChallenge.Pending)
		{
			OnlineController.Instance.ApplyRechallengeRequest((ApplyRechallengeReason)0);
		}
		else if (flag)
		{
			OnlineController.Instance.InviteRechallengeRequest();
		}
		else
		{
			OnlineController.Instance.ApplyRechallengeRequest((ApplyRechallengeReason)0);
		}
	}

	private List<IRewardExploreBar>? InitBarData()
	{
		List<IRewardExploreBar> list = new List<IRewardExploreBar>();
		IReadOnlyList<TrainingData> trainingDataList = TrainingDegreeModel.Instance.GetTrainingDataList();
		if (trainingDataList == null)
		{
			return null;
		}
		foreach (TrainingData item2 in trainingDataList)
		{
			RewardExploreBar item = new RewardExploreBar
			{
				TrainingData = item2
			};
			list.Add(item);
		}
		return list;
	}

	private void StartMatch(int instId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instId).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.MapName, (string)null);
		ScrollingTipsController.Instance.ShowTipsById("TeamLeaderMatch", localTextNew);
		InstanceDungeonEntranceModel entranceModel = InstanceDungeonEntranceModel.Instance;
		entranceModel.SetMatchingId(instId);
		entranceModel.SetMatchingState(EInstanceMatchState.Matching);
		EventSystem.Instance.Emit(EEventName.OnMatchingBegin);
		if (!UiManager.Instance.IsViewOpen(EUiViewName.OnlineWorldHallView) && !UiManager.Instance.IsViewOpen(EUiViewName.InstanceDungeonEntranceView) && !UiManager.Instance.IsViewOpen(EUiViewName.BattleTeam2DView))
		{
			entranceModel.MatchingTime = 0;
			entranceModel.OnStopTimer = StopTimer;
			StartMatchTimer();
		}
		bool StopTimer()
		{
			return entranceModel.GetMatchingState() != EInstanceMatchState.Matching;
		}
	}

	public void StartMatchTimer(Action? handle = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		InstanceDungeonEntranceModel entranceModel = InstanceDungeonEntranceModel.Instance;
		if (entranceModel.MatchingTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(entranceModel.MatchingTimer);
		}
		entranceModel.MatchingTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (entranceModel.OnStopTimer != null)
			{
				if (entranceModel.OnStopTimer())
				{
					if (entranceModel.MatchingTimer != null)
					{
						TimerSystem.GameplayTimeInstance.Remove(entranceModel.MatchingTimer);
					}
					entranceModel.MatchingTimer = null;
					if (entranceModel.OnStopHandle != null)
					{
						entranceModel.OnStopHandle();
					}
				}
				else
				{
					entranceModel.MatchingTimeIncrease();
					handle?.Invoke();
				}
			}
			else
			{
				if (entranceModel.MatchingTimer != null)
				{
					TimerSystem.GameplayTimeInstance.Remove(entranceModel.MatchingTimer);
				}
				entranceModel.OnStopTimer = null;
				entranceModel.OnStopHandle = null;
				entranceModel.MatchingTimer = null;
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	[AsyncStateMachine(typeof(_003COpenThirdPartyMessageBox_003Ed__97))]
	private UniTask OpenThirdPartyMessageBox(ESdkPrivilege privilege)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenThirdPartyMessageBox_003Ed__97 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.privilege = privilege;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenThirdPartyMessageBox_003Ed__97>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public IInstanceDungeonEntranceAbility? CreateInstanceSubViewByType(EInstanceEntranceSubViewType t)
	{
		if (InstanceSubViewCache.TryGetValue(t, out Func<IInstanceDungeonEntranceAbility> value))
		{
			return value();
		}
		return null;
	}

	public string? GetInstanceSubtitleTextIdByInstanceId(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(id);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon value = config.Value;
		if (value.InstSubType == 22)
		{
			return MowingRiskModel.Instance.BuildInstanceSubtitleTextIdByInstanceId(id);
		}
		return null;
	}

	public string[]? GetInstanceSubtitleArgsByInstanceId(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(id);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon value = config.Value;
		if (value.InstSubType == 22)
		{
			return MowingRiskModel.Instance.BuildInstanceSubtitleTextArgsByInstanceId(id);
		}
		return null;
	}

	public string? GetIconRightPathGetter(int instanceId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon value = config.Value;
		if (value.InstSubType == 28)
		{
			return SolarSpeedModel.Instance.GetIconPathInInstanceSeriesItemByInstanceId(instanceId);
		}
		return null;
	}

	public bool GetInstanceItemLockStateGetter(int instanceId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon value = config.Value;
		if (value.InstSubType == 28)
		{
			return false;
		}
		return !InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(instanceId);
	}

	public bool CheckRightTitleAvailableByInstanceId(int instanceId)
	{
		return InstanceDungeonEntranceConfig.Instance.GetEntranceIdByInstanceId(instanceId) != 9000;
	}

	public TPictureItemDataGetter? GetPictureItemDataGetter(int instanceId)
	{
		if (InstanceDungeonEntranceConfig.Instance.GetEntranceIdByInstanceId(instanceId) == 9000)
		{
			return () => SolarSpeedModel.Instance.GetInfoPicturePathByInstanceId(instanceId);
		}
		return null;
	}

	public TDescWidelyItemDataGetter? GetDescWidelyItemDataGetter(int instanceId)
	{
		if (InstanceDungeonEntranceConfig.Instance.GetEntranceIdByInstanceId(instanceId) == 9000)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (!config.HasValue)
			{
				return null;
			}
			return () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				InstanceDungeon value = config.Value;
				return value.DungeonDesc;
			};
		}
		return null;
	}

	public TTitleWidelyItemDataGetter? GetTitleWidelyItemDataGetter(int instanceId)
	{
		if (InstanceDungeonEntranceConfig.Instance.GetEntranceIdByInstanceId(instanceId) == 9000)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (!config.HasValue)
			{
				return null;
			}
			return () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				InstanceDungeon value = config.Value;
				return value.MapName;
			};
		}
		return null;
	}

	public TScoreListItemDataGetter? GetScoreListItemDataGetter(int instanceId)
	{
		if (InstanceDungeonEntranceConfig.Instance.GetEntranceIdByInstanceId(instanceId) == 9000)
		{
			return () =>
			{
				SolarSpeedModel instance = SolarSpeedModel.Instance;
				int? historyRankByInstanceId = instance.GetHistoryRankByInstanceId(instanceId);
				if (!historyRankByInstanceId.HasValue || historyRankByInstanceId == 0)
				{
					return (InstanceDungeonScoreListItemData?)null;
				}
				int? historyHighScoreByInstanceId = instance.GetHistoryHighScoreByInstanceId(instanceId);
				int valueOrDefault = instance.GetHistoryLapRecordByInstanceId(instanceId).GetValueOrDefault();
				string medalPathId = ((!historyRankByInstanceId.HasValue) ? null : instance.GetMedalPathByRank(historyRankByInstanceId.Value));
				return new InstanceDungeonScoreListItemData
				{
					TitleTextId1 = "LianjiPaoku_Top_Rank",
					TitleTextId2 = "LianjiPaoku_Top_Score",
					TitleTextId3 = "LianjiPaoku_Top_Time",
					ScoreText1 = (historyRankByInstanceId?.ToString() ?? ""),
					ScoreText2 = (historyHighScoreByInstanceId?.ToString() ?? ""),
					ScoreText3 = ((valueOrDefault == 0) ? (ConfigMultiTextLang.GetLocalTextNew("LianjiPaoku_Top_Time_No_Time", (string)null) ?? "") : TimeUtil.Instance.GetTimeString(valueOrDefault)),
					MedalPathId = medalPathId
				};
			};
		}
		return null;
	}

	public static InstanceDungeonEntranceController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new InstanceDungeonEntranceController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonEntranceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
