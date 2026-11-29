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

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipChoseRoleView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipChoseRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipChoseRoleView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals5.GetItem(4);
					CS_0024_003C_003E8__locals5.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals5.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals5.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals5.CloseMe();
				});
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<RhythmShipChoseRoleItem, int>? RoleLayout;

	private UUIExtendToggle? CurrentSelectToggle;

	private int CurrentSelectRole;

	public RhythmShipChoseRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickConfirmBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		CurrentSelectRole = activityData.CurrentRole;
		RoleLayout = new GenericLayout<RhythmShipChoseRoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(1), InitRoleItem);
		List<int> data = RhythmShipConfig.Instance.GetRhythmRoleAll() ?? new List<int>();
		RoleLayout.RefreshByData(data, () =>
		{
			foreach (RhythmShipChoseRoleItem item in RoleLayout?.GetLayoutItemList() ?? new List<RhythmShipChoseRoleItem>())
			{
				item.SetCurrentLevelSelectState(item.RoleId == CurrentSelectRole);
			}
		}, playGridAnim: true);
	}

	private RhythmShipChoseRoleItem InitRoleItem()
	{
		return new RhythmShipChoseRoleItem
		{
			OnClickToggleCallBack = OnClickRoleItem
		};
	}

	private void OnClickRoleItem(int roleId, UUIExtendToggle? toggle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectRole = roleId;
	}

	private void OnClickConfirmBtn()
	{
		if (CurrentSelectRole != 0 && CurrentSelectRole != RhythmShipModel.Instance.ActivityData?.CurrentRole)
		{
			RhythmShipController.Instance.RhythmChangePartnerRoleRequest(CurrentSelectRole);
		}
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "RoleItem")
		{
			int num = int.Parse(configParams[1]);
			if (num >= 0 && num < (RoleLayout?.GetLayoutItemList().Count ?? 0))
			{
				UUIItem val = RoleLayout?.GetItemByIndex(num);
				if (val == null)
				{
					return null;
				}
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}
}
