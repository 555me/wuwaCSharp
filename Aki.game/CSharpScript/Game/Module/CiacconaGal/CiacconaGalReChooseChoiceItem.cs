using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalReChooseChoiceItem : GridProxyAbstract<ICiacconaGalReChooseChoiceParam>
{
	public class EChoiceItemComponentDefine
	{
		public const int TogSelf = 0;

		public const int Text = 1;

		public const int TextureIconLock = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateIcon_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalReChooseChoiceItem _003C_003E4__this;

		public string resourceName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalReChooseChoiceItem ciacconaGalReChooseChoiceItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIExtendToggleTextureTransition uiExtendToggleTextureTransition = ciacconaGalReChooseChoiceItem.GetUiExtendToggleTextureTransition(2);
					UniTask val = ciacconaGalReChooseChoiceItem.SetExtendToggleTextureTransitionByPath(UiResourceConfig.Instance.GetResourcePath(resourceName), uiExtendToggleTextureTransition, (EToggleTransitionState)9);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateIcon_003Ed__11>(ref val2, ref this);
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

	private Action OnClick;

	private bool CanClick;

	private TimerHandle ProtectionTimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggleTextureTransition));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickInternal));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveProtectionTimer();
	}

	public override void Refresh(ICiacconaGalReChooseChoiceParam data, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		AddProtectionTimer();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Text);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(data.TogState, false, false, false);
		}
		OnClick = data.OnClick;
		UpdateIcon(data.IconResId);
	}

	public override void Clear()
	{
		RemoveProtectionTimer();
	}

	public void SetInteractive(bool isInteractive)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(isInteractive);
		}
	}

	private void AddProtectionTimer()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		CanClick = false;
		float num = CiacconaGalUtils.GetAvgChoiceProtectingTime() * (float)TimeUtil.Instance.InverseMillisecond;
		ProtectionTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CanClick = true;
		}), num, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveProtectionTimer()
	{
		if (ProtectionTimerHandle != null && TimerSystem.Instance.Has(ProtectionTimerHandle))
		{
			TimerSystem.Instance.Remove(ProtectionTimerHandle);
			ProtectionTimerHandle = null;
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateIcon_003Ed__11))]
	private UniTask UpdateIcon(string resourceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateIcon_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceName = resourceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateIcon_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickInternal(EToggleState toggleState)
	{
		if (OnClick != null && CanClick)
		{
			OnClick();
		}
	}
}
