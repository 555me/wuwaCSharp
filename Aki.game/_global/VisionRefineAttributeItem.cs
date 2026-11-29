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

public class VisionRefineAttributeItem : UiPanelBase, IGridProxy<VisionRefineAttributeItemData>
{
	private enum EComponent
	{
		Toggle,
		LightTexture,
		NameText,
		NumberText,
		ChosenSprite,
		NewItem,
		EffectItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineAttributeItem _003C_003E4__this;

		private void MoveNext()
		{
			VisionRefineAttributeItem visionRefineAttributeItem = _003C_003E4__this;
			try
			{
				UUIItem? item = visionRefineAttributeItem.GetItem(6);
				if (item != null)
				{
					item.SetUIActive(false);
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

	public Func<int, bool>? OnSelectedCallback;

	public Func<int, bool>? OnDeselectedCallback;

	public IScrollViewDelegate<IGridProxy<VisionRefineAttributeItemData>, VisionRefineAttributeItemData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Refresh(VisionRefineAttributeItemData data, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((UUISelectableComponent)extendToggle).IsSelfInteractive = data.CanInteractive;
		extendToggle.SetToggleState((EToggleState)(data.IsChosen ? 1 : 0), false, false, false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.NameTextId);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.NumberText ?? "", true);
		}
		if (data.ForceCheckboxActive.HasValue)
		{
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(data.ForceCheckboxActive.Value);
			}
		}
		if (!data.HasNewIcon.HasValue)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIItem? item3 = GetItem(5);
			if (item3 != null)
			{
				item3.SetAlpha((float)(data.HasNewIcon.Value ? 1 : 0));
			}
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.IsRecommend);
		}
		if (data.HasNewIcon == true)
		{
			UUIItem? item5 = GetItem(6);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
		}
	}

	public UniTask RefreshAsync(VisionRefineAttributeItemData data, bool isSelected, int gridIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data, isSelected, gridIndex);
		return UniTask.CompletedTask;
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (OnSelectedCallback != null && !OnSelectedCallback(GridIndex))
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	public void OnDeselected(bool fireEvent)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (OnDeselectedCallback != null && !OnDeselectedCallback(GridIndex))
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
	}

	public object? GetKey(VisionRefineAttributeItemData data, int gridIndex)
	{
		return data;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClick(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if ((int)toggleState != 0)
		{
			if ((int)toggleState == 1)
			{
				OnSelected(fireEvent: false);
			}
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
	}
}
