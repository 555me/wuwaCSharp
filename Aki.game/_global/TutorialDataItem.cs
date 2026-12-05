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

public class TutorialDataItem : UiPanelBase, IDynamicScrollItem<TutorialItemData>
{
	public enum EComponents
	{
		ItemTypeTitle,
		TxtTypeTitle,
		UUIItemStripD,
		PnlRedPoint,
		TxtList
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TutorialDataItem _003C_003E4__this;

		public UUIItem actor;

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
			TutorialDataItem tutorialDataItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = tutorialDataItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__3>(ref val2, ref this);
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

	private TutorialItemData? TutorialItemData;

	private Action<TutorialItemData, UUIExtendToggle>? OnToggleSelected;

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
	}

	public AUIBaseActor GetUsingItem(TutorialItemData data)
	{
		if (data.IsTypeTitle)
		{
			AActor owner = ((UActorComponent)GetItem(0)).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)GetRootItem()).GetOwner();
		return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void Update(TutorialItemData data, int index)
	{
		TutorialItemData = data;
		if (data.IsTypeTitle)
		{
			RefreshTitleItem();
		}
		else
		{
			RefreshTutorialItem();
		}
	}

	public void InitData(TutorialItemData data)
	{
		TutorialItemData = data;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action<EToggleState>(OnToggleClick)) };
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			UUIExtendToggle extendToggle = GetExtendToggle(2);
			OnToggleSelected(TutorialItemData, extendToggle);
		}
	}

	public void SetOnToggleSelected(Action<TutorialItemData, UUIExtendToggle> onToggleSelected)
	{
		OnToggleSelected = onToggleSelected;
	}

	private void RefreshTitleItem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(true);
		((ULGUIBehaviour)GetExtendToggle(2)).RootUIComp.Get().SetUIActive(false);
		UUIText text = GetText(1);
		if (string.IsNullOrEmpty(TutorialItemData.Text))
		{
			LguiUtil.Instance.SetLocalTextNew(text, TutorialItemData.TextId);
		}
		else
		{
			text.SetText(TutorialItemData.Text, true);
		}
	}

	private void RefreshTutorialItem()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(false);
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		UUIText text = GetText(4);
		if (string.IsNullOrEmpty(TutorialItemData.Text))
		{
			LguiUtil.Instance.SetLocalTextNew(text, TutorialItemData.TextId);
		}
		else
		{
			text.SetText(TutorialItemData.Text, true);
		}
		RefreshRed();
		extendToggle.SetToggleState((EToggleState)0, false, false, false);
		if (TutorialItemData.Selected == true)
		{
			OnSelected(fireEvent: true);
		}
	}

	public void RefreshRed()
	{
		if (!TutorialItemData.IsTypeTitle)
		{
			GetItem(3).SetUIActive(TutorialItemData.SavedData.HasRedDot);
		}
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(2).SetToggleState((EToggleState)1, fireEvent, false, false);
		OnToggleClick((EToggleState)1);
	}

	protected override void OnBeforeDestroy()
	{
		if (TutorialItemData != null)
		{
			TutorialItemData = null;
		}
	}
}
