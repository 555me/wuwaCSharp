using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class PhantomArenaBattleLoadingItem : GridProxyAbstract<IPhantomArenaBattleLoadingInfo>
{
	private class ELoadingItem
	{
		public const int CardItem = 0;

		public const int SpriteState = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleLoadingItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleLoadingItem phantomArenaBattleLoadingItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleLoadingItem.CardItem = new PhantomArenaCard();
					UniTask val = phantomArenaBattleLoadingItem.CardItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleLoadingItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private const int CARD_FRONT = 3;

	private const int CARD_TOTAL = 6;

	protected PhantomArenaCard CardItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(IPhantomArenaBattleLoadingInfo data, bool isSelected, int gridIndex)
	{
		if (data.CardData != null)
		{
			CardItem.SetUiActive(visibility: true);
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			CardItem.Refresh(data.CardData);
			return;
		}
		CardItem.SetUiActive(visibility: false);
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(true);
		}
		if (data.IsMe)
		{
			string resourceId = ((data.Index < 3) ? "SP_LoadingMeFront" : "SP_LoadingMeBack");
			RefreshCardFaceByResource(resourceId);
		}
		else
		{
			string resourceId2 = ((data.Index >= 3) ? "SP_LoadingPlayerFront" : "SP_LoadingPlayerBack");
			RefreshCardFaceByResource(resourceId2);
		}
	}

	public void RefreshCardFaceByResource(string resourceId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (resourcePath != null)
		{
			UUISprite sprite = GetSprite(1);
			if (sprite != null)
			{
				SetSpriteByPath(resourcePath, sprite, setSize: false);
			}
		}
	}
}
