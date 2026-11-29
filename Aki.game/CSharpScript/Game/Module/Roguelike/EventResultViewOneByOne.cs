using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class EventResultViewOneByOne : RogueSelectResultBaseView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EventResultViewOneByOne _003C_003E4__this;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EventResultViewOneByOne eventResultViewOneByOne = _003C_003E4__this;
			try
			{
				Awaiter<UiPoolActor> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_CommonSelectItem_Prefab");
					val = UiActorPool.Instance.GetAsync(resourcePath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiPoolActor result = val.GetResult();
				eventResultViewOneByOne.CommonItemActor = result;
				UUIHorizontalLayout? horizontalLayout = eventResultViewOneByOne.GetHorizontalLayout(3);
				Func<CommonSelectItem> gridProxyCreateFunction = eventResultViewOneByOne.CreateCommonSelectItem;
				UiPoolActor commonItemActor = eventResultViewOneByOne.CommonItemActor;
				AActor obj = ((commonItemActor != null) ? ((UActorComponent)commonItemActor.UiItem).GetOwner() : null);
				eventResultViewOneByOne.CommonSelectItemLayout = new GenericLayout<CommonSelectItem, RogueGainEntry>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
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

	private EventResult EventResult;

	private int CurIndex;

	private UiPoolActor CommonItemActor;

	protected GenericLayout<CommonSelectItem, RogueGainEntry> CommonSelectItemLayout;

	public EventResultViewOneByOne(UiViewInfo info)
		: base(info)
	{
	}

	protected override void CloseBtn()
	{
		if (CurIndex + 1 >= EventResult.RogueGainEntryArray.Count)
		{
			CloseMe((bool success) =>
			{
				EventResult?.Callback?.Invoke(success);
			});
		}
		else
		{
			PlaySequence("Start");
			CurIndex++;
			Refresh();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected CommonSelectItem CreateCommonSelectItem()
	{
		return new CommonSelectItem();
	}

	protected override void OnStart()
	{
		base.OnStart();
		EventResult = OpenParam as EventResult;
		UUIItem rootComponent = ((ULGUIBehaviour)GetHorizontalLayout(3)).GetRootComponent();
		CommonItemActor.UiItem.SetUIParent(rootComponent, false);
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		CommonSelectItemLayout?.ClearChildren();
		if (CommonItemActor != null)
		{
			UiActorPool.Instance.RecycleAsync(CommonItemActor, "UiItem_CommonSelectItem_Prefab");
		}
	}

	protected override void OnDescModelChange()
	{
		Refresh();
	}

	protected override void Refresh()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(CommonSelectItemLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlySingleElementList<RogueGainEntry>(EventResult.RogueGainEntryArray[CurIndex])), (Action)(() =>
		{
			CommonSelectItemLayout.GetLayoutItemList().ForEach((CommonSelectItem item) =>
			{
				item.SetToggleUnDetermined();
			});
		}));
		RefreshTitleText();
	}

	protected void RefreshTitleText()
	{
		GetText(4).ShowTextNew("RoguelikeView_20_Text");
	}
}
