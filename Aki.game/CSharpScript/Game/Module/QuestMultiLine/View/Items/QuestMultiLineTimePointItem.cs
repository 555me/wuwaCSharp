using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineTimePointItem : GridProxyAbstract<QuestMultiLineTimePointData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshPointSprite_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineTimePointItem _003C_003E4__this;

		public QuestMultiLineTimePointData data;

		private UUIExtendToggleSpriteTransition _003Ctransition_003E5__2;

		private ITimePointSpritePaths _003Cpaths_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineTimePointItem questMultiLineTimePointItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				string selected;
				UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition;
				EToggleTransitionState[] array;
				switch (num)
				{
				default:
					_003Ctransition_003E5__2 = questMultiLineTimePointItem.GetUiExtendToggleSpriteTransition(2);
					if (_003Ctransition_003E5__2 != null)
					{
						_003Cpaths_003E5__3 = QuestMultiLineUtils.GetPointSpritePaths(data);
						val2 = questMultiLineTimePointItem.SetExtendToggleSpriteTransitionByStateList(_003Cpaths_003E5__3.Idle, _003Ctransition_003E5__2, new EToggleTransitionState[1]);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPointSprite_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_00bd;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0136;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01af;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01af:
					val.GetResult();
					selected = _003Cpaths_003E5__3.Selected;
					uiExtendToggleSpriteTransition = _003Ctransition_003E5__2;
					array = new EToggleTransitionState[3];
					RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
					val2 = questMultiLineTimePointItem.SetExtendToggleSpriteTransitionByStateList(selected, uiExtendToggleSpriteTransition, array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPointSprite_003Ed__4>(ref val, ref this);
						return;
					}
					break;
					IL_0136:
					val.GetResult();
					val2 = questMultiLineTimePointItem.SetExtendToggleSpriteTransitionByStateList(_003Cpaths_003E5__3.Pressed, _003Ctransition_003E5__2, new EToggleTransitionState[1] { (EToggleTransitionState)2 });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPointSprite_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_01af;
					IL_00bd:
					val.GetResult();
					val2 = questMultiLineTimePointItem.SetExtendToggleSpriteTransitionByStateList(_003Cpaths_003E5__3.Hover, _003Ctransition_003E5__2, new EToggleTransitionState[1] { (EToggleTransitionState)1 });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPointSprite_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0136;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctransition_003E5__2 = null;
				_003Cpaths_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctransition_003E5__2 = null;
			_003Cpaths_003E5__3 = null;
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

	private QuestMultiLineTimePointData? Data;

	private Action<QuestMultiLineTimePointData>? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIExtendToggleSpriteTransition)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClick)),
			(7, new Action<EToggleState>(OnToggleClick))
		};
	}

	public override void Refresh(QuestMultiLineTimePointData data, bool isSelected, int gridIndex)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		((UUIItem)GetSprite(0)).SetUIActive(true);
		RefreshPointSprite(data);
		if (Data.IsUnLock)
		{
			((UUIItem)GetText(6)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), data.NameBottom);
		}
		else
		{
			((UUIItem)GetText(6)).SetUIActive(false);
			GetText(3).SetText("???", true);
		}
		RefreshRedDot();
		RefreshSelected(isSelected);
	}

	[AsyncStateMachine(typeof(_003CRefreshPointSprite_003Ed__4))]
	private UniTask RefreshPointSprite(QuestMultiLineTimePointData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPointSprite_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPointSprite_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRedDot()
	{
		QuestMultiLineTimePointData? data = Data;
		bool uIActive = data != null && data.IsUnLock && QuestMultiLineModel.Instance.GetTimePointRedDot(Data.Id);
		GetItem(4).SetUIActive(uIActive);
	}

	public override void OnSelected(bool fireEvent)
	{
		QuestMultiLineModel.Instance.ClearTimePointRedDot(Data.Id);
		RefreshRedDot();
		RefreshSelected(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		RefreshSelected(selected: false);
	}

	public void RefreshSelected(bool selected)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(3);
		bool flag = selected;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		UUIText text2 = GetText(6);
		bool flag2 = selected;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag2, ref val);
		UUIExtendToggle extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			EToggleState val2 = (EToggleState)(selected ? 1 : 0);
			extendToggle.SetToggleStateForce(val2, false, false, false);
		}
	}

	public void SetFunction(Action<QuestMultiLineTimePointData> buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	private void OnClick()
	{
		ButtonFunction?.Invoke(Data);
	}

	private void OnToggleClick(EToggleState state)
	{
		OnClick();
	}
}
