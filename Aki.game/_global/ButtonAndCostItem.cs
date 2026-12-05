using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ButtonAndCostItem : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int ButtonText = 1;

		public const int RedDot = 2;

		public const int TextureCost = 3;

		public const int TextCost = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ButtonAndCostItem _003C_003E4__this;

		public UUIItem uiItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ButtonAndCostItem buttonAndCostItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = buttonAndCostItem.CreateByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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

	private int Data;

	private ERedDotName? RedDotName;

	private Action<int>? ButtonFunction;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem uiItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	private void ButtonClick()
	{
		ButtonFunction?.Invoke(Data);
	}

	public void SetButtonAllowEventBubbleUp(bool value)
	{
		UUIButtonComponent btn = GetBtn();
		if (btn != null)
		{
			((UUISelectableComponent)btn).AllowEventBubbleUp = value;
		}
	}

	public void SetText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetLocalTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetShowText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
	}

	public void SetData(int data)
	{
		Data = data;
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent? btn = GetBtn();
		if (btn != null)
		{
			((UUISelectableComponent)btn).SetSelfInteractive(state);
		}
	}

	public void SetFunction(Action<int> buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetRedDotVisible(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		UnBindRedDot();
		RedDotName = redDotName;
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(2);
			RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
		}
	}

	public void BindGivenUid(ERedDotName redDotName, int uId)
	{
		RedDotName = redDotName;
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(2);
			RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
		}
	}

	public void UnBindGivenUid(int uId)
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2), uId);
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}

	public UUIButtonComponent? GetBtn()
	{
		return GetButton(0);
	}

	public void UpdateCostIcon(string path)
	{
		UUITexture texture = GetTexture(3);
		SetTextureByPath(path, texture);
	}

	public void UpdateCostNum(int num)
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
	}

	public void UpdateCostColor(bool useChangeColor)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(4);
		if (text != null)
		{
			bool flag = useChangeColor;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}
}
