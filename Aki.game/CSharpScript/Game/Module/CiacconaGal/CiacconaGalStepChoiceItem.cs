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

public class CiacconaGalStepChoiceItem : GridProxyAbstract<CiacconaGalChoiceData>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int TextContent = 1;

		public const int ImageIcon = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateIcon_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalStepChoiceItem _003C_003E4__this;

		public string resourceName;

		private UUIExtendToggleTextureTransition _003Ctransition_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalStepChoiceItem ciacconaGalStepChoiceItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Ctransition_003E5__2 = ciacconaGalStepChoiceItem.GetUiExtendToggleTextureTransition(2);
					UniTask val = ciacconaGalStepChoiceItem.SetExtendToggleTextureTransitionByPath(UiResourceConfig.Instance.GetResourcePath(resourceName), _003Ctransition_003E5__2, (EToggleTransitionState)9);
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
				((ULGUIBehaviour)_003Ctransition_003E5__2).GetRootComponent().SetUIActive(true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctransition_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctransition_003E5__2 = null;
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

	private CiacconaGalChoiceData? ChoiceData;

	private ECiacconaGalStepState LastState;

	private UUIExtendToggle? Toggle;

	private LevelSequencePlayer? SeqPlayer;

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
		span2[num] = (0, new Action<EToggleState>(OnToggleClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnAfterShow()
	{
		SeqPlayer?.PlayLevelSequenceByName("Start");
	}

	public override void Refresh(CiacconaGalChoiceData data, bool isSelected, int gridIndex)
	{
		ChoiceData = data;
		RefreshContent();
		RefreshState();
	}

	private void RefreshContent()
	{
		if (ChoiceData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), ChoiceData.Content);
		}
	}

	private void RefreshState()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (ChoiceData == null)
		{
			return;
		}
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			((FScriptDelegate)toggle.OnPointUpCallBack).Unbind();
		}
		switch (ChoiceData.State)
		{
		case ECiacconaGalStepState.Normal:
		{
			if (LastState == ECiacconaGalStepState.LockingByInspiration)
			{
				SeqPlayer?.PlayLevelSequenceByName("Use");
			}
			UpdateIcon("T_PlotReasoningIcon04");
			UUIExtendToggle? toggle4 = Toggle;
			if (toggle4 != null)
			{
				toggle4.SetToggleState((EToggleState)0, false, false, false);
			}
			break;
		}
		case ECiacconaGalStepState.LockingByInspiration:
		{
			UpdateIcon("T_PlotReasoningIcon02");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Xkjsx_Inspiration_Unlockcondition", new int[1] { ChoiceData.RequiredInspiration });
			UUIExtendToggle? toggle6 = Toggle;
			if (toggle6 != null)
			{
				toggle6.SetToggleState((EToggleState)0, false, false, false);
			}
			break;
		}
		case ECiacconaGalStepState.LockingByCondition:
		{
			UpdateIcon("T_PlotReasoningIcon01");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), ChoiceData.Content);
			UUIExtendToggle? toggle5 = Toggle;
			if (toggle5 != null)
			{
				toggle5.SetToggleState((EToggleState)0, false, false, false);
			}
			break;
		}
		case ECiacconaGalStepState.Chosen:
		{
			UpdateIcon("T_PlotReasoningIcon03");
			UUIExtendToggle? toggle2 = Toggle;
			if (toggle2 != null)
			{
				toggle2.SetToggleState((EToggleState)2, false, false, false);
			}
			UUIExtendToggle? toggle3 = Toggle;
			if (toggle3 != null)
			{
				toggle3.OnPointUpCallBack.Bind((Action<EToggleState>)OnToggleClicked);
			}
			break;
		}
		}
		LastState = ChoiceData.State;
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

	private void OnToggleClicked(EToggleState state)
	{
		CiacconaGalController.Instance.GalPlayer.OnClick(ChoiceData.Id);
	}
}
