using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerBuffSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewResource
{
	private class BuffCard : GridProxyAbstract<int>
	{
		private int BuffId = -1;

		private Action<int, int>? ToggleCallback;

		protected override void OnRegisterComponent()
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (1, typeof(UUITexture));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIText));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnToggleClick));
			BtnBindInfo = list2;
		}

		public override void Refresh(int data, bool isSelected, int gridIndex)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			BuffId = data;
			Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(data);
			if (buffConfigById.HasValue)
			{
				NewTowerBuff value = buffConfigById.Value;
				SetTextureShowUntilLoaded(value.Icon, GetTexture(1));
				UUIText? text = GetText(2);
				if (text != null)
				{
					value = buffConfigById.Value;
					text.ShowTextNew(value.Name);
				}
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text2 = GetText(3);
				value = buffConfigById.Value;
				string desc = value.Desc;
				value = buffConfigById.Value;
				instance.SetLocalTextNew(text2, desc, value.DescParam());
				UUIItem? item = GetItem(4);
				if (item != null)
				{
					item.SetUIActive(WheelTowerModel.Instance.SelectedBuff == data);
				}
				SetToggleSelect(selected: false, skipAnim: true);
			}
		}

		public override void OnDeselected(bool fireEvent)
		{
			SetToggleSelect(selected: false);
		}

		public void SetToggleCallback(Action<int, int> callback)
		{
			ToggleCallback = callback;
		}

		public void SetToggleSelect(bool selected, bool skipAnim = false)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, skipAnim);
		}

		private void OnToggleClick(EToggleState state)
		{
			ToggleCallback?.Invoke(BuffId, GridIndex);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBuffSelectView wheelTowerBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = wheelTowerBuffSelectView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)wheelTowerBuffSelectView.GetItem(2)).GetOwner();
					wheelTowerBuffSelectView.CardScroll = new LoopScrollView<BuffCard, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), wheelTowerBuffSelectView.CreateCard);
					wheelTowerBuffSelectView.CaptionItem = new PopupCaptionItem();
					UniTask val = wheelTowerBuffSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBuffSelectView.GetItem(0)).GetOwner());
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
				UUIItem? item = wheelTowerBuffSelectView.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(WheelTowerModel.Instance.EndlessMode);
				}
				UUIItem? item2 = wheelTowerBuffSelectView.GetItem(6);
				if (item2 != null)
				{
					item2.SetUIActive(!WheelTowerModel.Instance.EndlessMode);
				}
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

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<BuffCard, int>? CardScroll;

	private int SelectedBuffId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickConfirm));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		List<int> levelBuffList = WheelTowerModel.Instance.GetLevelBuffList();
		CardScroll?.RefreshByData(new _003C_003Ez__ReadOnlyArray<int>(levelBuffList.ToArray()));
		CaptionItem?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(SelectedBuffId != -1);
		}
	}

	private BuffCard CreateCard()
	{
		BuffCard buffCard = new BuffCard();
		buffCard.SetToggleCallback(OnClickCard);
		return buffCard;
	}

	private void OnClickCard(int buffId, int index)
	{
		SelectedBuffId = buffId;
		CardScroll?.SelectGridProxy(index);
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
	}

	private void OnClickConfirm()
	{
		if (SelectedBuffId != -1)
		{
			WheelTowerModel.Instance.SelectedBuff = SelectedBuffId;
		}
		CloseMe();
	}

	public string GetExtraResourceId(object? param = null)
	{
		if (param as int? != 32)
		{
			return string.Empty;
		}
		return "UiView_WheelTowerBuffSelect32";
	}
}
