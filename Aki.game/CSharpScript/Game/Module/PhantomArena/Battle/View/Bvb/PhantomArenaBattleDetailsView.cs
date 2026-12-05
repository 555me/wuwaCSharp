using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb.DamageStatistics;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDetailsView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiProhibitRefreshData, IExtraShowCursor
{
	private class EComponentDefine
	{
		public const int OwnArea = 0;

		public const int OpponentArea = 1;

		public const int BackBtn = 2;

		public const int SkipBtn = 3;

		public const int DraggableComponent = 4;

		public const int NiagaraPoint = 5;

		public const int TxtSpeed = 6;

		public const int NiagaraPointMe = 7;

		public const int CameraMoveItem = 8;

		public const int DamageStatisticsItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCurve_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[7]
					{
						phantomArenaBattleDetailsView.InitCurveZ(),
						phantomArenaBattleDetailsView.InitCurveMeX(),
						phantomArenaBattleDetailsView.InitCurveOppositeX(),
						phantomArenaBattleDetailsView.InitCurveCommon(),
						phantomArenaBattleDetailsView.InitCurveDamageX(),
						phantomArenaBattleDetailsView.InitCurveDamageYMe(),
						phantomArenaBattleDetailsView.InitCurveDamageYNpc()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCurve_003Ed__39>(ref val2, ref this);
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
	private struct _003CInitCurveCommon_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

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
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleAccumulateCommon"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveCommon_003Ed__43>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDetailsView.CurveCommon = result;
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
	private struct _003CInitCurveDamageX_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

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
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleDamage"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveDamageX_003Ed__44>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDetailsView.CurveDamageX = result;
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
	private struct _003CInitCurveDamageYMe_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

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
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleDamageY"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveDamageYMe_003Ed__45>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDetailsView.CurveDamageYMe = result;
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
	private struct _003CInitCurveDamageYNpc_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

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
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleDamageYNPC"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveDamageYNpc_003Ed__46>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDetailsView.CurveDamageYNpc = result;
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
	private struct _003CInitCurveMeX_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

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
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleAccumulateMeX"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveMeX_003Ed__41>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDetailsView.CurveMeX = result;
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
	private struct _003CInitCurveOppositeX_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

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
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleAccumulateNpcX"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveOppositeX_003Ed__42>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDetailsView.CurveOppositeX = result;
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
	private struct _003CInitCurveZ_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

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
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleAccumulateY"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveZ_003Ed__40>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaBattleDetailsView.CurveZ = result;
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
	private struct _003CInitDamageStatistics_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsView.DamageStatistics = new PhantomArenaBattleDamageStatisticsPanel();
					UniTask val = phantomArenaBattleDetailsView.DamageStatistics.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleDetailsView.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDamageStatistics_003Ed__48>(ref val2, ref this);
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
	private struct _003CInitMobileJoystick_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (Info.Instance.IsMobilePlatform())
				{
					phantomArenaBattleDetailsView.MobileJoystick = new PhantomArenaJoystick();
					UUIItem item = phantomArenaBattleDetailsView.GetItem(8);
					UniTask val2 = phantomArenaBattleDetailsView.MobileJoystick.NewByResourceId(item, "PnlJoystick");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMobileJoystick_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0097;
				}
				goto end_IL_000e;
				IL_0097:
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
	private struct _003CInitOpponentArea_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsView.OpponentArea = new PhantomArenaBattleDetailsAreaItem();
					phantomArenaBattleDetailsView.OpponentArea.IsOwn = false;
					phantomArenaBattleDetailsView.OpponentArea.RegisterProxy(phantomArenaBattleDetailsView.Proxy);
					List<long> npcEntityIdListBySort = PhantomArenaBattleModel.Instance.BattleData.GetNpcEntityIdListBySort();
					phantomArenaBattleDetailsView.OpponentArea.EntityIdList = npcEntityIdListBySort;
					UniTask val = phantomArenaBattleDetailsView.OpponentArea.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleDetailsView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOpponentArea_003Ed__38>(ref val2, ref this);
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
				phantomArenaBattleDetailsView.OpponentArea.RoleItem.SetBarActive(isOwn: false);
				if (PhantomArenaBattleModel.Instance.OpponentData.RoleId != 0)
				{
					int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
					PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(challengeId);
					phantomArenaBattleDetailsView.OpponentArea.RoleItem.RefreshHeadIcon(phantomBattleChallengeConfig.NpcHead);
				}
				phantomArenaBattleDetailsView.RefreshOpponentLife();
				phantomArenaBattleDetailsView.RefreshOpponentShield();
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
	private struct _003CInitOwnArea_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsView.OwnArea = new PhantomArenaBattleDetailsAreaItem();
					phantomArenaBattleDetailsView.OwnArea.IsOwn = true;
					phantomArenaBattleDetailsView.OwnArea.RegisterProxy(phantomArenaBattleDetailsView.Proxy);
					List<long> playerEntityIdListBySort = PhantomArenaBattleModel.Instance.BattleData.GetPlayerEntityIdListBySort();
					phantomArenaBattleDetailsView.OwnArea.EntityIdList = playerEntityIdListBySort;
					UniTask val = phantomArenaBattleDetailsView.OwnArea.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleDetailsView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOwnArea_003Ed__37>(ref val2, ref this);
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
				phantomArenaBattleDetailsView.OwnArea.RoleItem.SetBarActive(isOwn: true);
				int roleId = PhantomArenaBattleModel.Instance.OwnData.RoleId;
				PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
				phantomArenaBattleDetailsView.OwnArea.RoleItem.RefreshHeadIcon(phantomBattleCardRole.RoleHeadTexture);
				phantomArenaBattleDetailsView.RefreshOwnLife();
				phantomArenaBattleDetailsView.RefreshOwnShield();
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
	private struct _003COnBeforeStartAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsView.Proxy.RegisterView(phantomArenaBattleDetailsView);
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						phantomArenaBattleDetailsView.InitOwnArea(),
						phantomArenaBattleDetailsView.InitOpponentArea(),
						phantomArenaBattleDetailsView.InitMobileJoystick(),
						phantomArenaBattleDetailsView.InitCurve(),
						phantomArenaBattleDetailsView.InitDamageStatistics()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__49>(ref val2, ref this);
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
				phantomArenaBattleDetailsView.InitHeadStatePanel();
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
	private struct _003COnMeWinDamage_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string damageNiagaraPath = phantomArenaBattleDetailsView.GetDamageNiagaraPath(phantomArenaBattleDetailsView.MeOriginalDamage);
					UniTask val = phantomArenaBattleDetailsView.SetNiagaraSystemByPathAsync(damageNiagaraPath, phantomArenaBattleDetailsView.GetUiNiagara(7));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnMeWinDamage_003Ed__77>(ref val2, ref this);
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
				UUINiagara? uiNiagara = phantomArenaBattleDetailsView.GetUiNiagara(7);
				if (uiNiagara != null)
				{
					((UUIItem)uiNiagara).SetUIActive(true);
				}
				FVectorDouble headLocation = phantomArenaBattleDetailsView.OpponentArea.GetHeadLocation();
				FVectorDouble headLocation2 = phantomArenaBattleDetailsView.OwnArea.GetHeadLocation();
				UUINiagara? uiNiagara2 = phantomArenaBattleDetailsView.GetUiNiagara(7);
				if (uiNiagara2 != null)
				{
					((USceneComponent)uiNiagara2).D_K2_SetWorldLocation(headLocation2, false, ref WorldGlobal.SweepHitResult, false);
				}
				phantomArenaBattleDetailsView.TweenerMeX.PlayTween((float)headLocation2.X, (float)headLocation.X, 0.4f, phantomArenaBattleDetailsView.CurveDamageX);
				phantomArenaBattleDetailsView.TweenerMeZ.PlayTween((float)headLocation2.Z, (float)headLocation.Z, 0.4f, phantomArenaBattleDetailsView.CurveDamageYMe);
				AudioSystem.Instance.PostEvent("play_ui_phantomarena_missile_shot_settlement");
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
	private struct _003COnOpponentWinDamage_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsView phantomArenaBattleDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string damageNiagaraPath = phantomArenaBattleDetailsView.GetDamageNiagaraPath(phantomArenaBattleDetailsView.NpcOriginalDamage);
					UniTask val = phantomArenaBattleDetailsView.SetNiagaraSystemByPathAsync(damageNiagaraPath, phantomArenaBattleDetailsView.GetUiNiagara(5));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnOpponentWinDamage_003Ed__76>(ref val2, ref this);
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
				UUINiagara? uiNiagara = phantomArenaBattleDetailsView.GetUiNiagara(5);
				if (uiNiagara != null)
				{
					((UUIItem)uiNiagara).SetUIActive(true);
				}
				FVectorDouble headLocation = phantomArenaBattleDetailsView.OwnArea.GetHeadLocation();
				FVectorDouble headLocation2 = phantomArenaBattleDetailsView.OpponentArea.GetHeadLocation();
				UUINiagara? uiNiagara2 = phantomArenaBattleDetailsView.GetUiNiagara(5);
				if (uiNiagara2 != null)
				{
					((USceneComponent)uiNiagara2).D_K2_SetWorldLocation(headLocation2, false, ref WorldGlobal.SweepHitResult, false);
				}
				phantomArenaBattleDetailsView.TweenerNpcX.PlayTween((float)headLocation2.X, (float)headLocation.X, 0.4f, phantomArenaBattleDetailsView.CurveDamageX);
				phantomArenaBattleDetailsView.TweenerNpcZ.PlayTween((float)headLocation2.Z, (float)headLocation.Z, 0.4f, phantomArenaBattleDetailsView.CurveDamageYNpc);
				AudioSystem.Instance.PostEvent("play_ui_phantomarena_missile_shot_settlement");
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

	private const int ANIM_DAMAGE_DELAY = 4500;

	private const int DAMAGE_FIRST = 10;

	protected PhantomArenaBattleDetailsAreaItem OwnArea;

	protected PhantomArenaBattleDetailsAreaItem OpponentArea;

	protected PhantomArenaBattleDetailsViewProxy Proxy;

	protected BattleHeadStatePanel HeadStatePanel;

	protected PhantomArenaJoystick MobileJoystick;

	protected PhantomArenaBattleDamageStatisticsPanel DamageStatistics;

	protected bool IsWin;

	protected bool AccumulateTween;

	protected bool AnimDamageTween;

	protected UCurveFloat CurveZ;

	protected UCurveFloat CurveMeX;

	protected UCurveFloat CurveOppositeX;

	protected UCurveFloat CurveCommon;

	protected UCurveFloat CurveDamageX;

	protected UCurveFloat CurveDamageYMe;

	protected UCurveFloat CurveDamageYNpc;

	protected LguiFloatTween TweenerNpcX;

	protected LguiFloatTween TweenerNpcZ;

	protected LguiFloatTween TweenerMeX;

	protected LguiFloatTween TweenerMeZ;

	protected LevelSequencePlayer SequencePlayer;

	protected int MeDamaged;

	protected int MeBeforeDamaged;

	protected int MeOriginalDamage;

	protected int NpcDamaged;

	protected int NpcBeforeDamaged;

	protected int NpcOriginalDamage;

	protected bool IsFinishSettle;

	protected string FlowListName = "";

	protected bool DamageAnimEnd;

	protected TimerHandle TimeHandle;

	protected override void OnRegisterComponent()
	{
		Proxy = OpenParam as PhantomArenaBattleDetailsViewProxy;
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIDraggableComponent)),
			(5, typeof(UUINiagara)),
			(6, typeof(UUIText)),
			(7, typeof(UUINiagara)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickBackBtn)),
			(3, new Action(OnClickSkipBtn))
		};
	}

	[AsyncStateMachine(typeof(_003CInitMobileJoystick_003Ed__36))]
	private UniTask InitMobileJoystick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMobileJoystick_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMobileJoystick_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitOwnArea_003Ed__37))]
	private UniTask InitOwnArea()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOwnArea_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOwnArea_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitOpponentArea_003Ed__38))]
	private UniTask InitOpponentArea()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOpponentArea_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOpponentArea_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurve_003Ed__39))]
	private UniTask InitCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurve_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurve_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurveZ_003Ed__40))]
	private UniTask InitCurveZ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveZ_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveZ_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurveMeX_003Ed__41))]
	private UniTask InitCurveMeX()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveMeX_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveMeX_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurveOppositeX_003Ed__42))]
	private UniTask InitCurveOppositeX()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveOppositeX_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveOppositeX_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurveCommon_003Ed__43))]
	private UniTask InitCurveCommon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveCommon_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveCommon_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurveDamageX_003Ed__44))]
	private UniTask InitCurveDamageX()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveDamageX_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveDamageX_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurveDamageYMe_003Ed__45))]
	private UniTask InitCurveDamageYMe()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveDamageYMe_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveDamageYMe_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCurveDamageYNpc_003Ed__46))]
	private UniTask InitCurveDamageYNpc()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveDamageYNpc_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveDamageYNpc_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitHeadStatePanel()
	{
		HeadStatePanel = (UiManager.Instance.GetViewByName(EUiViewName.BattleView)?.OpenParam as BattleViewProxy)?.HeadStatePanel;
	}

	[AsyncStateMachine(typeof(_003CInitDamageStatistics_003Ed__48))]
	private UniTask InitDamageStatistics()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDamageStatistics_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDamageStatistics_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__49))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnDamageAnimEnd);
		TweenerNpcX = new LguiFloatTween();
		TweenerNpcX.BindUpdateTween(TweenCallNpcX);
		TweenerNpcX.BindCompleteTween(OnTweenerNpcXEnd);
		TweenerNpcZ = new LguiFloatTween();
		TweenerNpcZ.BindUpdateTween(TweenCallNpcZ);
		TweenerMeX = new LguiFloatTween();
		TweenerMeX.BindUpdateTween(TweenCallMeX);
		TweenerMeX.BindCompleteTween(OnTweenerMeXEnd);
		TweenerMeZ = new LguiFloatTween();
		TweenerMeZ.BindUpdateTween(TweenCallMeZ);
		UUINiagara? uiNiagara = GetUiNiagara(5);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(7);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(false);
		}
		BattleUiModel.Instance.ChildViewData?.AddBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.PhantomArena);
		InitBattleEntityList();
		RegisterExtraShowCursor();
		RegisterExtraUiProhibitRefresh();
		SetSpeedText();
		EFunctionType functionId = (PhantomArenaBattleModel.Instance.IsOldBvb ? EFunctionType.PhantomArenaSkipFuncUnlock : EFunctionType.PermanentPhantomArenaSkipFuncUnlock);
		bool uIActive = FunctionModel.Instance.IsOpen(functionId);
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		EventSystem.Instance.Add<float>(EEventName.PlotSequencePlay, OnPlotStart);
		EventSystem.Instance.Add(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotEnd));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PhantomArenaStartTurnResult, (Delegate)new Action<PhantomBattleBvBSettleNotify>(OnTurnBattleEnd));
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnAnimEvent));
		EventSystem.Instance.Add(EEventName.OnPhantomArenaBattleDamageAccumulateEnd, (Action)OnAccumulateAnimEnd);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PhantomArenaStartTurnResult, (Delegate)new Action<PhantomBattleBvBSettleNotify>(OnTurnBattleEnd));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnAnimEvent));
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaBattleDamageAccumulateEnd, (Action)OnAccumulateAnimEnd);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.PlotSequencePlay, (Delegate)new Action<float>(OnPlotStart));
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotEnd));
		UnRegisterExtraShowCursor();
		UnRegisterExtraUiProhibitRefresh();
		BattleUiModel.Instance.ChildViewData?.RemoveBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.PhantomArena);
		Proxy.DialogManager.Clear();
		TweenerNpcX.Destroy();
		TweenerNpcZ.Destroy();
		TweenerMeX.Destroy();
		TweenerMeZ.Destroy();
		CurveZ = null;
		CurveMeX = null;
		CurveOppositeX = null;
		CurveCommon = null;
		CurveDamageX = null;
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomArenaBattleFloatTips))
		{
			UiManager.Instance.CloseView(EUiViewName.PhantomArenaBattleFloatTips);
		}
		RemoveTimerHandle();
		PhantomArenaBattleModel.Instance.SetIsInBattle(inBattle: false);
		UiManager.Instance.CloseView(EUiViewName.PhantomArenaBattleDamageView);
	}

	protected override void OnTick(float deltaTime)
	{
		HeadStatePanel?.Tick(deltaTime);
		OwnArea?.TickMonster(deltaTime);
		OpponentArea?.TickMonster(deltaTime);
		MobileJoystick?.Tick(deltaTime);
		DamageStatistics?.Tick(deltaTime);
	}

	private void OnClickBackBtn()
	{
		InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton(PhantomArenaBattleModel.Instance.OnClickExitButtonConfirm);
	}

	private void OnClickSkipBtn()
	{
		PhantomArenaBattleModel.Instance.SetSpeedUp();
		SetSpeedText();
	}

	private void RegisterExtraShowCursor()
	{
		InputExtraShowCursorCenter.Instance.RegisterExtraRefreshData(ViewInfo.Name, this);
	}

	private void UnRegisterExtraShowCursor()
	{
		InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData(ViewInfo.Name);
	}

	private void RegisterExtraUiProhibitRefresh()
	{
		UiProhibitFightInputCenter.Instance.RegisterExtraRefreshData(ViewInfo.Name, this);
	}

	private void UnRegisterExtraUiProhibitRefresh()
	{
		UiProhibitFightInputCenter.Instance.UnRegisterExtraRefreshData(ViewInfo.Name);
	}

	private void InitBattleEntityList()
	{
		List<long> allEntityIdList = PhantomArenaBattleModel.Instance.BattleData.GetAllEntityIdList();
		Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "场上的实体列表", new ReadOnlySpan<(string, object)>(("entityIdList", (object)allEntityIdList)));
	}

	private void RefreshOwnLife()
	{
		int battleStatusValue = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		int battleStatusValue2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		OwnArea.RoleItem.RefreshLifeNum(battleStatusValue, battleStatusValue2);
	}

	private void RefreshOwnShield()
	{
		int battleBattleAttr = PhantomArenaBattleModel.Instance.OwnData.GetBattleBattleAttr((PhantomBattleCardAttr)5);
		OwnArea.RoleItem.RefreshShieldNum(battleBattleAttr);
	}

	private void RefreshOpponentLife()
	{
		int battleStatusValue = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
		int battleStatusValue2 = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
		OpponentArea.RoleItem.RefreshLifeNum(battleStatusValue, battleStatusValue2);
	}

	private void RefreshOpponentShield()
	{
		int battleBattleAttr = PhantomArenaBattleModel.Instance.OpponentData.GetBattleBattleAttr((PhantomBattleCardAttr)5);
		OpponentArea.RoleItem.RefreshShieldNum(battleBattleAttr);
	}

	private void SetSpeedText()
	{
		float speedUpText = PhantomArenaBattleModel.Instance.GetSpeedUpText();
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText($"{speedUpText:F1}X", true);
		}
	}

	public void SetOwnAllSettlePoint(int allSettlePoint)
	{
		OwnArea.SetSettlePoint(allSettlePoint);
	}

	public void SetOpponentSettlePoint(int opponentSettlePoint)
	{
		OpponentArea.SetSettlePoint(opponentSettlePoint);
	}

	public bool CheckCondition()
	{
		HashSet<EUiViewName> hashSet = InputDistributeModel.Instance?.GetNotAllowFightInputViewNameSet();
		if (hashSet == null || hashSet.Count == 0)
		{
			return false;
		}
		List<EUiViewName> list = new List<EUiViewName>(hashSet);
		if (list[list.Count - 1] != ViewInfo.Name)
		{
			return false;
		}
		return true;
	}

	public string[] GetDistributeTags()
	{
		if (!Proxy.IsInGamepadNavigation)
		{
			if (InputManager.Instance.IsShowMouseCursor() && Info.Instance.IsInKeyBoard())
			{
				return new string[1] { "UiInputRoot.MouseInputTag" };
			}
			return new string[3] { "FightInputRoot", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" };
		}
		return new string[2] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" };
	}

	public bool IsShowCursor()
	{
		HashSet<EUiViewName> hashSet = InputDistributeModel.Instance?.GetNotAllowFightInputViewNameSet();
		if (hashSet == null || hashSet.Count == 0)
		{
			return true;
		}
		List<EUiViewName> list = new List<EUiViewName>(hashSet);
		if (list[list.Count - 1] != ViewInfo.Name)
		{
			return true;
		}
		return false;
	}

	private void ShowBattleSettleWinAnim()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("isWin", IsWin);
		buffer[1] = ("MeDamaged", MeDamaged);
		buffer[2] = ("NpcDamaged", NpcDamaged);
		instance.Info((ELogModule)269, (ELogAuthor)78, "声骸竞技场BvB结算表现开始", (ReadOnlySpan<(string, object)>)buffer);
		NpcBeforeDamaged = OwnArea.GetBeforeDamage();
		MeBeforeDamaged = OpponentArea.GetBeforeDamage();
		if (NpcBeforeDamaged == 0 && MeBeforeDamaged == 0)
		{
			PhantomArenaBattleModel.Instance.TryPhantomBattleDealCardNotify();
			return;
		}
		OwnArea?.SetHitNum(MeDamaged);
		OpponentArea?.SetHitNum(NpcDamaged);
		if (IsWin || NpcBeforeDamaged > 0)
		{
			OwnArea?.StartShowWinAnim();
		}
		if (!IsWin || MeBeforeDamaged > 0)
		{
			OpponentArea?.StartShowWinAnim();
		}
	}

	private void OnTurnBattleEnd(PhantomBattleBvBSettleNotify resultData)
	{
		IsWin = resultData.IsWin;
		NpcDamaged = resultData.NpcDeductLife;
		NpcOriginalDamage = resultData.NpcOriginalDamage;
		MeDamaged = resultData.PlayerDeductLife;
		MeOriginalDamage = resultData.PlayerOriginalDamage;
		IsFinishSettle = resultData.IsFinalSettle;
		ShowBattleSettleWinAnim();
	}

	private void OnAnimEvent(string param)
	{
		if (param == EPhantomBattleHeadAnim.DamageAccumulate.ToString())
		{
			if (!AccumulateTween)
			{
				AccumulateTween = true;
				if (IsWin || NpcBeforeDamaged > 0)
				{
					OwnArea?.StartAccumulate(CurveMeX, CurveZ, CurveCommon);
				}
				if (!IsWin && MeBeforeDamaged > 0)
				{
					OpponentArea?.StartAccumulate(CurveOppositeX, CurveZ, CurveCommon);
				}
			}
		}
		else if (param == EPhantomBattleHeadAnim.Damage.ToString())
		{
			if (!AnimDamageTween)
			{
				AnimDamageTween = true;
				if (MeDamaged > 0)
				{
					OwnArea?.SetDamageTween(CurveDamageX, MeDamaged);
				}
			}
		}
		else if (param == EPhantomBattleHeadAnim.DamageNPC.ToString() && !AnimDamageTween)
		{
			AnimDamageTween = true;
			if (NpcDamaged > 0)
			{
				OpponentArea?.SetDamageTween(CurveDamageX, NpcDamaged);
			}
		}
	}

	private string GetDamageNiagaraPath(int damage)
	{
		string text = "";
		text = ((damage >= 10) ? "NS_Fx_LGUI_Trail_1" : "NS_Fx_LGUI_Trail_0");
		return UiResourceConfig.Instance.GetResourcePath(text);
	}

	[AsyncStateMachine(typeof(_003COnOpponentWinDamage_003Ed__76))]
	private UniTask OnOpponentWinDamage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpponentWinDamage_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpponentWinDamage_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnMeWinDamage_003Ed__77))]
	private UniTask OnMeWinDamage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnMeWinDamage_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnMeWinDamage_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RemoveTimerHandle()
	{
		if (TimeHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeHandle);
			TimeHandle = null;
		}
	}

	protected override string OnGetBgm()
	{
		if (PhantomArenaBattleModel.Instance.IsOldBvb)
		{
			return ViewInfo.LoopAudioEvent;
		}
		return "play_ui_music_3_0_arena_card_battle";
	}

	private void TweenCallNpcX(float value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara? uiNiagara = GetUiNiagara(5);
		Nullable val = ((uiNiagara != null) ? new Nullable(((USceneComponent)uiNiagara).D_K2_GetComponentLocation()) : ((Nullable)null));
		if (val.HasValue)
		{
			FVectorDouble val2 = Vector.Create((double)value, val.Value.Y, val.Value.Z).ToUeVector(false);
			UUINiagara? uiNiagara2 = GetUiNiagara(5);
			if (uiNiagara2 != null)
			{
				((USceneComponent)uiNiagara2).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}

	private void TweenCallNpcZ(float value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara? uiNiagara = GetUiNiagara(5);
		Nullable val = ((uiNiagara != null) ? new Nullable(((USceneComponent)uiNiagara).D_K2_GetComponentLocation()) : ((Nullable)null));
		if (val.HasValue)
		{
			FVectorDouble val2 = Vector.Create(val.Value.X, val.Value.Y, (double)value).ToUeVector(false);
			UUINiagara? uiNiagara2 = GetUiNiagara(5);
			if (uiNiagara2 != null)
			{
				((USceneComponent)uiNiagara2).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}

	private void TweenCallMeX(float value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara? uiNiagara = GetUiNiagara(7);
		Nullable val = ((uiNiagara != null) ? new Nullable(((USceneComponent)uiNiagara).D_K2_GetComponentLocation()) : ((Nullable)null));
		if (val.HasValue)
		{
			FVectorDouble val2 = Vector.Create((double)value, val.Value.Y, val.Value.Z).ToUeVector(false);
			UUINiagara? uiNiagara2 = GetUiNiagara(7);
			if (uiNiagara2 != null)
			{
				((USceneComponent)uiNiagara2).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}

	private void TweenCallMeZ(float value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara? uiNiagara = GetUiNiagara(7);
		Nullable val = ((uiNiagara != null) ? new Nullable(((USceneComponent)uiNiagara).D_K2_GetComponentLocation()) : ((Nullable)null));
		if (val.HasValue)
		{
			FVectorDouble val2 = Vector.Create(val.Value.X, val.Value.Y, (double)value).ToUeVector(false);
			UUINiagara? uiNiagara2 = GetUiNiagara(7);
			if (uiNiagara2 != null)
			{
				((USceneComponent)uiNiagara2).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}

	private void OnTweenerNpcXEnd()
	{
		UUINiagara? uiNiagara = GetUiNiagara(5);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		SequencePlayer?.PlayLevelSequenceByName(EPhantomBattleHeadAnim.Damage.ToString());
		RefreshOwnShield();
	}

	private void OnTweenerMeXEnd()
	{
		UUINiagara? uiNiagara = GetUiNiagara(7);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		SequencePlayer?.PlayLevelSequenceByName(EPhantomBattleHeadAnim.DamageNPC.ToString());
		RefreshOpponentShield();
	}

	private void OnAccumulateAnimEnd()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (IsWin && IsFinishSettle)
		{
			int instId = PhantomArenaBattleModel.Instance.InstId;
			Nullable seqConfig = PhantomArenaConfig.Instance.GetSeqConfig(instId);
			if (!seqConfig.HasValue)
			{
				PhantomArenaBattleModel.Instance.TryPhantomBattleDealCardNotify();
				Log.Instance.Error((ELogModule)269, (ELogAuthor)78, "声骸竞技场3D BvB缺少胜利Seq配置", new ReadOnlySpan<(string, object)>(("instId", (object)instId)));
				return;
			}
			PhantomBattleWinSeq value = seqConfig.Value;
			FlowListName = value.FlowListName;
			FlowController instance = FlowController.Instance;
			value = seqConfig.Value;
			string flowListName = value.FlowListName;
			value = seqConfig.Value;
			int flowId = value.FlowId;
			value = seqConfig.Value;
			instance.StartFlow(flowListName, flowId, value.StateId, null, 0L);
		}
		else
		{
			if (MeBeforeDamaged > 0)
			{
				UniTaskExtensions.Forget(OnOpponentWinDamage());
			}
			if (NpcBeforeDamaged > 0)
			{
				UniTaskExtensions.Forget(OnMeWinDamage());
			}
		}
	}

	private void OnDamageAnimEnd(string name)
	{
		if ((!(name != EPhantomBattleHeadAnim.Damage.ToString()) || !(name != EPhantomBattleHeadAnim.DamageNPC.ToString())) && !DamageAnimEnd)
		{
			DamageAnimEnd = true;
			PhantomArenaBattleModel.Instance.TryPhantomBattleDealCardNotify();
		}
	}

	private void OnPlotStart(float viewBlendDuration)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		if (IsWin && !(FlowListName == ""))
		{
			int battleStatusValue = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)0);
			int battleStatusValue2 = PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)1);
			OpponentArea?.RoleItem.RefreshLifeNum(Math.Max(battleStatusValue, 0), battleStatusValue2);
			HeadStatePanel?.RefreshAllHeadState(0f);
			TimeHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.PhantomArenaBattleDamageView, MeOriginalDamage);
				TimeHandle = null;
			}), 4500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnPlotEnd(PlotResultInfo plotInfo)
	{
		if (IsWin && !(plotInfo.FlowListName != FlowListName))
		{
			if (TimeHandle != null)
			{
				RemoveTimerHandle();
			}
			else
			{
				UiManager.Instance.CloseView(EUiViewName.PhantomArenaBattleDamageView);
			}
			PhantomArenaBattleModel.Instance.TryPhantomBattleDealCardNotify();
		}
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)last == 2)
		{
			Proxy.SetIsInGamepadNavigation(isInGamepadNavigation: false);
		}
	}
}
