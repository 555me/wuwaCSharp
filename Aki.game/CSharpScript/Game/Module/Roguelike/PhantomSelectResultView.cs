using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomSelectResultView : RogueSelectResultBaseView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomSelectResultView _003C_003E4__this;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomSelectResultView phantomSelectResultView = _003C_003E4__this;
			try
			{
				Awaiter<UiPoolActor> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_PhantomSelectItem_Prefab");
					val = UiActorPool.Instance.GetAsync(resourcePath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003COnCreateAsync_003Ed__4>(ref val, ref this);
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
				phantomSelectResultView.UiPoolActorPrivate = result;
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

	private RogueSelectResult? RogueSelectResult;

	private GenericLayout<PhantomSelectItem, IPhantomSelectItemContextData>? PhantomSelectItemLayout;

	private UiPoolActor? UiPoolActorPrivate;

	public PhantomSelectResultView(UiViewInfo info)
		: base(info)
	{
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__4))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		RogueSelectResult = OpenParam as RogueSelectResult;
		UiPoolActorPrivate.UiItem.SetUIParent(((ULGUIBehaviour)GetHorizontalLayout(3)).GetRootComponent(), false);
		PhantomSelectItemLayout = new GenericLayout<PhantomSelectItem, IPhantomSelectItemContextData>((UUILayoutBase)(object)GetHorizontalLayout(3), CreatePhantomSelectItem);
	}

	private PhantomSelectItem CreatePhantomSelectItem()
	{
		return new PhantomSelectItem(isRaycastTarget: false);
	}

	protected override void OnBeforeDestroy()
	{
		if (UiPoolActorPrivate != null)
		{
			UiActorPool.Instance.RecycleAsync(UiPoolActorPrivate, "UiItem_PhantomSelectItem_Prefab");
		}
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnDescModelChange()
	{
		Refresh();
	}

	protected override void Refresh()
	{
		RefreshPhantomSelectItemList();
		RefreshTitleText();
	}

	private void RefreshPhantomSelectItemList()
	{
		PhantomSelectItemContextData phantomSelectItemContextData = new PhantomSelectItemContextData
		{
			RogueGainEntry = RogueSelectResult.NewRogueGainEntry,
			RoguelikeInfo = RoguelikeModel.Instance.RogueInfo
		};
		int num = 1;
		List<IPhantomSelectItemContextData> list = new List<IPhantomSelectItemContextData>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<IPhantomSelectItemContextData> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = phantomSelectItemContextData;
		List<IPhantomSelectItemContextData> data = list;
		PhantomSelectItemLayout.RefreshByData(data);
	}

	protected void RefreshTitleText()
	{
		if (RogueSelectResult.OldRogueGainEntry == null)
		{
			GetText(4).ShowTextNew("RoguelikeView_25_Text");
		}
		else
		{
			GetText(4).ShowTextNew("RoguelikeView_19_Text");
		}
	}
}
