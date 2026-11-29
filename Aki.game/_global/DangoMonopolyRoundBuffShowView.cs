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

public class DangoMonopolyRoundBuffShowView : DangoMonopolyViewBase
{
	private enum EChildType
	{
		BtnClose,
		TxtTitle,
		BtnEmpty,
		VLayoutProperty,
		ItemProperty
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyRoundBuffShowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyRoundBuffShowView dangoMonopolyRoundBuffShowView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoMonopolyRoundBuffShowView.InitDataParam();
					UniTask val = ((UiPanelBase)dangoMonopolyRoundBuffShowView).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				UUILayoutBase? layoutBase = dangoMonopolyRoundBuffShowView.GetLayoutBase(3);
				Func<DangoMonopolyRoundBuffShowItem> gridProxyCreateFunction = dangoMonopolyRoundBuffShowView.CreateBuffItem;
				AActor owner = ((UActorComponent)dangoMonopolyRoundBuffShowView.GetItem(4)).GetOwner();
				dangoMonopolyRoundBuffShowView.BuffLayout = new GenericLayout<DangoMonopolyRoundBuffShowItem, IDangoMonopolyRoundBuffData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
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

	private GenericLayout<DangoMonopolyRoundBuffShowItem, IDangoMonopolyRoundBuffData>? BuffLayout;

	public new DangoMonopolyRoundBuffShowViewParam? OpenParam => base.OpenParam as DangoMonopolyRoundBuffShowViewParam;

	public DangoMonopolyRoundBuffShowView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUILayoutBase)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickClose)),
			(2, new Action(OnClickClose))
		};
	}

	private void InitDataParam()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		BuffLayout?.RefreshByData(GetBuffList(), null, playGridAnim: true);
	}

	private List<IDangoMonopolyRoundBuffData> GetBuffList()
	{
		int key = OpenParam?.BoardId ?? 0;
		if (!ActivityData.BoardMap.TryGetValue(key, out DangoMonopolyBoardData value))
		{
			value = ActivityData.CurrentBoardData;
		}
		return value?.GetDangoBuffShowList() ?? new List<IDangoMonopolyRoundBuffData>();
	}

	protected override void OnBeforeDestroy()
	{
		DangoMonopolyRoundBuffShowViewParam? openParam = OpenParam;
		if (openParam != null)
		{
			CustomPromise? promise = openParam.Promise;
			if (promise != null)
			{
				promise.SetResult();
			}
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private DangoMonopolyRoundBuffShowItem CreateBuffItem()
	{
		return new DangoMonopolyRoundBuffShowItem();
	}
}
