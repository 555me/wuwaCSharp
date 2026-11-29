using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ActivityNamespace.MapTravel.MapTravelSubViewQuest;
using ActivityNamespace.MapTravel.MapTravelSubViewSoarChallenge;
using ActivityNamespace.MapTravel.MapTravelSubViewTravelTask;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MapTravelMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int TxtLevel = 1;

		public const int TexExpProgress = 2;

		public const int TxtExpProgress = 3;

		public const int BtnLevelLeft = 4;

		public const int BtnLevelRight = 5;

		public const int LevelRewardItem = 6;

		public const int LevelRewardLayout = 7;

		public const int LevelRewardGrid = 8;

		public const int LevelTipsItem = 9;

		public const int TxtLevelTips = 10;

		public const int BtnLevelUp = 11;

		public const int PanelActive = 12;

		public const int PanelLock = 13;

		public const int SubView1 = 14;

		public const int SubView2 = 15;

		public const int SubView3 = 16;

		public const int SubView4 = 17;

		public const int SubViewContent = 18;

		public const int TexIcon = 19;

		public const int AniOpen = 20;

		public const int AniClose = 21;

		public const int SpineBook = 22;

		public const int BarEffectRight = 23;

		public const int BarEffectLeft = 24;

		public const int AnchorLeft = 25;

		public const int BgItem = 26;

		public const int SpineItem = 27;
	}

	private class ETweenType
	{
		public const int None = -1;

		public const int SpineScale = 0;

		public const int SpineLocation = 1;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public MapTravelMainView _003C_003E4__this;

		public MapTravelConfig actConfig;

		public EMapTravelSubType type;

		public IMapTravelViewProxy proxy;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public MapTravelMainView _003C_003E4__this;

		public IMapTravelViewProxy proxy;

		internal void _003CCloseSubView_003Eb__1()
		{
			proxy.UiProxy.SetActive(visibility: false);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseSubView_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelMainView _003C_003E4__this;

		private _003C_003Ec__DisplayClass51_0 _003C_003E8__1;

		private EMapTravelSubType _003CcloseViewType_003E5__2;

		private Awaiter<IMapTravelViewProxy?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelMainView mapTravelMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<IMapTravelViewProxy> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0173;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass51_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003CcloseViewType_003E5__2 = mapTravelMainView.SelectedViewType;
					val2 = mapTravelMainView.GetSubViewProxy(_003CcloseViewType_003E5__2).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMapTravelViewProxy>, _003CCloseSubView_003Ed__51>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMapTravelViewProxy result = val2.GetResult();
				_003C_003E8__1.proxy = result;
				if (_003C_003E8__1.proxy != null)
				{
					if (_003C_003E8__1.proxy.UiProxy.NeedDestroySelf)
					{
						mapTravelMainView.SubViewProxyMap.Remove(_003CcloseViewType_003E5__2);
					}
					mapTravelMainView.RefreshMainView();
					UniTask val3 = UniTaskExtensions.ContinueWith(_003C_003E8__1.proxy.UiProxy.PlayCloseSequence(), (Action)(() =>
					{
						_003C_003E8__1.proxy.UiProxy.SetActive(visibility: false);
					}));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseSubView_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_0173;
				}
				goto end_IL_000e;
				IL_0173:
				val.GetResult();
				mapTravelMainView.PlayTween(_003CcloseViewType_003E5__2, isOpen: false);
				((USpineSkeletonComponent)mapTravelMainView.GetSpine(22)).SetSkin(_003C_003E8__1.proxy.SpineSkinName);
				mapTravelMainView.GetSpine(22).SetAnimation(0, EMapTravelAnim.AniClose.ToString(), false).AnimationComplete.Add((Action<UTrackEntry>)playStart);
				mapTravelMainView.CaptionSequencePlayer.PlayLevelSequenceByName("Close");
				mapTravelMainView.UiViewSequence.PlaySequence("AniClose", blockClick: true);
				mapTravelMainView.SelectedViewType = EMapTravelSubType.Main;
				end_IL_000e:;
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
			void playStart(UTrackEntry? _)
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				MapTravelConfig activityConfig = ((_003C_003Ec__DisplayClass51_0)(object)this)._003C_003E4__this.ActivityBaseData.GetActivityConfig();
				((_003C_003Ec__DisplayClass51_0)(object)this)._003C_003E4__this.CaptionComponent.SetTitleByTextIdAndArgNew(activityConfig.GetTabName(0));
				((_003C_003Ec__DisplayClass51_0)(object)this)._003C_003E4__this.CaptionSequencePlayer.PlayLevelSequenceByName("Start");
				if (((_003C_003Ec__DisplayClass51_0)(object)this).proxy.UiProxy.NeedDestroySelf)
				{
					((_003C_003Ec__DisplayClass51_0)(object)this).proxy.UiProxy.Destroy();
				}
			}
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
	private struct _003CCreateSubViewButton_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelMainView mapTravelMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<(EMapTravelSubType, int)>.Enumerator enumerator = new List<(EMapTravelSubType, int)>
					{
						(EMapTravelSubType.TravelTask, 14),
						(EMapTravelSubType.PhantomQuest, 15),
						(EMapTravelSubType.PhantomCollect, 16),
						(EMapTravelSubType.SoarChallenge, 17)
					}.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(EMapTravelSubType, int) current = enumerator.Current;
							EMapTravelSubType item = current.Item1;
							int item2 = current.Item2;
							MapTravelSubViewButton mapTravelSubViewButton = new MapTravelSubViewButton(item);
							list.Add(mapTravelSubViewButton.CreateThenShowByActorAsync(((UActorComponent)mapTravelMainView.GetItem(item2)).GetOwner()));
							mapTravelMainView.SubViewButtonMap[item] = mapTravelSubViewButton;
							mapTravelSubViewButton.SetFunction(mapTravelMainView.OnOpenSubView);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubViewButton_003Ed__26>(ref val2, ref this);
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
	private struct _003CGetSubViewProxy_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IMapTravelViewProxy> _003C_003Et__builder;

		public MapTravelMainView _003C_003E4__this;

		public EMapTravelSubType type;

		private MapTravelSubViewTravelTask _003CsubView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private MapTravelSubViewQuest _003CsubView_003E5__3;

		private MapTravelSubViewPhantomCollect _003CsubView_003E5__4;

		private MapTravelSubViewSoarChallenge _003CsubView_003E5__5;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelMainView mapTravelMainView = _003C_003E4__this;
			IMapTravelViewProxy result;
			try
			{
				UUIItem item;
				UniTask val2;
				Awaiter val;
				MapTravelViewProxy mapTravelViewProxy;
				MapTravelViewProxy mapTravelViewProxy2;
				MapTravelViewProxy mapTravelViewProxy3;
				switch (num)
				{
				default:
				{
					if (!mapTravelMainView.SubViewProxyMap.TryGetValue(type, out IMapTravelViewProxy value))
					{
						item = mapTravelMainView.GetItem(18);
						switch (type)
						{
						case EMapTravelSubType.TravelTask:
							break;
						case EMapTravelSubType.PhantomQuest:
							goto IL_0135;
						case EMapTravelSubType.PhantomCollect:
							goto IL_01fa;
						case EMapTravelSubType.SoarChallenge:
							goto IL_02bf;
						default:
							result = null;
							goto end_IL_000e;
						}
						_003CsubView_003E5__2 = new MapTravelSubViewTravelTask(mapTravelMainView.ActivityBaseData);
						val2 = _003CsubView_003E5__2.CreateByResourceIdAsync("UiItem_TravelMapTask", item);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetSubViewProxy_003Ed__49>(ref val, ref this);
							return;
						}
						goto IL_00e9;
					}
					result = value;
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ae;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0273;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0273:
					val.GetResult();
					mapTravelViewProxy = new MapTravelViewProxy
					{
						Type = type,
						SpineSkinName = "Grey",
						UiProxy = _003CsubView_003E5__4
					};
					mapTravelMainView.SubViewProxyMap[type] = mapTravelViewProxy;
					result = mapTravelViewProxy;
					goto end_IL_000e;
					IL_0135:
					_003CsubView_003E5__3 = new MapTravelSubViewQuest(mapTravelMainView.ActivityBaseData);
					val2 = _003CsubView_003E5__3.CreateByResourceIdAsync("UiItem_TravelMapPhantomTask", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetSubViewProxy_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_01ae;
					IL_02bf:
					_003CsubView_003E5__5 = new MapTravelSubViewSoarChallenge(mapTravelMainView.ActivityBaseData);
					val2 = _003CsubView_003E5__5.CreateByResourceIdAsync("UiItem_TravelMapSoarChallenge", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetSubViewProxy_003Ed__49>(ref val, ref this);
						return;
					}
					break;
					IL_00e9:
					val.GetResult();
					mapTravelViewProxy2 = new MapTravelViewProxy
					{
						Type = type,
						SpineSkinName = "Green",
						UiProxy = _003CsubView_003E5__2
					};
					mapTravelMainView.SubViewProxyMap[type] = mapTravelViewProxy2;
					result = mapTravelViewProxy2;
					goto end_IL_000e;
					IL_01fa:
					_003CsubView_003E5__4 = new MapTravelSubViewPhantomCollect(mapTravelMainView.ActivityBaseData);
					val2 = _003CsubView_003E5__4.CreateByResourceIdAsync("UiItem_TravelMapPhantomCollect", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetSubViewProxy_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_0273;
					IL_01ae:
					val.GetResult();
					mapTravelViewProxy3 = new MapTravelViewProxy
					{
						Type = type,
						SpineSkinName = "Blue",
						UiProxy = _003CsubView_003E5__3
					};
					mapTravelMainView.SubViewProxyMap[type] = mapTravelViewProxy3;
					result = mapTravelViewProxy3;
					goto end_IL_000e;
				}
				val.GetResult();
				MapTravelViewProxy mapTravelViewProxy4 = new MapTravelViewProxy
				{
					Type = type,
					SpineSkinName = "Orange",
					UiProxy = _003CsubView_003E5__5
				};
				mapTravelMainView.SubViewProxyMap[type] = mapTravelViewProxy4;
				result = mapTravelViewProxy4;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelMainView mapTravelMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b6;
				}
				mapTravelMainView.ActivityBaseData = mapTravelMainView.OpenParam as ActivityMapTravelData;
				if (mapTravelMainView.ActivityBaseData != null)
				{
					List<UniTask> list = new List<UniTask>();
					mapTravelMainView.CaptionComponent = new PopupCaptionItem();
					list.Add(mapTravelMainView.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)mapTravelMainView.GetItem(0)).GetOwner()));
					mapTravelMainView.CaptionComponent.SetCloseCallBack(mapTravelMainView.CloseButtonClicked);
					mapTravelMainView.CaptionSequencePlayer = new LevelSequencePlayer(mapTravelMainView.GetItem(0));
					mapTravelMainView.PanelLock = new FunctionalPanelConditionLock();
					list.Add(mapTravelMainView.PanelLock.CreateByActorAsync(((UActorComponent)mapTravelMainView.GetItem(13)).GetOwner()));
					mapTravelMainView.PanelActivate = new FunctionalPanelConditionActivate();
					list.Add(mapTravelMainView.PanelActivate.CreateByActorAsync(((UActorComponent)mapTravelMainView.GetItem(12)).GetOwner()));
					mapTravelMainView.LevelUpButton = new ActivityButtonItem();
					list.Add(mapTravelMainView.LevelUpButton.CreateByActorAsync(((UActorComponent)mapTravelMainView.GetItem(11)).GetOwner()));
					mapTravelMainView.LevelUpButton.SetFunction(mapTravelMainView.OnClickedLevelUpButton);
					list.Add(mapTravelMainView.CreateSubViewButton());
					mapTravelMainView.LevelRewardLayout = new GenericLayout<ActivitySmallItemGrid, IItemGridData>((UUILayoutBase)(object)mapTravelMainView.GetMultiTemplateLayout(7), () => new ActivitySmallItemGrid());
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01b6;
				}
				goto end_IL_000e;
				IL_01b6:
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
	private struct _003CStartSubView_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelMainView _003C_003E4__this;

		public EMapTravelSubType type;

		private _003C_003Ec__DisplayClass50_0 _003C_003E8__1;

		private Awaiter<IMapTravelViewProxy?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelMainView mapTravelMainView = _003C_003E4__this;
			try
			{
				Awaiter<IMapTravelViewProxy> val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass50_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.type = type;
					mapTravelMainView.SelectedViewType = _003C_003E8__1.type;
					val = mapTravelMainView.GetSubViewProxy(_003C_003E8__1.type).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMapTravelViewProxy>, _003CStartSubView_003Ed__50>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMapTravelViewProxy result = val.GetResult();
				_003C_003E8__1.proxy = result;
				if (_003C_003E8__1.proxy != null)
				{
					_003C_003E8__1.actConfig = mapTravelMainView.ActivityBaseData.GetActivityConfig();
					mapTravelMainView.SetTextureShowUntilLoaded(_003C_003E8__1.actConfig.GetTabIcon((int)_003C_003E8__1.type), mapTravelMainView.GetTexture(19));
					mapTravelMainView.PlayTween(_003C_003E8__1.type, isOpen: true);
					((USpineSkeletonComponent)mapTravelMainView.GetSpine(22)).SetSkin(_003C_003E8__1.proxy.SpineSkinName);
					mapTravelMainView.GetSpine(22).SetAnimation(0, EMapTravelAnim.AniOpen.ToString(), false).AnimationComplete.Add((Action<UTrackEntry>)playStart);
					mapTravelMainView.CaptionSequencePlayer.PlayLevelSequenceByName("Close");
					mapTravelMainView.UiViewSequence.PlaySequence("AniOpen", blockClick: true);
				}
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
			void playStart(UTrackEntry? entry)
			{
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				((_003C_003Ec__DisplayClass50_0)(object)this)._003C_003E4__this.CaptionComponent.SetTitleByTextIdAndArgNew(((_003C_003Ec__DisplayClass50_0)(object)this).actConfig.GetTabName((int)((_003C_003Ec__DisplayClass50_0)(object)this).type));
				((_003C_003Ec__DisplayClass50_0)(object)this)._003C_003E4__this.CaptionSequencePlayer.PlayLevelSequenceByName("Start");
				((_003C_003Ec__DisplayClass50_0)(object)this).proxy.UiProxy.SetActive(visibility: true);
				((_003C_003Ec__DisplayClass50_0)(object)this).proxy.UiProxy.PlayStartSequence();
			}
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

	private const float SPINE_PLAY_TIME_SCALE = 1.5f;

	private readonly int[] openTweenGroupDefine = new int[4] { 0, -1, -1, 1 };

	private readonly int[] closeTweenGroupDefine = new int[4] { 1, -1, 0, -1 };

	private const int SPINE_LAYER_WIDTH = 2520;

	private PopupCaptionItem? CaptionComponent;

	private LevelSequencePlayer? CaptionSequencePlayer;

	private GenericLayout<ActivitySmallItemGrid, IItemGridData>? LevelRewardLayout;

	private FunctionalPanelConditionLock? PanelLock;

	private FunctionalPanelConditionActivate? PanelActivate;

	private ActivityButtonItem? LevelUpButton;

	private readonly Dictionary<EMapTravelSubType, MapTravelSubViewButton> SubViewButtonMap = new Dictionary<EMapTravelSubType, MapTravelSubViewButton>();

	protected readonly Dictionary<EMapTravelSubType, IMapTravelViewProxy> SubViewProxyMap = new Dictionary<EMapTravelSubType, IMapTravelViewProxy>();

	protected ActivityMapTravelData ActivityBaseData;

	private EMapTravelSubType SelectedViewType;

	private int SelectedLevel = -1;

	private bool NeedLevelUp;

	private int CurrentRewardSoarStrengthCount;

	private FRotator EffectRotator = new FRotator(0f, 0f, 0f);

	protected float BgOffset;

	protected float BgScale = 1f;

	protected Nullable BgLocation;

	protected override void OnRegisterComponent()
	{
		int num = 28;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickedPreLevelButton));
		num++;
		span2[num] = (5, new Action(OnClickedNextLevelButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSubViewButton_003Ed__26))]
	private UniTask CreateSubViewButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSubViewButton_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSubViewButton_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		LevelUpButton.SetRedDotVisible(bVisible: true);
		SelectedLevel = ActivityBaseData.TravelLevel;
		MapTravelConfig activityConfig = ActivityBaseData.GetActivityConfig();
		CaptionComponent.SetTitleByTextIdAndArgNew(activityConfig.GetTabName(0));
		GetSpine(22).SetTimeScale(1.5f);
		UUIItem item = GetItem(25);
		UUIItem item2 = GetItem(27);
		FVector val = ((USceneComponent)item2).K2_GetComponentLocation();
		BgOffset = Math.Abs(((USceneComponent)item).K2_GetComponentLocation().X - val.X);
		int num = 2520;
		BgScale = (BgOffset + (float)num) / (float)num * ((USceneComponent)item2).K2_GetComponentScale().X;
		BgLocation = ((USceneComponent)GetItem(27)).K2_GetComponentLocation();
		BgLocation = new FVector(((USceneComponent)item).K2_GetComponentLocation().X, val.Y, ((USceneComponent)item).K2_GetComponentLocation().Z);
	}

	protected override void OnBeforeShow()
	{
		RefreshMainView();
	}

	protected override void OnBeforeDestroy()
	{
		BgLocation = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnRewardViewClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnRewardViewClose));
	}

	private void RefreshMainView()
	{
		RefreshExpComponent(SelectedLevel);
		RefreshSubViewButton();
	}

	private void CloseButtonClicked()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedViewType == EMapTravelSubType.Main)
		{
			CloseMe();
		}
		else
		{
			CloseSubView();
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "LevelChange")
		{
			RefreshExpComponent(SelectedLevel);
		}
	}

	private void RefreshExpComponent(int level)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = level < ActivityBaseData.TravelLevel;
		if (level < ActivityBaseData.TravelLevel)
		{
			SetPerformanceFinishedLevel(level);
		}
		else if (level == ActivityBaseData.TravelLevel)
		{
			SetPerformanceCurrentLevel(level);
		}
		else
		{
			SetPerformanceUnFinishedLevel(level);
		}
		IMapTravelLevelData mapTravelLevelData = ActivityBaseData.TravelLevelData[level];
		MapLevelExp value = ActivityMapTravelConfig.Instance.GetLevelExpConfig(mapTravelLevelData.Id).Value;
		GetText(1).SetText(level.ToString(), true);
		CurrentRewardSoarStrengthCount = 0;
		int? intConfig = ConfigCommonParamById.GetIntConfig("FlyStrengthItemId");
		List<TItem> obj = ((value.RewardDropId > 0) ? RewardConfig.Instance.GetDropPackagePreviewItemList(value.RewardDropId) : new List<TItem>());
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem item2 in obj)
		{
			ItemGridData item = new ItemGridData
			{
				Item = item2,
				HasClaimed = flag
			};
			list.Add(item);
			if (item2.ItemData.ItemId == intConfig)
			{
				CurrentRewardSoarStrengthCount++;
			}
		}
		LevelRewardLayout.RefreshByData(list);
		GetItem(6).SetUIActive(list.Count > 0);
		GetItem(9).SetUIActive(!StringUtils.IsEmpty(value.TipsLock));
		if (!StringUtils.IsEmpty(value.TipsLock))
		{
			string textStringId = (flag ? value.TipsDone : value.TipsLock);
			LguiUtil.Instance.SetLocalTextNew(GetText(10), textStringId);
		}
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(level > 0);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(level < ActivityBaseData.MaxTravelLevel);
	}

	private void SetLevelProgress(int current, int target)
	{
		SetBarProgress((float)current / (float)target);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "MapTravelExpYellow_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { current, target }));
		((UUIItem)GetText(3)).SetUIActive(true);
	}

	private void SetBarProgress(float percent)
	{
		float num = MathUtils.Instance.Clamp(percent, 0f, 1f);
		GetTexture(2).SetFillAmount(num);
		float yaw = (1f - num) * 360f;
		EffectRotator.Yaw = yaw;
		GetItem(24).SetUIActive(num > 0.5f);
		GetItem(23).SetUIRelativeRotation(ref EffectRotator);
		GetItem(24).SetUIRelativeRotation(ref EffectRotator);
	}

	private void SetPerformanceFinishedLevel(int level)
	{
		IMapTravelLevelData mapTravelLevelData = ActivityBaseData.TravelLevelData[level];
		int targetExp = mapTravelLevelData.TargetExp;
		int targetExp2 = mapTravelLevelData.TargetExp;
		SetLevelProgress(targetExp, targetExp2);
		PanelLock.SetUiActive(visibility: false);
		PanelActivate.SetUiActive(visibility: true);
		LevelUpButton.SetUiActive(visibility: false);
		PanelActivate.SetTextByTextId("MapTravelReward_Get");
	}

	private void SetPerformanceCurrentLevel(int level)
	{
		bool flag = ActivityBaseData.MaxTravelLevel == level;
		bool flag2 = !flag && ActivityBaseData.CanTravelLevelUp();
		int currentExp = ActivityBaseData.GetCurrentExp();
		int currentTargetExp = ActivityBaseData.GetCurrentTargetExp();
		if (flag)
		{
			SetBarProgress(1f);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "MapTravelLevelMaxYellow_Text");
			((UUIItem)GetText(3)).SetUIActive(true);
		}
		else
		{
			SetLevelProgress(currentExp, currentTargetExp);
		}
		PanelLock.SetUiActive(!flag && !flag2);
		PanelLock.SetTextByTextId("PrefabTextItem_2462272635_Text");
		PanelActivate.SetUiActive(flag);
		LevelUpButton.SetUiActive(flag2);
		if (flag)
		{
			PanelActivate.SetTextByTextId("MapTravelLv_Max");
		}
		if (flag2)
		{
			UiViewSequence.PlaySequence("PreLevelUp");
		}
	}

	private void SetPerformanceUnFinishedLevel(int level)
	{
		IMapTravelLevelData mapTravelLevelData = ActivityBaseData.TravelLevelData[level];
		bool flag = ActivityBaseData.MaxTravelLevel == level;
		int current = 0;
		int target = (flag ? mapTravelLevelData.AccumulateExp : mapTravelLevelData.TargetExp);
		if (flag)
		{
			SetBarProgress(0f);
			((UUIItem)GetText(3)).SetUIActive(false);
		}
		else
		{
			SetLevelProgress(current, target);
		}
		PanelLock.SetUiActive(visibility: true);
		PanelLock.SetTextByTextId("MapTravelLevelOverUp_Text");
		PanelActivate.SetUiActive(visibility: false);
		LevelUpButton.SetUiActive(visibility: false);
	}

	private void OnClickedPreLevelButton()
	{
		SelectedLevel--;
		UiViewSequence.PlaySequence("SwitchLeft", blockClick: true);
	}

	private void OnClickedNextLevelButton()
	{
		SelectedLevel++;
		UiViewSequence.PlaySequence("SwitchRight", blockClick: true);
	}

	private void OnClickedLevelUpButton()
	{
		ActivityMapTravelController.Instance.RequestMapTravelLevelUp((bool success) =>
		{
			NeedLevelUp = success;
		});
	}

	private void LevelUp()
	{
		if (NeedLevelUp)
		{
			UiViewSequence.PlaySequence("LevelUp");
			SelectedLevel++;
			RefreshExpComponent(SelectedLevel);
			RefreshSubViewButton();
		}
	}

	private void OnRewardViewClose(EUiViewName viewName, int ViewId)
	{
		if (SelectedViewType != EMapTravelSubType.Main)
		{
			return;
		}
		if (viewName == EUiViewName.CommonRewardView)
		{
			if (CurrentRewardSoarStrengthCount > 0)
			{
				OpenSoarStrengthView();
			}
			else
			{
				LevelUp();
			}
		}
		if (viewName == EUiViewName.RoleLevelUpSuccessAttributeView)
		{
			LevelUp();
		}
	}

	private void OpenSoarStrengthView()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		int value = ConfigCommonParamById.GetIntConfig("FlyStrengthItemId").Value;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(value);
		if (!itemConfig.HasValue)
		{
			return;
		}
		ItemInfo value2 = itemConfig.Value;
		if (value2.ParametersLength == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		value2 = itemConfig.Value;
		if (num2 < value2.ParametersLength)
		{
			value2 = itemConfig.Value;
			DicIntInt value3 = value2.Parameters(num2).Value;
			num = value3.Value;
		}
		if (num == 0)
		{
			return;
		}
		Nullable config = ConfigPropRewardConfById.GetConfig(num, true);
		if (!config.HasValue)
		{
			return;
		}
		float num3 = 0f;
		int num4 = 0;
		while (true)
		{
			int num5 = num4;
			PropRewardConf value4 = config.Value;
			if (num5 >= value4.PropsLength)
			{
				break;
			}
			value4 = config.Value;
			ConfigPropValue value5 = value4.Props(num4).Value;
			if (value5.Id == 10)
			{
				num3 = value5.Value;
				break;
			}
			num4++;
		}
		if (num3 != 0f)
		{
			num3 *= (float)CurrentRewardSoarStrengthCount;
			ActivityMapTravelController.Instance.OpenSoarStrengthView(num3);
		}
	}

	private void RefreshSubViewButton()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		MapTravelConfig activityConfig = ActivityBaseData.GetActivityConfig();
		foreach (var (eMapTravelSubType2, mapTravelSubViewButton2) in SubViewButtonMap)
		{
			(int, int) typeProgress = ActivityBaseData.GetTypeProgress(eMapTravelSubType2);
			int item = typeProgress.Item1;
			int item2 = typeProgress.Item2;
			double value = Math.Ceiling((float)item / (float)item2 * 100f);
			mapTravelSubViewButton2.SetProgressText($"{value}%");
			mapTravelSubViewButton2.SetProgressTextChangeColor(item != item2);
			mapTravelSubViewButton2.SetNameTextId(activityConfig.GetTabName((int)eMapTravelSubType2));
			bool typeRedDotState = ActivityBaseData.GetTypeRedDotState(eMapTravelSubType2);
			bool typeNewState = ActivityBaseData.GetTypeNewState(eMapTravelSubType2);
			mapTravelSubViewButton2.SetItemNew(!typeRedDotState & typeNewState);
			mapTravelSubViewButton2.RefreshRedDot(typeRedDotState);
			mapTravelSubViewButton2.SetItemDone(item == item2);
		}
	}

	protected void OnOpenSubView(EMapTravelSubType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		StartSubView(type);
	}

	[AsyncStateMachine(typeof(_003CGetSubViewProxy_003Ed__49))]
	private UniTask<IMapTravelViewProxy?> GetSubViewProxy(EMapTravelSubType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSubViewProxy_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IMapTravelViewProxy>.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSubViewProxy_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartSubView_003Ed__50))]
	private UniTask StartSubView(EMapTravelSubType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartSubView_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartSubView_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseSubView_003Ed__51))]
	private UniTask CloseSubView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseSubView_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseSubView_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayTween(EMapTravelSubType type, bool isOpen)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = ((UActorComponent)(isOpen ? GetItem(20) : GetItem(21))).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>(val.Num());
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			list.Add((ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null));
		}
		int[] array = (isOpen ? openTweenGroupDefine : closeTweenGroupDefine);
		for (int j = 0; j < list.Count; j++)
		{
			ULGUIPlayTweenComponent val3 = list[j];
			switch (array[j])
			{
			case 1:
			{
				ULGUIPlayTween playTween2 = val3.GetPlayTween();
				ULGUIPlayTween_Vector3 tween2 = (ULGUIPlayTween_Vector3)(object)((playTween2 is ULGUIPlayTween_Vector3) ? playTween2 : null);
				FVector location = ((USceneComponent)SubViewButtonMap[type].GetIconItem()).K2_GetComponentLocation();
				if (isOpen)
				{
					SetTweenLocation(tween2, location, isFrom: true);
					SetTweenLocation(tween2, BgLocation.Value, isFrom: false);
				}
				else
				{
					SetTweenLocation(tween2, BgLocation.Value, isFrom: true);
					SetTweenLocation(tween2, location, isFrom: false);
				}
				break;
			}
			case 0:
			{
				ULGUIPlayTween playTween = val3.GetPlayTween();
				ULGUIPlayTween_Vector3 tween = (ULGUIPlayTween_Vector3)(object)((playTween is ULGUIPlayTween_Vector3) ? playTween : null);
				SetTweenLocation(tween, new FVector(BgScale, BgScale, BgScale), !isOpen);
				break;
			}
			}
			val3.Stop();
			val3.Play();
		}
	}

	private void SetTweenLocation(ULGUIPlayTween_Vector3 tween, FVector location, bool isFrom)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (isFrom)
		{
			tween.from = location;
		}
		else
		{
			tween.to = location;
		}
	}
}
