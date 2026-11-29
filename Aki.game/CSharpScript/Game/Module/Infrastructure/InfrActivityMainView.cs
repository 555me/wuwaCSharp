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

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrActivityMainView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int CommonActionInfo = 0;

		public const int BtnLimitReward = 1;

		public const int BtnPermanentReward = 2;

		public const int PanelActivated = 3;

		public const int SpriteProgress = 4;

		public const int HorizontalLayoutPoint = 5;

		public const int PanelPoint = 6;

		public const int ArtTextProgress = 7;

		public const int ArtTextProgressBg = 8;

		public const int TextProgressDescription = 9;

		public const int TextRewardDescription = 10;

		public const int TextureRole = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateExchangeBtnAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrActivityMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrActivityMainView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.PermanentRewardBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals4.GetButton(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExchangeBtnAsync_003Ed__10>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals4.PermanentRewardBtn.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals4.OnBtnPermanentRewardClick();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateLimitedRewardBtnAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrActivityMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrActivityMainView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.LimitRewardBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals4.GetButton(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLimitedRewardBtnAsync_003Ed__9>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals4.LimitRewardBtn.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals4.OnBtnLimitRewardClick();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrActivityMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrActivityMainView infrActivityMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					infrActivityMainView.CommonInfoPanel.SetData(infrActivityMainView.ActivityBaseData);
					infrActivityMainView.ProgressLayout = new GenericLayout<InfrActivityProgressItem, List<bool>>((UUILayoutBase)(object)infrActivityMainView.GetHorizontalLayout(5), () => new InfrActivityProgressItem());
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						infrActivityMainView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)infrActivityMainView.GetItem(0)).GetOwner()),
						infrActivityMainView.CreateLimitedRewardBtnAsync(),
						infrActivityMainView.CreateExchangeBtnAsync()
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

	protected ActivitySubViewGeneralInfo CommonInfoPanel = new ActivitySubViewGeneralInfo();

	private ButtonItem PermanentRewardBtn = new ButtonItem();

	private ButtonItem LimitRewardBtn = new ButtonItem();

	private GenericLayout<InfrActivityProgressItem, List<bool>>? ProgressLayout;

	protected new InfrastructureActivityData? ActivityBaseData => base.ActivityBaseData as InfrastructureActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIArtText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnPermanentRewardClick));
		num++;
		span2[num] = (1, new Action(OnBtnLimitRewardClick));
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

	[AsyncStateMachine(typeof(_003CCreateLimitedRewardBtnAsync_003Ed__9))]
	private UniTask CreateLimitedRewardBtnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLimitedRewardBtnAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLimitedRewardBtnAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExchangeBtnAsync_003Ed__10))]
	private UniTask CreateExchangeBtnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExchangeBtnAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExchangeBtnAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshShopBtn();
		RefreshLimitRewardBtn();
		RefreshProgress();
		RefreshActivityInfo();
		RefreshGender();
	}

	protected override void OnRefreshView()
	{
		RefreshShopBtn();
		RefreshLimitRewardBtn();
		RefreshProgress();
		RefreshActivityInfo();
		RefreshGender();
	}

	private void RefreshLimitRewardBtn()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		if (!FunctionModel.Instance.IsOpen(EFunctionType.Infrastructure))
		{
			LimitRewardBtn.SetUiActive(visibility: false);
			return;
		}
		LimitRewardBtn.SetFunction((int _) =>
		{
			OnBtnLimitRewardClick();
		});
		LimitRewardBtn.BindRedDot(ERedDotName.InfrLimitedTask);
		List<InfrastructureLimitTaskData> list = InfrastructureModel.Instance.GetActivityData()?.GetActivityTaskDataList() ?? new List<InfrastructureLimitTaskData>();
		int num = 0;
		foreach (InfrastructureLimitTaskData item in list)
		{
			if ((int)item.Status == 2)
			{
				num++;
			}
		}
		LimitRewardBtn.SetText($"{num}/{list.Count}");
	}

	private void RefreshShopBtn()
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.Infrastructure))
		{
			PermanentRewardBtn.SetUiActive(visibility: false);
			return;
		}
		InfrastructureModel instance = InfrastructureModel.Instance;
		int allShopCurrencyNum = instance.GetAllShopCurrencyNum();
		PermanentRewardBtn.SetText($"{instance.MoneyHistorySpent}/{allShopCurrencyNum}");
		PermanentRewardBtn.BindRedDot(ERedDotName.InfrShop);
	}

	private void RefreshProgress()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		InfrastructureConfig instance = InfrastructureConfig.Instance;
		int fireLevel = InfrastructureModel.Instance.FireLevel;
		long fireExp = InfrastructureModel.Instance.FireExp;
		IReadOnlyList<InfrLevel> allLevelConfigs = instance.GetAllLevelConfigs();
		if (allLevelConfigs.Count == 0)
		{
			throw new InvalidOperationException("Sequence contains no elements");
		}
		InfrLevel val = allLevelConfigs[0];
		int level = val.Level;
		for (int i = 1; i < allLevelConfigs.Count; i++)
		{
			val = allLevelConfigs[i];
			if (val.Level > level)
			{
				val = allLevelConfigs[i];
				level = val.Level;
			}
		}
		List<List<bool>> list = new List<List<bool>>();
		for (int j = 1; j < level; j++)
		{
			if (j == level - 1 && fireLevel == level)
			{
				list.Add(new List<bool> { true, true });
			}
			else
			{
				List<bool> list2 = new List<bool>();
				val = instance.GetLevelConfigById(j).Value;
				list2.Add(fireExp >= val.Exp);
				list2.Add(item: false);
				list.Add(list2);
			}
		}
		ProgressLayout.RefreshByData(list);
		float num = 0f;
		if (fireLevel == level)
		{
			num = 1f;
		}
		else
		{
			float num2 = (float)(fireLevel - 1) / (float)(level - 1);
			val = instance.GetLevelConfigById(fireLevel).Value;
			float num3 = fireExp - val.Exp;
			val = instance.GetLevelConfigById(fireLevel + 1).Value;
			int exp = val.Exp;
			val = instance.GetLevelConfigById(fireLevel).Value;
			num = num2 + num3 / (float)(exp - val.Exp);
		}
		GetSprite(4).SetFillAmount(num);
		GetArtText(7).SetText((num * 100f).ToString("0"));
		GetArtText(8).SetText((num * 100f).ToString("0"));
	}

	private void RefreshActivityInfo()
	{
		CommonInfoPanel.SetBtnText("LongShanStage_Join01");
		CommonInfoPanel.SetClickFunc((ActivityBaseData? _) =>
		{
			OnConfirmBtnClick();
		});
		CommonInfoPanel.SetFunctionRedDotVisible(ActivityBaseData.CheckRedDot());
		ActivityFunctionalTypeA? functional = CommonInfoPanel.GetFunctional();
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "LongShanStage_Join01",
			UnlockBtnFunction = OnConfirmBtnClick
		};
		functional.RefreshGeneralPerformance(parameters);
	}

	private void RefreshGender()
	{
		if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
		{
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/BgCgBig/Activity/Activity30/ActivityInfrastructure/ActivityMain/T_AcivityMainMale.T_AcivityMainMale", GetTexture(11));
		}
		else
		{
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/BgCgBig/Activity/Activity30/ActivityInfrastructure/ActivityMain/T_AcivityMainFemale.T_AcivityMainFemale", GetTexture(11));
		}
	}

	private void OnConfirmBtnClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<int?>(InfrastructureController.Instance.OpenInfrastructureMainView());
		});
	}

	private void OnBtnPermanentRewardClick()
	{
		UiManager.Instance.OpenView(EUiViewName.InfrastructureShopMainView, new InfrastructureDefine.InfrShopOpenParam
		{
			OpenSource = InfrastructureDefine.EInfrViewOpenSource.Activity
		});
	}

	private void OnBtnLimitRewardClick()
	{
		UiManager.Instance.OpenView(EUiViewName.InfrLimitTaskMainView, new InfrastructureDefine.InfrLimitTaskOpenParam
		{
			OpenSource = InfrastructureDefine.EInfrViewOpenSource.Activity
		});
	}
}
