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

public class SvBuffGridItem : GridProxyAbstract<int>
{
	private class EItemGroupSubComponent
	{
		public const int ComBuff = 0;

		public const int LineSprite = 1;

		public const int Check = 2;

		public const int Lock = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SvBuffGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SvBuffGridItem svBuffGridItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ef;
					}
					val2 = ((UiPanelBase)svBuffGridItem).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUIItem item = svBuffGridItem.GetItem(0);
				if (item != null)
				{
					svBuffGridItem.ComBuffIns = new ComBuffSubComponent();
					val2 = svBuffGridItem.ComBuffIns.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				goto end_IL_000e;
				IL_00ef:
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

	public int BuffId;

	public Action<int, UUIExtendToggle?>? OnClickCallBack;

	private Func<bool>? CanClickCallBack;

	private MutexGroupItem? ParentItem;

	private ComBuffSubComponent? ComBuffIns;

	public bool IsSuppressToggleCallback;

	public void SetParentItem(MutexGroupItem parent)
	{
		ParentItem = parent;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		ComBuffIns?.SetActive(true);
		UUIExtendToggle val = ComBuffIns?.GetBuffToggle();
		if (val == null)
		{
			return;
		}
		val.CanExecuteChange.Bind((Func<bool>)(() =>
		{
			MutexGroupItem? parentItem = ParentItem;
			if (parentItem != null && parentItem.IsQuickSelectMode())
			{
				BabelTowerItemInfoViewInfo param = new BabelTowerItemInfoViewInfo
				{
					IsDeTerm = true,
					ConfigId = BuffId,
					ShowWays = false
				};
				UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
				return false;
			}
			return CanClickCallBack == null || CanClickCallBack();
		}));
		val.OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
		val.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (!IsSuppressToggleCallback)
		{
			if ((int)state == 1)
			{
				OnClickCallBack?.Invoke(BuffId, ComBuffIns?.GetBuffToggle());
			}
			else
			{
				OnClickCallBack?.Invoke(0, null);
			}
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		BuffId = data;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		if (gridIndex % 3 == 2)
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		bool flag = ParentItem?.GetIsNecessary() ?? false;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (data <= 0)
		{
			ComBuffIns?.SetLockActive(active: true);
			ComBuffIns?.SetToggleVisible(visible: false);
			return;
		}
		BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(data);
		ComBuffIns?.SetTextureByPath(babelTowerDeTerm.Texture);
		IBabelTowerSelectInfo valueOrDefault = BabelTowerModel.Instance.DeTermSelectInfo.GetValueOrDefault(data);
		ComBuffIns?.SetLockActive(valueOrDefault != null && valueOrDefault.State == EBabelTowerDeTermState.Lock);
	}

	public void SetCanClickCallBack(Func<bool> callback)
	{
		CanClickCallBack = callback;
	}

	private void OnUndeterminedClicked()
	{
		BabelTowerItemInfoViewInfo param = new BabelTowerItemInfoViewInfo
		{
			IsDeTerm = true,
			ConfigId = BuffId,
			ShowWays = true
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle val = ComBuffIns?.GetBuffToggle();
		if (val != null)
		{
			bool isSuppressToggleCallback = IsSuppressToggleCallback;
			IsSuppressToggleCallback = true;
			val.SetToggleStateForce(state, false, false, false);
			IsSuppressToggleCallback = isSuppressToggleCallback;
		}
	}

	public void SuppressToggleCallback(bool suppress)
	{
		IsSuppressToggleCallback = suppress;
	}

	public void UseChangeColor(bool use)
	{
		ComBuffIns?.UseChangeColor(use);
	}

	public void FlashHighlight()
	{
		ComBuffIns?.FlashHighlight();
	}
}
