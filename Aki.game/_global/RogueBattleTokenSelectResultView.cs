using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RogueBattleTokenSelectResultView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleTokenSelectResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleTokenSelectResultView rogueBattleTokenSelectResultView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					MapRogueOp opData = MapRogueModel.Instance.GetOpData((int)rogueBattleTokenSelectResultView.OpenParam);
					if (opData != null)
					{
						AddTokenView addTokenView = opData.Data.ShowViewOp.AddTokenView;
						rogueBattleTokenSelectResultView.TokenLayout = new GenericLayout<RogueBattleTokenItem, RogueResGainData>((UUILayoutBase)(object)rogueBattleTokenSelectResultView.GetHorizontalLayout(0), rogueBattleTokenSelectResultView.CreateItem);
						rogueBattleTokenSelectResultView.TopPanel = new RogueBattleTopPanel();
						if (addTokenView.Type == 1)
						{
							rogueBattleTokenSelectResultView.Index = int.MaxValue;
							rogueBattleTokenSelectResultView.PerShowCount = addTokenView.RogueResGainDatas.Count;
							val2 = rogueBattleTokenSelectResultView.TokenLayout.RefreshByDataAsync((IReadOnlyList<RogueResGainData>)addTokenView.RogueResGainDatas);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
								return;
							}
							goto IL_0114;
						}
						rogueBattleTokenSelectResultView.Index = 0;
						rogueBattleTokenSelectResultView.PerShowCount = 1;
						List<RogueResGainData> list = new List<RogueResGainData>();
						if (addTokenView.RogueResGainDatas.Count > 0)
						{
							list.Add(addTokenView.RogueResGainDatas[0]);
						}
						val2 = rogueBattleTokenSelectResultView.TokenLayout.RefreshByDataAsync(list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_01c3;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c3;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0114:
					val.GetResult();
					goto IL_01ca;
					IL_01c3:
					val.GetResult();
					goto IL_01ca;
					IL_01ca:
					val2 = rogueBattleTokenSelectResultView.TopPanel.CreateThenShowByActorAsync(((UActorComponent)rogueBattleTokenSelectResultView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
				}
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

	private GenericLayout<RogueBattleTokenItem, RogueResGainData>? TokenLayout;

	private RogueBattleTopPanel? TopPanel;

	private int Index;

	private int PerShowCount = 1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickBtnMask)) };
	}

	private void OnClickBtnMask()
	{
		MapRogueOp opData = MapRogueModel.Instance.GetOpData((int)OpenParam);
		if (opData == null)
		{
			return;
		}
		AddTokenView addTokenView = opData.Data.ShowViewOp.AddTokenView;
		if (addTokenView.Type == 1)
		{
			MapRogueModel.Instance.ExecuteOpData((int)OpenParam);
			CloseMe();
			return;
		}
		Index++;
		if (Index >= addTokenView.RogueResGainDatas.Count)
		{
			MapRogueModel.Instance.ExecuteOpData((int)OpenParam);
			CloseMe();
		}
		else
		{
			TokenLayout.RefreshByData(new List<RogueResGainData>((IEnumerable<RogueResGainData>)addTokenView.RogueResGainDatas).GetRange(Index, PerShowCount));
		}
	}

	private RogueBattleTokenItem CreateItem()
	{
		return new RogueBattleTokenItem();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
