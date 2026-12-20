using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightLevelDetailView : UiViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int TextRoleName = 1;

		public const int TextBuffDesc = 2;

		public const int BtnChangeRole = 3;

		public const int TextureBg = 4;

		public const int TextureInfoBg = 5;

		public const int TextureTitleBg = 6;

		public const int SpriteTitleLight = 7;

		public const int TextLevelName = 8;

		public const int ItemNumberPanel = 9;

		public const int ArtNumber = 10;

		public const int SpriteNumberBg = 11;

		public const int SpriteEndlessIcon = 12;

		public const int ItemRewardPanel = 13;

		public const int TextLevelDesc = 14;

		public const int LayoutReward = 15;

		public const int ItemReward = 16;

		public const int TextScore = 17;

		public const int BtnGoto = 18;

		public const int TextBuffName = 19;

		public const int ItemChangeBtnRedDot = 20;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightLevelDetailView motorFightLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightLevelDetailView.ViewModel = (MotorFightLevelDetailViewModel)motorFightLevelDetailView.OpenParam;
					motorFightLevelDetailView.LevelData = motorFightLevelDetailView.ViewModel.LevelData;
					motorFightLevelDetailView.CaptionItem = new PopupCaptionItem(motorFightLevelDetailView.GetItem(0));
					motorFightLevelDetailView.CaptionItem.SetCloseCallBack(motorFightLevelDetailView.OnCloseBtnClick);
					List<UniTask> list = new List<UniTask>();
					bool flag = motorFightLevelDetailView.LevelData.RewardId != 0;
					UUIItem? item = motorFightLevelDetailView.GetItem(13);
					if (item != null)
					{
						item.SetUIActive(flag);
					}
					if (flag)
					{
						motorFightLevelDetailView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)motorFightLevelDetailView.GetHorizontalLayout(15), motorFightLevelDetailView.CreateItem);
						List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(motorFightLevelDetailView.LevelData.RewardId);
						list.Add(motorFightLevelDetailView.RewardLayout.RefreshByDataAsync(dropPackagePreviewItemList, playGridAnim: true));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private MotorFightLevelData LevelData;

	private MotorFightLevelDetailViewModel ViewModel;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	public MotorFightLevelDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIArtText));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnChangeRoleBtnClick));
		num++;
		span2[num] = (18, new Action(OnGotoBtnClick));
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

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle, EUiModelUseWay.MotorTakeRole))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
			int trialRoleId = ViewModel.ActivityData.GetMotorFightRoleData(ViewModel.SelectedRoleId).TrialRoleId;
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(trialRoleId);
			MotorcycleUiModelUtil.Instance.LoadEquippedMotorAndRole(VehicleSkeletalHandle, roleDataById.GetRoleId(), roleDataById.GetRoleSkinId());
		}
	}

	protected override void OnBeforeDestroy()
	{
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	protected override void OnBeforeShow()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), LevelData.LevelName);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), LevelData.LevelDesc);
		bool flag = LevelData.Type == EMotorFightLevelType.Difficulty;
		bool flag2 = LevelData.Type == EMotorFightLevelType.Endless;
		UUIArtText artText = GetArtText(10);
		((UUIItem)artText).SetUIActive(!flag2);
		artText.SetText(LevelData.Number);
		bool flag3 = flag;
		Nullable val = ((UUIItem)artText).changeColor;
		((UUIItem)artText).SetChangeColor(flag3, ref val);
		Nullable motorFightLevelType = MotorFightConfig.Instance.GetMotorFightLevelType((int)LevelData.Type);
		MotorFightLevelType value = motorFightLevelType.Value;
		SetTextureByPath(value.SelectLevelStateBg, GetTexture(4));
		SetTextureByPath(LevelData.LevelBg, GetTexture(5));
		UUITexture texture = GetTexture(6);
		bool flag4 = flag;
		val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag4, ref val);
		UUISprite sprite = GetSprite(7);
		bool flag5 = flag;
		val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag5, ref val);
		UUISprite sprite2 = GetSprite(11);
		bool flag6 = flag;
		val = ((UUIItem)sprite2).changeColor;
		((UUIItem)sprite2).SetChangeColor(flag6, ref val);
		UUISprite? sprite3 = GetSprite(12);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(flag2);
		}
		UUIText text = GetText(17);
		if (LevelData.BestScore != 0)
		{
			text.SetText(LevelData.BestScore.ToString(), true);
		}
		RefreshRoleInfo();
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(ViewModel.ActivityData.IsRoleHasRedDot());
		}
	}

	private void RefreshRoleInfo()
	{
		int selectedRoleId = ViewModel.SelectedRoleId;
		MotorFightRoleData motorFightRoleData = ViewModel.ActivityData.GetMotorFightRoleData(selectedRoleId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), motorFightRoleData.RoleName);
		LguiUtil.Instance.SetLocalTextNew(GetText(19), motorFightRoleData.BuffName);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), motorFightRoleData.BuffDesc, motorFightRoleData.BuffDescParams);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(motorFightRoleData.TrialRoleId);
		MotorcycleUiModelUtil.Instance.RefreshRoleInMotor(VehicleSkeletalHandle, roleDataById.GetRoleId(), roleDataById.GetRoleSkinId(), motorFightRoleData.AnimPath);
	}

	private CommonItemSmallItemGrid CreateItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => LevelData.IsFinished
		};
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnChangeRoleBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightRoleSelectView, ViewModel);
	}

	private void OnGotoBtnClick()
	{
		MotorFightController.Instance.EnterMotorFightDungeonDirectly(LevelData.Id, ViewModel.SelectedRoleId);
	}
}
