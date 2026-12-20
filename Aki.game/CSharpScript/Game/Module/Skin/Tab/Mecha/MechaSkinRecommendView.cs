using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Tab.Mecha;

public class MechaSkinRecommendView : UiTabViewBase
{
	private enum EComponent
	{
		Content
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSkinRecommendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSkinRecommendView mechaSkinRecommendView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int num2 = (int)mechaSkinRecommendView.ExtraParams;
					mechaSkinRecommendView.RecommendData = PayShopModel.Instance.GetRecommendDataById(num2);
					if (PayGiftModel.Instance.GetPayShopGoodsById(mechaSkinRecommendView.RecommendData.RecommendId) == null)
					{
						Log.Instance.Error((ELogModule)67, (ELogAuthor)109, "PayGiftData is null", new ReadOnlySpan<(string, object)>(("id", (object)num2)));
					}
					mechaSkinRecommendView.MechaSkinItemContent = new MechaSkinItemContent();
					UniTask val = mechaSkinRecommendView.MechaSkinItemContent.CreateByResourceIdAsync(mechaSkinRecommendView.RecommendData.PrefabPath);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				mechaSkinRecommendView.MechaSkinItemContent.SetUiActive(visibility: true);
				mechaSkinRecommendView.MechaSkinItemContent.GetOriginalItem().SetUIParent(mechaSkinRecommendView.GetItem(0), false);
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

	private MechaSkinItemContent? MechaSkinItemContent;

	private PayShopRecommendData? RecommendData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnRefreshGoods);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnRefreshGoods));
	}

	private void OnRefreshGoods(PayItemSuccess _)
	{
		RefreshView();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer()).PlayLevelSequenceByName("Start");
	}

	protected override void OnAfterShow()
	{
		MechaSkinItemContent.Show();
	}

	protected override void OnAfterHide()
	{
		MechaSkinItemContent.Hide();
	}

	private void RefreshView()
	{
		MechaSkinItemContent.Refresh(RecommendData.Id);
	}
}
