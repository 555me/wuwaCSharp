using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoEnvironmentPanel : PhotoDetailPanelBase
{
	private enum EComponents
	{
		ItemSubTabMenu,
		ScrollWeatherPanel,
		ItemTimeSet,
		LayoutWeather,
		LayoutWindDirection,
		ItemWindStrength,
		ItemAtmospherePanel,
		LoopScrollAtmosphere,
		ItemAtmosphereTemplate,
		ItemAtmosphereStrength,
		ItemTabLockPanel,
		TextTabLockTips,
		ItemSubTabLockPanel,
		TextSubTabLockTips,
		ItemSliderPanel,
		ItemEmptyPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoEnvironmentPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoEnvironmentPanel CS_0024_003C_003E8__locals31 = _003C_003E4__this;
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
						goto IL_0259;
					}
					CS_0024_003C_003E8__locals31.SubTabPanel = new PhotoSubTabPanel();
					CS_0024_003C_003E8__locals31.SubTabPanel.OnSubTabClick = (PhotoSubTab data) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						CS_0024_003C_003E8__locals31.OnSubTabClick(data);
					};
					CS_0024_003C_003E8__locals31.WeatherLayout = new GenericLayout<PhotoWeatherItem, PhotoWeatherData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals31.GetGridLayout(3), CS_0024_003C_003E8__locals31.CreateWeatherItem);
					CS_0024_003C_003E8__locals31.WindLayout = new GenericLayout<PhotoWindItem, PhotoWindDirection>((UUILayoutBase)(object)CS_0024_003C_003E8__locals31.GetGridLayout(4), CS_0024_003C_003E8__locals31.CreateWindItem);
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals31.GetLoopScrollViewComponent(7);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(8)).GetOwner();
					CS_0024_003C_003E8__locals31.AtmosphereScroll = new LoopScrollView<PhotoAtmosphereItem, PhotoAtmosphere>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals31.CreateAtmosphereItem);
					CS_0024_003C_003E8__locals31.TimeSetItem = new PhotoTimeSetItem();
					CS_0024_003C_003E8__locals31.WindStrengthItem = new PhotoEnvStrengthItem();
					CS_0024_003C_003E8__locals31.AtmosphereStrengthItem = new PhotoEnvStrengthItem();
					CS_0024_003C_003E8__locals31.WindStrengthItem.OnStrengthChanged = CS_0024_003C_003E8__locals31.OnWindStrengthChanged;
					CS_0024_003C_003E8__locals31.AtmosphereStrengthItem.OnStrengthChanged = CS_0024_003C_003E8__locals31.OnAtmosphereStrengthChanged;
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						CS_0024_003C_003E8__locals31.SubTabPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals31.TimeSetItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals31.WindStrengthItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(5)).GetOwner()),
						CS_0024_003C_003E8__locals31.AtmosphereStrengthItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(9)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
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
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals31.GetScrollViewWithScrollbar(1);
				if (scrollViewWithScrollbar != null)
				{
					((ULGUIBehaviour)scrollViewWithScrollbar).OnLateUpdate.Bind((Action<float>)CS_0024_003C_003E8__locals31.OnLateTick);
				}
				val2 = CS_0024_003C_003E8__locals31.RefreshSubTabList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_0259;
				IL_0259:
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
	private struct _003CRefreshAtmosphereList_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoEnvironmentPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoEnvironmentPanel photoEnvironmentPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoEnvironmentPanel.AtmosphereDataList = new List<PhotoAtmosphere>();
					IReadOnlyList<PhotoAtmosphere> configList = ConfigPhotoAtmosphereAll.GetConfigList(true);
					if (configList != null)
					{
						photoEnvironmentPanel.AtmosphereDataList.AddRange(configList);
						photoEnvironmentPanel.AtmosphereDataList.Sort((PhotoAtmosphere a, PhotoAtmosphere b) => a.Id - b.Id);
					}
					UniTask val = photoEnvironmentPanel.AtmosphereScroll.RefreshByDataAsync(photoEnvironmentPanel.AtmosphereDataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAtmosphereList_003Ed__33>(ref val2, ref this);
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
				photoEnvironmentPanel.SelectCurAtmosphere();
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
	private struct _003CRefreshSubTabList_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoEnvironmentPanel _003C_003E4__this;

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
			PhotoEnvironmentPanel photoEnvironmentPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdataList_003E5__2 = new List<PhotoSubTab>();
					Nullable photoTabConfigByType = PhotographConfig.Instance.GetPhotoTabConfigByType(4);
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
					UniTask val = photoEnvironmentPanel.SubTabPanel.RefreshByDataAsync(_003CdataList_003E5__2, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubTabList_003Ed__21>(ref val2, ref this);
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
					photoEnvironmentPanel.OnSubTabClick(_003CdataList_003E5__2[0], playSwitchAnim: false);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshWeatherList_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoEnvironmentPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			PhotoEnvironmentPanel photoEnvironmentPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (photoEnvironmentPanel.WeatherDataList.Count == 0)
					{
						photoEnvironmentPanel.WeatherDataList = photoEnvironmentPanel.BuildWeatherDataList();
					}
					UniTask val = photoEnvironmentPanel.WeatherLayout.RefreshByDataAsync(photoEnvironmentPanel.WeatherDataList, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshWeatherList_003Ed__23>(ref val2, ref this);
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
				photoEnvironmentPanel.SelectCurWeather();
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
	private struct _003CRefreshWindList_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoEnvironmentPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoEnvironmentPanel photoEnvironmentPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoEnvironmentPanel.WindDataList = new List<PhotoWindDirection>();
					IReadOnlyList<PhotoWindDirection> configList = ConfigPhotoWindDirectionAll.GetConfigList(true);
					if (configList != null)
					{
						photoEnvironmentPanel.WindDataList.AddRange(configList);
						photoEnvironmentPanel.WindDataList.Sort((PhotoWindDirection a, PhotoWindDirection b) => a.Id - b.Id);
					}
					UniTask val = photoEnvironmentPanel.WindLayout.RefreshByDataAsync(photoEnvironmentPanel.WindDataList, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshWindList_003Ed__27>(ref val2, ref this);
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
				photoEnvironmentPanel.SelectCurWind();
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

	private PhotoSubTabPanel? SubTabPanel;

	private GenericLayout<PhotoWeatherItem, PhotoWeatherData>? WeatherLayout;

	private GenericLayout<PhotoWindItem, PhotoWindDirection>? WindLayout;

	private LoopScrollView<PhotoAtmosphereItem, PhotoAtmosphere>? AtmosphereScroll;

	private PhotoTimeSetItem? TimeSetItem;

	private PhotoEnvStrengthItem? WindStrengthItem;

	private PhotoEnvStrengthItem? AtmosphereStrengthItem;

	private List<PhotoWeatherData> WeatherDataList = new List<PhotoWeatherData>();

	private List<PhotoWindDirection> WindDataList = new List<PhotoWindDirection>();

	private List<PhotoAtmosphere> AtmosphereDataList = new List<PhotoAtmosphere>();

	private bool NeedScrollToEndOnLateTick;

	protected override int TabLockPanelIndex => 10;

	protected override int SubTabLockPanelIndex => 12;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIGridLayout)),
			(4, typeof(UUIGridLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUILoopScrollViewComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void RefreshDetail()
	{
		TimeSetItem?.Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (scrollViewWithScrollbar != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)scrollViewWithScrollbar).OnLateUpdate).Unbind();
		}
		base.OnBeforeDestroy();
	}

	private void OnLateTick(float _)
	{
		if (NeedScrollToEndOnLateTick)
		{
			NeedScrollToEndOnLateTick = false;
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
			if (scrollViewWithScrollbar != null)
			{
				scrollViewWithScrollbar.ScrollToEnd();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshSubTabList_003Ed__21))]
	private UniTask RefreshSubTabList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubTabList_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubTabList_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowSubTabContent(EPhotoEnvironmentSubTabType subTabType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = subTabType == EPhotoEnvironmentSubTabType.Weather;
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(flag);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (flag)
		{
			UniTaskExtensions.Forget(RefreshWeatherList());
			UniTaskExtensions.Forget(RefreshWindList());
		}
		else
		{
			UniTaskExtensions.Forget(RefreshAtmosphereList());
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshWeatherList_003Ed__23))]
	private UniTask RefreshWeatherList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshWeatherList_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshWeatherList_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectCurWeather()
	{
		if (WeatherDataList.Count == 0)
		{
			return;
		}
		int currentId = GetEffectComponent()?.GetCurrentWeatherId() ?? 0;
		int num = ((currentId > 0) ? WeatherDataList.FindIndex((PhotoWeatherData d) => d.WeatherId == currentId) : (-1));
		if (num < 0)
		{
			num = WeatherDataList.FindIndex((PhotoWeatherData d) => d.IsDefault);
		}
		WeatherLayout?.SelectGridProxy((num >= 0) ? num : 0);
	}

	private List<PhotoWeatherData> BuildWeatherDataList()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		List<PhotoWeatherData> list = new List<PhotoWeatherData>();
		list.Add(new PhotoWeatherData());
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		if (!areaInfo.HasValue)
		{
			return list;
		}
		Area value = areaInfo.Value;
		Nullable config = ConfigWeatherLibById.GetConfig(value.WeatherGroupId, true);
		if (!config.HasValue)
		{
			return list;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			WeatherLib value2 = config.Value;
			if (num2 >= value2.PhotoWeatherLength)
			{
				break;
			}
			value2 = config.Value;
			int num3 = value2.PhotoWeather(num);
			Nullable config2 = ConfigWeatherById.GetConfig(num3, true);
			if (config2.HasValue)
			{
				Weather value3 = config2.Value;
				Nullable config3 = ConfigPhotoWeatherById.GetConfig(value3.PhotoWeatherType, true);
				if (config3.HasValue)
				{
					list.Add(new PhotoWeatherData(num3, config3.Value));
				}
			}
			num++;
		}
		return list;
	}

	private void OnWeatherClick(int gridIndex)
	{
		if (gridIndex >= 0 && gridIndex < WeatherDataList.Count)
		{
			WeatherLayout?.SelectGridProxy(gridIndex);
			PhotoWeatherData photoWeatherData = WeatherDataList[gridIndex];
			ViewModel.CurrentWeatherId = photoWeatherData.WeatherId;
			GetEffectComponent()?.SelectWeather(photoWeatherData.WeatherId, photoWeatherData.IsDefault);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshWindList_003Ed__27))]
	private UniTask RefreshWindList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshWindList_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshWindList_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectCurWind()
	{
		if (WindDataList.Count == 0)
		{
			return;
		}
		int currentId = GetEffectComponent()?.GetCurrentWindId() ?? 0;
		int num = ((currentId > 0) ? WindDataList.FindIndex((PhotoWindDirection d) => d.Id == currentId) : (-1));
		if (num < 0)
		{
			num = WindDataList.FindIndex((PhotoWindDirection d) => d.IsDefault);
		}
		OnWindClick((num >= 0) ? num : 0);
	}

	private void OnWindClick(int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (gridIndex >= 0 && gridIndex < WindDataList.Count)
		{
			WindLayout?.SelectGridProxy(gridIndex);
			PhotoWindDirection val = WindDataList[gridIndex];
			bool isDefault = val.IsDefault;
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(!isDefault);
			}
			int num = GetEffectComponent()?.SelectWind(val.Id, val.Direction, val.DefaultStrength, isDefault) ?? val.DefaultStrength;
			ViewModel.CurrentWindId = val.Id;
			ViewModel.CurrentWindStrength = ((!isDefault) ? num : 0);
			if (!isDefault)
			{
				WindStrengthItem?.SetStrength(num, val.DefaultStrength);
				NeedScrollToEndOnLateTick = true;
			}
		}
	}

	private void OnWindStrengthChanged(float value)
	{
		GetEffectComponent()?.SetWindStrength((int)value);
		ViewModel.CurrentWindStrength = (int)value;
	}

	private void OnAtmosphereStrengthChanged(float value)
	{
		GetEffectComponent()?.SetAtmosphereStrength((int)value);
		ViewModel.CurrentAtmosphereStrength = (int)value;
	}

	private PhotoCameraEffectComponent? GetEffectComponent()
	{
		return PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraEffectComponent>(EPhotoCameraComponent.Effect);
	}

	[AsyncStateMachine(typeof(_003CRefreshAtmosphereList_003Ed__33))]
	private UniTask RefreshAtmosphereList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAtmosphereList_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAtmosphereList_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectCurAtmosphere()
	{
		if (AtmosphereDataList.Count == 0)
		{
			return;
		}
		int currentId = GetEffectComponent()?.GetCurrentAtmosphereId() ?? 0;
		int num = ((currentId > 0) ? AtmosphereDataList.FindIndex((PhotoAtmosphere d) => d.Id == currentId) : (-1));
		if (num < 0)
		{
			num = AtmosphereDataList.FindIndex((PhotoAtmosphere d) => d.IsDefault);
		}
		OnAtmosphereClick((num >= 0) ? num : 0);
	}

	private void OnAtmosphereClick(int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (gridIndex >= 0 && gridIndex < AtmosphereDataList.Count)
		{
			AtmosphereScroll?.SelectGridProxy(gridIndex);
			PhotoAtmosphere val = AtmosphereDataList[gridIndex];
			bool isDefault = val.IsDefault;
			UUIItem? item = GetItem(15);
			if (item != null)
			{
				item.SetUIActive(isDefault);
			}
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(!isDefault);
			}
			int num = GetEffectComponent()?.SelectAtmosphere(val.Id, (EPhotoClusterEffectType)val.EffectType, val.DefaultStrength, isDefault) ?? val.DefaultStrength;
			ViewModel.CurrentAtmosphereId = val.Id;
			ViewModel.CurrentAtmosphereStrength = ((!isDefault) ? num : 0);
			if (!isDefault)
			{
				AtmosphereStrengthItem?.SetStrength(num, val.DefaultStrength);
			}
		}
	}

	private PhotoWeatherItem CreateWeatherItem()
	{
		return new PhotoWeatherItem
		{
			OnWeatherClick = OnWeatherClick
		};
	}

	private PhotoWindItem CreateWindItem()
	{
		return new PhotoWindItem
		{
			OnWindClick = OnWindClick
		};
	}

	private PhotoAtmosphereItem CreateAtmosphereItem()
	{
		return new PhotoAtmosphereItem
		{
			OnAtmosphereClick = OnAtmosphereClick
		};
	}

	private void OnSubTabClick(PhotoSubTab data, bool playSwitchAnim = true)
	{
		SubTabPanel?.SelectByKey(data.Id);
		SetSubTabId(data.Id, playSwitchAnim);
		ShowSubTabContent((EPhotoEnvironmentSubTabType)data.Type);
	}
}
