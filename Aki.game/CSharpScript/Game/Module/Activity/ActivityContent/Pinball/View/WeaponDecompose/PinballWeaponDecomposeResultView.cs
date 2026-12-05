using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.WeaponDecompose;

public class PinballWeaponDecomposeResultView : UiViewBase
{
	private enum EComponent
	{
		BtnClose,
		Item,
		ItemReflection,
		TexLight
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponDecomposeResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponDecomposeResultView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (((UiPanelBase)CS_0024_003C_003E8__locals14).OpenParam is TItem openParam)
					{
						CS_0024_003C_003E8__locals14.OpenParam = openParam;
					}
					CS_0024_003C_003E8__locals14.ResultItemView = new PinballItemView();
					CS_0024_003C_003E8__locals14.ResultItemView.BindOnExtendToggleClicked(CS_0024_003C_003E8__locals14.OnResultItemExtendToggleClicked);
					CS_0024_003C_003E8__locals14.ResultItemView.BindOnCanExecuteChangeCallback(CS_0024_003C_003E8__locals14.OnResultItemCanExecuteChange);
					CS_0024_003C_003E8__locals14.ReflectionResultItemView = new PinballItemView();
					CS_0024_003C_003E8__locals14.ReflectionResultItemView.BindOnExtendToggleClicked((IPinballItemToggleCallback x) =>
					{
						CS_0024_003C_003E8__locals14.OnResultItemCanExecuteChange(x);
					});
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals14.ResultItemView.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals14.ReflectionResultItemView.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshItemsAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponDecomposeResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponDecomposeResultView pinballWeaponDecomposeResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ItemInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(pinballWeaponDecomposeResultView.OpenParam.ItemData.ItemId).Value;
					int qualityId = value.QualityId;
					QualityColorMap.TryGetValue((InventoryDefine.EQuality)qualityId, out string value2);
					((UUIItem)pinballWeaponDecomposeResultView.GetTexture(3)).SetColor(FColor.FromHex(value2));
					PinballItemDataItem data = new PinballItemDataItem
					{
						Type = EPinballItemType.Item,
						Item = pinballWeaponDecomposeResultView.OpenParam
					};
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						pinballWeaponDecomposeResultView.ResultItemView?.Apply(data) ?? UniTask.CompletedTask,
						pinballWeaponDecomposeResultView.ReflectionResultItemView?.Apply(data) ?? UniTask.CompletedTask
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemsAsync_003Ed__10>(ref val2, ref this);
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

	public new TItem OpenParam;

	private PinballItemView ResultItemView;

	private PinballItemView ReflectionResultItemView;

	private static readonly Dictionary<InventoryDefine.EQuality, string> QualityColorMap;

	public PinballWeaponDecomposeResultView(UiViewInfo info)
		: base(info)
	{
	}

	static PinballWeaponDecomposeResultView()
	{
		QualityColorMap = new Dictionary<InventoryDefine.EQuality, string>
		{
			{
				InventoryDefine.EQuality.White,
				"56D29BFF"
			},
			{
				InventoryDefine.EQuality.Green,
				"53D0FEFF"
			},
			{
				InventoryDefine.EQuality.Blue,
				"A651FEFF"
			},
			{
				InventoryDefine.EQuality.Purple,
				"E48C26FF"
			},
			{
				InventoryDefine.EQuality.Orange,
				"DD0D33FF"
			}
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnCloseClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshItemsAsync());
	}

	[AsyncStateMachine(typeof(_003CRefreshItemsAsync_003Ed__10))]
	private UniTask RefreshItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItemsAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItemsAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnCloseClick()
	{
		CloseMe();
	}

	private void OnResultItemExtendToggleClicked(IPinballItemToggleCallback callbackParameter)
	{
		ItemController.Instance.OpenItemTipsByItemId(89500002);
	}

	private bool OnResultItemCanExecuteChange(IPinballItemToggleCallback callbackParameter)
	{
		return false;
	}
}
