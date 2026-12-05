using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhonographView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int AlbumVerticalLayout = 1;

		public const int AlbumItem = 2;

		public const int TxtAlbumName = 3;

		public const int MusicVerticalLayout = 4;

		public const int MusicItem = 5;

		public const int TxtAlbumTitle = 6;

		public const int BtnSetBgMusic = 7;

		public const int TxtDescription = 8;

		public const int TxtMusicNum = 9;

		public const int TxtSwitchBtn = 10;

		public const int ScrollView = 11;

		public const int BtnTimeLimit = 12;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnClickAlbumItem_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

			private Awaiter<float[]> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_0087: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals9 = _003C_003E4__this;
				try
				{
					Awaiter<float[]> val;
					if (num != 0)
					{
						List<UniTask<float>> list = new List<UniTask<float>>();
						List<int>.Enumerator enumerator = CS_0024_003C_003E8__locals9.filterList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								list.Add(PhonographModel.Instance.GetMusicDuration(current));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val = UniTask.WhenAll<float>((IEnumerable<UniTask<float>>)list).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<float[]>, _003C_003COnClickAlbumItem_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					float[] result = val.GetResult();
					List<IPhonographMusicItemData> list2 = new List<IPhonographMusicItemData>();
					for (int i = 0; i < CS_0024_003C_003E8__locals9.filterList.Count; i++)
					{
						list2.Add(new PhonographMusicItemData
						{
							Id = CS_0024_003C_003E8__locals9.filterList[i],
							Duration = result[i]
						});
					}
					CS_0024_003C_003E8__locals9._003C_003E4__this.MusicGenericLayout.RefreshByData(list2, () =>
					{
						if (CS_0024_003C_003E8__locals9.selectIndex != -1)
						{
							CS_0024_003C_003E8__locals9._003C_003E4__this.MusicGenericLayout.SelectGridProxy(CS_0024_003C_003E8__locals9.selectIndex);
							CS_0024_003C_003E8__locals9._003C_003E4__this.RefreshMusicInfo(PhonographModel.Instance.CurrentSelectMusicId);
						}
						UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals9._003C_003E4__this.GetScrollViewWithScrollbar(11);
						if (scrollViewWithScrollbar != null)
						{
							((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
						}
					}, playGridAnim: true);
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

		public List<int> filterList;

		public PhonographView _003C_003E4__this;

		public int selectIndex;

		public Action _003C_003E9__2;

		[AsyncStateMachine(typeof(_003C_003COnClickAlbumItem_003Eb__1_003Ed))]
		internal UniTask _003COnClickAlbumItem_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickAlbumItem_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickAlbumItem_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal void _003COnClickAlbumItem_003Eb__2()
		{
			if (selectIndex != -1)
			{
				_003C_003E4__this.MusicGenericLayout.SelectGridProxy(selectIndex);
				_003C_003E4__this.RefreshMusicInfo(PhonographModel.Instance.CurrentSelectMusicId);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = _003C_003E4__this.GetScrollViewWithScrollbar(11);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnMusicForceRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass26_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass26_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshAlbumList(obj.defaultMusicId);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnMusicForceRefresh_003Eb__0_003Ed>(ref val2, ref this);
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

		public PhonographView _003C_003E4__this;

		public int defaultMusicId;

		[AsyncStateMachine(typeof(_003C_003COnMusicForceRefresh_003Eb__0_003Ed))]
		internal UniTask _003COnMusicForceRefresh_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnMusicForceRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnMusicForceRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhonographView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhonographView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = MotorcycleMusicPlayerController.Instance.GetMusicInfoRequest();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
					goto IL_0125;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0125:
					val.GetResult();
					CS_0024_003C_003E8__locals14.CaptionComponent = new PopupCaptionItem();
					CS_0024_003C_003E8__locals14.CaptionComponent.SetCloseCallBack(() =>
					{
						EventSystem.Instance.Emit(EEventName.OnExitNpcInteract);
						CS_0024_003C_003E8__locals14.CloseMe();
					});
					val2 = CS_0024_003C_003E8__locals14.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_007b:
					val.GetResult();
					CS_0024_003C_003E8__locals14.AlbumGenericLayout = new GenericLayout<PhonographAlbumItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals14.GetVerticalLayout(1), CS_0024_003C_003E8__locals14.OnCreateAlbumItem);
					CS_0024_003C_003E8__locals14.MusicGenericLayout = new GenericLayout<PhonographMusicPlayItem, IPhonographMusicItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals14.GetVerticalLayout(4), CS_0024_003C_003E8__locals14.OnCreateMusicItem);
					val2 = CS_0024_003C_003E8__locals14.RefreshAlbumList(PhonographModel.Instance.CurrentPlayMusicId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0125;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals14.SequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals14.RootItem);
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
	private struct _003CRefreshAlbumList_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhonographView _003C_003E4__this;

		public int selectMusicId;

		private int _003CselectAlbumId_003E5__2;

		private List<int> _003CalbumListArray_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhonographView phonographView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phonographView.MusicMap.Clear();
					HashSet<int> hashSet = new HashSet<int>();
					IReadOnlyList<PhonographMusic> readOnlyList = PhonographConfig.Instance?.GetMusicList();
					if (readOnlyList == null)
					{
						readOnlyList = Array.Empty<PhonographMusic>();
					}
					Dictionary<int, PhonographAlbum> albumMap = new Dictionary<int, PhonographAlbum>();
					_003CselectAlbumId_003E5__2 = 0;
					IEnumerator<PhonographMusic> enumerator = readOnlyList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhonographMusic current = enumerator.Current;
							for (int i = 0; i < current.AlbumLength; i++)
							{
								int num2 = current.Album(i);
								if (!MotorcycleMusicPlayerModel.Instance.IsAlbumInTimeRange(num2))
								{
									continue;
								}
								if (!hashSet.Contains(num2))
								{
									hashSet.Add(num2);
									Nullable musicAlbumById = PhonographConfig.Instance.GetMusicAlbumById(num2);
									if (musicAlbumById.HasValue)
									{
										albumMap[num2] = musicAlbumById.Value;
									}
								}
								if (!phonographView.MusicMap.ContainsKey(num2))
								{
									phonographView.MusicMap[num2] = new List<int>();
								}
								phonographView.MusicMap[num2].Add(current.Id);
								if (current.Id == selectMusicId)
								{
									_003CselectAlbumId_003E5__2 = num2;
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003CalbumListArray_003E5__3 = new List<int>(hashSet);
					_003CalbumListArray_003E5__3.Sort((int a, int b) => (albumMap.TryGetValue(a, out var value) && albumMap.TryGetValue(b, out var value2)) ? (value.SortIndex - value2.SortIndex) : 0);
					UniTask val = phonographView.AlbumGenericLayout.RefreshByDataAsync(_003CalbumListArray_003E5__3);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAlbumList_003Ed__16>(ref val2, ref this);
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
				int num3 = _003CalbumListArray_003E5__3.IndexOf(_003CselectAlbumId_003E5__2);
				phonographView.AlbumGenericLayout.SelectGridProxy((num3 > 0) ? num3 : 0, fireEvent: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CalbumListArray_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CalbumListArray_003E5__3 = null;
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

	private const int PHONO_MUSIC_HELP_ID = 653;

	protected GenericLayout<PhonographAlbumItem, int>? AlbumGenericLayout;

	protected GenericLayout<PhonographMusicPlayItem, IPhonographMusicItemData>? MusicGenericLayout;

	protected Dictionary<int, List<int>> MusicMap = new Dictionary<int, List<int>>();

	protected PopupCaptionItem? CaptionComponent;

	protected LevelSequencePlayer? SequencePlayer;

	private int EventHandleId;

	private int CurrentAlbumId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIScrollViewWithScrollbarComponent)),
			(12, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickSetBgMusic)),
			(12, new Action(OnClickLimitTimeRule))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhonographMusicForceRefresh, OnMusicForceRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPhonographMusicForceRefresh, OnMusicForceRefresh);
	}

	protected override void OnTick(float delta)
	{
		if (MusicGenericLayout.IsLock)
		{
			return;
		}
		foreach (PhonographMusicPlayItem layoutItem in MusicGenericLayout.GetLayoutItemList())
		{
			layoutItem.OnTick();
		}
	}

	protected override void OnBeforeDestroy()
	{
		PhonographModel.Instance.NewMusicIds = new List<int>();
		if (PhonographModel.Instance.IsGlobal)
		{
			if (PhonographModel.Instance.CurrentPlayMusicId != PhonographModel.Instance.RecordMusicId)
			{
				PhonographController.Instance.StopMusic(isEmit: false);
				if (PhonographModel.Instance.RecordMusicId != 0)
				{
					PhonographController.Instance.PlayGlobalMusic(PhonographModel.Instance.RecordMusicId, isForce: true);
				}
			}
		}
		else if (PhonographModel.Instance.CurrentPlayMusicId != PhonographModel.Instance.RecordMusicId)
		{
			PhonographController.Instance.StopMusic(isEmit: false);
			int? num = PhonographModel.Instance?.EntityId;
			if (PhonographModel.Instance.RecordMusicId != 0)
			{
				int musicId = PhonographController.Instance.PlayMusic(PhonographModel.Instance.RecordMusicId);
				PhonographModel.Instance.SetPlayIdRecord(num.Value, musicId);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAlbumList_003Ed__16))]
	protected UniTask RefreshAlbumList(int selectMusicId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAlbumList_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectMusicId = selectMusicId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAlbumList_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void RefreshAlbumInfo(int albumId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhonographConfig.Instance?.GetMusicAlbumById(albumId);
		if (!val.HasValue)
		{
			return;
		}
		PhonographAlbum value = val.Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), value.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), value.Desc);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value.Title);
		MotorcycleMusicPlayerModel instance = MotorcycleMusicPlayerModel.Instance;
		if (instance != null && instance.IsTimeLimitAlbum(albumId))
		{
			UUIButtonComponent? button = GetButton(12);
			if (button != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(true);
				}
			}
			return;
		}
		UUIButtonComponent? button2 = GetButton(12);
		if (button2 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
		}
	}

	protected void OnClickLimitTimeRule()
	{
		HelpController.Instance.OpenHelpById(653);
	}

	protected void RefreshMusicInfo(int musicId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhonographConfig.Instance?.GetMusicById(musicId);
		if (val.HasValue)
		{
			PhonographMusic value = val.Value;
			if (PhonographModel.Instance.IsUnlockMusic(musicId))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(8), value.Desc);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(8), value.UnlockConditionText);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(6), value.Title);
			RefreshSwitchBtn(musicId);
		}
	}

	protected void RefreshSwitchBtn(int musicId)
	{
		UUIItem rootComponent = ((ULGUIBehaviour)GetButton(7)).GetRootComponent();
		if (rootComponent != null)
		{
			rootComponent.SetUIActive(musicId != 0 && PhonographModel.Instance.IsUnlockMusic(musicId));
		}
		bool flag = PhonographModel.Instance.RecordMusicId == musicId;
		LguiUtil.Instance.SetLocalTextNew(GetText(10), flag ? "PhonographSwitchBtnNormal" : "PhonographSwitchBtnSelect");
	}

	protected PhonographAlbumItem OnCreateAlbumItem()
	{
		return new PhonographAlbumItem
		{
			OnClickAlbumItem = OnClickAlbumItem
		};
	}

	protected PhonographMusicPlayItem OnCreateMusicItem()
	{
		return new PhonographMusicPlayItem
		{
			OnClickMusicItem = OnClickMusicItem
		};
	}

	protected void OnClickAlbumItem(int albumId, int gridIndex)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass23_0();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CurrentAlbumId = albumId;
		AlbumGenericLayout.SelectGridProxy(gridIndex);
		List<int> collection = (MusicMap.TryGetValue(albumId, out List<int> value) ? value : new List<int>());
		CS_0024_003C_003E8__locals12.filterList = new List<int>(collection);
		CS_0024_003C_003E8__locals12.filterList.Sort((int a, int b) =>
		{
			bool flag = PhonographModel.Instance.CurrentPlayMusicId == a;
			bool flag2 = PhonographModel.Instance.CurrentPlayMusicId == b;
			if (flag && !flag2)
			{
				return -1;
			}
			if (!flag & flag2)
			{
				return 1;
			}
			if (PhonographModel.Instance.IsNewMusic(a) && !PhonographModel.Instance.IsNewMusic(b))
			{
				return -1;
			}
			if (!PhonographModel.Instance.IsNewMusic(a) && PhonographModel.Instance.IsNewMusic(b))
			{
				return 1;
			}
			if (PhonographModel.Instance.IsUnlockMusic(a) && !PhonographModel.Instance.IsUnlockMusic(b))
			{
				return -1;
			}
			return (!PhonographModel.Instance.IsUnlockMusic(a) && PhonographModel.Instance.IsUnlockMusic(b)) ? 1 : (a - b);
		});
		int num = 0;
		CS_0024_003C_003E8__locals12.selectIndex = -1;
		foreach (int item in CS_0024_003C_003E8__locals12.filterList)
		{
			if (PhonographModel.Instance.IsUnlockMusic(item))
			{
				num++;
			}
			PhonographModel instance = PhonographModel.Instance;
			if (instance != null && instance.CurrentPlayMusicId == item)
			{
				CS_0024_003C_003E8__locals12.selectIndex = CS_0024_003C_003E8__locals12.filterList.IndexOf(item);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "PrefabTextItem_1090321532_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num,
			CS_0024_003C_003E8__locals12.filterList.Count
		}));
		PhonographModel.Instance.CurrentSelectMusicId = ((CS_0024_003C_003E8__locals12.selectIndex != -1) ? CS_0024_003C_003E8__locals12.filterList[CS_0024_003C_003E8__locals12.selectIndex] : 0);
		RefreshSwitchBtn(PhonographModel.Instance.CurrentSelectMusicId);
		GenericLayout<PhonographMusicPlayItem, IPhonographMusicItemData>? musicGenericLayout = MusicGenericLayout;
		if (musicGenericLayout != null)
		{
			UUIInturnAnimController? uiAnimController = musicGenericLayout.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.Stop();
			}
		}
		UiAsyncTask task = new UiAsyncTask("PhonographView.OnClickAlbumItem", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass23_0._003C_003COnClickAlbumItem_003Eb__1_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass23_0._003C_003COnClickAlbumItem_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals12;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass23_0._003C_003COnClickAlbumItem_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
		SequencePlayer?.PlaySequencePurely("Album");
		RefreshAlbumInfo(albumId);
	}

	protected void OnClickMusicItem(int musicId, int gridIndex)
	{
		PhonographModel.Instance.CurrentSelectMusicId = musicId;
		if (!PhonographModel.Instance.IsUnlockMusic(musicId))
		{
			RefreshMusicInfo(musicId);
			MusicGenericLayout.SelectGridProxy(gridIndex);
			return;
		}
		MusicGenericLayout.SelectGridProxy(gridIndex);
		EventHandleId = PhonographController.Instance.PlayMusic(musicId, PhonographModel.Instance.IsGlobal);
		PhonographModel.Instance?.RemoveNewMusic(musicId);
		RefreshMusicInfo(musicId);
		SequencePlayer?.PlaySequencePurely("Single");
		EventSystem.Instance.Emit(EEventName.OnPhonographRemoveNewTag);
		EventSystem.Instance.Emit(EEventName.OnPhonographSwitchMusic);
		PhonographPlayLogEvent phonographPlayLogEvent = new PhonographPlayLogEvent();
		phonographPlayLogEvent.i_item_id = musicId;
		phonographPlayLogEvent.i_album_id = CurrentAlbumId;
		LogReportController.Instance.LogReport(phonographPlayLogEvent);
	}

	protected void OnClickSetBgMusic()
	{
		int currentSelectMusicId = PhonographModel.Instance.CurrentSelectMusicId;
		int num = ((PhonographModel.Instance.RecordMusicId != currentSelectMusicId) ? currentSelectMusicId : 0);
		PhonographModel.Instance.RecordMusicId = num;
		if (PhonographModel.Instance.IsGlobal)
		{
			PhonographModel.Instance.GlobalMusicId = num;
			PhonographController.Instance.SendMusicSaveRequest(num);
		}
		else
		{
			int? num2 = PhonographModel.Instance?.EntityId;
			if (num2.HasValue)
			{
				if (num == 0)
				{
					PhonographModel.Instance.RemovePlayIdRecord(num2.Value);
				}
				else
				{
					PhonographModel.Instance.SetPlayIdRecord(num2.Value, EventHandleId);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.OnPhonographSetBgm, num);
		RefreshSwitchBtn(currentSelectMusicId);
		if (num != 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("PhonographSwitchMusicSuccess");
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsById("PhonographSwitchMusicCancel");
		}
	}

	protected void OnMusicForceRefresh(int albumId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.defaultMusicId = MotorcycleMusicPlayerModel.Instance.GetDefaultMusicId();
		UiAsyncTask task = new UiAsyncTask("PhonographView.OnMusicForceRefresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass26_0._003C_003COnMusicForceRefresh_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass26_0._003C_003COnMusicForceRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass26_0._003C_003COnMusicForceRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}
}
