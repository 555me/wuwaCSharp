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

public class SurvivorsTalentUnlockView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTalentUnlockView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTalentUnlockView survivorsTalentUnlockView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				survivorsTalentUnlockView.ItemLayout = new GenericLayout<SurvivorsTalentTreeMediumItemGrid, int>((UUILayoutBase)(object)survivorsTalentUnlockView.GetHorizontalLayout(2), survivorsTalentUnlockView.InitItemGrid);
				if (survivorsTalentUnlockView.OpenParam is SurvivorsTalentEffect)
				{
					SurvivorsTalentEffect val2 = (SurvivorsTalentEffect)survivorsTalentUnlockView.OpenParam;
					LguiUtil.Instance.SetLocalTextNew(survivorsTalentUnlockView.GetText(1), val2.Tag);
					UUIItem rootComponent = ((ULGUIBehaviour)survivorsTalentUnlockView.GetHorizontalLayout(2)).GetRootComponent();
					UUIText text = survivorsTalentUnlockView.GetText(4);
					rootComponent.SetUIActive(false);
					((UUIItem)text).SetUIActive(false);
					if (val2.ShowType == 3)
					{
						rootComponent.SetUIActive(true);
						UniTask val3 = survivorsTalentUnlockView.ItemLayout.RefreshByDataAsync(val2.GetUnlockItemArray());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_011b;
					}
					((UUIItem)text).SetUIActive(true);
					List<string> list = new List<string>();
					for (int i = 0; i < val2.DescParamsLength; i++)
					{
						list.Add(val2.DescParams(i));
					}
					LguiUtil.Instance.SetLocalTextNew(survivorsTalentUnlockView.GetText(4), val2.Desc, list);
				}
				goto end_IL_000e;
				IL_011b:
				val.GetResult();
				end_IL_000e:;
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

	private GenericLayout<SurvivorsTalentTreeMediumItemGrid, int>? ItemLayout;

	public SurvivorsTalentUnlockView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickCloseBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SurvivorsTalentTreeMediumItemGrid InitItemGrid()
	{
		return new SurvivorsTalentTreeMediumItemGrid();
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
