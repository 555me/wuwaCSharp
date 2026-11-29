using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SignalMovePanel : UiComponentAction
{
	private static class EChildComponent
	{
		public const int LongNode = 0;

		public const int ShortNode = 1;

		public const int LineNode = 2;

		public const int ShortLineNode = 3;

		public const int MoveNode = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem uiItem;

		public SignalMovePanel _003C_003E4__this;

		public ESignalGameplayType gameplayType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SignalMovePanel signalMovePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					uiItem.SetAnchorOffsetY(0f);
					UniTask val = signalMovePanel.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val2, ref this);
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
				signalMovePanel.InitByGameplayType(gameplayType);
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

	private SignalItemBase[]? Signals;

	private UUIItem? LongNode;

	private UUIItem? ShortNode;

	private UUIItem? LineNode;

	private UUIItem? ShortLineNode;

	private UUIHorizontalLayout? MoveNode;

	private float Speed;

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public UniTask Init(UUIItem uiItem, ESignalGameplayType gameplayType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.gameplayType = gameplayType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIHorizontalLayout))
		};
	}

	protected override void OnStart()
	{
		LongNode = GetItem(0);
		ShortNode = GetItem(1);
		LineNode = GetItem(2);
		ShortLineNode = GetItem(3);
		MoveNode = GetHorizontalLayout(4);
		((ULGUIBehaviour)MoveNode).SetEnable(false);
		MoveNode.SetAlign((ELGUILayoutAlignmentType)3);
		CreateSignals();
		LongNode.SetUIActive(false);
		LineNode.SetUIActive(false);
		ShortNode.SetUIActive(false);
		ShortLineNode.SetUIActive(false);
	}

	private void CreateSignals()
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		SignalDecodeModel instance = SignalDecodeModel.Instance;
		string currentMorseCode = instance.CurrentMorseCode;
		Speed = instance.Speed;
		int startDecisionSize = instance.StartDecisionSize;
		int endDecisionSize = instance.EndDecisionSize;
		bool flag = instance.CurrentGameplayType == ESignalGameplayType.DrawSword;
		List<SignalItemBase> list = new List<SignalItemBase>();
		float rootHalfWidth = RootItem.GetWidth() / 2f;
		float num = 0f;
		for (int i = 0; i < currentMorseCode.Length; i++)
		{
			char c = currentMorseCode[i];
			int num2 = (int)char.GetNumericValue(c);
			if (c < '0' || c > '9')
			{
				num2 = 0;
			}
			if (i != currentMorseCode.Length - 1 && num2 != 0)
			{
				UUIItem uiItem = LguiUtil.Instance.CopyItem(LineNode, (USceneComponent?)(object)((ULGUIBehaviour)MoveNode).RootUIComp.Get());
				SignalLineItem signalLineItem = new SignalLineItem(ESignalType.Line, rootHalfWidth, startDecisionSize, endDecisionSize);
				signalLineItem.Init(uiItem, num);
				list.Add(signalLineItem);
				num -= signalLineItem.Width;
			}
			SignalItemBase signalItemBase = null;
			switch (num2)
			{
			case 1:
			{
				UUIItem uiItem4 = LguiUtil.Instance.CopyItem(ShortNode, (USceneComponent?)(object)((ULGUIBehaviour)MoveNode).RootUIComp.Get());
				signalItemBase = new SignalItem(ESignalType.Short, rootHalfWidth, startDecisionSize, endDecisionSize);
				((SignalItem)signalItemBase).Init(uiItem4, num);
				break;
			}
			case 2:
			{
				UUIItem uiItem3 = LguiUtil.Instance.CopyItem(LongNode, (USceneComponent?)(object)((ULGUIBehaviour)MoveNode).RootUIComp.Get());
				signalItemBase = new SignalItem(ESignalType.Long, rootHalfWidth, startDecisionSize, endDecisionSize);
				((SignalItem)signalItemBase).Init(uiItem3, num);
				break;
			}
			default:
			{
				UUIItem uiItem2 = LguiUtil.Instance.CopyItem(LineNode, (USceneComponent?)(object)((ULGUIBehaviour)MoveNode).RootUIComp.Get());
				signalItemBase = new SignalLineItem(ESignalType.Line, rootHalfWidth, startDecisionSize, endDecisionSize);
				((SignalLineItem)signalItemBase).Init(uiItem2, num);
				break;
			}
			}
			if ((num2 == 0) & flag)
			{
				((SignalLineItem)signalItemBase).AddWidth(ShortLineNode.GetWidth());
			}
			num -= signalItemBase.Width;
			list.Add(signalItemBase);
		}
		Signals = list.ToArray();
	}

	public void InitByGameplayType(ESignalGameplayType type)
	{
		if (Signals != null)
		{
			SignalItemBase[] signals = Signals;
			for (int i = 0; i < signals.Length; i++)
			{
				signals[i].InitByGameplayType(type);
			}
		}
	}

	public void InitMoveNode()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)MoveNode).RootUIComp.Get().SetAnchorOffsetX(-1280f);
	}

	public void StartAgain()
	{
		if (Signals != null)
		{
			SignalItemBase[] signals = Signals;
			for (int i = 0; i < signals.Length; i++)
			{
				signals[i].Reset();
			}
		}
	}

	public void UpdateMove(float delta)
	{
		UpdatePanelMove(delta);
		UpdateSignals();
	}

	public float GetCompleteness()
	{
		float num = 0f;
		float num2 = 0f;
		SignalItemBase[] signals = Signals;
		for (int i = 0; i < signals.Length; i++)
		{
			if (signals[i] is SignalItem signalItem)
			{
				num2 += signalItem.GetCompleteness();
				num++;
			}
		}
		if (num == 0f)
		{
			return 1f;
		}
		return num2 / num;
	}

	public float GetProgress()
	{
		float num = 0f;
		float num2 = 0f;
		SignalItemBase[] signals = Signals;
		foreach (SignalItemBase signalItemBase in signals)
		{
			num2 += signalItemBase.GetProgress();
			num++;
		}
		if (num == 0f)
		{
			return 1f;
		}
		return num2 / num;
	}

	private void UpdatePanelMove(float delta)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		float anchorOffsetX = ((ULGUIBehaviour)MoveNode).RootUIComp.Get().GetAnchorOffsetX() + delta / 1000f * Speed;
		((ULGUIBehaviour)MoveNode).RootUIComp.Get().SetAnchorOffsetX(anchorOffsetX);
	}

	private void UpdateSignals()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		float anchorOffsetX = ((ULGUIBehaviour)MoveNode).RootUIComp.Get().GetAnchorOffsetX();
		SignalItemBase[] signals = Signals;
		foreach (SignalItemBase signalItemBase in signals)
		{
			float relativeX = anchorOffsetX + signalItemBase.GetRootItem().GetAnchorOffsetX();
			signalItemBase.Update(relativeX);
		}
	}

	public void OnCatchBtnDown()
	{
		SignalItemBase[] signals = Signals;
		for (int i = 0; i < signals.Length; i++)
		{
			signals[i].OnCatchBtnDown();
		}
	}

	public void OnCatchBtnUp()
	{
		SignalItemBase[] signals = Signals;
		for (int i = 0; i < signals.Length; i++)
		{
			signals[i].OnCatchBtnUp();
		}
	}
}
