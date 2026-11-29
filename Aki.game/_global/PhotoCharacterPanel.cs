using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoCharacterPanel : PhotoDetailPanelBase
{
	private enum EComponents
	{
		SubTabMenu,
		LayoutMontagePanel,
		LoopScrollMontage,
		ItemMontageTemplate,
		ItemPlayPanel,
		TogglePauseAnim,
		TextActionCtrl,
		LoopScrollSelfie,
		ItemSelfieTemplate,
		ItemTabLockPanel,
		TextTabLockTips,
		ItemSubTabLockPanel,
		TextSubTabLockTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoCharacterPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCharacterPanel CS_0024_003C_003E8__locals15 = _003C_003E4__this;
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
						goto IL_0165;
					}
					CS_0024_003C_003E8__locals15.CacheRoleInfo();
					CS_0024_003C_003E8__locals15.SubTabPanel = new PhotoSubTabPanel();
					CS_0024_003C_003E8__locals15.SubTabPanel.OnSubTabClick = (PhotoSubTab data) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						CS_0024_003C_003E8__locals15.OnSubTabClick(data);
					};
					val2 = CS_0024_003C_003E8__locals15.SubTabPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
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
				UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals15.GetLoopScrollViewComponent(2);
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(3)).GetOwner();
				CS_0024_003C_003E8__locals15.MontageScroll = new LoopScrollView<PhotoMontageItem, PhotoMontageItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals15.CreateMontageItem);
				UUILoopScrollViewComponent? loopScrollViewComponent2 = CS_0024_003C_003E8__locals15.GetLoopScrollViewComponent(7);
				AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(8)).GetOwner();
				CS_0024_003C_003E8__locals15.SelfieScroll = new LoopScrollView<PhotoSelfieItem, PhotoSelfieItemData>(loopScrollViewComponent2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), CS_0024_003C_003E8__locals15.CreateSelfieItem);
				val2 = CS_0024_003C_003E8__locals15.RefreshSubTabList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_0165;
				IL_0165:
				val.GetResult();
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
	private struct _003CRefreshMontageList_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoCharacterPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCharacterPanel photoCharacterPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoCharacterPanel.MontageDataList = photoCharacterPanel.CachedMontageDataList ?? (photoCharacterPanel.CachedMontageDataList = photoCharacterPanel.BuildMontageDataList());
					UniTask val = photoCharacterPanel.MontageScroll.RefreshByDataAsync(photoCharacterPanel.MontageDataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMontageList_003Ed__33>(ref val2, ref this);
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
				photoCharacterPanel.SelectPlayingMontage();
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
	private struct _003CRefreshSelfieList_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EPhotoCharacterSubTabType subTabType;

		public PhotoCharacterPanel _003C_003E4__this;

		private bool _003CisMotion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCharacterPanel photoCharacterPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CisMotion_003E5__2 = subTabType == EPhotoCharacterSubTabType.Motion;
					photoCharacterPanel.SelfieDataList = (_003CisMotion_003E5__2 ? (photoCharacterPanel.CachedSelfieMotionDataList ?? (photoCharacterPanel.CachedSelfieMotionDataList = photoCharacterPanel.BuildSelfieDataList(subTabType))) : (photoCharacterPanel.CachedExpressionDataList ?? (photoCharacterPanel.CachedExpressionDataList = photoCharacterPanel.BuildSelfieDataList(subTabType))));
					UniTask val = photoCharacterPanel.SelfieScroll.RefreshByDataAsync(photoCharacterPanel.SelfieDataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSelfieList_003Ed__36>(ref val2, ref this);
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
				photoCharacterPanel.SelectCurrentSelfie(_003CisMotion_003E5__2);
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
	private struct _003CRefreshSubTabList_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoCharacterPanel _003C_003E4__this;

		private List<PhotoSubTab> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCharacterPanel photoCharacterPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdataList_003E5__2 = new List<PhotoSubTab>();
					Nullable photoTabConfigByType = PhotographConfig.Instance.GetPhotoTabConfigByType(5);
					if (photoTabConfigByType.HasValue)
					{
						PhotoTab value = photoTabConfigByType.Value;
						int photoSubTabListLength = value.PhotoSubTabListLength;
						for (int i = 0; i < photoSubTabListLength; i++)
						{
							value = photoTabConfigByType.Value;
							int id = value.PhotoSubTabList(i);
							Nullable photoSubTabConfigById = PhotographConfig.Instance.GetPhotoSubTabConfigById(id);
							if (photoSubTabConfigById.HasValue)
							{
								_003CdataList_003E5__2.Add(photoSubTabConfigById.Value);
							}
						}
					}
					UniTask val = photoCharacterPanel.SubTabPanel.RefreshByDataAsync(_003CdataList_003E5__2, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabList_003Ed__30>(ref val2, ref this);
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
				if (_003CdataList_003E5__2.Count > 0)
				{
					photoCharacterPanel.OnSubTabClick(_003CdataList_003E5__2[0], playSwitchAnim: false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdataList_003E5__2 = null;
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

	private EPhotoCharacterSubTabType CurrentSubTabType = EPhotoCharacterSubTabType.Motion;

	private EPhotoMotionSelectMode LastMotionSelectMode;

	private int CurrentSelfieMotionId;

	private int CurrentExpressionId;

	private PhotoSubTabPanel? SubTabPanel;

	private LoopScrollView<PhotoMontageItem, PhotoMontageItemData>? MontageScroll;

	private LoopScrollView<PhotoSelfieItem, PhotoSelfieItemData>? SelfieScroll;

	private int SkinId;

	private EMorphType MorphType;

	private int Gender;

	private List<PhotoMontageItemData> MontageDataList = new List<PhotoMontageItemData>();

	private List<PhotoSelfieItemData> SelfieDataList = new List<PhotoSelfieItemData>();

	private List<PhotoMontageItemData>? CachedMontageDataList;

	private List<PhotoSelfieItemData>? CachedSelfieMotionDataList;

	private List<PhotoSelfieItemData>? CachedExpressionDataList;

	protected override int TabLockPanelIndex => 9;

	protected override int SubTabLockPanelIndex => 11;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIText)),
			(7, typeof(UUILoopScrollViewComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LastMotionSelectMode = GetMotionSelectMode();
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnModeChanged = (Action<PhotoCameraType>)Delegate.Combine(viewModel.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotographController instance = PhotographController.Instance;
		instance.OnPhotographOptionChanged = (Action<EPhotoSetupValueType, float>)Delegate.Combine(instance.OnPhotographOptionChanged, new Action<EPhotoSetupValueType, float>(OnPhotographOptionChanged));
		EventSystem.Instance.Add<Entity, EMorphType, EMorphType>(EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	private void CacheRoleInfo()
	{
		Gender = (int)PlayerInfoModel.Instance.GetPlayerGender();
		TryRefreshRoleInfo(SceneTeamModel.Instance.GetCurrentEntity);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (TryRefreshRoleInfo(newEntity))
		{
			RefreshSubTabContent(CurrentSubTabType);
		}
	}

	private bool TryRefreshRoleInfo(EntityHandle? handle)
	{
		bool flag = TryRefreshSkinId(handle);
		bool flag2 = TryRefreshMorphType(handle);
		return flag | flag2;
	}

	private bool TryRefreshSkinId(EntityHandle? handle)
	{
		object obj;
		if (handle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = handle.Entity;
			obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		if (creatureDataComponent == null)
		{
			return false;
		}
		int skinId = creatureDataComponent.GetSkinId();
		if (skinId == SkinId)
		{
			return false;
		}
		SkinId = skinId;
		CachedMontageDataList = null;
		return true;
	}

	private bool TryRefreshMorphType(EntityHandle? handle)
	{
		EMorphType? eMorphType;
		if (handle == null)
		{
			eMorphType = null;
		}
		else
		{
			WorldEntity? entity = handle.Entity;
			eMorphType = ((entity == null) ? ((EMorphType?)null) : ((Entity)entity).GetComponent<CharacterMorphComponent>()?.GetMorphType());
		}
		EMorphType? eMorphType2 = eMorphType;
		EMorphType valueOrDefault = eMorphType2.GetValueOrDefault();
		if (valueOrDefault == MorphType)
		{
			return false;
		}
		MorphType = valueOrDefault;
		CachedMontageDataList = null;
		return true;
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType morphType, EMorphType oldMorphType)
	{
		if (((ObjectBase)entity).Id == SceneTeamModel.Instance.GetCurrentEntity?.Id && TryRefreshMorphType(SceneTeamModel.Instance.GetCurrentEntity))
		{
			RefreshSubTabContent(CurrentSubTabType);
		}
	}

	private EPhotoMotionSelectMode GetMotionSelectMode()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoModeConfigByType = PhotographConfig.Instance.GetPhotoModeConfigByType((int)ViewModel.CurrentMode);
		if (!photoModeConfigByType.HasValue)
		{
			return EPhotoMotionSelectMode.None;
		}
		PhotoMode value = photoModeConfigByType.Value;
		return (EPhotoMotionSelectMode)value.MotionSelectMode;
	}

	[AsyncStateMachine(typeof(_003CRefreshSubTabList_003Ed__30))]
	private UniTask RefreshSubTabList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubTabList_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubTabList_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSubTabContent(EPhotoCharacterSubTabType subTabType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		CurrentSubTabType = subTabType;
		RefreshContentVisible();
		RefreshPlayPanel();
		EPhotoMotionSelectMode motionSelectMode = GetMotionSelectMode();
		bool flag = motionSelectMode == EPhotoMotionSelectMode.Selfie;
		bool flag2 = motionSelectMode == EPhotoMotionSelectMode.PhotoMontage;
		bool flag3 = subTabType == EPhotoCharacterSubTabType.Motion;
		if (flag)
		{
			UniTaskExtensions.Forget(RefreshSelfieList(subTabType));
		}
		else if (flag2 & flag3)
		{
			UniTaskExtensions.Forget(RefreshMontageList());
		}
	}

	protected override void RefreshContentVisible()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		EPhotoMotionSelectMode motionSelectMode = GetMotionSelectMode();
		bool uIActive = motionSelectMode == EPhotoMotionSelectMode.Selfie;
		bool flag = motionSelectMode == EPhotoMotionSelectMode.PhotoMontage;
		bool flag2 = CurrentSubTabType == EPhotoCharacterSubTabType.Motion;
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(flag & flag2);
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(7);
		if (loopScrollViewComponent != null)
		{
			((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshMontageList_003Ed__33))]
	private UniTask RefreshMontageList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMontageList_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMontageList_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<PhotoMontageItemData> BuildMontageDataList()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		List<PhotoMontageItemData> list = new List<PhotoMontageItemData> { PhotoMontageItemData.CreateDefault() };
		IReadOnlyList<PhotoMontage> photoMontageConfigListBySkinIdAndMorph = PhotographConfig.Instance.GetPhotoMontageConfigListBySkinIdAndMorph(SkinId, MorphType);
		if (photoMontageConfigListBySkinIdAndMorph == null)
		{
			return list;
		}
		List<PhotoMontage> list2 = new List<PhotoMontage>(photoMontageConfigListBySkinIdAndMorph);
		list2.Sort((PhotoMontage a, PhotoMontage b) => a.Sort - b.Sort);
		foreach (PhotoMontage item in list2)
		{
			PhotoMontage current = item;
			if (current.MotionType == 0)
			{
				list.Add(PhotoMontageItemData.FromConfig(current));
			}
		}
		return list;
	}

	private void SelectPlayingMontage()
	{
		int montageId = PhotographModel.Instance.MontageId;
		for (int i = 0; i < MontageDataList.Count; i++)
		{
			if (MontageDataList[i].Id == montageId)
			{
				MontageScroll?.SelectGridProxy(i);
				return;
			}
		}
		MontageScroll?.SelectGridProxy(0);
	}

	[AsyncStateMachine(typeof(_003CRefreshSelfieList_003Ed__36))]
	private UniTask RefreshSelfieList(EPhotoCharacterSubTabType subTabType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSelfieList_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.subTabType = subTabType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSelfieList_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<PhotoSelfieItemData> BuildSelfieDataList(EPhotoCharacterSubTabType subTabType)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		List<PhotoSelfieItemData> list = new List<PhotoSelfieItemData>();
		if (subTabType == EPhotoCharacterSubTabType.Motion)
		{
			foreach (PhotoSelfieMontage item in PhotographConfig.Instance.GetPhotoSelfieMontageListByGender(Gender))
			{
				list.Add(PhotoSelfieItemData.FromMotion(item));
			}
		}
		else
		{
			foreach (PhotoExpression item2 in PhotographConfig.Instance.GetPhotoExpressionListByGender(Gender))
			{
				list.Add(PhotoSelfieItemData.FromExpression(item2));
			}
		}
		list.Sort();
		return list;
	}

	private void SelectCurrentSelfie(bool isMotion)
	{
		int num = (isMotion ? CurrentSelfieMotionId : CurrentExpressionId);
		int num2 = -1;
		for (int i = 0; i < SelfieDataList.Count; i++)
		{
			PhotoSelfieItemData photoSelfieItemData = SelfieDataList[i];
			if (num != 0 && photoSelfieItemData.Id == num)
			{
				SelfieScroll?.SelectGridProxy(i);
				return;
			}
			if (photoSelfieItemData.IsDefault && num2 < 0)
			{
				num2 = i;
			}
		}
		if (num2 >= 0)
		{
			SelfieScroll?.SelectGridProxy(num2);
			RecordSelfieId(isMotion, SelfieDataList[num2].Id);
		}
	}

	private void RecordSelfieId(bool isMotion, int id)
	{
		if (isMotion)
		{
			CurrentSelfieMotionId = id;
			ViewModel.CurrentSelfieMotionId = id;
		}
		else
		{
			CurrentExpressionId = id;
			ViewModel.CurrentExpressionId = id;
		}
	}

	private void RefreshPlayPanel()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnModeChanged = (Action<PhotoCameraType>)Delegate.Remove(viewModel.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotographController instance = PhotographController.Instance;
		instance.OnPhotographOptionChanged = (Action<EPhotoSetupValueType, float>)Delegate.Remove(instance.OnPhotographOptionChanged, new Action<EPhotoSetupValueType, float>(OnPhotographOptionChanged));
		EventSystem.Instance.Remove<Entity, EMorphType, EMorphType>(EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	private PhotoMontageItem CreateMontageItem()
	{
		return new PhotoMontageItem
		{
			OnMontageClick = OnMontageClick
		};
	}

	private PhotoSelfieItem CreateSelfieItem()
	{
		return new PhotoSelfieItem
		{
			OnSelfieClick = OnSelfieClick
		};
	}

	private void OnSubTabClick(PhotoSubTab data, bool playSwitchAnim = true)
	{
		SubTabPanel?.SelectByKey(data.Id);
		CurrentSubTabType = (EPhotoCharacterSubTabType)data.Type;
		SetSubTabId(data.Id, playSwitchAnim);
		RefreshSubTabContent(CurrentSubTabType);
	}

	private void OnMontageClick(int gridIndex)
	{
		if (gridIndex < 0 || gridIndex >= MontageDataList.Count)
		{
			return;
		}
		LoopScrollView<PhotoMontageItem, PhotoMontageItemData>? montageScroll = MontageScroll;
		if (montageScroll != null && montageScroll.GetSelectedGridIndex() == gridIndex)
		{
			return;
		}
		MontageScroll?.SelectGridProxy(gridIndex);
		PhotoMontageItemData photoMontageItemData = MontageDataList[gridIndex];
		if (photoMontageItemData.IsDefault)
		{
			PhotographController.Instance.ResetPhotoMontage();
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			PhotographController.Instance.PlayPhotoMontage(getCurrentEntity, photoMontageItemData.Id);
		}
	}

	private void OnSelfieClick(int gridIndex)
	{
		if (gridIndex >= 0 && gridIndex < SelfieDataList.Count)
		{
			LoopScrollView<PhotoSelfieItem, PhotoSelfieItemData>? selfieScroll = SelfieScroll;
			if (selfieScroll == null || selfieScroll.GetSelectedGridIndex() != gridIndex)
			{
				SelfieScroll?.SelectGridProxy(gridIndex);
				PhotoSelfieItemData photoSelfieItemData = SelfieDataList[gridIndex];
				RecordSelfieId(photoSelfieItemData.SubTabType == EPhotoCharacterSubTabType.Motion, photoSelfieItemData.Id);
				PhotographController.Instance.PlaySelfieMontage(photoSelfieItemData.MontageConfigDtId, photoSelfieItemData.MontageType);
			}
		}
	}

	private void OnPhotographOptionChanged(EPhotoSetupValueType valueType, float value)
	{
		if (valueType == EPhotoSetupValueType.MeshVisible && MontageDataList.Count != 0 && GetMotionSelectMode() != EPhotoMotionSelectMode.Selfie)
		{
			SelectPlayingMontage();
		}
	}

	private void OnModeChanged(PhotoCameraType mode)
	{
		TryRefreshRoleInfo(SceneTeamModel.Instance.GetCurrentEntity);
		EPhotoMotionSelectMode motionSelectMode = GetMotionSelectMode();
		if (motionSelectMode != LastMotionSelectMode)
		{
			LastMotionSelectMode = motionSelectMode;
			CurrentSelfieMotionId = 0;
			CurrentExpressionId = 0;
			ViewModel.CurrentExpressionId = 1;
			ViewModel.CurrentSelfieMotionId = 1;
		}
		RefreshSubTabContent(CurrentSubTabType);
	}
}
