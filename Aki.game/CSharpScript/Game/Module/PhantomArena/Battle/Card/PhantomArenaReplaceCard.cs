using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card;

public class PhantomArenaReplaceCard : GridProxyAbstract<PhantomCardData>, IPhantomCardProxy, IPhantomCardProxyBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaReplaceCard _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaReplaceCard phantomArenaReplaceCard = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaReplaceCard.Card = new PhantomArenaCard();
					string item = (PhantomArenaBattleModel.Instance.IsOldBvb ? "PnlStateChange" : "PnlStateChange_New");
					phantomArenaReplaceCard.Card.AddComponentsRegisterInfoByResourceId(Tuple.Create(ECardItemComponent.CardReplaceComponent, item));
					phantomArenaReplaceCard.Card.SetCardProxy(phantomArenaReplaceCard);
					UniTask val = phantomArenaReplaceCard.Card.CreateThenShowByActorAsync(phantomArenaReplaceCard.GetRootActor());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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

	public PhantomArenaCard Card;

	public Action<int, bool> ClickCallback;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(PhantomCardData data, bool isSelected, int gridIndex)
	{
		Card.Refresh(data);
	}

	private void ShowReplaceState()
	{
		Card.GetComponent<CardReplaceComponent>(ECardItemComponent.CardReplaceComponent)?.SetActive(visibility: true);
	}

	private void HideReplaceState()
	{
		Card.GetComponent<CardReplaceComponent>(ECardItemComponent.CardReplaceComponent)?.SetActive(visibility: false);
	}

	public void PointerClickCard(int id, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ShowReplaceState();
			ClickCallback?.Invoke(id, arg2: true);
		}
		else
		{
			HideReplaceState();
			ClickCallback?.Invoke(id, arg2: false);
		}
	}

	public void SetSelectState(bool value)
	{
		Card.SetSelectedState(value);
	}

	public void PointerEnterCard(int id)
	{
	}

	public void PointerDownCard(int id, ULGUIPointerEventData eventData)
	{
	}

	public override object GetKey(PhantomCardData data, int displayIndex)
	{
		return data.CardId;
	}
}
