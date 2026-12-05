using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoSettingPanel : PhotoDetailPanelBase
{
	private enum EComponents
	{
		ItemTabMenu,
		LoopScrollCameraTemplate,
		ItemCameraTemplate,
		ScrollSetting,
		ItemSliderTemplate,
		ItemToggleTemplate,
		ItemDropDownTemplate,
		ItemTabLockPanel,
		TextTabLockTips,
		ItemParentContent,
		ItemSubTabLockPanel,
		TextSubTabLockTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewSetupItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int setupId;

		public UUIItem itemSlider;

		public UUIItem contentItem;

		public UUIItem itemToggle;

		public PhotoSettingPanel _003C_003E4__this;

		public UUIItem itemDropDown;

		private PhotographSetupBase _003CsetupItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSettingPanel photoSettingPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				AActor actor2;
				AActor actor3;
				PhotoToggleSetItem photoToggleSetItem;
				switch (num)
				{
				default:
				{
					Nullable photoSetupConfigById = PhotographConfig.Instance.GetPhotoSetupConfigById(setupId);
					if (photoSetupConfigById.HasValue)
					{
						_003CsetupItem_003E5__2 = null;
						PhotoSetup value = photoSetupConfigById.Value;
						switch (value.Type)
						{
						case 1:
							break;
						case 0:
							goto IL_0106;
						case 2:
							goto IL_01b5;
						default:
							goto end_IL_000f;
						}
						AActor actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)itemSlider).GetOwner(), (USceneComponent?)(object)contentItem);
						_003CsetupItem_003E5__2 = new PhotoSliderSetItem();
						val2 = _003CsetupItem_003E5__2.CreateThenShowByActorAsync(actor);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSetupItem_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_00fa;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fa;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023e;
					}
					IL_00fa:
					val.GetResult();
					break;
					IL_01b5:
					actor2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)itemDropDown).GetOwner(), (USceneComponent?)(object)contentItem);
					_003CsetupItem_003E5__2 = new PhotographDropDownSetup();
					val2 = _003CsetupItem_003E5__2.CreateThenShowByActorAsync(actor2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSetupItem_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_023e;
					IL_01a9:
					val.GetResult();
					break;
					IL_023e:
					val.GetResult();
					break;
					IL_0106:
					actor3 = LguiUtil.Instance.DuplicateActor(((UActorComponent)itemToggle).GetOwner(), (USceneComponent?)(object)contentItem);
					photoToggleSetItem = new PhotoToggleSetItem();
					photoToggleSetItem.BindRefreshSubOptions(photoSettingPanel.RefreshSubOptions);
					_003CsetupItem_003E5__2 = photoToggleSetItem;
					val2 = _003CsetupItem_003E5__2.CreateThenShowByActorAsync(actor3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSetupItem_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_01a9;
					end_IL_000f:
					break;
				}
				if (_003CsetupItem_003E5__2 != null)
				{
					photoSettingPanel.SetupItemCache[setupId] = _003CsetupItem_003E5__2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsetupItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsetupItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSettingPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSettingPanel photoSettingPanel = _003C_003E4__this;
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
						goto IL_0132;
					}
					UUILoopScrollViewComponent? loopScrollViewComponent = photoSettingPanel.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)photoSettingPanel.GetItem(2)).GetOwner();
					photoSettingPanel.TemplateScroll = new LoopScrollView<PhotoCameraTempItem, PhotoTemplate>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), photoSettingPanel.CreateTemplateItem);
					photoSettingPanel.TabMenuPanel = new PhotoSubTabPanel();
					photoSettingPanel.TabMenuPanel.OnSubTabClick = photoSettingPanel.OnSubTabClick;
					val2 = photoSettingPanel.TabMenuPanel.CreateThenShowByActorAsync(((UActorComponent)photoSettingPanel.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				val2 = photoSettingPanel.RefreshSubTabList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_0132;
				IL_0132:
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
	private struct _003CRefreshSetupList_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSettingPanel _003C_003E4__this;

		private UUIItem _003CitemSlider_003E5__2;

		private UUIItem _003CitemToggle_003E5__3;

		private UUIItem _003CitemDropDown_003E5__4;

		private List<int> _003CsetupIdList_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Invalid comparison between Unknown and I4
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Invalid comparison between Unknown and I4
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSettingPanel photoSettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029a;
				}
				Nullable photoModeConfigByType = PhotographConfig.Instance.GetPhotoModeConfigByType((int)photoSettingPanel.ViewModel.CurrentMode);
				PhotoSetup value2;
				if (photoModeConfigByType.HasValue)
				{
					UUIItem item = photoSettingPanel.GetItem(9);
					_003CitemSlider_003E5__2 = photoSettingPanel.GetItem(4);
					_003CitemToggle_003E5__3 = photoSettingPanel.GetItem(5);
					_003CitemDropDown_003E5__4 = photoSettingPanel.GetItem(6);
					_003CsetupIdList_003E5__5 = new List<int>();
					List<int> list = new List<int>();
					PhotoMode value = photoModeConfigByType.Value;
					int photoSetupListLength = value.PhotoSetupListLength;
					bool flag = (int)Info.Instance.PlatformType == 8;
					bool flag2 = (int)Info.Instance.PlatformType == 9;
					for (int i = 0; i < photoSetupListLength; i++)
					{
						value = photoModeConfigByType.Value;
						int num2 = value.PhotoSetupList(i);
						Nullable photoSetupConfigById = PhotographConfig.Instance.GetPhotoSetupConfigById(num2);
						if (flag && photoSetupConfigById.HasValue)
						{
							value2 = photoSetupConfigById.Value;
							if (!value2.IsShowInPS5)
							{
								continue;
							}
						}
						if (flag2 && photoSetupConfigById.HasValue)
						{
							value2 = photoSetupConfigById.Value;
							if (!value2.IsShowInXbox)
							{
								continue;
							}
						}
						_003CsetupIdList_003E5__5.Add(num2);
						if (!photoSettingPanel.SetupItemCache.ContainsKey(num2))
						{
							list.Add(num2);
						}
					}
					HashSet<int>.Enumerator enumerator = photoSettingPanel.CurrentShowSetupIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (photoSettingPanel.SetupItemCache.TryGetValue(current, out PhotographSetupBase value3))
							{
								value3.SetInCurrentMode(bInCurrentMode: false);
								value3.SetUiActive(visibility: false);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					photoSettingPanel.CurrentShowSetupIdList.Clear();
					photoSettingPanel.SetupItemMap.Clear();
					if (list.Count > 0)
					{
						_003CitemSlider_003E5__2.SetUIActive(true);
						_003CitemToggle_003E5__3.SetUIActive(true);
						_003CitemDropDown_003E5__4.SetUIActive(true);
						List<UniTask> list2 = new List<UniTask>();
						List<int>.Enumerator enumerator2 = list.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								int current2 = enumerator2.Current;
								list2.Add(photoSettingPanel.NewSetupItem(current2, item, _003CitemSlider_003E5__2, _003CitemToggle_003E5__3, _003CitemDropDown_003E5__4));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSetupList_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_029a;
					}
					goto IL_02c5;
				}
				goto end_IL_000e;
				IL_029a:
				val.GetResult();
				_003CitemSlider_003E5__2.SetUIActive(false);
				_003CitemToggle_003E5__3.SetUIActive(false);
				_003CitemDropDown_003E5__4.SetUIActive(false);
				goto IL_02c5;
				IL_02c5:
				for (int j = 0; j < _003CsetupIdList_003E5__5.Count; j++)
				{
					int num3 = _003CsetupIdList_003E5__5[j];
					if (photoSettingPanel.SetupItemCache.TryGetValue(num3, out PhotographSetupBase value4))
					{
						Nullable photoSetupConfigById2 = PhotographConfig.Instance.GetPhotoSetupConfigById(num3);
						if (photoSetupConfigById2.HasValue)
						{
							value4.InitializeById(num3);
							value4.SetInCurrentMode(bInCurrentMode: true);
							value4.SetUiActive(visibility: true);
							photoSettingPanel.SetHierarchyIndex(value4, j);
							photoSettingPanel.CurrentShowSetupIdList.Add(num3);
							Dictionary<int, PhotographSetupBase> setupItemMap = photoSettingPanel.SetupItemMap;
							value2 = photoSetupConfigById2.Value;
							setupItemMap[value2.ValueType] = value4;
						}
					}
				}
				photoSettingPanel.RefreshSubItemFlag();
				photoSettingPanel.RefreshAllSubOption();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemSlider_003E5__2 = null;
				_003CitemToggle_003E5__3 = null;
				_003CitemDropDown_003E5__4 = null;
				_003CsetupIdList_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemSlider_003E5__2 = null;
			_003CitemToggle_003E5__3 = null;
			_003CitemDropDown_003E5__4 = null;
			_003CsetupIdList_003E5__5 = null;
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
	private struct _003CRefreshSubTabContent_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSettingPanel _003C_003E4__this;

		public EPhotoSetSubTabType subTabType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSettingPanel photoSettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (num != 1)
				{
					photoSettingPanel.CurrentSubTabType = subTabType;
					photoSettingPanel.RefreshContentVisible();
					UniTask val2;
					if (subTabType == EPhotoSetSubTabType.Setting)
					{
						val2 = photoSettingPanel.RefreshSetupList();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabContent_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_008a;
					}
					val2 = photoSettingPanel.RefreshTemplateList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabContent_003Ed__16>(ref val, ref this);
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
				goto end_IL_000e;
				IL_008a:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshSubTabList_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSettingPanel _003C_003E4__this;

		private List<PhotoSubTab> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSettingPanel photoSettingPanel = _003C_003E4__this;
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
						goto IL_01ba;
					}
					_003CdataList_003E5__2 = new List<PhotoSubTab>();
					Nullable photoTabConfigByType = PhotographConfig.Instance.GetPhotoTabConfigByType(1);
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
					val2 = photoSettingPanel.TabMenuPanel.RefreshByDataAsync(_003CdataList_003E5__2, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabList_003Ed__15>(ref val, ref this);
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
				if (_003CdataList_003E5__2.Count > 0)
				{
					PhotoSubTab val3 = _003CdataList_003E5__2[0];
					photoSettingPanel.TabMenuPanel.SelectByKey(val3.Id);
					photoSettingPanel.CurrentSubTabType = (EPhotoSetSubTabType)val3.Type;
					photoSettingPanel.SetSubTabId(val3.Id);
					val2 = photoSettingPanel.RefreshSubTabContent(photoSettingPanel.CurrentSubTabType);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabList_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_01ba;
				}
				goto end_IL_000e;
				IL_01ba:
				val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTemplateList_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSettingPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSettingPanel photoSettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				Nullable photoModeConfigByType = PhotographConfig.Instance.GetPhotoModeConfigByType((int)photoSettingPanel.ViewModel.CurrentMode);
				if (photoModeConfigByType.HasValue)
				{
					PhotographConfig instance = PhotographConfig.Instance;
					PhotoMode value = photoModeConfigByType.Value;
					IReadOnlyList<PhotoTemplate> photoTemplateListByGroupId = instance.GetPhotoTemplateListByGroupId(value.PhotoTemplateGroupId);
					photoSettingPanel.TemplateDataList.Clear();
					if (photoTemplateListByGroupId != null)
					{
						photoSettingPanel.TemplateDataList.AddRange(photoTemplateListByGroupId);
					}
					UniTask val2 = photoSettingPanel.TemplateScroll.RefreshByDataAsync(photoSettingPanel.TemplateDataList, keepContentPosition: false, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTemplateList_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				goto end_IL_000e;
				IL_00d2:
				val.GetResult();
				if (photoSettingPanel.TemplateDataList.Count > 0 && photoSettingPanel.TemplateScroll.GetSelectedGridIndex() < 0)
				{
					photoSettingPanel.RestoreSelectedTemplate();
				}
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

	private readonly Dictionary<int, PhotographSetupBase> SetupItemMap = new Dictionary<int, PhotographSetupBase>();

	private readonly Dictionary<int, PhotographSetupBase> SetupItemCache = new Dictionary<int, PhotographSetupBase>();

	private readonly HashSet<int> CurrentShowSetupIdList = new HashSet<int>();

	private PhotoSubTabPanel? TabMenuPanel;

	private LoopScrollView<PhotoCameraTempItem, PhotoTemplate>? TemplateScroll;

	private readonly List<PhotoTemplate> TemplateDataList = new List<PhotoTemplate>();

	private EPhotoSetSubTabType CurrentSubTabType = EPhotoSetSubTabType.Setting;

	protected override int TabLockPanelIndex => 7;

	protected override int SubTabLockPanelIndex => 10;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnModeChanged = (Action<PhotoCameraType>)Delegate.Combine(viewModel.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotoMainViewModel viewModel2 = ViewModel;
		viewModel2.OnCameraReset = (Action)Delegate.Combine(viewModel2.OnCameraReset, new Action(OnCameraReset));
	}

	[AsyncStateMachine(typeof(_003CRefreshSubTabList_003Ed__15))]
	private UniTask RefreshSubTabList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubTabList_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubTabList_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSubTabContent_003Ed__16))]
	private UniTask RefreshSubTabContent(EPhotoSetSubTabType subTabType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubTabContent_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.subTabType = subTabType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubTabContent_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void RefreshContentVisible()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurrentSubTabType == EPhotoSetSubTabType.Setting;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (loopScrollViewComponent != null)
		{
			((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(!flag && !IsCurrentSubTabBanned);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshSetupList_003Ed__18))]
	private UniTask RefreshSetupList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSetupList_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSetupList_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSubItemFlag()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhotographSetupBase value3 in SetupItemMap.Values)
		{
			value3.SetSubItem(bSubItem: false);
		}
		foreach (int currentShowSetupId in CurrentShowSetupIdList)
		{
			Nullable photoSetupConfigById = PhotographConfig.Instance.GetPhotoSetupConfigById(currentShowSetupId);
			if (!photoSetupConfigById.HasValue)
			{
				continue;
			}
			PhotoSetup value = photoSetupConfigById.Value;
			int subOptionsLength = value.SubOptionsLength;
			for (int i = 0; i < subOptionsLength; i++)
			{
				value = photoSetupConfigById.Value;
				Nullable val = value.SubOptions(i);
				object obj;
				if (!val.HasValue)
				{
					obj = null;
				}
				else
				{
					DicIntIntArray valueOrDefault = val.GetValueOrDefault();
					Nullable value2 = valueOrDefault.Value;
					if (!value2.HasValue)
					{
						obj = null;
					}
					else
					{
						IntArray valueOrDefault2 = value2.GetValueOrDefault();
						obj = valueOrDefault2.GetArrayIntArray();
					}
				}
				int[] array = (int[])obj;
				if (array != null)
				{
					int[] array2 = array;
					foreach (int valueType in array2)
					{
						GetSetupItem((EPhotoSetupValueType)valueType)?.SetSubItem(bSubItem: true);
					}
				}
			}
		}
	}

	private void SetHierarchyIndex(PhotographSetupBase item, int index)
	{
		UUIItem? val = item.GetOriginalItem() ?? item.GetRootItem();
		if (val != null)
		{
			val.SetHierarchyIndex(index);
		}
	}

	private void RefreshAllSubOption()
	{
		foreach (PhotographSetupBase value in SetupItemMap.Values)
		{
			if (value is PhotoToggleSetItem photoToggleSetItem)
			{
				photoToggleSetItem.RefreshSubOption();
			}
		}
	}

	private void RefreshSubOptions(List<EPhotoSetupValueType> allTypes, List<EPhotoSetupValueType> banTypes, EPhotoSubOptionBanType banType)
	{
		foreach (EPhotoSetupValueType allType in allTypes)
		{
			PhotographSetupBase setupItem = GetSetupItem(allType);
			if (setupItem != null)
			{
				setupItem.SetUiActive(visibility: true);
				setupItem.SetLock(bLock: false);
			}
		}
		foreach (EPhotoSetupValueType banType2 in banTypes)
		{
			PhotographSetupBase setupItem2 = GetSetupItem(banType2);
			if (setupItem2 != null)
			{
				switch (banType)
				{
				case EPhotoSubOptionBanType.Hide:
					setupItem2.SetUiActive(visibility: false);
					break;
				case EPhotoSubOptionBanType.Lock:
					setupItem2.SetLock(bLock: true);
					break;
				}
			}
		}
	}

	private PhotographSetupBase? GetSetupItem(EPhotoSetupValueType valueType)
	{
		if (SetupItemMap.TryGetValue((int)valueType, out PhotographSetupBase value))
		{
			return value;
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CNewSetupItem_003Ed__24))]
	private UniTask NewSetupItem(int setupId, UUIItem contentItem, UUIItem itemSlider, UUIItem itemToggle, UUIItem itemDropDown)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSetupItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.setupId = setupId;
		obj.contentItem = contentItem;
		obj.itemSlider = itemSlider;
		obj.itemToggle = itemToggle;
		obj.itemDropDown = itemDropDown;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSetupItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearSetupItems()
	{
		foreach (PhotographSetupBase value in SetupItemCache.Values)
		{
			value.Destroy();
		}
		SetupItemCache.Clear();
		SetupItemMap.Clear();
		CurrentShowSetupIdList.Clear();
	}

	[AsyncStateMachine(typeof(_003CRefreshTemplateList_003Ed__26))]
	private UniTask RefreshTemplateList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTemplateList_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTemplateList_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RestoreSelectedTemplate()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (TemplateScroll == null || TemplateDataList.Count == 0)
		{
			ViewModel.CurrentTemplateId = 1;
			return;
		}
		int templateId = GetTemplatePart()?.TemplateId ?? 0;
		int num = TemplateDataList.FindIndex((PhotoTemplate template) => template.Id == templateId);
		if (num < 0)
		{
			SelectDefaultTemplate();
			return;
		}
		TemplateScroll.SelectGridProxy(num);
		PhotoMainViewModel viewModel = ViewModel;
		PhotoTemplate val = TemplateDataList[num];
		viewModel.CurrentTemplateId = val.Id;
	}

	private void SelectDefaultTemplate()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (TemplateScroll != null && TemplateDataList.Count != 0)
		{
			int num = TemplateDataList.FindIndex((PhotoTemplate template) => template.IsDefault);
			num = ((num >= 0) ? num : 0);
			TemplateScroll.SelectGridProxy(num);
			PhotoMainViewModel viewModel = ViewModel;
			PhotoTemplate val = TemplateDataList[num];
			viewModel.CurrentTemplateId = val.Id;
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnModeChanged = (Action<PhotoCameraType>)Delegate.Remove(viewModel.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotoMainViewModel viewModel2 = ViewModel;
		viewModel2.OnCameraReset = (Action)Delegate.Remove(viewModel2.OnCameraReset, new Action(OnCameraReset));
		ClearSetupItems();
	}

	private PhotoCameraTempItem CreateTemplateItem()
	{
		PhotoCameraTempItem photoCameraTempItem = new PhotoCameraTempItem();
		photoCameraTempItem.OnTemplateClick = OnTemplateClick;
		photoCameraTempItem.SetViewModel(ViewModel);
		return photoCameraTempItem;
	}

	private void OnSubTabClick(PhotoSubTab data)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		TabMenuPanel?.SelectByKey(data.Id);
		CurrentSubTabType = (EPhotoSetSubTabType)data.Type;
		SetSubTabId(data.Id, playSwitchAnim: true);
		UniTaskExtensions.Forget(RefreshSubTabContent(CurrentSubTabType));
	}

	private void OnTemplateClick(int gridIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!ViewModel.IsSwitchingMode)
		{
			TemplateScroll?.SelectGridProxy(gridIndex);
			PhotoTemplate template = TemplateDataList[gridIndex];
			ViewModel.CurrentTemplateId = template.Id;
			if (template.IsDefault)
			{
				OnDefaultTemplateClick(template);
			}
			else
			{
				OnCustomTemplateClick(template);
			}
		}
	}

	private void OnCustomTemplateClick(PhotoTemplate template)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(template.DAPath))
		{
			return;
		}
		PhotoCamera photoCamera = PhotographController.Instance.GetPhotoCamera();
		if (photoCamera == null)
		{
			return;
		}
		PhotoTemplatePart orCreateTemplatePart = GetOrCreateTemplatePart();
		if (orCreateTemplatePart != null)
		{
			if (!orCreateTemplatePart.HasDefaultState)
			{
				orCreateTemplatePart.CaptureDefaultState();
			}
			orCreateTemplatePart.TemplateId = template.Id;
			orCreateTemplatePart.TemplateDaPath = template.DAPath;
		}
		UniTaskExtensions.Forget<bool>(photoCamera.ApplyTemplate(template.DAPath));
	}

	private void OnDefaultTemplateClick(PhotoTemplate template)
	{
		PhotoTemplatePart templatePart = GetTemplatePart();
		if (templatePart != null && templatePart.HasDefaultState)
		{
			PhotoCamera photoCamera = PhotographController.Instance.GetPhotoCamera();
			if (photoCamera != null)
			{
				photoCamera.ApplyDefaultTemplate(templatePart.DefaultLens);
				PhotographController.Instance.RestoreDepthOfField(templatePart.DefaultDofMap);
				templatePart.TemplateId = template.Id;
				templatePart.TemplateDaPath = "";
				templatePart.ClearDefaultState();
			}
		}
	}

	private void OnCameraReset()
	{
		PhotoTemplatePart templatePart = GetTemplatePart();
		if (templatePart != null)
		{
			templatePart.ClearDefaultState();
			templatePart.TemplateId = 0;
			templatePart.TemplateDaPath = "";
		}
		SelectDefaultTemplate();
	}

	private PhotoTemplatePart? GetTemplatePart()
	{
		int photoModeIdByType = PhotographConfig.Instance.GetPhotoModeIdByType(ViewModel.CurrentMode);
		if (photoModeIdByType <= 0)
		{
			return null;
		}
		return PhotoSnapshotController.Instance.GetSessionSnapshot(photoModeIdByType)?.Template;
	}

	private PhotoTemplatePart? GetOrCreateTemplatePart()
	{
		int photoModeIdByType = PhotographConfig.Instance.GetPhotoModeIdByType(ViewModel.CurrentMode);
		if (photoModeIdByType <= 0)
		{
			return null;
		}
		return PhotoSnapshotController.Instance.GetOrCreateSessionSnapshot(photoModeIdByType).Template;
	}

	private void OnModeChanged(PhotoCameraType mode)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		TemplateScroll?.ClearSelectInfo();
		UniTaskExtensions.Forget(RefreshSetupList());
		UniTaskExtensions.Forget(RefreshTemplateList());
	}
}
