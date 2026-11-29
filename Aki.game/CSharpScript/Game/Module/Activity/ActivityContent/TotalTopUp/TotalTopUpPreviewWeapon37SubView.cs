using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPreviewWeapon37SubView : TotalTopUpPreviewSubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowPreviewAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITotalTopUpPreviewViewParam param;

		public TotalTopUpPreviewWeapon37SubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPreviewWeapon37SubView totalTopUpPreviewWeapon37SubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				if (param?.RewardData != null)
				{
					totalTopUpPreviewWeapon37SubView.TrailIdList = new List<int>(param.RewardData.TotalTopUpWeaponPackageData?.WeaponTrialIdList ?? new List<int>());
					UUIItem? item = totalTopUpPreviewWeapon37SubView.GetItem(0);
					AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					if (val2 != null)
					{
						totalTopUpPreviewWeapon37SubView.RechargeInfo = new TotalTopUpRecharge37InfoItem();
						UniTask val3 = totalTopUpPreviewWeapon37SubView.RechargeInfo.CreateThenShowByActorAsync(val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPreviewAsync_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_00df;
					}
				}
				goto end_IL_000e;
				IL_00df:
				val.GetResult();
				totalTopUpPreviewWeapon37SubView.RechargeInfo.SetScore(param.RewardData.Score);
				totalTopUpPreviewWeapon37SubView.RechargeInfo.SetHelpVisible(visible: false);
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

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickPreview)) };
	}

	[AsyncStateMachine(typeof(_003CShowPreviewAsync_003Ed__3))]
	public UniTask ShowPreviewAsync(ITotalTopUpPreviewViewParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPreviewAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPreviewAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void ShowPreview(ITotalTopUpPreviewViewParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ShowPreviewAsync(param));
	}

	private void OnClickPreview()
	{
		List<WeaponDataBase> list = new List<WeaponDataBase>();
		foreach (int trailId in TrailIdList)
		{
			WeaponTrialData weaponTrialData = new WeaponTrialData();
			weaponTrialData.SetTrialId(trailId);
			list.Add(weaponTrialData);
		}
		IWeaponPreviewViewParam param = new WeaponPreviewViewParam
		{
			WeaponDataList = list.ToArray(),
			SelectedIndex = 0
		};
		UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
	}
}
