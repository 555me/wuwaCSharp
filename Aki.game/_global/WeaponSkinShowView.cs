using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponSkinShowView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponent
	{
		CaptionItem,
		HideRootItem,
		TitleText,
		DescText,
		HideToggle,
		LoopScrollView,
		WeaponSkinItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandlePostLoadSceneAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponSkinShowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponSkinShowView weaponSkinShowView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (weaponSkinShowView.WeaponObserver == null)
				{
					weaponSkinShowView.WeaponObserver = UiSceneManager.Instance.InitWeaponObserver();
					weaponSkinShowView.WeaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
					if (weaponSkinShowView.SkinScrollView != null)
					{
						UniTask val2 = weaponSkinShowView.SkinScrollView.RefreshByDataAsync(weaponSkinShowView.SkinDataList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00a8;
					}
					goto IL_00af;
				}
				goto end_IL_000e;
				IL_00af:
				if (weaponSkinShowView.SkinDataList.Count > 0)
				{
					weaponSkinShowView.SelectSkinByIndex(0);
				}
				goto end_IL_000e;
				IL_00a8:
				val.GetResult();
				goto IL_00af;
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

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<WeaponSkinPreviewGridItem, WeaponSkinData>? SkinScrollView;

	private List<WeaponSkinData> SkinDataList = new List<WeaponSkinData>();

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	private readonly WeaponTrialData TrialWeaponData = new WeaponTrialData();

	private int CurrentSkinId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUILoopScrollViewComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(OnClickHideToggle)) };
	}

	protected override void OnStart()
	{
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponLevelUpView);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseView);
		CaptionItem.SetHelpBtnActive(state: false);
		CaptionItem.SetTitleLocalText("WeaponSkin_Preview");
		List<int> obj = (OpenParam as WeaponSkinShowViewData)?.SkinIdList ?? new List<int>();
		SkinDataList = new List<WeaponSkinData>();
		foreach (int item in obj)
		{
			int valueOrDefault = (WeaponSkinModel.Instance?.GetRoleIdBySkinId(item)).GetValueOrDefault();
			SkinDataList.Add(new WeaponSkinData(item, valueOrDefault));
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(5);
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		SkinScrollView = new LoopScrollView<WeaponSkinPreviewGridItem, WeaponSkinData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateSkinGridItem);
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__11))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.None);
		if (WeaponObserver != null)
		{
			UiSceneManager.Instance.DestroyWeaponObserver(WeaponObserver);
			WeaponObserver = null;
		}
		if (WeaponScabbardObserver != null)
		{
			UiSceneManager.Instance.DestroyWeaponScabbardObserver(WeaponScabbardObserver);
			WeaponScabbardObserver = null;
		}
	}

	private WeaponSkinPreviewGridItem CreateSkinGridItem()
	{
		WeaponSkinPreviewGridItem weaponSkinPreviewGridItem = new WeaponSkinPreviewGridItem();
		weaponSkinPreviewGridItem.BindOnExtendToggleStateChanged(OnClickSkinGridItem);
		return weaponSkinPreviewGridItem;
	}

	private void OnClickSkinGridItem(MediumItemGridExtendCallback parameters)
	{
		if (parameters.Data is WeaponSkinData weaponSkinData)
		{
			SwitchSkin(weaponSkinData.SkinId);
		}
	}

	private void SelectSkinByIndex(int index)
	{
		SkinScrollView?.DeselectCurrentGridProxy();
		SkinScrollView?.SelectGridProxy(index, fireEvent: true);
		SwitchSkin(SkinDataList[index].SkinId);
	}

	private void SwitchSkin(int skinId)
	{
		if (CurrentSkinId != skinId)
		{
			CurrentSkinId = skinId;
			LoadWeaponModel(skinId);
			RefreshText(skinId);
		}
	}

	private void LoadWeaponModel(int skinId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (WeaponObserver != null && WeaponScabbardObserver != null)
		{
			WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(skinId);
			TrialWeaponData.SetTrialId(weaponSkinConfig.HandBookTrialId);
			WeaponController.Instance.OnSelectedWeaponChange(TrialWeaponData, WeaponObserver, WeaponScabbardObserver, skinId);
		}
	}

	private void RefreshText(int skinId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(skinId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), weaponSkinConfig.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), weaponSkinConfig.BgDescription);
	}

	private void OnClickHideToggle(EToggleState toggleState)
	{
		UUIItem? item = GetItem(1);
		item.SetUIActive(!item.bIsUIActive);
	}

	private void OnCloseView()
	{
		CloseMe();
	}
}
