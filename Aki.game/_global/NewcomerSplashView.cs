using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NewcomerSplashView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TxtDesc = 0;

		public const int RewardLayout = 1;

		public const int RewardItem = 2;

		public const int TxtTipTitle = 3;

		public const int TxtTitle = 4;

		public const int EmptyBtn = 5;

		public const int TitleLogo = 6;

		public const int TitleLogo2 = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewcomerSplashView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewcomerSplashView newcomerSplashView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				object openParam = newcomerSplashView.OpenParam;
				int num2 = ((openParam is int num3) ? num3 : Convert.ToInt32(openParam));
				if (newcomerSplashView.CheckActivityData(num2))
				{
					newcomerSplashView.ActivityIdCached = num2;
					newcomerSplashView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>(newcomerSplashView.GetLayoutBase(1), newcomerSplashView.CreateRewardItem);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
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

	private const string NEWCOMER_LOGO_MALE_RESOURCE_ID = "T_RoleLogoMale";

	private const string NEWCOMER_LOGO_FEMALE_RESOURCE_ID = "T_RoleLogoFemale";

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private int ActivityIdCached;

	public NewcomerSplashView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickEmptyBtn));
		BtnBindInfo = list2;
	}

	private void OnClickEmptyBtn()
	{
		if (CheckActivityData(ActivityIdCached))
		{
			ActivityController.Instance.OpenActivityById(ActivityIdCached, EActivityViewOpenType.HotKey);
			CloseMe();
		}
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

	private bool CheckActivityData(int activityId)
	{
		if (activityId <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
			CloseMe();
			return false;
		}
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
		if (activityById == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
			CloseMe();
			return false;
		}
		if (!(activityById is ActivitySevenDaySignData))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
			CloseMe();
			return false;
		}
		if (!activityById.CheckIfInShowTime())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
			CloseMe();
			return false;
		}
		return true;
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.SetAllowClickBack(isAllow: false);
		return commonItemSmallItemGrid;
	}

	protected override void OnBeforeShow()
	{
		LoadLogoTexture();
		int? intConfig = ConfigCommonParamById.GetIntConfig("NewPlayerSplashScreenItem");
		if (!intConfig.HasValue || intConfig == 0)
		{
			return;
		}
		try
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(intConfig.Value);
			RewardLayout?.RefreshByData(dropPackagePreviewItemList);
		}
		catch
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
			CloseMe();
		}
		finally
		{
			SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.NewcomerActivity);
		}
	}

	private void LoadLogoTexture()
	{
		UUITexture texture = GetTexture(6);
		UUITexture texture2 = GetTexture(7);
		if (texture != null && texture2 != null)
		{
			string resourceId = (((PlayerInfoModel.Instance?.GetPlayerGender() ?? EPlayerGender.None) == EPlayerGender.Male) ? "T_RoleLogoMale" : "T_RoleLogoFemale");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetTextureByPath(resourcePath, texture);
				SetTextureByPath(resourcePath, texture2);
			}
		}
	}
}
