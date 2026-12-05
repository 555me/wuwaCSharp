using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleMusicPlayerView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int UiItemCaption = 0;

		public const int TxtAlbumNum = 1;

		public const int PanelDrag = 2;

		public const int TogAlbum = 3;

		public const int TxtDescName = 4;

		public const int BtnSort = 5;

		public const int Content = 6;

		public const int TogCommon2 = 7;

		public const int TxtMusicName = 8;

		public const int PanelClip = 9;

		public const int TxtDesc = 10;

		public const int TxtDescTimeL = 11;

		public const int SpriteProgressBar = 12;

		public const int TxtDescTimeR = 13;

		public const int TogLike = 14;

		public const int BtnBack = 15;

		public const int TogPlay = 16;

		public const int BtnNext = 17;

		public const int BtnType = 18;

		public const int BtnLikeMarkPos = 19;

		public const int SvDefault = 20;

		public const int SpritePlayMode = 21;

		public const int SpriteCDIcon = 22;

		public const int PanelEmpty = 23;

		public const int StartTween = 24;

		public const int StopTween = 25;

		public const int BtnNextAlbum = 26;

		public const int BtnPrevAlbum = 27;

		public const int SprTimeLimit = 28;

		public const int BtnHelpB = 29;
	}

	private class TempAlbumSortData
	{
		public UUIItem UiItem;

		public float Distance;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public int curPlayAlbum;

		internal bool _003COnBeforeStartAsync_003Eb__0(IAlbumUiData x)
		{
			return x.Id == curPlayAlbum;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCurveResource_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<(UCurveFloat, UCurveFloat, UCurveFloat)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<(UCurveFloat, UCurveFloat, UCurveFloat)> val;
				if (num != 0)
				{
					CustomPromise<UCurveFloat> rotatePromise = new CustomPromise<UCurveFloat>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(MotorcycleMusicPlayerConfig.Instance.GetRotateCurvePath(), (Action<UCurveFloat, string>)((UCurveFloat? value, string _) =>
					{
						MotorcycleAlbumItemGrid.RotateCurve = value;
						rotatePromise.SetResult(value);
					}), 100, "js_undefined");
					CustomPromise<UCurveFloat> scalePromise = new CustomPromise<UCurveFloat>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(MotorcycleMusicPlayerConfig.Instance.GetScaleCurvePath(), (Action<UCurveFloat, string>)((UCurveFloat? value, string _) =>
					{
						MotorcycleAlbumItemGrid.ScaleCurve = value;
						scalePromise.SetResult(value);
					}), 100, "js_undefined");
					CustomPromise<UCurveFloat> alphaPromise = new CustomPromise<UCurveFloat>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(MotorcycleMusicPlayerConfig.Instance.GetAlphaCurvePath(), (Action<UCurveFloat, string>)((UCurveFloat? value, string _) =>
					{
						MotorcycleAlbumItemGrid.AlphaCurve = value;
						alphaPromise.SetResult(value);
					}), 100, "js_undefined");
					val = UniTask.WhenAll<UCurveFloat, UCurveFloat, UCurveFloat>(rotatePromise.Promise, scalePromise.Promise, alphaPromise.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UCurveFloat, UCurveFloat, UCurveFloat)>, _003CLoadCurveResource_003Ed__27>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleMusicPlayerView _003C_003E4__this;

		private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Expected Obj, but got Unknown
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			MotorcycleMusicPlayerView motorcycleMusicPlayerView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass28_0();
					motorcycleMusicPlayerView.DescTweenDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(motorcycleMusicPlayerView.OnSetDescOffsetX));
					UniTask val = motorcycleMusicPlayerView.LoadCurveResource();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val2, ref this);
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
				UUIItem item = motorcycleMusicPlayerView.GetItem(24);
				if (item != null)
				{
					AActor owner = ((UActorComponent)item).GetOwner();
					if (owner != null)
					{
						UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
						motorcycleMusicPlayerView.StartTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
					}
				}
				UUIItem item2 = motorcycleMusicPlayerView.GetItem(25);
				if (item2 != null)
				{
					AActor owner2 = ((UActorComponent)item2).GetOwner();
					if (owner2 != null)
					{
						UActorComponent componentByClass2 = owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
						motorcycleMusicPlayerView.StopTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
					}
				}
				new PopupCaptionItem(motorcycleMusicPlayerView.GetItem(0)).SetCloseCallBack(motorcycleMusicPlayerView.CloseView);
				motorcycleMusicPlayerView.InitScrollView();
				motorcycleMusicPlayerView.InitLongPressButton();
				motorcycleMusicPlayerView.InitMusicListData();
				_003C_003E8__1.curPlayAlbum = MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum();
				if (_003C_003E8__1.curPlayAlbum == -1)
				{
					MotorcycleMusicPlayerController.Instance.PlayDefaultMusic();
					_003C_003E8__1.curPlayAlbum = MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum();
				}
				motorcycleMusicPlayerView.InitAlbumUiDataList(_003C_003E8__1.curPlayAlbum);
				motorcycleMusicPlayerView.AlbumListView.ReloadView(motorcycleMusicPlayerView.AlbumUiDataList.Length, motorcycleMusicPlayerView.AlbumUiDataList);
				int num2 = Array.FindIndex(motorcycleMusicPlayerView.AlbumUiDataList, (IAlbumUiData x) => x.Id == _003C_003E8__1.curPlayAlbum);
				if (num2 == -1)
				{
					num2 = 0;
					_003C_003E8__1.curPlayAlbum = ((motorcycleMusicPlayerView.AlbumUiDataList.Length != 0) ? motorcycleMusicPlayerView.AlbumUiDataList[0].Id : (-1));
				}
				motorcycleMusicPlayerView.StartAlbumIndex = _003C_003E8__1.curPlayAlbum;
				motorcycleMusicPlayerView.AlbumListView.AttachToIndex(Math.Max(num2 - 3, 0), force: true);
				motorcycleMusicPlayerView.AlbumListView.AttachToIndex(num2);
				motorcycleMusicPlayerView.TimerHandle = TimerSystem.Instance.Forever((TTimerAction)motorcycleMusicPlayerView.TimerUpdate, 20f, 1f, (Stat)null, (string)null, true);
				motorcycleMusicPlayerView.PlayTimeTimer = TimerSystem.Instance.Forever((TTimerAction)motorcycleMusicPlayerView.OnRefreshProgressTimer, 1000f, 1f, (Stat)null, (string)null, true);
				motorcycleMusicPlayerView.OnPlayModeChanged();
				motorcycleMusicPlayerView.RefreshCurMusicInfo();
				motorcycleMusicPlayerView.RefreshCurMusicProgress();
				motorcycleMusicPlayerView.PlayDescTween();
				motorcycleMusicPlayerView.RefreshPointerTween();
				int currentValueSafely = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.MUSICVOLUMEFUNCTION);
				int currentValueSafely2 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.MASTERVOLUMEFUNCTION);
				if (currentValueSafely == 0 || currentValueSafely2 == 0)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("MotorMusicTips01");
				}
				motorcycleMusicPlayerView.RefreshTimeLimitSprite(_003C_003E8__1.curPlayAlbum);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private LoopScrollView<MotorcycleMusicItemGrid, IMusicUiData>? ScrollView;

	private readonly Dictionary<int, List<int>> Album2MusicMap = new Dictionary<int, List<int>>();

	private NoCircleAttachView<IAlbumUiData, MotorcycleAlbumItemGrid>? AlbumListView;

	private int SelectAlbumId = -1;

	private IAlbumUiData[] AlbumUiDataList;

	private List<int>? FavoriteMusicList;

	private FLTweenFloatSetterDynamic? DescTweenDelegate;

	private ULTweener? DescTween;

	private TimerHandle? MusicDescTimer;

	private TimerHandle? TimerHandle;

	private TimerHandle? PlayTimeTimer;

	private float RotateAngle;

	private ULGUIPlayTweenComponent? StartTweenComp;

	private ULGUIPlayTweenComponent? StopTweenComp;

	private readonly Rotator CdRotator = Rotator.Create(0f, 0f, 0f);

	private bool IsPointerPause;

	private readonly Vector2D ProjectOffset = Vector2D.Create(0.0, 0.0);

	private List<TempAlbumSortData> TempAlbumSortDataList = new List<TempAlbumSortData>();

	private List<IMusicUiData> MusicUiDataList = new List<IMusicUiData>();

	private int? StartAlbumIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUISprite)),
			(13, typeof(UUIText)),
			(14, typeof(UUIExtendToggle)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIExtendToggle)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIButtonComponent)),
			(20, typeof(UUILoopScrollViewComponent)),
			(21, typeof(UUISprite)),
			(22, typeof(UUISprite)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIButtonComponent)),
			(27, typeof(UUIButtonComponent)),
			(28, typeof(UUISprite)),
			(29, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickBtnSort)),
			(14, new Action<EToggleState>(OnExtendToggleLike)),
			(15, new Action(OnClickBtnBack)),
			(16, new Action<EToggleState>(OnExtendToggleTogPlay)),
			(17, new Action(OnClickBtnNext)),
			(18, new Action(OnClickBtnType)),
			(19, new Action(OnClickBtnLikeMarkPos)),
			(26, new Action(OnClickBtnNextAlbum)),
			(27, new Action(OnClickBtnPrevAlbum)),
			(29, new Action(OnClickBtnHelp))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMotorSwitchMusic, (Action)OnMotorSwitchMusic);
		EventSystem.Instance.Add<int>(EEventName.OnMotorMusicForceRefresh, OnMotorMusicForceRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMotorSwitchMusic, (Action)OnMotorSwitchMusic);
		EventSystem.Instance.Remove<int>(EEventName.OnMotorMusicForceRefresh, OnMotorMusicForceRefresh);
	}

	private void OnMotorMusicForceRefresh(int albumId)
	{
		StartAlbumIndex = null;
		SelectAlbumId = -1;
		InitAlbumUiDataList(albumId);
		AlbumListView.ReloadView(AlbumUiDataList.Length, AlbumUiDataList);
		int num = Array.FindIndex(AlbumUiDataList, (IAlbumUiData x) => x.Id == albumId);
		if (num == -1)
		{
			num = 0;
		}
		AlbumListView.AttachToIndex(Math.Max(num - 3, 0), force: true);
		AlbumListView.AttachToIndex(num);
		RefreshCurMusicInfo();
		RefreshMusicInfoAndList();
		RefreshPointerTween();
		int albumId2 = ((num >= 0 && num < AlbumUiDataList.Length) ? AlbumUiDataList[num].Id : albumId);
		RefreshTimeLimitSprite(albumId2);
	}

	[AsyncStateMachine(typeof(_003CLoadCurveResource_003Ed__27))]
	protected UniTask LoadCurveResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveResource_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveResource_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTimeLimitSprite(int albumId)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		IAlbumTimeInfo albumTimeInfo = MotorcycleMusicPlayerModel.Instance.GetAlbumTimeInfo(albumId);
		bool flag = false;
		if (albumTimeInfo != null && albumTimeInfo.MusicIds.Count > 0)
		{
			foreach (int musicId in albumTimeInfo.MusicIds)
			{
				if (MotorcycleMusicPlayerModel.Instance.IsTimeLimitMusic(musicId))
				{
					flag = true;
					break;
				}
			}
		}
		UUISprite? sprite = GetSprite(28);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUIButtonComponent? button = GetButton(29);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "MotorMusic_TimeLimited_Title");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "MotorMusicList");
		}
	}

	private void OnClickBtnHelp()
	{
		HelpController.Instance.OpenHelpById(653);
	}

	private void CloseView()
	{
		CloseMe();
	}

	private void InitScrollView()
	{
		AlbumListView = new NoCircleAttachView<IAlbumUiData, MotorcycleAlbumItemGrid>(((UActorComponent)GetItem(2)).GetOwner(), isNeedScrollCallback: true);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		AlbumListView.CreateItems(((UActorComponent)GetItem(3)).GetOwner(), 0f - (GetItem(3).GetWidth() - 276f), CreateAlbumItem);
		AlbumListView.SetShowItemNum(7);
		AlbumListView.SetMoveItemsCallback(OnMoveItemsCallback);
		AlbumListView.SetMoveMultiFactor(MotorcycleMusicPlayerConfig.Instance.GetAlbumVelocity());
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(20);
		UUIItem? item2 = GetItem(7);
		AActor obj = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (loopScrollViewComponent != null && val != null)
		{
			ScrollView = new LoopScrollView<MotorcycleMusicItemGrid, IMusicUiData>(loopScrollViewComponent, val, CreateMusicItem);
		}
	}

	private void InitMusicListData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhonographMusic item in PhonographConfig.Instance?.GetMusicList() ?? new List<PhonographMusic>())
		{
			PhonographMusic current = item;
			int[] albumArray = current.GetAlbumArray();
			if (albumArray == null)
			{
				continue;
			}
			int[] array = albumArray;
			foreach (int key in array)
			{
				if (!Album2MusicMap.ContainsKey(key))
				{
					Album2MusicMap[key] = new List<int>();
				}
				Album2MusicMap[key].Add(current.Id);
			}
		}
		FavoriteMusicList = new List<int>(MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList());
		foreach (List<int> value in Album2MusicMap.Values)
		{
			MotorcycleMusicPlayerModel model = MotorcycleMusicPlayerModel.Instance;
			value.Sort((int aId, int bId) =>
			{
				bool flag = model.IsMusicUnlock(aId);
				bool flag2 = model.IsMusicUnlock(bId);
				return (flag != flag2) ? ((!flag) ? 1 : (-1)) : (aId - bId);
			});
		}
	}

	private void InitLongPressButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		LongPressButtonItem longPressButtonItem = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(26)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnLongPressNextButton);
		LongPressButtonItem longPressButtonItem2 = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(27)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnLongPressPreButton);
		longPressButtonItem.ShouldPlayLongPressSound = true;
		longPressButtonItem2.ShouldPlayLongPressSound = true;
	}

	protected override void OnBeforeShow()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		FIntPoint viewportSize = RootItem.GetRootCanvas().GetViewportSize();
		float num = MathUtils.Instance.RangeClamp(GetItem(2).GetPositionInScreen(true).X, 0f, (float)viewportSize.X, -1f, 1f);
		float num2 = MathUtils.Instance.RangeClamp(GetItem(2).GetPositionInScreen(true).Y, 0f, (float)viewportSize.Y, 1f, -1f);
		ProjectOffset.X = 0f - num;
		ProjectOffset.Y = 0f - num2;
		UiLayer.Instance.UiRootItem.GetRootCanvas().ProjectCenterOffset = ProjectOffset.ToUeVector2D(false);
	}

	protected override void OnAfterHide()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UiLayer.Instance.UiRootItem.GetRootCanvas().ProjectCenterOffset = Vector2D.ZeroVector;
	}

	private void OnMoveItemsCallback()
	{
		List<MotorcycleAlbumItemGrid> items = AlbumListView.GetItems();
		TempAlbumSortDataList.Clear();
		for (int i = 0; i < items.Count; i++)
		{
			if (i >= TempAlbumSortDataList.Count)
			{
				TempAlbumSortDataList.Add(new TempAlbumSortData
				{
					UiItem = items[i].GetRootItem(),
					Distance = Math.Abs(items[i].GetCurrentMovePercentage() - 0.5f)
				});
			}
			else
			{
				TempAlbumSortDataList[i].UiItem = items[i].GetRootItem();
				TempAlbumSortDataList[i].Distance = Math.Abs(items[i].GetCurrentMovePercentage() - 0.5f);
			}
		}
		NoLinq.SortStable<TempAlbumSortData>(TempAlbumSortDataList, (Comparison<TempAlbumSortData>)((TempAlbumSortData left, TempAlbumSortData right) => left.Distance.CompareTo(right.Distance)));
		bool flag = false;
		for (int num = 1; num < TempAlbumSortDataList.Count; num += 2)
		{
			int hierarchyIndex = TempAlbumSortDataList[num - 1].UiItem.GetHierarchyIndex();
			if (TempAlbumSortDataList[num].UiItem.GetHierarchyIndex() > hierarchyIndex || (num + 1 < TempAlbumSortDataList.Count && TempAlbumSortDataList[num + 1].UiItem.GetHierarchyIndex() > hierarchyIndex))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (TempAlbumSortData tempAlbumSortData in TempAlbumSortDataList)
		{
			tempAlbumSortData.UiItem.SetHierarchyIndex(-1);
		}
	}

	private void TimerUpdate(float delta)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!MotorcycleMusicPlayerModel.Instance.GetIsPause())
		{
			RotateAngle -= 0.2f;
			if (RotateAngle < -360f)
			{
				RotateAngle += 360f;
			}
			CdRotator.Yaw = RotateAngle;
			UUISprite? sprite = GetSprite(22);
			FRotator val = CdRotator.ToUeRotator();
			((UUIItem)sprite).SetUIRelativeRotation(ref val);
		}
	}

	private void OnRefreshProgressTimer(float delta)
	{
		RefreshCurMusicProgress();
	}

	private void InitAlbumUiDataList(int curPlayAlbum)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhonographAlbum> readOnlyList = PhonographConfig.Instance?.GetMusicAlbumList() ?? new List<PhonographAlbum>();
		List<IAlbumUiData> list = new List<IAlbumUiData>(readOnlyList.Count);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			PhonographAlbum config = readOnlyList[i];
			if (MotorcycleMusicPlayerModel.Instance.IsAlbumInTimeRange(config.Id))
			{
				list.Add(new AlbumUiData
				{
					Id = config.Id,
					Config = config,
					UnlockMusicNum = MotorcycleMusicPlayerModel.Instance.GetUnlockMusicByAlbum(config.Id).Count,
					AllMusicNum = (Album2MusicMap.ContainsKey(config.Id) ? Album2MusicMap[config.Id].Count : 0),
					IsSelected = (config.Id == curPlayAlbum)
				});
			}
		}
		list.Sort((IAlbumUiData a, IAlbumUiData b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			PhonographAlbum config2 = a.Config;
			int sortIndex = config2.SortIndex;
			config2 = b.Config;
			return sortIndex - config2.SortIndex;
		});
		AlbumUiDataList = list.ToArray();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (DescTweenDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnSetDescOffsetX));
			DescTweenDelegate = null;
		}
		if (TimerSystem.Instance.Has(MusicDescTimer))
		{
			TimerSystem.Instance.Remove(MusicDescTimer);
			MusicDescTimer = null;
		}
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		if (PlayTimeTimer != null)
		{
			TimerSystem.Instance.Remove(PlayTimeTimer);
			PlayTimeTimer = null;
		}
		ClearDescTween();
		if (SelectAlbumId == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			SaveTempFavoriteMusicList(isSendRequest: true);
			if (MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum() == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
			{
				MotorcycleMusicPlayerModel.Instance.SetPlayList(new List<int>(MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList()));
			}
		}
		MotorcycleMusicPlayerController.Instance.SendFavoriteUpdateRequest();
		UiLayer.Instance.UiRootItem.GetRootCanvas().ProjectCenterOffset = Vector2D.ZeroVector;
		MotorcycleMusicPlayerModel.Instance.ClearAlbum2MusicCache();
		MotorcycleAlbumItemGrid.RotateCurve = null;
		MotorcycleAlbumItemGrid.ScaleCurve = null;
		MotorcycleAlbumItemGrid.AlphaCurve = null;
	}

	private void SaveTempFavoriteMusicList(bool isSendRequest = false)
	{
		if (FavoriteMusicList == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int favoriteMusic in FavoriteMusicList)
		{
			if (MotorcycleMusicPlayerModel.Instance.IsMusicFavorite(favoriteMusic))
			{
				list.Add(favoriteMusic);
			}
		}
		MotorcycleMusicPlayerModel.Instance.SetFavoriteMusicList(list);
	}

	private void OnMotorSwitchMusic()
	{
		int curPlayAlbum = MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum();
		int curPlayMusicId = MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId();
		if (curPlayAlbum != -1 && curPlayMusicId != -1 && SelectAlbumId == curPlayAlbum)
		{
			RefreshCurMusicInfo();
			RefreshMusicList(SelectAlbumId, isClick: false, isPlayAnim: false, () =>
			{
				if (ScrollView != null)
				{
					int num = MusicUiDataList.FindIndex((IMusicUiData x) => x.Id == curPlayMusicId);
					if (num != -1 && !IsItemInViewport(num))
					{
						ScrollView.ScrollToGridIndex(num, playGridAnim: false);
					}
				}
			});
			AlbumListView.RefreshItems();
		}
		else
		{
			RefreshMusicInfoAndList();
		}
		PlayDescTween();
	}

	private MotorcycleAlbumItemGrid CreateAlbumItem(AActor actor, int index, int showNum)
	{
		return new MotorcycleAlbumItemGrid(actor)
		{
			OnSelectAlbumItem = OnSelectAlbumItem,
			OnClickAlbumItem = OnClickAlbumItem,
			OnClickBtnPlay = OnClickAlbumPlay
		};
	}

	private MotorcycleMusicItemGrid CreateMusicItem()
	{
		return new MotorcycleMusicItemGrid
		{
			OnClickCallback = OnClickMusicItem,
			OnClickLikeCallback = OnClickLikeMusic
		};
	}

	private void OnClickMusicItem(int musicId)
	{
		PlayMusic(musicId);
	}

	private void OnDescTweenComplete()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (TimerSystem.Instance.Has(MusicDescTimer))
		{
			TimerSystem.Instance.Remove(MusicDescTimer);
			MusicDescTimer = null;
		}
		MusicDescTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnSetDescOffsetX(0f);
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnSetDescOffsetX(float value)
	{
		((UUIItem)GetText(10)).SetAnchorOffsetX(value);
	}

	private void PlayDescTween()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		OnSetDescOffsetX(0f);
		if (TimerSystem.Instance.Has(MusicDescTimer))
		{
			TimerSystem.Instance.Remove(MusicDescTimer);
		}
		ClearDescTween();
		MusicDescTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			float width = GetItem(9).GetWidth();
			float width2 = ((UUIItem)GetText(10)).GetWidth();
			if (width2 > width)
			{
				ClearDescTween();
				DescTween = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DescTweenDelegate, 0f, width - width2, (width2 - width) / 30f, 0f, (LTweenEase)0);
				DescTween.OnCompleteCallBack.Bind((Action)OnDescTweenComplete);
			}
		}), 1500f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearDescTween()
	{
		if (DescTween != null)
		{
			DescTween.Kill(false);
			DescTween = null;
		}
	}

	private void PlayMusic(int musicId)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int albumId = SelectAlbumId;
		if (SelectAlbumId == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			MotorcycleMusicPlayerModel.Instance.SetPlayList(FavoriteMusicList ?? new List<int>());
			MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
			if (instance.IsTimeLimitMusic(musicId))
			{
				Nullable val = PhonographConfig.Instance?.GetMusicById(musicId);
				object obj;
				if (!val.HasValue)
				{
					obj = null;
				}
				else
				{
					PhonographMusic valueOrDefault = val.GetValueOrDefault();
					obj = valueOrDefault.GetAlbumArray();
				}
				int[] array = (int[])obj;
				if (array != null)
				{
					int[] array2 = array;
					foreach (int num in array2)
					{
						if (instance.IsTimeLimitAlbum(num))
						{
							albumId = num;
							break;
						}
					}
				}
			}
		}
		else if (MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum() != SelectAlbumId && SelectAlbumId != MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			MotorcycleMusicPlayerModel.Instance.SetPlayList(MotorcycleMusicPlayerModel.Instance.GetUnlockMusicByAlbum(SelectAlbumId).ConvertAll((PhonographMusic x) => x.Id));
		}
		MotorcycleMusicPlayerController.Instance.PlayAlbumMusic(albumId, musicId);
		RefreshPointerTween();
	}

	private void OnClickLikeMusic(int musicId)
	{
		if (musicId == -1)
		{
			return;
		}
		if (MotorcycleMusicPlayerModel.Instance.IsMusicNew(musicId))
		{
			MotorcycleMusicPlayerModel.Instance.ClearMusicNew(musicId);
		}
		bool flag = MotorcycleMusicPlayerController.Instance.RequestToggleMusicFavorite(musicId);
		if (MotorcycleMusicPlayerModel.Instance.IsMusicFavorite(musicId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorMusicTips05");
		}
		if (SelectAlbumId != MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			if (MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum() == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
			{
				MotorcycleMusicPlayerModel.Instance.SetPlayList(new List<int>(MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList()));
			}
			RefreshMusicInfoAndList();
			return;
		}
		RefreshCurMusicInfo();
		bool flag2 = MotorcycleMusicPlayerModel.Instance.IsMusicFavorite(musicId);
		if ((flag & flag2) && !FavoriteMusicList.Contains(musicId))
		{
			FavoriteMusicList.Insert(0, musicId);
			RefreshMusicList(MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId(), isClick: false, isPlayAnim: true);
		}
		else
		{
			if (flag && !flag2)
			{
				int num = FavoriteMusicList.IndexOf(musicId);
				if (num != -1)
				{
					FavoriteMusicList.RemoveAt(num);
				}
			}
			RefreshMusicList(MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId());
		}
		AlbumListView.RefreshItems();
	}

	private void OnClickAlbumPlay(MotorcycleAlbumItemGrid itemGrid, int albumId)
	{
		if (SelectAlbumId != albumId)
		{
			AlbumListView?.AttachToIndex(Array.FindIndex(AlbumUiDataList, (IAlbumUiData x) => x.Id == albumId));
			SelectAlbumId = albumId;
		}
		List<int> musicList = GetMusicList(albumId);
		int? num = ((musicList != null && musicList.Count > 0) ? new int?(musicList[0]) : ((int?)null));
		if (num.HasValue && num.Value != 0)
		{
			PlayMusic(num.Value);
		}
		AlbumListView.RefreshItems();
	}

	private void OnClickAlbumItem(MotorcycleAlbumItemGrid itemGrid, int _)
	{
		AlbumListView?.AttachToIndex(itemGrid.GetCurrentShowItemIndex());
	}

	private void OnSelectAlbumItem(int albumId)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		if (StartAlbumIndex.HasValue)
		{
			if (albumId != StartAlbumIndex.Value)
			{
				return;
			}
			StartAlbumIndex = null;
		}
		if (SelectAlbumId == albumId)
		{
			return;
		}
		IReadOnlyList<int> favoriteMusicList = MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList();
		if (SelectAlbumId == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			if (MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum() == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
			{
				MotorcycleMusicPlayerModel.Instance.SetPlayList(new List<int>(favoriteMusicList));
			}
			SaveTempFavoriteMusicList();
		}
		SelectAlbumId = albumId;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "MotorMusicAlbum", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			Array.FindIndex(AlbumUiDataList, (IAlbumUiData x) => x.Id == albumId) + 1,
			AlbumUiDataList.Length
		}));
		RefreshMusicList(albumId, isClick: true, isPlayAnim: false, () =>
		{
			int num2 = MusicUiDataList.FindIndex((IMusicUiData x) => x.Id == MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId());
			int gridIndex = ((num2 != -1) ? num2 : 0);
			if (ScrollView.GetDisplayGridNum() != 0)
			{
				if (!IsItemInViewport(gridIndex))
				{
					ScrollView.ScrollToGridIndex(gridIndex);
				}
				else
				{
					ScrollView.ResetGridController();
				}
				UUIItem grid = ScrollView.GetGrid(gridIndex);
				if (grid != null && Info.Instance.IsInGamepad())
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(grid);
				}
			}
		});
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(SelectAlbumId == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId() && (FavoriteMusicList?.Count ?? 0) >= 2);
		UUIButtonComponent? button = GetButton(26);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(AlbumListView.GetCurrentSelectIndex() < AlbumUiDataList.Length - 1);
			}
		}
		UUIButtonComponent? button2 = GetButton(27);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(AlbumListView.GetCurrentSelectIndex() > 0);
			}
		}
		((ULGUIBehaviour)GetButton(19)).RootUIComp.Get().SetUIActive(SelectAlbumId != MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId());
		IAlbumUiData[] albumUiDataList = AlbumUiDataList;
		foreach (IAlbumUiData obj in albumUiDataList)
		{
			obj.IsSelected = obj.Id == SelectAlbumId;
		}
		AlbumListView?.RefreshItems();
		RefreshTimeLimitSprite(SelectAlbumId);
	}

	private void RefreshCurMusicInfo()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int curPlayMusicId = MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId();
		if (curPlayMusicId != -1)
		{
			Nullable val = PhonographConfig.Instance?.GetMusicById(curPlayMusicId);
			if (val.HasValue)
			{
				UUIText? text = GetText(8);
				PhonographMusic value = val.Value;
				text.ShowTextNew(value.Title);
				TextConfig instance = TextConfig.Instance;
				value = val.Value;
				string multiText = instance.GetMultiText(value.Desc);
				string text2 = ((multiText != null) ? Regex.Replace(multiText, "[\\n]+", " ") : "");
				GetText(10).SetText(text2, true);
				bool flag = !MotorcycleMusicPlayerModel.Instance.GetIsPause();
				GetExtendToggle(16).SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
				bool flag2 = MotorcycleMusicPlayerModel.Instance?.IsMusicFavorite(curPlayMusicId) ?? false;
				GetExtendToggle(14).SetToggleStateForce((EToggleState)(flag2 ? 1 : 0), false, false, false);
				RefreshCurMusicProgress();
			}
		}
	}

	private void RefreshCurMusicProgress()
	{
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		int currentPlayTimeFromAudio = MotorcycleMusicPlayerController.Instance.GetCurrentPlayTimeFromAudio();
		float fillAmount = (float)currentPlayTimeFromAudio / (float)instance.CurrentPlayMusicTotalTime;
		if (instance.CurrentPlayMusicTotalTime == 0)
		{
			fillAmount = 0f;
		}
		GetSprite(12).SetFillAmount(fillAmount);
		GetText(11).SetText(TimeUtil.Instance.GetTimeDataFormat(currentPlayTimeFromAudio), true);
		GetText(13).SetText("/" + TimeUtil.Instance.GetTimeDataFormat(instance.CurrentPlayMusicTotalTime), true);
	}

	private List<int>? GetMusicList(int albumId)
	{
		if (albumId != MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			if (!Album2MusicMap.ContainsKey(albumId))
			{
				return null;
			}
			return Album2MusicMap[albumId];
		}
		return FavoriteMusicList;
	}

	private bool IsFavoriteMusicExpired(int musicId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleMusicPlayerModel model = MotorcycleMusicPlayerModel.Instance;
		if (!model.IsTimeLimitMusic(musicId))
		{
			return false;
		}
		Nullable val = PhonographConfig.Instance?.GetMusicById(musicId);
		if (!val.HasValue)
		{
			return false;
		}
		PhonographMusic value = val.Value;
		int[] albumArray = value.GetAlbumArray();
		if (albumArray == null)
		{
			return false;
		}
		return !Array.Exists(albumArray, (int id) => model.IsAlbumInTimeRange(id));
	}

	private void RefreshMusicList(int albumId, bool isClick = false, bool isPlayAnim = false, Action? onComplete = null)
	{
		List<int> list = (Album2MusicMap.ContainsKey(albumId) ? Album2MusicMap[albumId] : null);
		if (albumId == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			list = ((!isClick) ? FavoriteMusicList : (FavoriteMusicList = new List<int>(MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList())));
			if (list != null)
			{
				List<int> list2 = new List<int>(list.Count);
				foreach (int item2 in list)
				{
					if (!IsFavoriteMusicExpired(item2))
					{
						list2.Add(item2);
					}
				}
				list = list2;
			}
			FavoriteMusicList = list;
			MotorcycleMusicPlayerModel.Instance.SetFavoriteMusicList(list ?? new List<int>());
		}
		if (list == null)
		{
			list = new List<int>();
		}
		List<IMusicUiData> list3 = new List<IMusicUiData>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			int id = list[i];
			list3.Add(new MusicUiData
			{
				Id = id,
				IsFavorite = MotorcycleMusicPlayerModel.Instance.IsMusicFavorite(id)
			});
		}
		MusicUiDataList = list3;
		ScrollView.RefreshByData(list3, keepContentPosition: false, onComplete, isPlayAnim);
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(list3.Count == 0);
		}
	}

	private void RefreshMusicInfoAndList()
	{
		RefreshCurMusicInfo();
		RefreshMusicList(SelectAlbumId);
		AlbumListView.RefreshItems();
	}

	private void OnPlayModeChanged()
	{
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(MotorcycleMusicPlayerDefine.motorMusicPlayModeIcon[MotorcycleMusicPlayerModel.Instance.GetPlayMode()]), GetSprite(21), setSize: false);
	}

	private void OnClickBtnSort()
	{
		if (MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList().Count >= 2)
		{
			MusicSortViewOpenParams param = new MusicSortViewOpenParams
			{
				MusicList = FavoriteMusicList,
				OnCallback = OnSortFinishCallback
			};
			UiManager.Instance.OpenView(EUiViewName.MotorcycleMusicSortView, param);
		}
	}

	private void OnSortFinishCallback(List<int> musicList)
	{
		FavoriteMusicList = musicList;
		RefreshMusicList(SelectAlbumId, isClick: false, isPlayAnim: true);
		if (MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum() == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			MotorcycleMusicPlayerModel.Instance.SetPlayList(new List<int>(FavoriteMusicList));
		}
	}

	private void OnExtendToggleLike(EToggleState toggleState)
	{
		OnClickLikeMusic(MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId());
	}

	private void OnClickBtnBack()
	{
		MotorcycleMusicPlayerController.Instance.QuickPlayMusic(isNext: false);
		RefreshPointerTween();
	}

	private void OnExtendToggleTogPlay(EToggleState toggleState)
	{
		if (MotorcycleMusicPlayerModel.Instance.GetIsPause())
		{
			MotorcycleMusicPlayerController.Instance.ResumeMusic();
		}
		else
		{
			MotorcycleMusicPlayerController.Instance.PauseMusic();
		}
		RefreshPointerTween();
		RefreshMusicInfoAndList();
	}

	private void RefreshPointerTween()
	{
		bool isPause = MotorcycleMusicPlayerModel.Instance.GetIsPause();
		if (isPause == IsPointerPause)
		{
			return;
		}
		IsPointerPause = isPause;
		if (isPause)
		{
			ULGUIPlayTweenComponent? startTweenComp = StartTweenComp;
			if (startTweenComp != null)
			{
				startTweenComp.Stop();
			}
			ULGUIPlayTweenComponent? stopTweenComp = StopTweenComp;
			if (stopTweenComp != null)
			{
				stopTweenComp.Play();
			}
		}
		else
		{
			ULGUIPlayTweenComponent? startTweenComp2 = StartTweenComp;
			if (startTweenComp2 != null)
			{
				startTweenComp2.Play();
			}
			ULGUIPlayTweenComponent? stopTweenComp2 = StopTweenComp;
			if (stopTweenComp2 != null)
			{
				stopTweenComp2.Stop();
			}
		}
	}

	private void OnClickBtnNext()
	{
		MotorcycleMusicPlayerController.Instance.QuickPlayMusic();
		RefreshPointerTween();
	}

	private void OnLongPressNextButton(bool isShortPress)
	{
		UiNavigationNewController.Instance.ResetNavigationFocusForViewWithDirtyCheck();
		AlbumListView?.AttachToNextItem(1);
	}

	private void OnClickBtnNextAlbum()
	{
		UiNavigationNewController.Instance.ResetNavigationFocusForViewWithDirtyCheck();
		AlbumListView?.AttachToNextItem(1);
	}

	private void OnLongPressPreButton(bool isShortPress)
	{
		UiNavigationNewController.Instance.ResetNavigationFocusForViewWithDirtyCheck();
		AlbumListView?.AttachToNextItem(-1);
	}

	private void OnClickBtnPrevAlbum()
	{
		UiNavigationNewController.Instance.ResetNavigationFocusForViewWithDirtyCheck();
		AlbumListView?.AttachToNextItem(-1);
	}

	private void OnClickBtnType()
	{
		EMotorMusicPlayMode eMotorMusicPlayMode = MotorcycleMusicPlayerModel.Instance.GetPlayMode();
		switch (eMotorMusicPlayMode)
		{
		case EMotorMusicPlayMode.Order:
			eMotorMusicPlayMode = EMotorMusicPlayMode.Random;
			break;
		case EMotorMusicPlayMode.Random:
			eMotorMusicPlayMode = EMotorMusicPlayMode.Repeat;
			break;
		case EMotorMusicPlayMode.Repeat:
			eMotorMusicPlayMode = EMotorMusicPlayMode.Order;
			break;
		}
		MotorcycleMusicPlayerModel.Instance.SetCurPlayMode(eMotorMusicPlayMode);
		ScrollingTipsController.Instance.ShowTipsByTextId(MotorcycleMusicPlayerDefine.motorPlayModeName[eMotorMusicPlayMode]);
		OnPlayModeChanged();
	}

	private void OnClickBtnLikeMarkPos()
	{
		AlbumListView?.AttachToIndex(Array.FindIndex(AlbumUiDataList, (IAlbumUiData x) => x.Id == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId()));
	}

	public bool IsItemInViewport(int gridIndex, int tolerance = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollView == null)
		{
			return false;
		}
		if (!ScrollView.IsGridDisplaying(gridIndex))
		{
			return false;
		}
		UUIItem grid = ScrollView.GetGrid(gridIndex);
		if (grid == null)
		{
			return false;
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(20);
		UUIItem val = ((UUIScrollViewComponent)loopScrollViewComponent).ContentUIItem.Get();
		AUIBaseActor viewport = ((UUIScrollViewWithScrollbarComponent)loopScrollViewComponent).GetViewport();
		UUIItem val2 = ((viewport != null) ? viewport.GetUIItem() : null);
		if (val == null || val2 == null)
		{
			return false;
		}
		float anchorOffsetY = grid.GetAnchorOffsetY();
		float height = grid.GetHeight();
		float height2 = val2.GetHeight();
		if (0f - anchorOffsetY < val.GetAnchorOffsetY())
		{
			return false;
		}
		if (0f - anchorOffsetY + height > val.GetAnchorOffsetY() + height2)
		{
			return false;
		}
		return true;
	}
}
