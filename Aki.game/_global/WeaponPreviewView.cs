using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponPreviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		WeaponDetailItem,
		CaptionItem,
		WeaponScrollView
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponPreviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponPreviewView weaponPreviewView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				WeaponDataBase[] weaponDataList;
				switch (num)
				{
				default:
					weaponPreviewView.WeaponDetailComponent = new WeaponDetailTipsComponent();
					val2 = weaponPreviewView.WeaponDetailComponent.CreateThenShowByActorAsync(((UActorComponent)weaponPreviewView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0096;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0158;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0158:
					val.GetResult();
					weaponPreviewView.CaptionItem.SetToggleName("PrefabTextItem_3652268202_Text");
					weaponPreviewView.CaptionItem.SetCloseCallBack(weaponPreviewView.OnCloseBtnClick);
					weaponDataList = (weaponPreviewView.OpenParam as IWeaponPreviewViewParam).WeaponDataList;
					if (weaponDataList != null && weaponDataList.Length != 0)
					{
						val2 = weaponPreviewView.WeaponListComponent.UpdateDataList(new List<WeaponDataBase>(weaponDataList));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0096:
					val.GetResult();
					weaponPreviewView.WeaponDetailComponent.SetCanShowEquip();
					weaponPreviewView.WeaponListComponent = new WeaponListComponent();
					weaponPreviewView.WeaponListComponent.Init(weaponPreviewView.GetScrollViewWithScrollbar(2));
					weaponPreviewView.WeaponListComponent.SetWeaponChangeCallBack(weaponPreviewView.OnWeaponChange);
					weaponPreviewView.CaptionItem = new PopupCaptionItem(weaponPreviewView.GetItem(1));
					val2 = weaponPreviewView.CaptionItem.CreateToggleTab(weaponPreviewView.OnClickFullLevelToggle);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0158;
				}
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

	private WeaponDetailTipsComponent? WeaponDetailComponent;

	private WeaponListComponent? WeaponListComponent;

	private PopupCaptionItem? CaptionItem;

	private readonly bool NeedMeshStreaming = true;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponLevelUpView);
		IWeaponPreviewViewParam weaponPreviewViewParam = OpenParam as IWeaponPreviewViewParam;
		WeaponListComponent?.SetCurSelect(weaponPreviewViewParam.SelectedIndex);
	}

	protected override void OnAfterHide()
	{
		WeaponListComponent?.CancelSelect();
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.None);
	}

	private void OnCloseBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.WeaponPreviewView);
	}

	private void OnWeaponChange()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		WeaponTrialData weaponTrialData = WeaponListComponent.GetCurSelectedData() as WeaponTrialData;
		WeaponTrialData fullLevelWeaponData = weaponTrialData.GetFullLevelWeaponData();
		if (fullLevelWeaponData == null)
		{
			CaptionItem.SetToggleVisible(visible: false);
		}
		else
		{
			CaptionItem.SetToggleVisible(visible: true);
			weaponTrialData = (((int)CaptionItem.GetToggleState() == 1) ? fullLevelWeaponData : weaponTrialData);
		}
		WeaponDetailComponent.UpdateComponent(weaponTrialData);
		WeaponController.Instance.OnSelectedWeaponChange(weaponTrialData, WeaponObserver, WeaponScabbardObserver, -1, NeedMeshStreaming);
	}

	protected override void OnBeforeCreate()
	{
		WeaponSkeletalObserverHandles weaponSkeletalObserverHandles = (OpenParam as IWeaponPreviewViewParam)?.WeaponObservers;
		if (weaponSkeletalObserverHandles != null)
		{
			WeaponObserver = weaponSkeletalObserverHandles.WeaponObserver;
			WeaponScabbardObserver = weaponSkeletalObserverHandles.WeaponScabbardObserver;
		}
		else
		{
			WeaponObserver = UiSceneManager.Instance.InitWeaponObserver(NeedMeshStreaming);
			WeaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if ((OpenParam as IWeaponPreviewViewParam)?.WeaponObservers == null)
		{
			UiSceneManager.Instance.DestroyWeaponObserver(WeaponObserver);
			WeaponObserver = null;
			UiSceneManager.Instance.DestroyWeaponScabbardObserver(WeaponScabbardObserver);
			WeaponScabbardObserver = null;
		}
	}

	private void OnClickFullLevelToggle(EToggleState state)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		WeaponTrialData weaponTrialData = WeaponListComponent.GetCurSelectedData() as WeaponTrialData;
		WeaponTrialData fullLevelWeaponData = weaponTrialData.GetFullLevelWeaponData();
		if ((int)state == 1 && fullLevelWeaponData != null)
		{
			weaponTrialData = fullLevelWeaponData;
		}
		WeaponDetailComponent.UpdateComponent(weaponTrialData);
		WeaponController.Instance.OnSelectedWeaponChange(weaponTrialData, WeaponObserver, WeaponScabbardObserver, -1, NeedMeshStreaming);
	}
}
