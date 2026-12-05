using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPreviewPersonalized37SubView : TotalTopUpPreviewSubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowPreviewAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITotalTopUpPreviewViewParam param;

		public TotalTopUpPreviewPersonalized37SubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPreviewPersonalized37SubView totalTopUpPreviewPersonalized37SubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				}
				if (param?.RewardData != null)
				{
					totalTopUpPreviewPersonalized37SubView.ItemIdList = new List<int>(param.RewardData.ItemIdList);
					for (int i = 0; i < MAGNIFIER_NODES.Length; i++)
					{
						bool value = i < totalTopUpPreviewPersonalized37SubView.ItemIdList.Count;
						totalTopUpPreviewPersonalized37SubView.SetButtonUiActive(MAGNIFIER_NODES[i], value);
					}
					UUIItem? item = totalTopUpPreviewPersonalized37SubView.GetItem(0);
					AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					if (val2 != null)
					{
						totalTopUpPreviewPersonalized37SubView.RechargeInfo = new TotalTopUpRecharge37InfoItem();
						UniTask val3 = totalTopUpPreviewPersonalized37SubView.RechargeInfo.CreateThenShowByActorAsync(val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPreviewAsync_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_00fe;
					}
				}
				goto end_IL_000e;
				IL_00fe:
				val.GetResult();
				totalTopUpPreviewPersonalized37SubView.RechargeInfo.SetScore(param.RewardData.Score);
				totalTopUpPreviewPersonalized37SubView.RechargeInfo.SetHelpVisible(visible: false);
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

	[StaticVariableRuleIgnore]
	private static readonly int[] MAGNIFIER_NODES = new int[3] { 1, 2, 3 };

	private TotalTopUpRecharge37InfoItem? RechargeInfo;

	private List<int> ItemIdList = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickMagnifier1)),
			(2, new Action(OnClickMagnifier2)),
			(3, new Action(OnClickMagnifier3))
		};
	}

	[AsyncStateMachine(typeof(_003CShowPreviewAsync_003Ed__4))]
	public UniTask ShowPreviewAsync(ITotalTopUpPreviewViewParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPreviewAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPreviewAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void ShowPreview(ITotalTopUpPreviewViewParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ShowPreviewAsync(param));
	}

	private void OnClickMagnifier1()
	{
		OpenItemTips(0);
	}

	private void OnClickMagnifier2()
	{
		OpenItemTips(1);
	}

	private void OnClickMagnifier3()
	{
		OpenItemTips(2);
	}

	private void OpenItemTips(int index)
	{
		if (index >= ItemIdList.Count)
		{
			return;
		}
		int num = ItemIdList[index];
		if (num == 0)
		{
			return;
		}
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfig = InventoryConfig.Instance?.GetItemConfigData(num);
		if (itemConfig == null)
		{
			TotalTopUpUtil.Error("未找到个性化饰品道具配置", ("ItemId", (object)num));
			return;
		}
		foreach (var (func, action) in TotalTopUpDefine.itemTipsFunctionList)
		{
			if (func(num, itemConfig))
			{
				action(num, itemConfig);
				return;
			}
		}
		ItemController.Instance.OpenItemTipsByItemId(num, canSkip: false);
	}
}
