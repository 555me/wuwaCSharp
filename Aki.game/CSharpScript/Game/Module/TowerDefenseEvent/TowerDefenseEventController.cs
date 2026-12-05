using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using CSharpScript.Game.Module.TrapDefense;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseEvent;

[TickController(0)]
public class TowerDefenseEventController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOccupyTrap_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TowerDefenseEventController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseEventController towerDefenseEventController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = towerDefenseEventController.OccupyTrap().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOccupyTrap_003Ed__45>(ref val, ref this);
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
	private struct _003CExecuteStartFighting_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TowerDefenseEventController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseEventController towerDefenseEventController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = towerDefenseEventController.StartFighting().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteStartFighting_003Ed__44>(ref val, ref this);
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
	private struct _003CExecuteUnOccupyTrap_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TowerDefenseEventController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseEventController towerDefenseEventController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = towerDefenseEventController.UnOccupyTrap().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteUnOccupyTrap_003Ed__46>(ref val, ref this);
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
	private struct _003COccupyTrap_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TowerDefenseEventController _003C_003E4__this;

		private TowerDefenseEventTrapModel _003CtrapModel_003E5__2;

		private Awaiter<Nullable> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseEventController towerDefenseEventController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<Nullable> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				if (towerDefenseEventController.RaycastResult.IsCanBuild && towerDefenseEventController.TrapTemplateInfo.IsInPreview())
				{
					AKuroBuildingGrid grid = towerDefenseEventController.RaycastResult.Grid;
					if (grid == null || !((UnrealObject)grid).IsValid())
					{
						Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "占用陷阱失败，网格无效", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						if (TrapDefenseBattleGuideManager.CheckCanExecuteAndShowFailTips((ETrapDefensePlayerOperationType)1))
						{
							_003CtrapModel_003E5__2 = TowerDefenseEventTrapModel.GetTrapModel(towerDefenseEventController.TrapTemplateInfo);
							_003CtrapModel_003E5__2.UpdateData(grid.GetBuildingGridGuidString(), towerDefenseEventController.RaycastResult.Coords);
							val = towerDefenseEventController.RequestOccupyTrap(_003CtrapModel_003E5__2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Nullable>, _003COccupyTrap_003Ed__53>(ref val, ref this);
								return;
							}
							goto IL_0113;
						}
						result = false;
					}
				}
				else
				{
					result = false;
				}
				goto end_IL_000e;
				IL_0113:
				Nullable result2 = val.GetResult();
				bool num2 = result2 == (Nullable)0;
				if (!num2)
				{
					Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "占用陷阱失败，服务器请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)result2)));
				}
				_003CtrapModel_003E5__2.Release();
				result = num2;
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
	private struct _003CRequestOccupyTrap_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Nullable> _003C_003Et__builder;

		public ITowerDefenseEventTrapInfo trapInfo;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Expected Obj, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Nullable result;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					ConstructTrapRequest val = ConstructTrapRequest.Create();
					val.ConfigId = trapInfo.ConfigId;
					GridPlacementPbInfo val2 = GridPlacementPbInfo.Create();
					val2.ActorGuid = trapInfo.GridId;
					val2.X = (int)trapInfo.Coords.X;
					val2.Y = (int)trapInfo.Coords.Y;
					val2.Direction = TowerDefenseEventUtility.ConvertDegree2Direction(trapInfo.Degree);
					val.TrapGridPlacementPbInfo = val2;
					val3 = Net.Instance.CallAsync((ERequestMessageId)17132, (IMessage)(object)val, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestOccupyTrap_003Ed__54>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ConstructTrapResponse val4 = (ConstructTrapResponse)val3.GetResult();
				if (val4 != null && (int)val4.ErrorCode == 0)
				{
					trapInfo.Uid = val4.Id;
				}
				result = ((val4 != null) ? new Nullable(val4.ErrorCode) : ((Nullable)null));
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
	private struct _003CRequestUnoccupyTrap_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Nullable> _003C_003Et__builder;

		public ITowerDefenseEventTrapInfo trapInfo;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Nullable result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DeconstructTrapRequest val = DeconstructTrapRequest.Create();
					val.Id = trapInfo.Uid;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20360, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestUnoccupyTrap_003Ed__56>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DeconstructTrapResponse val3 = (DeconstructTrapResponse)val2.GetResult();
				result = (((int)val3 != 0) ? new Nullable(val3.ErrorCode) : ((Nullable)null));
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
	private struct _003CStartFighting_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TowerDefenseEventController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Expected Obj, but got Unknown
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseEventController towerDefenseEventController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (!towerDefenseEventController.IsInPreview())
				{
					Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "开始战斗失败: 当前不在准备阶段", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					if (TrapDefenseBattleGuideManager.CheckCanExecuteAndShowFailTips((ETrapDefensePlayerOperationType)0))
					{
						TrapDefensePreviewFinishRequest val2 = TrapDefensePreviewFinishRequest.Create();
						val = Net.Instance.CallAsync((ERequestMessageId)16711, (IMessage)(object)val2, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CStartFighting_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00be:
				TrapDefensePreviewFinishResponse val3 = (TrapDefensePreviewFinishResponse)val.GetResult();
				if (val3 != null && (int)val3.ErrorCode == 0)
				{
					result = true;
				}
				else
				{
					Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "开始战斗失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)((val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null)))));
					result = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUnOccupyTrap_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TowerDefenseEventController _003C_003E4__this;

		private Awaiter<Nullable> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseEventController towerDefenseEventController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<Nullable> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011c;
				}
				if (towerDefenseEventController.RaycastResult.IsCanRecycle)
				{
					AKuroBuildingGrid grid = towerDefenseEventController.RaycastResult.Grid;
					if (grid == null || !((UnrealObject)grid).IsValid())
					{
						Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "取消占用陷阱失败，网格无效", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else if (!(towerDefenseEventController.RaycastResult.RaycastTarget.GetTapModel() is ITowerDefenseEventTrapInfo towerDefenseEventTrapInfo) || !towerDefenseEventTrapInfo.IsValid())
					{
						Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "取消占用陷阱失败，陷阱数据无效", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						if (TrapDefenseBattleGuideManager.CheckCanExecuteAndShowFailTips((ETrapDefensePlayerOperationType)2))
						{
							val = towerDefenseEventController.RequestUnoccupyTrap(towerDefenseEventTrapInfo).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Nullable>, _003CUnOccupyTrap_003Ed__55>(ref val, ref this);
								return;
							}
							goto IL_011c;
						}
						result = false;
					}
				}
				else
				{
					result = false;
				}
				goto end_IL_000e;
				IL_011c:
				Nullable result2 = val.GetResult();
				bool num2 = result2 == (Nullable)0;
				if (!num2)
				{
					Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "占用陷阱失败，服务器请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)result2)));
				}
				result = num2;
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

	private readonly Stat StepUpdateNotifyStat = Stat.Create("TowerDefenseEventController.StepUpdateNotify", "", "");

	private readonly Stat RaycastStateChangedStat = Stat.Create("TowerDefenseEventController.RaycastStateChanged", "", "");

	private long? CurRaycastOrgan;

	protected bool IsWorldInit;

	public bool TestBpUsing;

	private ETowerDefenseEventProcessStatus ProcessStatusInternal;

	private ETrapDefenseBuildTipsType BuildTipsTypeInternal;

	public readonly TowerDefenseEventEntityRedirectFilter EntityRedirectFilter = new TowerDefenseEventEntityRedirectFilter();

	private readonly TowerDefenseTrapTemplateInfo TrapTemplateInfo = new TowerDefenseTrapTemplateInfo();

	private TsTowerDefenseEventActor? PreviewTrapActor;

	private TsTowerDefenseEventActor? PrepareRemoveTrapActor;

	public readonly TowerDefenseEventRaycastResult RaycastResult = new TowerDefenseEventRaycastResult();

	private bool IsRaycast;

	private readonly TowerDefenseEventPreviewMonsterSpawner PreviewMonsterSpawner = new TowerDefenseEventPreviewMonsterSpawner();

	private long GoldNum;

	private int BattleWave;

	private static TowerDefenseEventController? _Instance;

	public ETowerDefenseEventProcessStatus ProcessStatus => ProcessStatusInternal;

	public ETrapDefenseBuildTipsType BuildTipsType => BuildTipsTypeInternal;

	public static TowerDefenseEventController Instance => _Instance;

	public bool IsInPreview()
	{
		return ProcessStatusInternal == ETowerDefenseEventProcessStatus.Ready;
	}

	public bool IsFighting()
	{
		return ProcessStatusInternal == ETowerDefenseEventProcessStatus.Fighting;
	}

	public void ResetWorldAttr()
	{
		GoldNum = 0L;
		BattleWave = 0;
	}

	public bool IsTowerDefenseEventInstance()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			if (GameModeModel.Instance.InstanceDungeon.HasValue)
			{
				InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
				return value.InstSubType == 37;
			}
			return false;
		}
		return false;
	}

	public void InitMap()
	{
		InitTowerDefenseEventInstance();
		Net.Instance.Register((ENotifyMessageId)23425, (Action<IMessage, CallbackStatus>)OnStepUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18208, (Action<IMessage, CallbackStatus>)OnEntityDataChanged);
	}

	public void OnWorldDone()
	{
		IsWorldInit = true;
		ResetWorldAttr();
	}

	public void OnWorldReset()
	{
		if (IsWorldInit)
		{
			IsWorldInit = false;
			Net.Instance.UnRegister((ENotifyMessageId)23425);
			Net.Instance.UnRegister((ENotifyMessageId)18208);
			ResetTowerDefenseEventInstance();
		}
	}

	private void OnEntityDataChanged(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TrapDefenseEntityDataChangeNotify val = (TrapDefenseEntityDataChangeNotify)msg;
		if (val != null)
		{
			EntityRedirectFilter.UpdateEntity(val);
		}
	}

	public void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		if (context.IsPreview)
		{
			PreviewMonsterSpawner.RemovePreviewMonster(context.CreatureDataId);
			return;
		}
		ITowerDefenseEventCombatInfo entity = TowerDefenseEventModel.Instance.GetEntity(context.CreatureDataId);
		if (entity == null)
		{
			return;
		}
		if (context.ReasonName != KscEntityRemoveReason.LandFire)
		{
			entity.Position.DeepCopy(context.Location);
		}
		SimpleCombatEntityDieContext val = SimpleCombatEntityDieContext.Create();
		Vector val2 = Vector.Create();
		val2.X = (float)entity.Position.X;
		val2.Y = (float)entity.Position.Y;
		val2.Z = (float)entity.Position.Z;
		val.DiePos = val2;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(((object)context.ReasonName/*cast due to constrained. prefix*/).ToString());
		Nullable val3 = dynamicFName;
		FName dead = KscEntityRemoveReason.Dead;
		if (val3.HasValue && val3.GetValueOrDefault() == dead)
		{
			TrapDefenseMonsterKilledCtxPb val4 = TrapDefenseMonsterKilledCtxPb.Create();
			val4.EntityId = context.KillerId;
			val4.PollutedGridCells.AddRange((IEnumerable<GridPlacementPbInfo>)DoDeathRattle(entity));
			val.TrapDefenseMonsterKilledCtx = val4;
		}
		else
		{
			val3 = dynamicFName;
			dead = KscEntityRemoveReason.WorldKill;
			if (val3.HasValue && val3.GetValueOrDefault() == dead)
			{
				TrapDefenseEnvironmentalKillCtxPb val5 = TrapDefenseEnvironmentalKillCtxPb.Create();
				val5.TrapId = context.KillerId;
				val.TrapDefenseEnvironmentalKillCtx = val5;
			}
			else
			{
				val3 = dynamicFName;
				dead = KscEntityRemoveReason.Arrival;
				if (val3.HasValue && val3.GetValueOrDefault() == dead)
				{
					TrapDefenseReachInstEndpointCtxPb trapDefenseReachInstEndpointCtx = TrapDefenseReachInstEndpointCtxPb.Create();
					val.TrapDefenseReachInstEndpointCtx = trapDefenseReachInstEndpointCtx;
				}
				else
				{
					val3 = dynamicFName;
					dead = KscEntityRemoveReason.Coin;
					if (val3.HasValue && val3.GetValueOrDefault() == dead)
					{
						TrapDefenseGoldenCoinAbosorbedCtxPb trapDefenseGoldenCoinAbosorbedCtx = TrapDefenseGoldenCoinAbosorbedCtxPb.Create();
						val.TrapDefenseGoldenCoinAbosorbedCtx = trapDefenseGoldenCoinAbosorbedCtx;
					}
					else
					{
						val3 = dynamicFName;
						dead = KscEntityRemoveReason.LandFire;
						if (!val3.HasValue || !(val3.GetValueOrDefault() == dead))
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("creatureDataId", context.CreatureDataId);
							buffer[1] = ("reasonName", context.ReasonName);
							instance.Error((ELogModule)280, (ELogAuthor)61, "移除塔防实体失败: 未处理移除原因", (ReadOnlySpan<(string, object)>)buffer);
							return;
						}
						TrapDefenseTrapSelfDestructCtxPb val6 = TrapDefenseTrapSelfDestructCtxPb.Create();
						List<GridPlacementPbInfo> gridCells = new List<GridPlacementPbInfo>();
						BuildingGridController.Instance.LandFireGrids(entity.Position, context.EffectRange, context.ClearCell, (string gridId, FKuroBuildingGridCellVector coords) =>
						{
							//IL_000e: Unknown result type (might be due to invalid IL or missing references)
							//IL_001a: Unknown result type (might be due to invalid IL or missing references)
							GridPlacementPbInfo val7 = GridPlacementPbInfo.Create();
							val7.ActorGuid = gridId;
							val7.X = coords.X;
							val7.Y = coords.Y;
							val7.Direction = (GridPbDirection)0;
							gridCells.Add(val7);
						});
						DoLandFire(entity, context.Params);
						val6.DamagedGridCells.AddRange((IEnumerable<GridPlacementPbInfo>)gridCells);
						val6.FireCount = context.FireNum;
						val.TrapDefenseTrapSelfDestructCtx = val6;
					}
				}
			}
		}
		if (entity is ITowerDefenseEventSpecialCellBaseInfo)
		{
			TrapDefenseSpcecialCellDestructCtxPb trapDefenseSpcecialCellDestructCtx = TrapDefenseSpcecialCellDestructCtxPb.Create();
			val.TrapDefenseSpcecialCellDestructCtx = trapDefenseSpcecialCellDestructCtx;
		}
		protoContexts[context.CreatureDataId] = val;
	}

	private void DoLandFire(ITowerDefenseEventCombatInfo model, TMap<EKSC_AttrType, int>? @params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (@params == null || @params.Num() <= 0)
		{
			return;
		}
		TMap<EKSC_AttrType, int> val = new TMap<EKSC_AttrType, int>();
		Enumerator<EKSC_AttrType, int> enumerator = @params.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val3, num2) = enumerator.Current;
				val[val3] = num2;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		model.ExtraInfo = new Dictionary<ETowerDefenseEventCombatExtraInfoType, CombatExtraInfoBase> { [ETowerDefenseEventCombatExtraInfoType.LandFire] = new LandFireExtraInfo
		{
			Params = val
		} };
	}

	private List<GridPlacementPbInfo> DoDeathRattle(ITowerDefenseEventCombatInfo model)
	{
		if (!(model is ITowerDefenseEventMonsterInfo towerDefenseEventMonsterInfo))
		{
			return new List<GridPlacementPbInfo>();
		}
		if (towerDefenseEventMonsterInfo.DeathType == ETowerDefenseEventMonsterDeathType.Pollute)
		{
			return BuildingGridController.Instance.PolluteGrids(towerDefenseEventMonsterInfo.Position, towerDefenseEventMonsterInfo.PolluteRadius);
		}
		return new List<GridPlacementPbInfo>();
	}

	private void InitTowerDefenseEventInstance()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
		Nullable config = ConfigTrapDefenseActivityByInstId.GetConfig(value.Id, true);
		TowerDefenseEventModel.Instance.InitInstance(config);
	}

	private void ResetTowerDefenseEventInstance()
	{
		ProcessStatusInternal = ETowerDefenseEventProcessStatus.None;
		RaycastResult.Reset();
		DestroyPreviewTrapActor("TowerDefenseEventController.ResetTowerDefenseEventInstance");
		TrapTemplateInfo.Reset();
		PrepareRemoveTrapActor = null;
		BuildTipsTypeInternal = ETrapDefenseBuildTipsType.None;
		PreviewMonsterSpawner.Clear();
	}

	private void OnStepUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseStepUpdateNotify val = (TrapDefenseStepUpdateNotify)msg;
		if (val == null)
		{
			return;
		}
		switch (((object)val.StepPbDataCase/*cast due to constrained. prefix*/).ToString())
		{
		case "PreviewStepPbData":
		{
			ProcessStatusInternal = ETowerDefenseEventProcessStatus.Ready;
			TrapDefensePreviewStepPbData previewStepPbData = val.PreviewStepPbData;
			if (previewStepPbData != null)
			{
				OnPreviewStepUpdate(previewStepPbData);
			}
			else
			{
				Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "预览阶段数据为空", default(ReadOnlySpan<(string, object)>));
			}
			if (!TrapDefenseModel.Instance.BattleData.HasStartAkEvent)
			{
				TrapDefenseModel.Instance.BattleData.SetHasStartAkEvent(value: true);
				AudioSystem.Instance.PostEvent("play_2_6_tower_defence_music_ingame");
			}
			else
			{
				AudioSystem.Instance.SetState("tower_defence_music_2_6", "none", true);
			}
			break;
		}
		case "MonsterStepPbData":
		{
			ProcessStatusInternal = ETowerDefenseEventProcessStatus.Fighting;
			TrapDefenseSpawnMonsterStepPbData monsterStepPbData = val.MonsterStepPbData;
			if (monsterStepPbData != null)
			{
				OnFightingStepUpdate(monsterStepPbData);
			}
			else
			{
				Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "战斗阶段数据为空", default(ReadOnlySpan<(string, object)>));
			}
			AudioSystem.Instance.SetState("tower_defence_music_2_6", "battle", true);
			break;
		}
		case "RewardStepPbData":
			ProcessStatusInternal = ETowerDefenseEventProcessStatus.Reward;
			break;
		}
		TsTowerDefenseEventActor.UpdateTrapRangeState();
		EventSystem.Instance.Emit(EEventName.TowerDefenseEventStepUpdate, ProcessStatusInternal);
	}

	private void OnPreviewStepUpdate(TrapDefensePreviewStepPbData data)
	{
		PreviewMonsterSpawner.Init(new Dictionary<int, TrapDefenseMonsterPbGroup>((IDictionary<int, TrapDefenseMonsterPbGroup>)data.MonsterRoutesPreviewInfo));
		if (data.ShopInfo != null)
		{
			TrapDefenseModel.Instance.BattleData.SetShopOpen(data.ShopInfo.ShopProductPbInfos.Count > 0);
		}
		else
		{
			TrapDefenseModel.Instance.BattleData.SetShopOpen(isOpen: false);
		}
		Log.Instance.Info((ELogModule)280, (ELogAuthor)10, "塔防进入准备阶段", default(ReadOnlySpan<(string, object)>));
		if (data.ShopInfo != null)
		{
			TrapDefenseModel.Instance.ProtoShopInitNotify(data.ShopInfo);
		}
	}

	private void OnFightingStepUpdate(TrapDefenseSpawnMonsterStepPbData data)
	{
		PreviewMonsterSpawner.Reset();
		TrapDefenseModel.Instance.BattleData.SetPreviewCountDown(data.EndCountdownSecond);
		TrapDefenseModel.Instance.BattleData.SetSpecialShow(data.IsWarningPrepareStyle);
		Log.Instance.Info((ELogModule)280, (ELogAuthor)10, "塔防进入战斗阶段", default(ReadOnlySpan<(string, object)>));
	}

	public void ControllerTick(float delta)
	{
		((ControllerBase)this).OnTick(delta);
	}

	protected override void OnTick(float delta)
	{
		if (IsInPreview())
		{
			PreviewMonsterSpawner.OnTick(delta);
		}
		if (IsFighting())
		{
			int batch = TrapDefenseModel.Instance.BattleData.GetBatch();
			if (batch != BattleWave)
			{
				UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
				if (kscWorld != null)
				{
					kscWorld.SetWorldAttr((EKSC_WorldAttrType)3, batch);
				}
				BattleWave = batch;
			}
			long goldNum = TrapDefenseModel.Instance.BattleData.GetGoldNum();
			if (goldNum != GoldNum)
			{
				UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
				if (kscWorld2 != null)
				{
					kscWorld2.SetWorldAttr((EKSC_WorldAttrType)2, (int)goldNum);
				}
				GoldNum = goldNum;
			}
		}
		bool flag = (IsInPreview() && TowerDefenseEventModel.Instance.CurrentTrapCount > 0) || TrapTemplateInfo.IsInPreview();
		if (flag)
		{
			if (RaycastResult.Raycast(PreviewTrapActor, TrapTemplateInfo.PlacementType, TrapTemplateInfo.Degree, !IsFighting()))
			{
				TrapTemplateInfo.Position.DeepCopy(RaycastResult.Location);
				TrapTemplateInfo.Rotation.DeepCopy(RaycastResult.Rotation);
				TrapTemplateInfo.Degree = (int)RaycastResult.Degree;
			}
		}
		else if (IsRaycast)
		{
			RaycastResult.Reset();
		}
		IsRaycast = flag;
		if (!RaycastResult.IsCanPlace)
		{
			HidePreviewTrap();
		}
		if (RaycastResult.IsCanRecycle)
		{
			if (PrepareRemoveTrapActor != RaycastResult.RaycastTarget)
			{
				PrepareRemoveTrapActor?.ResetRemove();
				PrepareRemoveTrapActor = RaycastResult.RaycastTarget;
				PrepareRemoveTrapActor.PrepareRemove();
			}
		}
		else if (PrepareRemoveTrapActor != null)
		{
			PrepareRemoveTrapActor.ResetRemove();
			PrepareRemoveTrapActor = null;
		}
		CheckRaycastOnOrgan();
		if (TrapTemplateInfo.GetConfigDirtyAndReset() || RaycastResult.IsStateDirty)
		{
			UpdateRaycastState();
		}
	}

	private void HidePreviewTrap()
	{
		if (TrapTemplateInfo.IsInPreview() && PreviewTrapActor != null && ((UnrealObject)PreviewTrapActor).IsValid())
		{
			PreviewTrapActor.Hide();
		}
	}

	private void UpdateRaycastState()
	{
		ETrapDefenseBuildTipsType eTrapDefenseBuildTipsType = ETrapDefenseBuildTipsType.None;
		if (RaycastResult.IsCanBuild)
		{
			eTrapDefenseBuildTipsType |= ETrapDefenseBuildTipsType.Build;
		}
		else if (TrapTemplateInfo.IsInPreview())
		{
			eTrapDefenseBuildTipsType |= ETrapDefenseBuildTipsType.Disable;
		}
		if (RaycastResult.IsCanRecycle)
		{
			eTrapDefenseBuildTipsType |= ETrapDefenseBuildTipsType.Recycle;
		}
		if (RaycastResult.IsPolluted)
		{
			eTrapDefenseBuildTipsType |= ETrapDefenseBuildTipsType.Pollute;
		}
		if (TrapTemplateInfo.IsInPreview() && TrapTemplateInfo.CanRotate)
		{
			eTrapDefenseBuildTipsType |= ETrapDefenseBuildTipsType.Rotate;
		}
		if (BuildTipsTypeInternal != eTrapDefenseBuildTipsType)
		{
			BuildTipsTypeInternal = eTrapDefenseBuildTipsType;
			EventSystem.Instance.Emit(EEventName.TowerDefenseEventNotifyType, BuildTipsTypeInternal);
		}
	}

	[AsyncStateMachine(typeof(_003CStartFighting_003Ed__40))]
	private UniTask<bool> StartFighting()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartFighting_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartFighting_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DoSelectAction(int index)
	{
		int? machineIdByIndex = TowerDefenseEventModel.Instance.GetMachineIdByIndex(index);
		if (machineIdByIndex.HasValue && machineIdByIndex.Value != 0 && !TrapTemplateInfo.IsTargetLevel(machineIdByIndex.Value))
		{
			PreviewTrap(machineIdByIndex.Value);
		}
	}

	public void HandleTowerDefenseSelect(int index)
	{
		TowerDefensePlayerController.EnablePlayerFollower(isEnable: false);
		DoSelectAction(index);
	}

	public void CancelCurrentPreviewTrap()
	{
		if (PreviewTrapActor != null)
		{
			ITowerDefenseEventTrapBaseInfo tapModel = PreviewTrapActor.GetTapModel();
			if (tapModel != null && TrapTemplateInfo.IsTargetLevel(tapModel.ConfigId))
			{
				TrapTemplateInfo.Reset();
				DestroyPreviewTrapActor("TowerDefenseEventController.CancelCurrentPreviewTrap");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteStartFighting_003Ed__44))]
	public UniTask<bool> ExecuteStartFighting()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteStartFighting_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteStartFighting_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteOccupyTrap_003Ed__45))]
	public UniTask<bool> ExecuteOccupyTrap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOccupyTrap_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOccupyTrap_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteUnOccupyTrap_003Ed__46))]
	public UniTask<bool> ExecuteUnOccupyTrap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteUnOccupyTrap_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteUnOccupyTrap_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ExecuteRotateTrap()
	{
		RotateTrap();
	}

	public bool PreviewTrap(int configId)
	{
		RaycastResult.Reset();
		TrapTemplateInfo.BeginInit(configId);
		string text = TowerDefenseEventConfig.FillUpModelInfo(TrapTemplateInfo);
		TrapTemplateInfo.EndInit();
		if (text != null)
		{
			Log instance = Log.Instance;
			string text2 = "预览陷阱失败: " + text;
			_003C_003Ey__InlineArray8<(string, object)> buffer = default;
			buffer[0] = ("configId", configId);
			buffer[1] = ("trapId", TrapTemplateInfo.TrapId);
			buffer[2] = ("level", TrapTemplateInfo.Level);
			buffer[3] = ("branchId", TrapTemplateInfo.BranchId);
			buffer[4] = ("templateId", TrapTemplateInfo.TemplateId);
			buffer[5] = ("subTypeId", TrapTemplateInfo.SubTypeId);
			buffer[6] = ("combatId", TrapTemplateInfo.CombatId);
			buffer[7] = ("prefabPath", TrapTemplateInfo.PrefabPath);
			instance.Error((ELogModule)280, (ELogAuthor)61, text2, (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		InitPreviewTrapActor();
		EventSystem.Instance.Emit(EEventName.TrapDefensePreviewMachine, configId);
		return true;
	}

	private void InitPreviewTrapActor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewTrapActor == null)
		{
			PreviewTrapActor = ActorSystem.Instance.Get(TsTowerDefenseEventActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as TsTowerDefenseEventActor;
		}
		PreviewTrapActor.Init(TrapTemplateInfo);
	}

	private void DestroyPreviewTrapActor(string reason)
	{
		if (PreviewTrapActor != null && ((UnrealObject)PreviewTrapActor).IsValid())
		{
			PreviewTrapActor.Destroy(reason);
		}
		PreviewTrapActor = null;
	}

	public void RotateTrap()
	{
		TrapTemplateInfo.Rotate();
	}

	public bool IsEnoughGoldToBuildTrap()
	{
		return TowerDefenseEventModel.Instance.IsEnoughGoldToBuildTrap(TrapTemplateInfo);
	}

	[AsyncStateMachine(typeof(_003COccupyTrap_003Ed__53))]
	public UniTask<bool> OccupyTrap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COccupyTrap_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COccupyTrap_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestOccupyTrap_003Ed__54))]
	private UniTask<Nullable> RequestOccupyTrap(ITowerDefenseEventTrapInfo trapInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestOccupyTrap_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Nullable>.Create();
		obj.trapInfo = trapInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestOccupyTrap_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUnOccupyTrap_003Ed__55))]
	public UniTask<bool> UnOccupyTrap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUnOccupyTrap_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUnOccupyTrap_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestUnoccupyTrap_003Ed__56))]
	private UniTask<Nullable> RequestUnoccupyTrap(ITowerDefenseEventTrapInfo trapInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUnoccupyTrap_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Nullable>.Create();
		obj.trapInfo = trapInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUnoccupyTrap_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckRaycastOnOrgan()
	{
		ITowerDefenseEventTrapInfo towerDefenseEventTrapInfo = RaycastResult.RaycastTarget?.GetTapModel() as ITowerDefenseEventTrapInfo;
		long? num = towerDefenseEventTrapInfo?.Uid;
		if (CurRaycastOrgan != num)
		{
			CurRaycastOrgan = num;
			if (num.HasValue && num.Value != 0L)
			{
				EventSystem.Instance.Emit(EEventName.TowerDefenseRecycleRaycastNotify, towerDefenseEventTrapInfo?.DeconstructReturn);
			}
		}
	}

	public static TowerDefenseEventController GetOrCreateInstance()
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
		_Instance = new TowerDefenseEventController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerDefenseEventController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
