using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPreviewRole37SubView : TotalTopUpPreviewSubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowPreviewAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITotalTopUpPreviewViewParam param;

		public TotalTopUpPreviewRole37SubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPreviewRole37SubView totalTopUpPreviewRole37SubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0104;
				}
				if (param?.RewardData != null)
				{
					totalTopUpPreviewRole37SubView.TrailIdList = new List<int>(param.RewardData.TotalTopUpRolePackageData?.RoleTrialIdList ?? new List<int>());
					totalTopUpPreviewRole37SubView.PropsItemId = param.RewardData.TotalTopUpRolePackageData?.ItemId ?? 0;
					UUIItem? item = totalTopUpPreviewRole37SubView.GetItem(0);
					AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					if (val2 != null)
					{
						totalTopUpPreviewRole37SubView.RechargeInfo = new TotalTopUpRecharge37InfoItem();
						UniTask val3 = totalTopUpPreviewRole37SubView.RechargeInfo.CreateThenShowByActorAsync(val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPreviewAsync_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_0104;
					}
				}
				goto end_IL_000e;
				IL_0104:
				val.GetResult();
				totalTopUpPreviewRole37SubView.RechargeInfo.SetScore(param.RewardData.Score);
				totalTopUpPreviewRole37SubView.RechargeInfo.SetHelpVisible(totalTopUpPreviewRole37SubView.PropsItemId > 0);
				totalTopUpPreviewRole37SubView.RechargeInfo.SetHelpCallback(totalTopUpPreviewRole37SubView.OnClickHelp);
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

	private TotalTopUpRecharge37InfoItem? RechargeInfo;

	private List<int> TrailIdList = new List<int>();

	private int PropsItemId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickPreview)) };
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

	private void OnClickPreview()
	{
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, TrailIdList);
	}

	private void OnClickHelp()
	{
		if (PropsItemId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(PropsItemId, canSkip: false);
		}
	}
}
