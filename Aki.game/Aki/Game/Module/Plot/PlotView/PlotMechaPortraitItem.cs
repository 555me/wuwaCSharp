using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Plot.PlotView;

public class PlotMechaPortraitItem : PlotPortraitItemBase
{
	private static class EPlotMechaPortraitItem
	{
		public const int PnlState1 = 0;

		public const int TxtName = 1;

		public const int PnlRole = 2;

		public const int TexRole = 3;

		public const int PnlUnknow = 4;

		public const int PnlState2 = 5;

		public const int PnlState3 = 6;

		public const int AniCommIn = 7;

		public const int AniCommOut = 8;

		public const int AniCommOn = 9;

		public const int AniCommOff = 10;

		public const int AniCommEmerg = 11;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public UniTaskCompletionSource promise;

		internal void _003CPlayTweenAsync_003Eb__0()
		{
			promise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAndShowAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotMechaPortraitItem _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UUIItem?> _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotMechaPortraitItem plotMechaPortraitItem = _003C_003E4__this;
			try
			{
				UniTask val4;
				Awaiter val2;
				Awaiter<UUIItem> val3;
				Awaiter<bool> val;
				UUIItem val5;
				UUIItem val6;
				switch (num)
				{
				default:
					val4 = plotMechaPortraitItem.CreateByResourceIdAsync("UiItem_MechHUDCommunicate", parentItem, usePool: true);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAndShowAsync_003Ed__8>(ref val2, ref this);
						return;
					}
					goto IL_008b;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				case 3:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0117:
					val5 = val3.GetResult();
					goto IL_012a;
					IL_008b:
					val2.GetResult();
					if (!plotMechaPortraitItem.IsActorBeingDestroyed && !plotMechaPortraitItem.WaitToDestroy && !plotMechaPortraitItem.IsDestroyOrDestroying)
					{
						if (plotMechaPortraitItem.ParentItemGetter != null)
						{
							val3 = plotMechaPortraitItem.ParentItemGetter().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003CCreateAndShowAsync_003Ed__8>(ref val3, ref this);
								return;
							}
							goto IL_0117;
						}
						val5 = parentItem;
						goto IL_012a;
					}
					goto end_IL_000e;
					IL_012a:
					val6 = val5;
					if (!plotMechaPortraitItem.IsActorBeingDestroyed && !plotMechaPortraitItem.WaitToDestroy && !plotMechaPortraitItem.IsDestroyOrDestroying)
					{
						UUIItem originalItem = plotMechaPortraitItem.GetOriginalItem();
						if (!ObjectUtils.IsValid((UObject)(object)val6) || !ObjectUtils.IsValid((UObject)(object)originalItem))
						{
							val4 = plotMechaPortraitItem.CloseAsync();
							val2 = val4.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAndShowAsync_003Ed__8>(ref val2, ref this);
								return;
							}
							goto IL_01bc;
						}
						if (originalItem.GetParentAsUIItem() != val6)
						{
							originalItem.SetUIParent(val6, false);
						}
						plotMechaPortraitItem.ParentUiItem = val6;
						val = plotMechaPortraitItem.ShowAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateAndShowAsync_003Ed__8>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_01bc:
					val2.GetResult();
					goto end_IL_000e;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHideAsyncImplementImplement_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotMechaPortraitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotMechaPortraitItem plotMechaPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0075;
				}
				plotMechaPortraitItem.StopAllTweens();
				if (plotMechaPortraitItem.StateTweenIndex >= 0)
				{
					UniTask val2 = plotMechaPortraitItem.PlayTweenAsync(8);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0075;
				}
				goto end_IL_000e;
				IL_0075:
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
	private struct _003COnShowAsyncImplementImplement_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotMechaPortraitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotMechaPortraitItem plotMechaPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				if (plotMechaPortraitItem.StateTweenIndex >= 0 && !plotMechaPortraitItem.IsActorBeingDestroyed)
				{
					plotMechaPortraitItem.SetUiActive(plotMechaPortraitItem.VisibilityGetter?.Invoke() ?? true);
					plotMechaPortraitItem.GetTween(plotMechaPortraitItem.StateTweenIndex).Play();
					UniTask val2 = plotMechaPortraitItem.PlayTweenAsync(7);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				}
				goto end_IL_000e;
				IL_00a5:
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
	private struct _003CPlayTweenAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotMechaPortraitItem _003C_003E4__this;

		public int index;

		private _003C_003Ec__DisplayClass18_0 _003C_003E8__1;

		private ULGUIPlayTween _003CplayTween_003E5__2;

		private Action _003ConComplete_003E5__3;

