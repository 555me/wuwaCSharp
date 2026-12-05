using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattlePhantomSelectView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattlePhantomSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Expected Obj, but got Unknown
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattlePhantomSelectView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals13.PhantomLayout = new GenericLayout<RogueBattlePhantomItem, RogueResGainData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals13.GetHorizontalLayout(1), CS_0024_003C_003E8__locals13.CreatePhantomItem);
					CS_0024_003C_003E8__locals13.ElementInfoPanel = new RogueBattleElementPanel();
					CS_0024_003C_003E8__locals13.CaptionItem = new RogueBattleTopPanel();
					CS_0024_003C_003E8__locals13.CaptionItem.CloseCallback = () =>
					{
						CS_0024_003C_003E8__locals13.CloseMe();
					};
					RogueResOption optionDataById = RogueBattleModel.Instance.GetOptionDataById((int)CS_0024_003C_003E8__locals13.OpenParam);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals13.PhantomLayout.RefreshByDataAsync((IReadOnlyList<RogueResGainData>)optionDataById.RogueResGainDatas),
						CS_0024_003C_003E8__locals13.ElementInfoPanel.CreateThenShowByActorAsync((AActor)(AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals13.CaptionItem.CreateThenShowByActorAsync((AActor)(AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	public GenericLayout<RogueBattlePhantomItem, RogueResGainData>? PhantomLayout;

	public RogueBattleElementPanel? ElementInfoPanel;

	public RogueBattleTopPanel? CaptionItem;

	public RogueBattlePhantomSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnBtnConfirm)) };
	}

	private void OnBtnConfirm()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int? num = PhantomLayout?.GetSelectedGridIndex();
		if (!num.HasValue || num.Value <= 0)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RogueBattleController.Instance.SelectTokenRequest(num.Value), (Action)(() =>
			{
				CloseMe();
			})));
		}
	}

	private RogueBattlePhantomItem CreatePhantomItem()
	{
		return new RogueBattlePhantomItem
		{
			SelectCallBack = OnSelectPhantom
		};
	}

	private void OnSelectPhantom(int? index)
	{
		if (!index.HasValue)
		{
			PhantomLayout?.DeselectCurrentGridProxy();
			((UUISelectableComponent)GetButton(2)).SetSelfInteractive(false);
		}
		else
		{
			((UUISelectableComponent)GetButton(2)).SetSelfInteractive(true);
			PhantomLayout?.SelectGridProxy(index.Value);
		}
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
