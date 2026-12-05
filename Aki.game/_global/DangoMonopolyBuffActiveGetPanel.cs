using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoMonopolyBuffActiveGetPanel : UiPanelBase
{
	private enum EChildType
	{
		BtnConfirm,
		TxtName,
		ItemDialog,
		TxtDangoSay,
		ItemNameRoot,
		TxtDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyBuffActiveGetPanel _003C_003E4__this;

		public DangoMonopolyGridData gridData;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyBuffActiveGetPanel dangoMonopolyBuffActiveGetPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoMonopolyBuffActiveGetPanel.GridData = gridData;
					UniTask val = dangoMonopolyBuffActiveGetPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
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

	public DangoMonopolyGridData GridData;

	public Action? OnClickCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init(UUIItem item, DangoMonopolyGridData gridData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.gridData = gridData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtnConfirm)) };
	}

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	public void UpdateData()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		DangoData? dangoData = GridData.GetDangoData();
		Nullable addPropertyConfig = GridData.GetAddPropertyConfig();
		string text = dangoData?.NameKey ?? "DangoName";
		string dangoSay = dangoData?.DangoSay ?? "";
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			object obj;
			if (!addPropertyConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoMonopolyProperty valueOrDefault = addPropertyConfig.GetValueOrDefault();
				obj = valueOrDefault.Desc;
			}
			if (obj == null)
			{
				obj = "";
			}
			text3.ShowTextNew((string)obj);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UpdateDangoSay(dangoSay);
	}

	public void SetDialogVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void OnClickBtnConfirm()
	{
		OnClickCallback?.Invoke();
	}

	public void UpdateDangoSay(string? dangoSay)
	{
		bool flag = dangoSay != null;
		SetDialogVisible(flag);
		if (flag)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.ShowTextNew(dangoSay);
			}
		}
	}
}
