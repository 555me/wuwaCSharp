using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem;

public abstract class CardItemBase<TItemData> : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardItemBase<TItemData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardItemBase<TItemData> cardItemBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01b8;
					}
					cardItemBase.RegisterCardComponent();
					List<UniTask> list = new List<UniTask>();
					List<TCardComponentsRegisterInfoByItem>.Enumerator enumerator = cardItemBase.ComponentsRegisterInfoByItem.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							TCardComponentsRegisterInfoByItem current = enumerator.Current;
							ECardItemComponent componentType = current.ComponentType;
							UUIItem item = current.Item;
							ICardComponentBase cardComponentBase = cardItemBase.AddComponent(componentType);
							if (cardComponentBase != null)
							{
								UniTask item2 = cardComponentBase.CreateByActorAsync(((UActorComponent)item).GetOwner());
								list.Add(item2);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<TCardComponentsRegisterInfoByResourceId>.Enumerator enumerator2 = cardItemBase.ComponentsRegisterInfoByResourceId.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							TCardComponentsRegisterInfoByResourceId current2 = enumerator2.Current;
							ECardItemComponent componentType2 = current2.ComponentType;
							string resourceId = current2.ResourceId;
							UUIItem parentItem = current2.ParentItem;
							ICardComponentBase cardComponentBase2 = cardItemBase.AddComponent(componentType2);
							if (cardComponentBase2 != null)
							{
								UniTask item3 = cardComponentBase2.CreateByResourceIdAsync(resourceId, parentItem);
								list.Add(item3);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				val2 = cardItemBase.OnBeforeChildStartAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_01b8;
				IL_01b8:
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

	protected List<TCardComponentsRegisterInfoByItem> ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>();

	protected List<TCardComponentsRegisterInfoByResourceId> ComponentsRegisterInfoByResourceId = new List<TCardComponentsRegisterInfoByResourceId>();

	private readonly Dictionary<ECardItemComponent, ICardComponentBase> ComponentsMap = new Dictionary<ECardItemComponent, ICardComponentBase>();

	private void RegisterCardComponent()
	{
		OnRegisterCardComponent();
	}

	protected virtual void OnRegisterCardComponent()
	{
	}

	[AsyncStateMachine(typeof(CardItemBase<>._003COnBeforeStartAsync_003Ed__5))]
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

	private ICardComponentBase? AddComponent(ECardItemComponent key)
	{
		ICardComponentBase cardComponentBase = GetComponent<ICardComponentBase>(key);
		if (cardComponentBase != null)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)44, "重复添加组件", default(ReadOnlySpan<(string, object)>));
			return cardComponentBase;
		}
		if (CardItemDefine.cardItemCreatorMap.ContainsKey(key))
		{
			cardComponentBase = CardItemDefine.cardItemCreatorMap[key]();
			ComponentsMap[key] = cardComponentBase;
		}
		return cardComponentBase;
	}

	public T? GetComponent<T>(ECardItemComponent key) where T : class, ICardComponentBase
	{
		if (!ComponentsMap.TryGetValue(key, out ICardComponentBase value))
		{
			return null;
		}
		return value as T;
	}

	public abstract void Refresh(TItemData data);

	protected virtual UniTask OnBeforeChildStartAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
