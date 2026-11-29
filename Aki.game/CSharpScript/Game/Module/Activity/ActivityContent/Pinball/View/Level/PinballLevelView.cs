using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballLevelView : PinballMainChildViewBase<PinballMainViewModel>
{
	private enum EComponent
	{
		LevelDetailTips,
		SpineRoleNotDone,
		TxtRescueRole,
		RoleDoneItem,
		SpineRoleDone,
		ComLevelItem1,
		ComLevelItem2,
		ComLevelItem3,
		CowLevelItem,
		ChapterItem,
		RoleNotDoneItem,
		RoleShowItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnBtnBackClick_003Eb__19_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLevelView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLevelView pinballLevelView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = pinballLevelView.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COnBtnBackClick_003Eb__19_0_003Ed>(ref val, ref this);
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
				pinballLevelView.OpenChildView("PinballMainView");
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshRoleSpine_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass18_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0091: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass18_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						PinballLevelView pinballLevelView = obj._003C_003E4__this;
						PinballRoleConfig value = obj.roleConfig.Value;
						string spineAtlasPath = value.SpineAtlasPath;
						value = obj.roleConfig.Value;
						UniTask val = pinballLevelView.SetSpineAssetByPath(spineAtlasPath, value.SpineSkeletonDataPath, obj._003C_003E4__this.GetSpine(1));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshRoleSpine_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.GetSpine(1).SetAnimation(0, obj.spineAnim, obj.bLoop);
					obj.finishCallback?.Invoke();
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

		public PinballLevelView _003C_003E4__this;

		public Nullable roleConfig;

		public string spineAnim;

		public bool bLoop;

		public Action finishCallback;

		[AsyncStateMachine(typeof(_003C_003CRefreshRoleSpine_003Eb__0_003Ed))]
		internal UniTask _003CRefreshRoleSpine_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshRoleSpine_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshRoleSpine_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLevelView pinballLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballLevelView.LevelInfoPanel = new PinballLevelInfoPanel();
					pinballLevelView.ChapterItem = new PinballMainChapterItem();
					pinballLevelView.CommonLevelItem1 = new PinballLevelItem();
					pinballLevelView.CommonLevelItem2 = new PinballLevelItem();
					pinballLevelView.CommonLevelItem3 = new PinballLevelItem();
					pinballLevelView.CowLevelItem = new PinballCowLevelItem();
					pinballLevelView.CommonLevelItem1.OnTogLevelClick = pinballLevelView.OnClickLevel;
					pinballLevelView.CommonLevelItem2.OnTogLevelClick = pinballLevelView.OnClickLevel;
					pinballLevelView.CommonLevelItem3.OnTogLevelClick = pinballLevelView.OnClickLevel;
					pinballLevelView.CowLevelItem.OnTogLevelClick = pinballLevelView.OnClickLevel;
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						pinballLevelView.LevelInfoPanel.CreateThenShowByActorAsync(((UActorComponent)pinballLevelView.GetItem(0)).GetOwner()),
						pinballLevelView.ChapterItem.CreateThenShowByActorAsync(((UActorComponent)pinballLevelView.GetItem(9)).GetOwner()),
						pinballLevelView.CommonLevelItem1.CreateThenShowByActorAsync(((UActorComponent)pinballLevelView.GetItem(5)).GetOwner()),
						pinballLevelView.CommonLevelItem2.CreateThenShowByActorAsync(((UActorComponent)pinballLevelView.GetItem(6)).GetOwner()),
						pinballLevelView.CommonLevelItem3.CreateThenShowByActorAsync(((UActorComponent)pinballLevelView.GetItem(7)).GetOwner()),
						pinballLevelView.CowLevelItem.CreateThenShowByActorAsync(((UActorComponent)pinballLevelView.GetItem(8)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				pinballLevelView.RefreshChapterInfo();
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLevelView pinballLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballLevelView.PlayRootSequenceAsync("PlanetMaskHide");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLevelView pinballLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballLevelView.PlayRootSequenceAsync("PlanetMaskShow");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__10>(ref val2, ref this);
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

	private PinballLevelInfoPanel? LevelInfoPanel;

	private PinballMainChapterItem? ChapterItem;

	private PinballLevelItem? CommonLevelItem1;

	private PinballLevelItem? CommonLevelItem2;

	private PinballLevelItem? CommonLevelItem3;

	private PinballCowLevelItem? CowLevelItem;

	private UUIExtendToggle? CurrentLevelToggle;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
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

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__10))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SetCaptionInfo();
		RefreshLevelInfo();
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__12))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetCaptionInfo()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			PinballChapterData chapterData = ViewModel.GetChapterData();
			Nullable pinballChapterConfigById = PinballConfig.Instance.GetPinballChapterConfigById(chapterData.ChapterId);
			Action<string>? setViewTitle = ViewModel.SetViewTitle;
			PinballChapterConfig value;
			if (setViewTitle != null)
			{
				value = pinballChapterConfigById.Value;
				setViewTitle(value.Name);
			}
			ViewModel.SetViewHelpId?.Invoke(555);
			ViewModel.SetOverrideCloseFunc(OnBtnBackClick);
			Action<string>? changePlanetTexture = ViewModel.ChangePlanetTexture;
			if (changePlanetTexture != null)
			{
				value = pinballChapterConfigById.Value;
				changePlanetTexture(value.PlanetBg);
			}
			Action<string>? changePlanetMaskTexture = ViewModel.ChangePlanetMaskTexture;
			if (changePlanetMaskTexture != null)
			{
				value = pinballChapterConfigById.Value;
				changePlanetMaskTexture(value.PlanetMaskBg);
			}
			Action<string>? changePlanetSwitchTexture = ViewModel.ChangePlanetSwitchTexture;
			if (changePlanetSwitchTexture != null)
			{
				value = pinballChapterConfigById.Value;
				changePlanetSwitchTexture(value.PlanetBg);
			}
		}
	}

	private void RefreshChapterInfo()
	{
		PinballChapterData chapterData = ViewModel.GetChapterData();
		if (chapterData != null)
		{
			ChapterItem.Refresh(chapterData);
			ChapterItem.SetProgressActive(isActive: false);
		}
	}

	private void RefreshLevelInfo()
	{
		List<PinballLevelRecordData> levelDataList = ViewModel.GetLevelDataList();
		PinballLevelRecordData selectLevelData = ViewModel.GetSelectLevelData();
		PinballLevelRecordData pinballLevelRecordData = AutoFindTargetLevelData(levelDataList);
		PinballLevelRecordData pinballLevelRecordData2 = ((selectLevelData != null) ? selectLevelData : pinballLevelRecordData);
		UiPanelBase[] array = new UiPanelBase[4] { CommonLevelItem1, CommonLevelItem2, CommonLevelItem3, CowLevelItem };
		for (int i = 0; i < levelDataList.Count; i++)
		{
			PinballLevelRecordData pinballLevelRecordData3 = levelDataList[i];
			UiPanelBase uiPanelBase = array[i];
			if (uiPanelBase == null)
			{
				continue;
			}
			if (uiPanelBase is PinballLevelItem pinballLevelItem)
			{
				pinballLevelItem.Refresh(pinballLevelRecordData3);
				if (pinballLevelRecordData3.LevelId == pinballLevelRecordData2.LevelId)
				{
					pinballLevelItem.SelectLevel();
					if (Info.Instance.IsInGamepad())
					{
						UiNavigationNewController.Instance.SetNavigationFocusForView(pinballLevelItem.GetRootItem(), checkDirty: true);
					}
				}
			}
			else
			{
				if (!(uiPanelBase is PinballCowLevelItem pinballCowLevelItem))
				{
					continue;
				}
				pinballCowLevelItem.Refresh(pinballLevelRecordData3);
				if (pinballLevelRecordData3.LevelId == pinballLevelRecordData2.LevelId)
				{
					pinballCowLevelItem.SelectLevel();
					if (Info.Instance.IsInGamepad())
					{
						UiNavigationNewController.Instance.SetNavigationFocusForView(pinballCowLevelItem.GetRootItem(), checkDirty: true);
					}
				}
			}
		}
	}

	private PinballLevelRecordData AutoFindTargetLevelData(List<PinballLevelRecordData> levelDataList)
	{
		PinballLevelRecordData pinballLevelRecordData = null;
		foreach (PinballLevelRecordData levelData in levelDataList)
		{
			if (levelData.PassStatus == EPinballLevelPassStatus.Unfinished)
			{
				pinballLevelRecordData = levelData;
				break;
			}
			if (levelData.PassStatus != EPinballLevelPassStatus.Perfect && (pinballLevelRecordData == null || levelData.LevelShowType == EPinballLevelShowType.Cow))
			{
				pinballLevelRecordData = levelData;
			}
		}
		return pinballLevelRecordData ?? levelDataList[levelDataList.Count - 1];
	}

	private void OnClickLevel(PinballLevelRecordData data, IPinballLevelInfoData infoData, UUIExtendToggle toggle)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentLevelToggle != null)
		{
			CurrentLevelToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentLevelToggle = toggle;
		CurrentLevelToggle.SetToggleState((EToggleState)1, false, false, false);
		LevelInfoPanel.Refresh(infoData);
		ViewModel.SetSelectLevelData(data);
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(data.LevelId);
		bool isLevelFinished = data.PassStatus != EPinballLevelPassStatus.Unfinished;
		PinballLevelConfig value = pinballLevelConfigById.Value;
		bool hasRole = value.ShowRoleId > 0;
		if (hasRole)
		{
			PinballConfig instance = PinballConfig.Instance;
			value = pinballLevelConfigById.Value;
			Nullable pinballRoleConfigById = instance.GetPinballRoleConfigById(value.ShowRoleId);
			RoleConfig instance2 = RoleConfig.Instance;
			PinballRoleConfig value2 = pinballRoleConfigById.Value;
			RoleInfo value3 = instance2.GetRoleConfig(value2.RoleId).Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value3.Name, (string)null);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Pinball_Level_UnlockCharacter", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
		}
		value = pinballLevelConfigById.Value;
		RefreshRoleSpine(value.ShowRoleId, "Idle_Fight", bLoop: true, () =>
		{
			((UUIItem)GetText(2)).SetUIActive(!isLevelFinished & hasRole);
			GetItem(11).SetUIActive(hasRole);
			GetItem(3).SetUIActive(isLevelFinished & hasRole);
		});
	}

	private void RefreshRoleSpine(int roleId, string spineAnim, bool bLoop, Action finishCallback)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.spineAnim = spineAnim;
		CS_0024_003C_003E8__locals8.bLoop = bLoop;
		CS_0024_003C_003E8__locals8.finishCallback = finishCallback;
		if (roleId <= 0)
		{
			CS_0024_003C_003E8__locals8.finishCallback?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals8.roleConfig = PinballConfig.Instance.GetPinballRoleConfigById(roleId);
		if (CS_0024_003C_003E8__locals8.roleConfig.HasValue)
		{
			UiAsyncTask task = new UiAsyncTask("PinballLevelRoleSpine", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass18_0._003C_003CRefreshRoleSpine_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass18_0._003C_003CRefreshRoleSpine_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass18_0._003C_003CRefreshRoleSpine_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			UniTaskExtensions.Forget(RunAsyncTask(task));
		}
	}

	private void OnBtnBackClick()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.ClearSelectLevelData();
		if (RootView.GetChildViewStackNum() > 1)
		{
			BackToLastView();
			return;
		}
		UiAsyncTask task = new UiAsyncTask("PinballLevelViewToMainView", [AsyncStateMachine(typeof(_003C_003COnBtnBackClick_003Eb__19_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnBtnBackClick_003Eb__19_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnBtnBackClick_003Eb__19_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Level")
		{
			return LevelInfoPanel.GetGuideUiItemAndUiItemForShowEx(configParams[1..]);
		}
		return null;
	}
}
