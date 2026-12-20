using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Spring25;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoSaveView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		PhotoTexture,
		PhotoFrameItem,
		CloseButton,
		BlackBgSprite,
		BtnParent,
		ShareBtnLayout,
		SaveButton,
		PnlTips,
		SprCross,
		SprTick,
		TxtConditions,
		MinItemPhoto,
		MaxItemPhoto,
		PhotoItem,
		PhotoPanel,
		LandscapePanel,
		TypeText,
		NameText,
		DateText,
		LandscapeTexture,
		DescriptionText,
		MarkItemPhoto,
		MarkItemLandscape,
		MinItemLandscape,
		MaxItemLandscape,
		TxtCostPhoto,
		TxtCostLandscape,
		FirstPhoto,
		FirstLandscape,
		RetakeButton,
		LineParent,
		LineItem,
		TextureCostPhoto,
		TextureCostLandscape,
		PersonalInfoTogglePhoto,
		PersonalInfoToggleLandscape,
		SubViewRoot,
		ExternalTexture,
		GachaSwitchLayout,
		GachaSwitchItem,
		TransitionTexture
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public PhotoSaveView _003C_003E4__this;

		public List<GachaShareSwitchData> showDataList;

		internal void _003CRefreshTenGachaView_003Eb__0()
		{
			_003C_003E4__this.GachaSwitchLayout?.SelectGridProxy(showDataList.Count - 1);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFinishPs5PhotoNextFrameAsync_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = GameUtils.WaitFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPs5PhotoNextFrameAsync_003Ed__87>(ref val2, ref this);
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
				photoSaveView.RestorePhotographUiAfterCapture();
				if (!photoSaveView.IsDestroyOrDestroying)
				{
					photoSaveView.ClosePhotoSaveView();
				}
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
	private struct _003CInitChallengeRecordShareView_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public ShipTowerRecordShareData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.ChallengeRecordShareView = new ShipTowerSharePanel();
					photoSaveView.ChallengeRecordShareView.OpenParam = data;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_ChallengeRecordShare");
					UniTask val = photoSaveView.ChallengeRecordShareView.CreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChallengeRecordShareView_003Ed__49>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.ChallengeRecordShareView);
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
	private struct _003CInitFragmentMemorySubView_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public FragmentMemoryCollectData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.FragmentMemoryShareViewRef = new FragmentMemoryShareView();
					photoSaveView.FragmentMemoryShareViewRef.OpenParam = data;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_MemoryShare");
					UniTask val = photoSaveView.FragmentMemoryShareViewRef.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFragmentMemorySubView_003Ed__45>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.FragmentMemoryShareViewRef);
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
	private struct _003CInitHandBookPhotoShareView_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public HandBookPhotoData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.HandBookPhotoShareView = new HandBookPhotoShareView();
					photoSaveView.HandBookPhotoShareView.OpenParam = data;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_PhotoFullShare");
					UniTask val = photoSaveView.HandBookPhotoShareView.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitHandBookPhotoShareView_003Ed__50>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.HandBookPhotoShareView);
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
	private struct _003CInitRoleSkinSubView_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public RoleSkinData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.RoleSkinShareView = new RoleSkinShareView();
					photoSaveView.RoleSkinShareView.OpenParam = data;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_ObtainSkinShare");
					UniTask val = photoSaveView.RoleSkinShareView.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleSkinSubView_003Ed__46>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.RoleSkinShareView);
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
	private struct _003CInitSpring25SubView_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public Spring25ShareData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.Spring25View = new Spring25SharePanel();
					photoSaveView.Spring25View.OpenParam = data;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_MemoryShare");
					UniTask val = photoSaveView.Spring25View.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSpring25SubView_003Ed__53>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.Spring25View);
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
	private struct _003CInitTowerVariationShareView_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.TowerVariationShareView = new TowerVariationShareView();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_DailyTowerChallengeShare");
					UniTask val = photoSaveView.TowerVariationShareView.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTowerVariationShareView_003Ed__51>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.TowerVariationShareView);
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
	private struct _003CInitVersionPreheatSubView_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public VersionPreheatShareData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.VersionPreheatView = new VersionPreheatSharePanel();
					photoSaveView.VersionPreheatView.OpenParam = data;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_MemoryShare");
					UniTask val = photoSaveView.VersionPreheatView.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitVersionPreheatSubView_003Ed__52>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.VersionPreheatView);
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
	private struct _003CInitWheelTowerSettlementShareView_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public IWheelTowerSettlementViewData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.WheelTowerSettlementShareView = new WheelTowerSettlementShareView();
					photoSaveView.WheelTowerSettlementShareView.OpenParam = data;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_BattleResultsShare");
					UniTask val = photoSaveView.WheelTowerSettlementShareView.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWheelTowerSettlementShareView_003Ed__47>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.WheelTowerSettlementShareView);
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
	private struct _003CInitWheelTowerTotalScoreView_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.WheelTowerTotalScoreView = new WheelTowerTotalScoreSharePanel();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_BattleTeamRankShare");
					UniTask val = photoSaveView.WheelTowerTotalScoreView.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWheelTowerTotalScoreView_003Ed__48>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.WheelTowerTotalScoreView);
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
	private struct _003COnAfterShowPrepareFullScreenAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = photoSaveView.WaitForNextTick();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAfterShowPrepareFullScreenAsync_003Ed__67>(ref val, ref this);
						return;
					}
					goto IL_007b;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00da:
					val.GetResult();
					photoSaveView.RefreshMarkItem(isProcess: false);
					val2 = photoSaveView.WaitForNextTick();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAfterShowPrepareFullScreenAsync_003Ed__67>(ref val, ref this);
						return;
					}
					goto IL_013f;
					IL_007b:
					val.GetResult();
					val2 = photoSaveView.PrepareScreenShotAsync(isFirst: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAfterShowPrepareFullScreenAsync_003Ed__67>(ref val, ref this);
						return;
					}
					goto IL_00da;
					IL_013f:
					val.GetResult();
					val2 = photoSaveView.PrepareScreenShotAsync(isFirst: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAfterShowPrepareFullScreenAsync_003Ed__67>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				photoSaveView.RefreshFullScreenPhotoPanel(isProcess: false);
				photoSaveView.PlayScreenShotSequence();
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
	private struct _003COnBeforeStartAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		private PhotoSaveViewParam _003Cparam_003E5__2;

		private List<UniTask> _003Cpromises_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0646: Unknown result type (might be due to invalid IL or missing references)
			//IL_064b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0653: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0501: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0443: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_0520: Unknown result type (might be due to invalid IL or missing references)
			//IL_0524: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0608: Unknown result type (might be due to invalid IL or missing references)
			//IL_060d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0611: Unknown result type (might be due to invalid IL or missing references)
			//IL_0616: Unknown result type (might be due to invalid IL or missing references)
			//IL_062b: Unknown result type (might be due to invalid IL or missing references)
			//IL_062d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UTexture2D externalTexture;
				EToggleState val3;
				EChildType name;
				UUIExtendToggle? extendToggle;
				UUIItem? item2;
				UUIItem? item3;
				UUIItem? item4;
				UUIButtonComponent? button;
				UUITexture texture;
				switch (num)
				{
				default:
				{
					UUIItem? item = photoSaveView.GetItem(7);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIVerticalLayout? verticalLayout = photoSaveView.GetVerticalLayout(38);
					if (verticalLayout != null)
					{
						((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
					}
					_003Cparam_003E5__2 = (PhotoSaveViewParam)photoSaveView.OpenParam;
					photoSaveView.ShareActionId = (EShareActionId)_003Cparam_003E5__2.ShareId;
					photoSaveView.ShareReportExtraType = _003Cparam_003E5__2.ReportExtraType.GetValueOrDefault();
					photoSaveView.IsPhoto = _003Cparam_003E5__2.ShareId != 2;
					photoSaveView.PrepareFullScreenShot = _003Cparam_003E5__2.PrepareFullScreenShot;
					photoSaveView.CaptureFullScene = _003Cparam_003E5__2.CaptureFullScene == true;
					_003Cpromises_003E5__3 = new List<UniTask>();
					photoSaveView.MarkItem = new PhotoSaveMarkItem();
					if (!string.IsNullOrEmpty(_003Cparam_003E5__2.LogoConfigName))
					{
						photoSaveView.MarkItem.LogoConfigName = _003Cparam_003E5__2.LogoConfigName;
					}
					if (_003Cparam_003E5__2.LogoLeft == true)
					{
						photoSaveView.GetItem(21).SetUIActive(false);
						if (!string.IsNullOrEmpty(_003Cparam_003E5__2.DateText))
						{
							photoSaveView.MarkItem.DateText = _003Cparam_003E5__2.DateText;
						}
						_003Cpromises_003E5__3.Add(photoSaveView.MarkItem.CreateThenShowByResourceIdAsync("UiItem_PlayerInfoLeft", (UUIItem?)(object)photoSaveView.GetTexture(0)));
					}
					else if (!string.IsNullOrEmpty(_003Cparam_003E5__2.DateText))
					{
						photoSaveView.GetItem(21).SetUIActive(false);
						photoSaveView.MarkItem.DateText = _003Cparam_003E5__2.DateText;
						_003Cpromises_003E5__3.Add(photoSaveView.MarkItem.CreateThenShowByResourceIdAsync((_003Cparam_003E5__2.ShareId == 9) ? "UiItem_SurvivorShareInfo" : "UiItem_PhotoSharePlayerInfoNew", (UUIItem?)(object)photoSaveView.GetTexture(0)));
					}
					else
					{
						_003Cpromises_003E5__3.Add(photoSaveView.MarkItem.CreateThenShowByActorAsync(((UActorComponent)photoSaveView.GetItem(photoSaveView.IsPhoto ? 21 : 22)).GetOwner()));
					}
					if (_003Cparam_003E5__2.GachaData != null)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.RefreshGachaView(_003Cparam_003E5__2.GachaData));
					}
					if (_003Cparam_003E5__2.FragmentMemory != null)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitFragmentMemorySubView(_003Cparam_003E5__2.FragmentMemory));
					}
					if (_003Cparam_003E5__2.RoleSkinData != null)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitRoleSkinSubView(_003Cparam_003E5__2.RoleSkinData));
					}
					if (_003Cparam_003E5__2.VersionPreheat != null)
					{
						val2 = photoSaveView.SetTextureAsync(_003Cparam_003E5__2.VersionPreheat.PhotoPath, photoSaveView.GetTexture(0));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_0318;
					}
					goto IL_033b;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0318;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_049d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0662;
					}
					IL_033b:
					if (_003Cparam_003E5__2.Spring25Data != null)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitSpring25SubView(_003Cparam_003E5__2.Spring25Data));
					}
					if (_003Cparam_003E5__2.ShareId == 11)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitWheelTowerTotalScoreView());
					}
					if (_003Cparam_003E5__2.ShareId == 13 && _003Cparam_003E5__2.ShipTowerRecordShareData != null)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitChallengeRecordShareView(_003Cparam_003E5__2.ShipTowerRecordShareData));
					}
					if (_003Cparam_003E5__2.WheelTowerSettlementViewData != null)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitWheelTowerSettlementShareView(_003Cparam_003E5__2.WheelTowerSettlementViewData));
					}
					if (_003Cparam_003E5__2.ShareId == 15 && _003Cparam_003E5__2.HandBookPhotoData != null)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitHandBookPhotoShareView(_003Cparam_003E5__2.HandBookPhotoData));
					}
					if (_003Cparam_003E5__2.ShareId == 14)
					{
						_003Cpromises_003E5__3.Add(photoSaveView.InitTowerVariationShareView());
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_049d;
					IL_0318:
					val.GetResult();
					_003Cpromises_003E5__3.Add(photoSaveView.InitVersionPreheatSubView(_003Cparam_003E5__2.VersionPreheat));
					goto IL_033b;
					IL_0662:
					val.GetResult();
					break;
					IL_049d:
					val.GetResult();
					externalTexture = _003Cparam_003E5__2.ExternalTexture;
					if (externalTexture != null && ((UnrealObject)externalTexture).IsValid())
					{
						((UUIItem)photoSaveView.GetTexture(37)).SetUIActive(true);
						((UUITextureBase)photoSaveView.GetTexture(37)).SetTexture((UTexture)(object)externalTexture);
					}
					else
					{
						((UUIItem)photoSaveView.GetTexture(37)).SetUIActive(false);
					}
					photoSaveView.IsShowPlayerName = LocalStorage.GetGlobal(ELocalStorageGlobalKey.PhotoAndShareShowPlayerName, defaultValue: true);
					val3 = (EToggleState)(photoSaveView.IsShowPlayerName ? 1 : 0);
					name = (photoSaveView.IsPhoto ? EChildType.PersonalInfoTogglePhoto : EChildType.PersonalInfoToggleLandscape);
					extendToggle = photoSaveView.GetExtendToggle((int)name);
					if (extendToggle != null)
					{
						extendToggle.SetToggleState(val3, false, false, false);
					}
					if (_003Cparam_003E5__2.Spring25Data != null)
					{
						photoSaveView.RefreshPhotoPanelByUiDirectly();
					}
					else if (photoSaveView.IsPhoto)
					{
						photoSaveView.RefreshPhotoPanel();
					}
					else
					{
						photoSaveView.RefreshLandscapePanel(_003Cparam_003E5__2.HandBookPhotoData);
					}
					photoSaveView.RefreshFirstShare();
					photoSaveView.TransitionImagePath = PhotographController.Instance.GetTransitionBackgroundImagePath();
					if (string.IsNullOrEmpty(photoSaveView.TransitionImagePath))
					{
						break;
					}
					BlackScreenFadeController.Instance.PrepareTransitionImage(photoSaveView.TransitionImagePath);
					item2 = photoSaveView.GetItem(14);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					item3 = photoSaveView.GetItem(7);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					item4 = photoSaveView.GetItem(4);
					if (item4 != null)
					{
						item4.SetUIActive(false);
					}
					button = photoSaveView.GetButton(2);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					texture = photoSaveView.GetTexture(40);
					if (texture == null)
					{
						break;
					}
					val2 = photoSaveView.SetTextureAsync(photoSaveView.TransitionImagePath, texture);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0662;
				}
				if (_003Cparam_003E5__2.ScreenShot)
				{
					UKuroRenderingRuntimeBPPluginBPLibrary.GetSceneColorShotNow();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003Cpromises_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
			_003Cpromises_003E5__3 = null;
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
	private struct _003CPrepareScreenShotAsync_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public bool isFirst;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num != 0)
				{
					CustomPromise<object> promise = new CustomPromise<object>();
					photoSaveView.PrepareScreenShot(isFirst, () =>
					{
						promise.SetResult((object)null);
					});
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CPrepareScreenShotAsync_003Ed__99>(ref val, ref this);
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
	private struct _003CRefreshGachaView_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<GachaResult> gachaInfos;

		public PhotoSaveView _003C_003E4__this;

		private bool _003CisSingle_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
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
						goto IL_013f;
					}
					_003CisSingle_003E5__2 = gachaInfos.Count == 1;
					val2 = photoSaveView.RefreshOneGachaView(_003CisSingle_003E5__2 ? gachaInfos[0] : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaView_003Ed__41>(ref val, ref this);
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
				((ULGUIBehaviour)photoSaveView.GetVerticalLayout(38)).RootUIComp.Get().SetUIActive(!_003CisSingle_003E5__2);
				photoSaveView.SetGachaExtraType(_003CisSingle_003E5__2, gachaInfos[0]);
				if (!_003CisSingle_003E5__2)
				{
					val2 = photoSaveView.RefreshTenGachaView(gachaInfos);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaView_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_013f;
				}
				goto end_IL_000e;
				IL_013f:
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
	private struct _003CRefreshOneGachaView_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public GachaResult gachaInfo;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoSaveView.GachaView = new GachaShareOnePanel();
					photoSaveView.GachaView.OpenParam = gachaInfo;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_ShareInfo");
					UniTask val = photoSaveView.GachaView.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshOneGachaView_003Ed__42>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.GachaView);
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
	private struct _003CRefreshTenGachaView_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoSaveView _003C_003E4__this;

		public IReadOnlyList<GachaResult> gachaInfos;

		private _003C_003Ec__DisplayClass43_0 _003C_003E8__1;

		private IReadOnlyList<GachaResult> _003CsortGachaInfos_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoSaveView photoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass43_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003CsortGachaInfos_003E5__2 = photoSaveView.GetSortTenGachaInfos(gachaInfos);
					photoSaveView.SetGachaExtraType(isSingle: false, _003CsortGachaInfos_003E5__2[0]);
					photoSaveView.GachaViewTen = new GachaShareTenPanel();
					GachaResult[] array = new GachaResult[_003CsortGachaInfos_003E5__2.Count];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = _003CsortGachaInfos_003E5__2[i];
					}
					photoSaveView.GachaViewTen.OpenParam = array;
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_SettlementShare");
					UniTask val = photoSaveView.GachaViewTen.OnlyCreateByPathAsync(resourcePath, photoSaveView.GetItem(36));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTenGachaView_003Ed__43>(ref val2, ref this);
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
				photoSaveView.AddChild(photoSaveView.GachaViewTen);
				photoSaveView.GachaSwitchLayout = new GenericLayout<GachaShareSwitchItem, GachaShareSwitchData>((UUILayoutBase)(object)photoSaveView.GetVerticalLayout(38), photoSaveView.InitGachaShareSwitchItem);
				_003C_003E8__1.showDataList = new List<GachaShareSwitchData>();
				HashSet<int> hashSet = new HashSet<int>();
				IEnumerator<GachaResult> enumerator = gachaInfos.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						GachaResult current = enumerator.Current;
						int itemId = current.Proto_GachaReward.ItemId;
						int qualityId = InventoryConfig.Instance.GetItemConfigData(itemId).QualityId;
						if (hashSet.Contains(itemId) || qualityId < 5)
						{
							continue;
						}
						Nullable config = ConfigGaChaShareById.GetConfig(itemId, true);
						if (config.HasValue)
						{
							GaChaShare value = config.Value;
							if (value.ShareTypesLength != 0)
							{
								value = config.Value;
								if (Array.IndexOf(value.GetShareTypesArray(), 5) < 0)
								{
									goto IL_0214;
								}
							}
							_003C_003E8__1.showDataList.Add(new GachaShareSwitchData
							{
								GachaInfo = current,
								TenGachaInfo = null
							});
						}
						goto IL_0214;
						IL_0214:
						hashSet.Add(itemId);
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				_003C_003E8__1.showDataList.Add(new GachaShareSwitchData
				{
					GachaInfo = null,
					TenGachaInfo = _003CsortGachaInfos_003E5__2
				});
				photoSaveView.GachaSwitchLayout.RefreshByData(_003C_003E8__1.showDataList, () =>
				{
					_003C_003E8__1._003C_003E4__this.GachaSwitchLayout?.SelectGridProxy(_003C_003E8__1.showDataList.Count - 1);
				});
				((ULGUIBehaviour)photoSaveView.GetVerticalLayout(38)).RootUIComp.Get().SetUIActive(_003C_003E8__1.showDataList.Count > 1);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CsortGachaInfos_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CsortGachaInfos_003E5__2 = null;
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
	private struct _003CWaitForNextTick_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = GameUtils.WaitFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForNextTick_003Ed__98>(ref val2, ref this);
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

	private GenericLayout<PhotoShareBtnItem, EChannelShare>? ShareBtnLayout;

	private GenericLayout<GachaShareSwitchItem, GachaShareSwitchData>? GachaSwitchLayout;

	private bool IsPhoto = true;

	private bool PrepareFullScreenShot;

	private bool CaptureFullScene;

	private string RelativeShotPath = "";

	private PhotoSaveMarkItem? MarkItem;

	private GachaShareOnePanel? GachaView;

	private GachaShareTenPanel? GachaViewTen;

	private FragmentMemoryShareView? FragmentMemoryShareViewRef;

	private RoleSkinShareView? RoleSkinShareView;

	private VersionPreheatSharePanel? VersionPreheatView;

	private Spring25SharePanel? Spring25View;

	private HandBookPhotoShareView? HandBookPhotoShareView;

	private TowerVariationShareView? TowerVariationShareView;

	private WheelTowerTotalScoreSharePanel WheelTowerTotalScoreView;

	private WheelTowerSettlementShareView WheelTowerSettlementShareView;

	private ShipTowerSharePanel ChallengeRecordShareView;

	private EShareActionId ShareActionId = EShareActionId.Photo;

	private EShareReportExtraType ShareReportExtraType;

	private int CurrentTakeWidth;

	private int CurrentTakeHeight;

	private TArray<FColor>? CurrentTakeColors;

	private int CurrentWatermarkTakeWidth;

	private int CurrentWatermarkTakeHeight;

	private TArray<FColor>? CurrentWatermarkTakeColors;

	private Nullable PanelItemOriginalScale;

	private bool IsShowPlayerName;

	private Action? RestoreCaptureUi;

	private const string SHUTTER_CLOSED_EVENT = "Sequence_ShutterClosed";

	private const string TRANSITION_SHOT_SEQUENCE = "ScreenAnnaShot";

	private string? TransitionImagePath;

	private bool IsTransitionImageOpened;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUISprite)),
			(9, typeof(UUISprite)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIText)),
			(18, typeof(UUIText)),
			(19, typeof(UUITexture)),
			(20, typeof(UUIText)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIText)),
			(26, typeof(UUIText)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIButtonComponent)),
			(30, typeof(UUIItem)),
			(31, typeof(UUIItem)),
			(32, typeof(UUITexture)),
			(33, typeof(UUITexture)),
			(34, typeof(UUIExtendToggle)),
			(35, typeof(UUIExtendToggle)),
			(36, typeof(UUIItem)),
			(37, typeof(UUITexture)),
			(38, typeof(UUIVerticalLayout)),
			(40, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnClickedConfirmButton)),
			(2, new Action(OnClickedCloseButton)),
			(29, new Action(OnClickRetake)),
			(34, new Action<EToggleState>(OnClickPersonalInfoShow)),
			(35, new Action<EToggleState>(OnClickPersonalInfoShow))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__36))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PhotoShareBtnItem InitShareBtn()
	{
		PhotoShareBtnItem photoShareBtnItem = new PhotoShareBtnItem();
		photoShareBtnItem.SetClickCallBack(OnClickShareBtn);
		return photoShareBtnItem;
	}

	private GachaShareSwitchItem InitGachaShareSwitchItem()
	{
		GachaShareSwitchItem gachaShareSwitchItem = new GachaShareSwitchItem();
		gachaShareSwitchItem.SetToggleClickCallback(OnClickGachaSwitchItem);
		return gachaShareSwitchItem;
	}

	private void OnClickGachaSwitchItem(GachaShareSwitchData switchData, int gridIndex)
	{
		GenericLayout<GachaShareSwitchItem, GachaShareSwitchData>? gachaSwitchLayout = GachaSwitchLayout;
		if (gachaSwitchLayout == null || gachaSwitchLayout.GetSelectedGridIndex() != gridIndex)
		{
			GachaViewTen?.SetUiActive(switchData.TenGachaInfo != null);
			GachaView?.SetUiActive(switchData.GachaInfo != null);
			if (switchData.GachaInfo != null)
			{
				GachaView?.Refresh(switchData.GachaInfo);
			}
			GachaSwitchLayout?.SelectGridProxy(gridIndex);
			bool flag = switchData.GachaInfo != null;
			GachaResult gachaInfo = (flag ? switchData.GachaInfo : switchData.TenGachaInfo[0]);
			SetGachaExtraType(flag, gachaInfo);
		}
	}

	private void SetGachaExtraType(bool isSingle, GachaResult gachaInfo)
	{
		InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(gachaInfo.Proto_GachaReward.ItemId);
		EShareReportExtraType shareReportExtraType = EShareReportExtraType.None;
		switch (itemIdType)
		{
		case InventoryDefine.EItemDataType.RoleItem:
			shareReportExtraType = ((!isSingle) ? EShareReportExtraType.CharacterGachaTen : EShareReportExtraType.CharacterGachaOne);
			break;
		case InventoryDefine.EItemDataType.WeaponItem:
			shareReportExtraType = (isSingle ? EShareReportExtraType.WeaponGachaOne : EShareReportExtraType.WeaponGachaTen);
			break;
		}
		ShareReportExtraType = shareReportExtraType;
	}

	[AsyncStateMachine(typeof(_003CRefreshGachaView_003Ed__41))]
	private UniTask RefreshGachaView(IReadOnlyList<GachaResult> gachaInfos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshGachaView_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gachaInfos = gachaInfos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshGachaView_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshOneGachaView_003Ed__42))]
	private UniTask RefreshOneGachaView(GachaResult? gachaInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshOneGachaView_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gachaInfo = gachaInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshOneGachaView_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshTenGachaView_003Ed__43))]
	private UniTask RefreshTenGachaView(IReadOnlyList<GachaResult> gachaInfos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTenGachaView_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gachaInfos = gachaInfos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTenGachaView_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private IReadOnlyList<GachaResult> GetSortTenGachaInfos(IReadOnlyList<GachaResult> gachaInfos)
	{
		List<GachaResult> list = new List<GachaResult>(gachaInfos);
		list.Sort((GachaResult a, GachaResult b) =>
		{
			if (a.Proto_GachaReward == null || b.Proto_GachaReward == null)
			{
				return 0;
			}
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.Proto_GachaReward.ItemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.Proto_GachaReward.ItemId);
			int num = itemConfigData?.QualityId ?? 0;
			int num2 = itemConfigData2?.QualityId ?? 0;
			if (num == num2)
			{
				int num3 = RevertType(GachaConfig.Instance.GetItemIdType(a.Proto_GachaReward.ItemId));
				return RevertType(GachaConfig.Instance.GetItemIdType(b.Proto_GachaReward.ItemId)) - num3;
			}
			return num2 - num;
		});
		return list;
		static int RevertType(InventoryDefine.EItemDataType type)
		{
			return type switch
			{
				InventoryDefine.EItemDataType.RoleItem => 2, 
				InventoryDefine.EItemDataType.WeaponItem => 1, 
				_ => 0, 
			};
		}
	}

	[AsyncStateMachine(typeof(_003CInitFragmentMemorySubView_003Ed__45))]
	private UniTask InitFragmentMemorySubView(FragmentMemoryCollectData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFragmentMemorySubView_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFragmentMemorySubView_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleSkinSubView_003Ed__46))]
	private UniTask InitRoleSkinSubView(RoleSkinData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleSkinSubView_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleSkinSubView_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitWheelTowerSettlementShareView_003Ed__47))]
	private UniTask InitWheelTowerSettlementShareView(IWheelTowerSettlementViewData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWheelTowerSettlementShareView_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWheelTowerSettlementShareView_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitWheelTowerTotalScoreView_003Ed__48))]
	private UniTask InitWheelTowerTotalScoreView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWheelTowerTotalScoreView_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWheelTowerTotalScoreView_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitChallengeRecordShareView_003Ed__49))]
	private UniTask InitChallengeRecordShareView(ShipTowerRecordShareData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChallengeRecordShareView_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChallengeRecordShareView_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitHandBookPhotoShareView_003Ed__50))]
	private UniTask InitHandBookPhotoShareView(HandBookPhotoData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitHandBookPhotoShareView_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitHandBookPhotoShareView_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTowerVariationShareView_003Ed__51))]
	private UniTask InitTowerVariationShareView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTowerVariationShareView_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTowerVariationShareView_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitVersionPreheatSubView_003Ed__52))]
	private UniTask InitVersionPreheatSubView(VersionPreheatShareData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitVersionPreheatSubView_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitVersionPreheatSubView_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSpring25SubView_003Ed__53))]
	private UniTask InitSpring25SubView(Spring25ShareData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSpring25SubView_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSpring25SubView_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshPhotoPanel()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		GetItem(14).SetUIActive(true);
		GetItem(15).SetUIActive(false);
		UUIItem item = GetItem(13);
		UUIItem item2 = GetItem(7);
		UUIText text = GetText(10);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
		if (ShareActionId == EShareActionId.Photo || ShareActionId == EShareActionId.Birthday)
		{
			item.SetWidth(viewportSize.X / (viewportScale * 1.5f));
			item.SetHeight(viewportSize.Y / (viewportScale * 1.5f));
		}
		else
		{
			item.SetWidth(1750f);
			item.SetHeight(986f);
		}
		if (PhotographController.Instance.CheckIfInNormalCamera())
		{
			((UUIItem)text).SetUIActive(false);
			item2.SetUIActive(false);
			RefreshShareBtn();
		}
		else if (PhotographController.Instance.CheckIfInEntityCamera())
		{
			((UUIItem)text).SetUIActive(true);
			item2.SetUIActive(true);
			RefreshBtnEmpty();
		}
		else if (PhotographController.Instance.CheckIfInTogetherCamera())
		{
			((UUIItem)text).SetUIActive(false);
			item2.SetUIActive(false);
			RefreshShareBtn();
		}
		RefreshSaveBtn();
	}

	private void RefreshLandscapePanel(HandBookPhotoData data)
	{
		GetItem(14).SetUIActive(false);
		GetItem(15).SetUIActive(true);
		GetItem(7).SetUIActive(false);
		RefreshShareBtn();
		RefreshSaveBtn();
		int index = data.Index;
		((UUIItem)GetText(18)).SetUIActive(data.DateText != null);
		if (data.DateText != null)
		{
			LguiUtil.Instance.SetLocalText(GetText(18), "DateOfAcquisition", new _003C_003Ez__ReadOnlySingleElementList<object>(data.DateText[index]));
		}
		((UUIItem)GetText(17)).SetUIActive(data.NameText != null);
		if (data.NameText != null)
		{
			GetText(17).SetText(data.NameText[index], true);
		}
		((UUIItem)GetText(16)).SetUIActive(data.TypeText != null);
		if (data.TypeText != null)
		{
			GetText(16).SetText(data.TypeText[index], true);
		}
		((UUIItem)GetText(20)).SetUIActive(data.DescrtptionText != null);
		if (data.DescrtptionText != null)
		{
			GetText(20).SetText(data.DescrtptionText[index], true);
		}
		((UUIItem)GetTexture(19)).SetUIActive(data.TextureList != null);
		if (data.TextureList != null)
		{
			SetTextureByPath(data.TextureList[index], GetTexture(19));
		}
	}

	private void RefreshFullScreenPhotoPanel(bool isProcess)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(14);
		item.SetUIActive(string.IsNullOrEmpty(TransitionImagePath));
		GetItem(15).SetUIActive(false);
		UUIItem item2 = GetItem(13);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
		if (isProcess)
		{
			item2.SetWidth(viewportSize.X / viewportScale);
			item2.SetHeight(viewportSize.Y / viewportScale);
			PanelItemOriginalScale = ((USceneComponent)item).K2_GetComponentScale();
			FVector uIItemScale = new FVector(1f, 1f, 1f);
			item.SetUIItemScale(uIItemScale);
			EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
		}
		else
		{
			item2.SetWidth(viewportSize.X / (viewportScale * 1.5f));
			item2.SetHeight(viewportSize.Y / (viewportScale * 1.5f));
			item.SetUIItemScale(PanelItemOriginalScale.Value);
			EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
		}
	}

	private void RefreshMarkItem(bool isProcess)
	{
		if (isProcess)
		{
			MarkItem?.SetUiActive(!IsShowPlayerName);
		}
		else
		{
			MarkItem?.SetUiActive(IsShowPlayerName);
		}
	}

	private void RefreshPhotoPanelByUiDirectly()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		GetItem(14).SetUIActive(true);
		GetItem(15).SetUIActive(false);
		UUIItem item = GetItem(13);
		UUIItem? item2 = GetItem(7);
		UUIText? text = GetText(10);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
		if (ShareActionId == EShareActionId.Photo)
		{
			item.SetWidth(viewportSize.X / (viewportScale * 1.5f));
			item.SetHeight(viewportSize.Y / (viewportScale * 1.5f));
		}
		else
		{
			item.SetWidth(1750f);
			item.SetHeight(986f);
		}
		((UUIItem)text).SetUIActive(false);
		item2.SetUIActive(false);
		RefreshShareBtn();
		RefreshSaveBtn();
	}

	private bool GetIfShareBtnCanShow()
	{
		if (BaseConfigController.Instance.GetIosAuditFirstDownloadTip())
		{
			return false;
		}
		return true;
	}

	private void RefreshSaveBtn()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		bool flag = PhotographController.Instance.CheckHasSpecifiedFeatureForSave();
		bool flag2 = Info.Instance.IsXSXPlatform();
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag2 && !flag);
		}
	}

	private void RefreshShareBtn()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GetItem(31).SetUIActive(true);
		((ULGUIBehaviour)GetButton(29)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetHorizontalLayout(5)).RootUIComp.Get().SetUIActive(GetIfShareBtnCanShow());
		List<EChannelShare> openedShareIds = ChannelController.Instance.GetOpenedShareIds();
		ShareBtnLayout = new GenericLayout<PhotoShareBtnItem, EChannelShare>((UUILayoutBase)(object)GetHorizontalLayout(5), InitShareBtn);
		ShareBtnLayout.RefreshByData(openedShareIds);
		GetItem(30).SetUIActive(openedShareIds.Count > 0);
	}

	private void RefreshRetakeBtn()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		GetItem(31).SetUIActive(false);
		GetItem(30).SetUIActive(true);
		((ULGUIBehaviour)GetButton(29)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetHorizontalLayout(5)).RootUIComp.Get().SetUIActive(false);
	}

	private void RefreshBtnEmpty()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GetItem(30).SetUIActive(false);
		((ULGUIBehaviour)GetButton(29)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetHorizontalLayout(5)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnEntityCameraFinished, (Delegate)new Action<bool>(EntityCameraFinished));
		EventSystem.Instance.Add(EEventName.OnFirstShare, (Action)RefreshFirstShare);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnEntityCameraFinished, (Delegate)new Action<bool>(EntityCameraFinished));
		EventSystem.Instance.Remove(EEventName.OnFirstShare, (Action)RefreshFirstShare);
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
	}

	protected override void OnAfterShow()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (CaptureFullScene)
		{
			PlayScreenShotSequence();
		}
		else if (PrepareFullScreenShot)
		{
			RefreshFullScreenPhotoPanel(isProcess: true);
			RefreshMarkItem(isProcess: true);
			UniTaskExtensions.Forget(OnAfterShowPrepareFullScreenAsync());
		}
		else
		{
			PlayScreenShotSequence();
		}
	}

	[AsyncStateMachine(typeof(_003COnAfterShowPrepareFullScreenAsync_003Ed__67))]
	private UniTask OnAfterShowPrepareFullScreenAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnAfterShowPrepareFullScreenAsync_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAfterShowPrepareFullScreenAsync_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RestorePhotographUiAfterCapture();
		if (!string.IsNullOrEmpty(TransitionImagePath))
		{
			AUIBaseActor? rootActor = RootActor;
			if (rootActor != null)
			{
				((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
			}
			UiViewSequence?.RemoveSequenceFinishEvent("ScreenAnnaShot", OnScreenShotSequenceEnd);
			if (!IsTransitionImageOpened)
			{
				BlackScreenFadeController.Instance.CancelPreparedTransitionImage();
			}
			TransitionImagePath = null;
		}
		UKuroRenderingRuntimeBPPluginBPLibrary.ReleaseGetSceneColorShotBefore();
		ShareBtnLayout?.ClearChildren();
		ShareBtnLayout = null;
		Reset();
	}

	private float[] GetCaptureRange()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(IsPhoto ? 11 : 23);
		UUIItem? item2 = GetItem(IsPhoto ? 12 : 24);
		FVector2D positionInViewPort = item.GetPositionInViewPort(true);
		FVector2D positionInViewPort2 = item2.GetPositionInViewPort(true);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float num = ((positionInViewPort.X < 0f) ? 0f : positionInViewPort.X);
		float num2 = ((positionInViewPort.Y < 0f) ? 0f : positionInViewPort.Y);
		float num3 = ((positionInViewPort2.X < viewportSize.X) ? positionInViewPort2.X : viewportSize.X);
		float num4 = ((positionInViewPort2.Y < viewportSize.Y) ? positionInViewPort2.Y : viewportSize.Y);
		return new float[4] { num, num2, num3, num4 };
	}

	private void PlayScreenShotSequence()
	{
		if (!string.IsNullOrEmpty(TransitionImagePath))
		{
			if (UiViewSequence == null)
			{
				OpenTransitionImage();
				return;
			}
			UpdateTransitionTextureUV();
			AUIBaseActor? rootActor = RootActor;
			if (rootActor != null)
			{
				rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnScreenShotSequenceEvent);
			}
			UiViewSequence.RemoveSequenceFinishEvent("ScreenAnnaShot", OnScreenShotSequenceEnd);
			UiViewSequence.AddSequenceFinishEvent("ScreenAnnaShot", OnScreenShotSequenceEnd);
			UiViewSequence.PlaySequence("ScreenAnnaShot");
		}
		else
		{
			UiViewSequence?.PlaySequence("ScreenShot");
		}
	}

	private void UpdateTransitionTextureUV()
	{
		UUITexture texture = GetTexture(40);
		if (texture != null)
		{
			float width = RootItem.GetWidth();
			float height = RootItem.GetHeight();
			float num = Math.Max(width / ((UUIItem)texture).GetWidth(), height / ((UUIItem)texture).GetHeight());
			LguiUtil.Instance.SetTextureFillViewUV(texture, ((UUIItem)texture).GetWidth() * num, ((UUIItem)texture).GetHeight() * num, width, height);
		}
	}

	private void OnScreenShotSequenceEvent(string sequenceName, string eventName)
	{
		if (!(eventName != "Sequence_ShutterClosed"))
		{
			OpenTransitionImage();
		}
	}

	private void OnScreenShotSequenceEnd(string sequenceName)
	{
		OpenTransitionImage();
	}

	private void OpenTransitionImage()
	{
		if (!IsTransitionImageOpened)
		{
			IsTransitionImageOpened = true;
			AUIBaseActor? rootActor = RootActor;
			if (rootActor != null)
			{
				((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
			}
			UiViewSequence?.RemoveSequenceFinishEvent("ScreenAnnaShot", OnScreenShotSequenceEnd);
			PhotographController.Instance.OpenTransitionImage(ClosePhotoSaveView);
		}
	}

	private void OnClickShareBtn(EChannelShare channel, int shareConfigId)
	{
		Log.Instance.Info((ELogModule)230, (ELogAuthor)59, "点击分享截图按钮", default(ReadOnlySpan<(string, object)>));
		TakeScreenshot(isSaveFile: false, (int width, int height, TArray<FColor>? colors) =>
		{
			TArray<byte> val = new TArray<byte>();
			UKuroGameScreenshotBPLibrary.CompressConvertColorsToBitmap(width, height, ref colors, ref val);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("width", width);
			buffer[1] = ("height", height);
			buffer[2] = ("ColorSize", colors?.Num());
			buffer[3] = ("bitMapSize", val?.Num());
			instance.Info((ELogModule)230, (ELogAuthor)59, "截图完成，压缩截图结果进行分享", (ReadOnlySpan<(string, object)>)buffer);
			ChannelController.Instance.ShareChannel(channel, val, ShareActionId, shareConfigId, ShareReportExtraType);
		});
	}

	private void OnClickedConfirmButton()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		Log.Instance.Info((ELogModule)230, (ELogAuthor)59, "点击保存截图按钮", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CheckPhotoPermission())
		{
			TakeScreenshot(isSaveFile: true, OnTakePhoto, OnIOSPhotoLibraryAuthorizationCompleted, OnPhotoCompressed);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhotoPermissionRequest);
		Action value = () =>
		{
			if (IsDestroyOrDestroying || IsHideOrHiding)
			{
				Log.Instance.Error((ELogModule)230, (ELogAuthor)59, "相册权限确认回调时PhotoSaveView已失效，取消请求权限", default(ReadOnlySpan<(string, object)>));
			}
			else if (PhotographController.Instance.CouldRequestPhotoPermission())
			{
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.RequestPhotoPermissionMinTime, TimeUtil.Instance.GetServerTime() + (double)ConfigCommonParamById.GetIntConfig("PermissionRequestsTimeId").Value);
				KuroSdkController.Instance.RequestPhotoPermission(OnRequestPermissionCallback);
			}
			else
			{
				OnPhotoPermissionDenied();
			}
		};
		confirmBoxDataNew.FunctionMap[1] = OnPhotoPermissionDenied;
		confirmBoxDataNew.FunctionMap[2] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnRequestPermissionCallback(bool isAllowed)
	{
		if (isAllowed)
		{
			TakeScreenshot(isSaveFile: true, OnTakePhoto, OnIOSPhotoLibraryAuthorizationCompleted);
		}
		else
		{
			OnPhotoPermissionDenied();
		}
	}

	private void OnPhotoPermissionDenied()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		ESourcePlatformType platformType = Info.Instance.PlatformType;
		if ((int)platformType != 1)
		{
			if ((int)platformType != 2)
			{
				if ((int)platformType == 10)
				{
					GenericPromptController.Instance.ShowPromptByCode("Privilege_album_Android");
				}
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("Privilege_album_Android");
			}
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("Privilege_album_IOS");
		}
	}

	private string GetPhotoName()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		return TimeUtil.Instance.DateFormatString2(serverTime) + ".png";
	}

	private void PrepareScreenShot(bool isFirst, Action onPrepareFinish)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		float[] captureRange = GetCaptureRange();
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		UGameScreenshotTask val = ScreenShotManager.PrepareTakeScreenshot("", (int)captureRange[0], (int)captureRange[1], (int)captureRange[2], (int)captureRange[3], saveFile: false, viewportSize.X, viewportSize.Y);
		if (val == null)
		{
			return;
		}
		((FMulticastScriptDelegate)val.OnTakeScreenshotCapturedDelegate).Clear();
		val.OnTakeScreenshotCapturedDelegate.Add((FOnTakeScreenshotCaptured_ScriptDelegate)delegate(int width, int height, in TArray<FColor> colors)
		{
			if ((IsShowPlayerName & isFirst) || (!IsShowPlayerName && !isFirst))
			{
				CurrentTakeColors = colors;
				CurrentTakeWidth = width;
				CurrentTakeHeight = height;
			}
			else
			{
				CurrentWatermarkTakeColors = colors;
				CurrentWatermarkTakeWidth = width;
				CurrentWatermarkTakeHeight = height;
			}
			onPrepareFinish();
		});
		val.TakeScreenshot();
	}

	private void TakeScreenshot(bool isSaveFile, Action<int, int, TArray<FColor>?> onTakeScreenShotCallback, Action<bool>? onIOSPhotoLibraryAuthorizationCompleted = null, FOnTakeScreenshotCompressed_ScriptDelegate? onPhotoCompressed = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		bool pngOnly = isSaveFile && (int)Info.Instance.PlatformType == 8;
		if (pngOnly)
		{
			onPhotoCompressed = OnPhotoCompressed;
		}
		string photoName = GetPhotoName();
		RelativeShotPath = GetRelativeShotPath(photoName);
		string storagePath = UBlueprintPathsLibrary.ProjectUserDir() + RelativeShotPath;
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		int multiplierScale = GetSafeMultiplierScale(viewportSize);
		if (CaptureFullScene & isSaveFile)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
			ULGUIBPLibrary.ResetGlobalBlurUIItem(UObjectGlobals.GetWorld((UObject)(object)GlobalData.GameInstance));
			EventSystem.Instance.Emit(EEventName.OnPhotographViewCaptureMode, p1: true, IsShowPlayerName);
			EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
			RestoreCaptureUi = () =>
			{
				EventSystem.Instance.Emit(EEventName.OnPhotographViewCaptureMode, p1: false, p2: false);
				EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
			};
			TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				if (IsDestroyOrDestroying)
				{
					RestorePhotographUiAfterCapture();
				}
				else if (!RunScreenShot(storagePath, 0, 0, (int)viewportSize.X, (int)viewportSize.Y, isSaveFile, viewportSize, multiplierScale, isHighRes: true, pngOnly ? null : ((Action<int, int, TArray<FColor>>)((int w, int h, TArray<FColor>? c) =>
				{
					RestorePhotographUiAfterCapture();
					onTakeScreenShotCallback(w, h, c);
				})), onIOSPhotoLibraryAuthorizationCompleted, onPhotoCompressed))
				{
					Log.Instance.Error((ELogModule)230, (ELogAuthor)72, "延迟场景截图：截图任务启动失败", default(ReadOnlySpan<(string, object)>));
					RestorePhotographUiAfterCapture();
					UUIItem? rootItem2 = GetRootItem();
					if (rootItem2 != null)
					{
						rootItem2.SetUIActive(true);
					}
					UiBlurLogic.Instance.SetNormalUiRenderAfterBlur(this);
				}
			}), (Stat)null, (string)null);
		}
		else
		{
			float[] captureRange = GetCaptureRange();
			RunScreenShot(storagePath, (int)captureRange[0], (int)captureRange[1], (int)captureRange[2], (int)captureRange[3], isSaveFile, viewportSize, multiplierScale, isHighRes: false, pngOnly ? null : onTakeScreenShotCallback, onIOSPhotoLibraryAuthorizationCompleted, onPhotoCompressed);
		}
	}

	private void RestorePhotographUiAfterCapture()
	{
		Action? restoreCaptureUi = RestoreCaptureUi;
		RestoreCaptureUi = null;
		restoreCaptureUi?.Invoke();
	}

	private bool RunScreenShot(string storagePath, int minX, int minY, int maxX, int maxY, bool isSaveFile, FVector2D viewportSize, int multiplierScale, bool isHighRes, Action<int, int, TArray<FColor>?>? onCaptured, Action<bool>? onIOSPhotoLibraryAuthorizationCompleted = null, FOnTakeScreenshotCompressed_ScriptDelegate? onPhotoCompressed = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		UGameScreenshotTask val = ScreenShotManager.PrepareTakeScreenshot(storagePath, minX, minY, maxX, maxY, isSaveFile, viewportSize.X, viewportSize.Y, multiplierScale);
		if (val == null)
		{
			return false;
		}
		if (onCaptured != null)
		{
			val.OnTakeScreenshotCapturedDelegate.Add((FOnTakeScreenshotCaptured_ScriptDelegate)delegate(int w, int h, in TArray<FColor> c)
			{
				onCaptured(w, h, c);
			});
		}
		if (onIOSPhotoLibraryAuthorizationCompleted != null)
		{
			val.OnIOSPhotoLibraryAuthorizationCompletedDelegate.Add(onIOSPhotoLibraryAuthorizationCompleted);
		}
		if (onPhotoCompressed != null)
		{
			val.OnTakeScreenshotCompressedDelegate.Add(onPhotoCompressed);
		}
		bool flag = (isHighRes ? val.TakeScreenshotHighRes(multiplierScale) : val.TakeScreenshot());
		if (!flag)
		{
			ScreenShotManager.ResetScreenShot();
		}
		return flag;
	}

	private int GetSafeMultiplierScale(FVector2D viewportSize)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = LocalStorage.GetGlobal<Dictionary<int, int>>(ELocalStorageGlobalKey.PhotographSetupOption) ?? new Dictionary<int, int>();
		int? num = (dictionary.ContainsKey(8) ? new int?(dictionary[8]) : ((int?)null));
		Nullable val = (num.HasValue ? ConfigPhotoDropDownById.GetConfig(num.Value, true) : ((Nullable)null));
		int num2;
		if (!val.HasValue)
		{
			num2 = 1;
		}
		else
		{
			PhotoDropDown value = val.Value;
			num2 = int.Parse(value.Param()[0]);
		}
		int num3 = num2;
		int? intConfig = ConfigCommonParamById.GetIntConfig("PhotoMaxAllowedResolution");
		if (intConfig > 0 && Math.Max(viewportSize.X, viewportSize.Y) * (float)num3 > (float?)intConfig)
		{
			num3 = 1;
		}
		return num3;
	}

	private void OnTakePhoto(int width, int height, TArray<FColor>? colors)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Invalid comparison between Unknown and I4
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		if (CurrentTakeColors == null || width > CurrentTakeWidth)
		{
			CurrentTakeWidth = width;
			CurrentTakeHeight = height;
			CurrentTakeColors = colors;
		}
		else if (IsShowPlayerName)
		{
			CurrentTakeColors = CurrentWatermarkTakeColors;
			CurrentTakeWidth = CurrentWatermarkTakeWidth;
			CurrentTakeHeight = CurrentWatermarkTakeHeight;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("width", width);
		buffer[1] = ("height", height);
		buffer[2] = ("ColorSize", colors?.Num());
		instance.Info((ELogModule)230, (ELogAuthor)59, "截图完成，截图结果进行保存", (ReadOnlySpan<(string, object)>)buffer);
		ESourcePlatformType platformType = Info.Instance.PlatformType;
		if ((int)platformType <= 2)
		{
			if ((int)platformType != 1)
			{
				if ((int)platformType != 2)
				{
					goto IL_02fa;
				}
				TArray<byte> val = new TArray<byte>();
				UKuroGameScreenshotBPLibrary.ConvertColorsToBitmap(CurrentTakeWidth, CurrentTakeHeight, ref CurrentTakeColors, ref val);
				Log instance2 = Log.Instance;
				(string, object) reference = ("bitmapSize", val?.Num());
				instance2.Info((ELogModule)230, (ELogAuthor)59, "截图保存至Android相册", new ReadOnlySpan<(string, object)>(in reference));
				UKuroGameScreenshotBPLibrary.SaveColorArrayToAndroidAlbum(CurrentTakeWidth, CurrentTakeHeight, val);
				GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
			}
			else
			{
				if (!UKuroGameScreenshotBPLibrary.IsPhotoLibraryAuthorized())
				{
					Log.Instance.Info((ELogModule)230, (ELogAuthor)59, "没有获得IOS相册权限，请求权限，请求完成后再次尝试截图", default(ReadOnlySpan<(string, object)>));
					ScreenShotManager.RequestIOSPhotoLibraryAuthorization();
					return;
				}
				Log instance3 = Log.Instance;
				(string, object) reference2 = ("colors", CurrentTakeColors?.Num());
				instance3.Info((ELogModule)230, (ELogAuthor)59, "截图保存IOS相册", new ReadOnlySpan<(string, object)>(in reference2));
				UKuroGameScreenshotBPLibrary.SaveColorArrayToIosAlbum(CurrentTakeWidth, CurrentTakeHeight, CurrentTakeColors);
				GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
			}
		}
		else if ((int)platformType != 8)
		{
			if ((int)platformType != 10)
			{
				goto IL_02fa;
			}
			TArray<byte> val2 = new TArray<byte>();
			UKuroGameScreenshotBPLibrary.CompressConvertColorsToBitmap(CurrentTakeWidth, CurrentTakeHeight, ref CurrentTakeColors, ref val2);
			Log instance4 = Log.Instance;
			(string, object) reference3 = ("bitmapSize", val2?.Num());
			instance4.Info((ELogModule)230, (ELogAuthor)59, "截图保存至鸿蒙相册", new ReadOnlySpan<(string, object)>(in reference3));
			UKuroGameScreenshotBPLibrary.SaveColorArrayToOpenHarmonyAlbum(CurrentTakeWidth, CurrentTakeHeight, val2);
			GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
		}
		goto IL_03c2;
		IL_03c2:
		ClosePhotoSaveView();
		return;
		IL_02fa:
		string photoName = GetPhotoName();
		RelativeShotPath = GetRelativeShotPath(photoName);
		string text = UBlueprintPathsLibrary.ProjectUserDir() + RelativeShotPath;
		bool flag = CurrentTakeColors != null && CurrentTakeWidth >= width;
		int num = (flag ? CurrentTakeWidth : width);
		int num2 = (flag ? CurrentTakeHeight : height);
		TArray<FColor> val3 = (flag ? CurrentTakeColors : colors);
		UKuroGameScreenshotBPLibrary.SaveScreenshot(text, num, num2, ref val3);
		Log.Instance.Info((ELogModule)230, (ELogAuthor)59, "截图保存至游戏安装文件夹", new ReadOnlySpan<(string, object)>(("path", (object)RelativeShotPath)));
		if (!Platform.Instance.IsCloudGame())
		{
			GenericPromptController.Instance.ShowPromptByCode("SavePathTips", RelativeShotPath);
		}
		goto IL_03c2;
	}

	private void OnPhotoCompressed(in TArray<byte>? compressedBitmap)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)230, (ELogAuthor)59, "PS Test OnPhotoCompressed", default(ReadOnlySpan<(string, object)>));
		if ((int)Info.Instance.PlatformType == 8)
		{
			try
			{
				string photoName = GetPhotoName();
				UGameplayStatics.ExportPngPhotoFromData(ref compressedBitmap, photoName);
			}
			finally
			{
				UniTaskExtensions.Forget(FinishPs5PhotoNextFrameAsync());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CFinishPs5PhotoNextFrameAsync_003Ed__87))]
	private UniTask FinishPs5PhotoNextFrameAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishPs5PhotoNextFrameAsync_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishPs5PhotoNextFrameAsync_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnIOSPhotoLibraryAuthorizationCompleted(bool isGranted)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("isGranted", isGranted);
		buffer[1] = ("width", CurrentTakeWidth);
		buffer[2] = ("height", CurrentTakeHeight);
		buffer[3] = ("colorsSize", CurrentTakeColors?.Num());
		instance.Info((ELogModule)230, (ELogAuthor)59, "允许权限后重新截图", (ReadOnlySpan<(string, object)>)buffer);
		if (!isGranted)
		{
			ClosePhotoSaveView();
			return;
		}
		if (CurrentTakeWidth <= 0 || CurrentTakeHeight <= 0 || CurrentTakeColors == null)
		{
			ClosePhotoSaveView();
			return;
		}
		UKuroGameScreenshotBPLibrary.SaveColorArrayToIosAlbum(CurrentTakeWidth, CurrentTakeHeight, CurrentTakeColors);
		GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
		ClosePhotoSaveView();
	}

	private void ClosePhotoSaveView()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (PhotographController.Instance.CheckIfInEntityCamera())
		{
			UiManager.Instance.CloseView(EUiViewName.PhotoSaveView);
			PhotographController.Instance.ClosePhotograph(bCloseFromSavePhoto: true);
		}
		else
		{
			UiManager.Instance.CloseView(EUiViewName.PhotoSaveView);
		}
	}

	private string GetRelativeShotPath(string photoName)
	{
		return PhotographModel.Instance.SavePath + photoName;
	}

	private void OnClickedCloseButton()
	{
		if (string.IsNullOrEmpty(TransitionImagePath))
		{
			if (!IsPhoto)
			{
				CloseMe();
			}
			else
			{
				ClosePhotoSaveView();
			}
		}
	}

	private void OnClickRetake()
	{
		if (string.IsNullOrEmpty(TransitionImagePath))
		{
			(OpenParam as PhotoSaveViewParam)?.OnRetake?.Invoke();
			PhotographController.Instance.ResetShotStateForRetake();
			PhotographController.Instance.UpdateMissionOptionToFinished(bNeedReset: false, bSubmitQuest: false);
			CloseMe();
		}
	}

	private void OnClickPersonalInfoShow(EToggleState toggleState)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.PhotoAndShareShowPlayerName, (int)toggleState == 1);
		IsShowPlayerName = (int)toggleState == 1;
		MarkItem?.SetUiActive((int)toggleState == 1);
		EventSystem.Instance.Emit(EEventName.OnPhotoSaveViewPersonalInfoShowRefresh);
	}

	private void EntityCameraFinished(bool judgement)
	{
		if (string.IsNullOrEmpty(TransitionImagePath))
		{
			if (!PhotographController.Instance.CheckIfInMission())
			{
				GetItem(7).SetUIActive(false);
				((UUIItem)GetSprite(9)).SetUIActive(false);
				((UUIItem)GetSprite(8)).SetUIActive(false);
			}
			else if (judgement)
			{
				GetItem(7).SetUIActive(true);
				((UUIItem)GetSprite(9)).SetUIActive(true);
				((UUIItem)GetSprite(8)).SetUIActive(false);
				LguiUtil.Instance.SetLocalText(GetText(10), "FindAllConditionsTrue");
				RefreshBtnEmpty();
			}
			else
			{
				GetItem(7).SetUIActive(true);
				((UUIItem)GetSprite(9)).SetUIActive(false);
				((UUIItem)GetSprite(8)).SetUIActive(true);
				LguiUtil.Instance.SetLocalText(GetText(10), "FindAllConditionsFalse");
				RefreshRetakeBtn();
			}
		}
	}

	private void RefreshFirstShare()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !PhotographController.Instance.CheckIfInEntityCamera() && ChannelModel.Instance.CouldGetShareReward(ShareActionId);
		GetItem(IsPhoto ? 27 : 28).SetUIActive(flag);
		if (!flag)
		{
			return;
		}
		Nullable config = ConfigShareRewardById.GetConfig((int)ShareActionId, true);
		if (!config.HasValue)
		{
			return;
		}
		ShareReward value = config.Value;
		Dictionary<int, int> dictionary = value.Reward();
		int itemConfigId = 0;
		int num = 0;
		using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				itemConfigId = current.Key;
				num = current.Value;
			}
		}
		ItemInfo value2 = InventoryConfig.Instance.GetItemConfig(itemConfigId).Value;
		string iconSmall = value2.IconSmall;
		UUITexture texture = GetTexture(IsPhoto ? 32 : 33);
		((UUIItem)texture).SetUIActive(false);
		SetTextureByPath(iconSmall, texture, null, (bool _) =>
		{
			((UUIItem)texture).SetUIActive(true);
		});
		GetText(IsPhoto ? 25 : 26).SetText(num.ToString(), true);
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName == EUiViewName.PhotoSaveView) && !(viewName == EUiViewName.NetWorkMaskView) && !(viewName == EUiViewName.ConfirmBoxView))
		{
			CloseMe();
		}
	}

	private void Reset()
	{
		CurrentTakeWidth = 0;
		CurrentTakeHeight = 0;
		CurrentTakeColors = null;
		UiLayer.Instance.SetLayerActive(ELayerType.Float, show: true);
		UiLayer.Instance.SetLayerActive(ELayerType.Pop, show: true);
		LoadingController.Instance.UpdateUidViewShow();
		if (!UiManager.Instance.IsViewShow(EUiViewName.PhotographView))
		{
			UiLayer.Instance.SetLayerActive(ELayerType.HUD, show: true);
		}
		ScreenShotManager.ResetScreenShot();
	}

	[AsyncStateMachine(typeof(_003CWaitForNextTick_003Ed__98))]
	private UniTask WaitForNextTick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForNextTick_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForNextTick_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareScreenShotAsync_003Ed__99))]
	private UniTask PrepareScreenShotAsync(bool isFirst)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareScreenShotAsync_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFirst = isFirst;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareScreenShotAsync_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
