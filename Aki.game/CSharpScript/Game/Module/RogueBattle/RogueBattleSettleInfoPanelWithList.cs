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

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSettleInfoPanelWithList<TItem, TData> : UiPanelBase where TItem : class, IGridProxy<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleSettleInfoPanelWithList<TItem, TData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleSettleInfoPanelWithList<TItem, TData> rogueBattleSettleInfoPanelWithList = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattleSettleInfoPanelWithList.LayoutComponent = new GenericLayout<TItem, TData>((UUILayoutBase)(object)rogueBattleSettleInfoPanelWithList.GetGridLayout(2), rogueBattleSettleInfoPanelWithList.CreateItem);
					LguiUtil.Instance.SetLocalTextNew(rogueBattleSettleInfoPanelWithList.GetText(1), "PrefabTextItem_2729256217_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(rogueBattleSettleInfoPanelWithList.Data.Count.ToString()));
					rogueBattleSettleInfoPanelWithList.OriginalHeight = ((ULGUIBehaviour)rogueBattleSettleInfoPanelWithList.GetVerticalLayout(5)).RootUIComp.Get().GetHeight();
					UUIGridLayout gridLayout = rogueBattleSettleInfoPanelWithList.GetGridLayout(2);
					float width = ((ULGUIBehaviour)gridLayout).RootUIComp.Get().GetWidth();
					float num2 = (float)rogueBattleSettleInfoPanelWithList.Data.Count * rogueBattleSettleInfoPanelWithList.GetItem(3).GetWidth() + (float)(rogueBattleSettleInfoPanelWithList.Data.Count - 1) * gridLayout.GetSpacing().X;
					((ULGUIBehaviour)rogueBattleSettleInfoPanelWithList.GetButton(4)).RootUIComp.Get().SetUIActive(num2 > width);
					UniTask val = rogueBattleSettleInfoPanelWithList.LayoutComponent.RefreshByDataAsync(rogueBattleSettleInfoPanelWithList.Data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private GenericLayout<TItem, TData>? LayoutComponent;

	private bool IsShowMore;

	private float OriginalHeight;

	public Func<TItem>? CreateItem;

	public List<TData> Data = new List<TData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIGridLayout)),
			(5, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(6, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickBtnShowMore)) };
	}

	private void OnClickBtnShowMore()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowMore)
		{
			IsShowMore = false;
			UUISprite? sprite = GetSprite(6);
			FRotator val = new FRotator(0f, -90f, 0f);
			((UUIItem)sprite).SetUIRelativeRotation(ref val);
			GetVerticalLayout(5).SetHeightFitToChildren(false);
			((ULGUIBehaviour)GetVerticalLayout(5)).RootUIComp.Get().SetHeight(OriginalHeight);
		}
		else
		{
			IsShowMore = true;
			UUISprite? sprite2 = GetSprite(6);
			FRotator val = new FRotator(0f, 90f, 0f);
			((UUIItem)sprite2).SetUIRelativeRotation(ref val);
			GetVerticalLayout(5).SetHeightFitToChildren(true);
		}
	}

	[AsyncStateMachine(typeof(RogueBattleSettleInfoPanelWithList<, >._003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