		private FLGUIDelegateHandleWrapper _003Chandle_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			PlotMechaPortraitItem plotMechaPortraitItem = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00e6;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass18_0();
				ULGUIPlayTweenComponent tween = default;
				if (!plotMechaPortraitItem.IsActorBeingDestroyed)
				{
					tween = plotMechaPortraitItem.GetTween(index);
					_003CplayTween_003E5__2 = ((tween != null) ? tween.GetPlayTween() : null);
					if (ObjectUtils.IsValid((UObject)(object)_003CplayTween_003E5__2))
					{
						_003C_003E8__1.promise = new UniTaskCompletionSource();
						plotMechaPortraitItem.TweenPromise = _003C_003E8__1.promise;
						_003ConComplete_003E5__3 = () =>
						{
							_003C_003E8__1.promise.TrySetResult();
						};
						FLGUIPlayTweenCompleteDynamicDelegate val = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)_003ConComplete_003E5__3);
						_003Chandle_003E5__4 = _003CplayTween_003E5__2.RegisterOnComplete(ref val);
						goto IL_00e6;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)119, "机甲通讯动效未配置", new ReadOnlySpan<(string, object)>(("对应的注册组件内的索引", (object)index)));
				}
				goto end_IL_000e;
				IL_00e6:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						tween.Play();
						UniTask task = _003C_003E8__1.promise.Task;
						val2 = task.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTweenAsync_003Ed__18>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						if (ObjectUtils.IsValid((UObject)(object)_003CplayTween_003E5__2))
						{
							_003CplayTween_003E5__2.UnregisterOnComplete(ref _003Chandle_003E5__4);
						}
						DelegateUtils.ReleaseManualReleaseDelegate((Delegate)_003ConComplete_003E5__3);
						if (plotMechaPortraitItem.TweenPromise == _003C_003E8__1.promise)
						{
							plotMechaPortraitItem.TweenPromise = null;
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CplayTween_003E5__2 = null;
				_003ConComplete_003E5__3 = null;
				_003Chandle_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CplayTween_003E5__2 = null;
			_003ConComplete_003E5__3 = null;
			_003Chandle_003E5__4 = null;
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

	private UUIItem? PnlOffset;

	private int StateTweenIndex = -1;

	private UniTaskCompletionSource? TweenPromise;

	private bool IsActorBeingDestroyed;

	public Func<UniTask<UUIItem?>>? ParentItemGetter;

	public Func<bool>? VisibilityGetter;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(ULGUIPlayTweenComponent));
		num2++;
		span[num2] = (8, typeof(ULGUIPlayTweenComponent));
		num2++;
		span[num2] = (9, typeof(ULGUIPlayTweenComponent));
		num2++;
		span[num2] = (10, typeof(ULGUIPlayTweenComponent));
		num2++;
		span[num2] = (11, typeof(ULGUIPlayTweenComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CCreateAndShowAsync_003Ed__8))]
	protected override UniTask CreateAndShowAsync(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAndShowAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAndShowAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PnlOffset = GetItem(0).GetParentAsUIItem();
	}

	protected override void OnBeforeShow()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		StopAllTweens();
		HideAll();
		StateTweenIndex = -1;
		PnlOffset.SetUIItemAlpha(0f);
		EHeadStyle type = OwnedSetHeadIcon.Type;
		switch ((int)type)
		{
		case 0:
			ShowVideoCall();
			StateTweenIndex = 9;
			break;
		case 1:
			ShowAudioCall();
			StateTweenIndex = 9;
			break;
		case 2:
			StateTweenIndex = 10;
			break;
		case 3:
			StateTweenIndex = 11;
			break;
		default:
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)119, "机甲通讯暂不支持该样式", new ReadOnlySpan<(string, object)>(("type", (object)OwnedSetHeadIcon.Type)));
			break;
		}
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__11))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__12))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAutoDestroy()
	{
		IsActorBeingDestroyed = true;
		StopAllTweens();
	}

	protected override void OnBeforeDestroy()
	{
		StopAllTweens();
		PnlOffset = null;
		StateTweenIndex = -1;
		ParentItemGetter = null;
		VisibilityGetter = null;
		base.OnBeforeDestroy();
	}

	private void HideAll()
	{
		GetItem(0).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(6).SetUIActive(false);
	}

	private void ShowVideoCall()
	{
		GetItem(2).SetUIActive(true);
		GetText(1).ShowTextNew(Name ?? string.Empty);
		((UUITextureBase)GetTexture(3)).SetTexture(Texture);
	}

	private void ShowAudioCall()
	{
		GetItem(4).SetUIActive(true);
		GetText(1).ShowTextNew(Name ?? string.Empty);
	}

	[AsyncStateMachine(typeof(_003CPlayTweenAsync_003Ed__18))]
	private UniTask PlayTweenAsync(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTweenAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTweenAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopAllTweens()
	{
		UniTaskCompletionSource tweenPromise = TweenPromise;
		TweenPromise = null;
		for (int i = 7; i <= 11; i++)
		{
			ULGUIPlayTweenComponent tween = GetTween(i);
			if (ObjectUtils.IsValid((UObject)(object)tween))
			{
				tween.Stop();
			}
		}
		if (tweenPromise != null)
		{
			tweenPromise.TrySetResult();
		}
	}

	public bool MoveBackToPlotHud(UUIItem plotRoot)
	{
		UUIItem originalItem = GetOriginalItem();
		if (!ObjectUtils.IsValid((UObject)(object)originalItem) || !ObjectUtils.IsValid((UObject)(object)plotRoot))
		{
			return false;
		}
		if (originalItem.GetParentAsUIItem() == plotRoot)
		{
			return false;
		}
		originalItem.SetUIParent(plotRoot, false);
		ParentUiItem = plotRoot;
		return true;
	}
}
