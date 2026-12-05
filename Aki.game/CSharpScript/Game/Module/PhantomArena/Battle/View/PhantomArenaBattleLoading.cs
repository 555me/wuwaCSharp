using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class PhantomArenaBattleLoading(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiViewResource
{
	private class EComponentDefine
	{
		public const int OpponentLayout = 0;

		public const int OpponentItem = 1;

		public const int OwnLayout = 2;

		public const int OwnItem = 3;

		public const int SliderL = 4;

		public const int SliderR = 5;

		public const int TxtTitle = 6;

		public const int LoadingBg = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLoadingBg_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleLoading _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleLoading phantomArenaBattleLoading = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
					PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(challengeId);
					UniTask val = phantomArenaBattleLoading.SetTextureAsync(phantomBattleChallengeConfig.BvbBattleLoadingBg, phantomArenaBattleLoading.GetTexture(7));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLoadingBg_003Ed__19>(ref val2, ref this);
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
	private struct _003CInitOpponentLayout_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleLoading _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleLoading phantomArenaBattleLoading = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PhantomCardData> cardDataList = PhantomArenaBattleModel.Instance.OpponentData.GetCardDataList();
					Dictionary<int, PhantomCardData> dictionary = new Dictionary<int, PhantomCardData>();
					List<PhantomCardData>.Enumerator enumerator = cardDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomCardData current = enumerator.Current;
							dictionary[phantomArenaBattleLoading.GetOpponentIndex(current.Index)] = current;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<IPhantomArenaBattleLoadingInfo> list = new List<IPhantomArenaBattleLoadingInfo>();
					for (int i = 0; i < 6; i++)
					{
						PhantomArenaBattleLoadingInfo phantomArenaBattleLoadingInfo = new PhantomArenaBattleLoadingInfo
						{
							Index = i,
							IsMe = false
						};
						if (dictionary.TryGetValue(i, out var value))
						{
							phantomArenaBattleLoadingInfo.CardData = value;
						}
						list.Add(phantomArenaBattleLoadingInfo);
					}
					UUILayoutBase? layoutBase = phantomArenaBattleLoading.GetLayoutBase(0);
					Func<PhantomArenaBattleLoadingItem> gridProxyCreateFunction = phantomArenaBattleLoading.InitLoadItem;
					AActor owner = ((UActorComponent)phantomArenaBattleLoading.GetItem(1)).GetOwner();
					phantomArenaBattleLoading.OpponentLayout = new GenericLayout<PhantomArenaBattleLoadingItem, IPhantomArenaBattleLoadingInfo>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val = phantomArenaBattleLoading.OpponentLayout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOpponentLayout_003Ed__20>(ref val2, ref this);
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
	private struct _003CInitOwnLayout_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleLoading _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleLoading phantomArenaBattleLoading = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PhantomCardData> battleCardDataList = PhantomArenaBattleModel.Instance.OwnData.GetBattleCardDataList();
					Dictionary<int, PhantomCardData> dictionary = new Dictionary<int, PhantomCardData>();
					List<PhantomCardData>.Enumerator enumerator = battleCardDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomCardData current = enumerator.Current;
							dictionary[current.Index] = current;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<IPhantomArenaBattleLoadingInfo> list = new List<IPhantomArenaBattleLoadingInfo>();
					for (int i = 0; i < 6; i++)
					{
						PhantomArenaBattleLoadingInfo phantomArenaBattleLoadingInfo = new PhantomArenaBattleLoadingInfo
						{
							Index = i,
							IsMe = true
						};
						if (dictionary.TryGetValue(i, out var value))
						{
							phantomArenaBattleLoadingInfo.CardData = value;
						}
						list.Add(phantomArenaBattleLoadingInfo);
					}
					UUILayoutBase? layoutBase = phantomArenaBattleLoading.GetLayoutBase(2);
					Func<PhantomArenaBattleLoadingItem> gridProxyCreateFunction = phantomArenaBattleLoading.InitLoadItem;
					AActor owner = ((UActorComponent)phantomArenaBattleLoading.GetItem(3)).GetOwner();
					phantomArenaBattleLoading.OwnLayout = new GenericLayout<PhantomArenaBattleLoadingItem, IPhantomArenaBattleLoadingInfo>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val = phantomArenaBattleLoading.OwnLayout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOwnLayout_003Ed__22>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleLoading _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleLoading phantomArenaBattleLoading = _003C_003E4__this;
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
						goto IL_0115;
					}
					if (PhantomArenaBattleModel.Instance.BattleData.PrepareLoadingPromise == null)
					{
						goto IL_0095;
					}
					val2 = PhantomArenaBattleModel.Instance.BattleData.PrepareLoadingPromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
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
				goto IL_0095;
				IL_0115:
				val.GetResult();
				phantomArenaBattleLoading.WaitEntityLoadFinish();
				goto end_IL_000e;
				IL_0095:
				val2 = UniTask.WhenAll(new UniTask[3]
				{
					phantomArenaBattleLoading.InitOpponentLayout(),
					phantomArenaBattleLoading.InitOwnLayout(),
					phantomArenaBattleLoading.InitLoadingBg()
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
					return;
				}
				goto IL_0115;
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

	private const int CARD_FRONT = 3;

	private const int CARD_TOTAL = 6;

	private const float PER_INTERVAL = 2f;

	protected GenericLayout<PhantomArenaBattleLoadingItem, IPhantomArenaBattleLoadingInfo> OpponentLayout;

	protected GenericLayout<PhantomArenaBattleLoadingItem, IPhantomArenaBattleLoadingInfo> OwnLayout;

	protected bool IsLoadStart;

	protected bool IsLoadEnd;

	protected bool NotNeedEntity;

	protected float NotNeedTimeCount;

	protected WaitEntityTask WaitTask;

	protected int EntityTotal;

	protected float CurCount;

	protected float CountSpeed = 1f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILayoutBase)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILayoutBase)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISliderComponent)),
			(5, typeof(UUISliderComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture))
		};
	}

	protected override void OnBeforeShow()
	{
		GameAudioController.Instance.UpdateLoadingType(ELoadingPerform.Loading);
	}

	protected override void OnBeforeHide()
	{
		GameAudioController.Instance.UpdateLoadingType(null);
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaBattleLoadingHide);
	}

	[AsyncStateMachine(typeof(_003CInitLoadingBg_003Ed__19))]
	private UniTask InitLoadingBg()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLoadingBg_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLoadingBg_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitOpponentLayout_003Ed__20))]
	private UniTask InitOpponentLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOpponentLayout_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOpponentLayout_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetOpponentIndex(int index)
	{
		if (index < 3)
		{
			return 3 + index;
		}
		return index - 3;
	}

	[AsyncStateMachine(typeof(_003CInitOwnLayout_003Ed__22))]
	private UniTask InitOwnLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOwnLayout_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOwnLayout_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PhantomArenaBattleLoadingItem InitLoadItem()
	{
		return new PhantomArenaBattleLoadingItem();
	}

	protected void WaitEntityLoadFinish()
	{
		List<long> allEntityIdList = PhantomArenaBattleModel.Instance.BattleData.GetAllEntityIdList();
		if (allEntityIdList.Count == 0)
		{
			NotNeedEntity = true;
		}
		else
		{
			NotNeedEntity = false;
			EntityTotal = allEntityIdList.Count;
			CurCount = 0f;
			CountSpeed = 2f * (float)EntityTotal;
			WaitTask = WaitEntityTask.Create("PhantomArenaEntityNotify", allEntityIdList, (bool? _) =>
			{
			});
		}
		IsLoadStart = true;
	}

	protected override void OnTick(float delta)
	{
		if (!IsLoadStart || IsLoadEnd)
		{
			return;
		}
		if (NotNeedEntity)
		{
			NotNeedTimeCount += delta;
			if (NotNeedTimeCount >= 2f)
			{
				NotNeedTimeCount = 2f;
				SetLoadingValue(1f);
				OnLoadingEnd();
			}
			else
			{
				SetLoadingValue(NotNeedTimeCount / 2f);
			}
			return;
		}
		int currentLoading = PhantomArenaBattleModel.Instance.CurrentLoading;
		if (CurCount < (float)currentLoading)
		{
			float num = delta * CountSpeed / 1000f;
			CurCount = Math.Min(CurCount + num, currentLoading);
			CurCount = Math.Min(CurCount, EntityTotal);
		}
		float loadingValue = CurCount / (float)EntityTotal;
		SetLoadingValue(loadingValue);
		if (CurCount >= (float)EntityTotal)
		{
			OnLoadingEnd();
		}
	}

	protected void SetLoadingValue(float value)
	{
		UUISliderComponent? slider = GetSlider(4);
		if (slider != null)
		{
			slider.SetValue(value, true);
		}
		UUISliderComponent? slider2 = GetSlider(5);
		if (slider2 != null)
		{
			slider2.SetValue(value, true);
		}
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText($"{Math.Floor(value * 100f)}%", true);
		}
	}

	protected void OnLoadingEnd()
	{
		IsLoadEnd = true;
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaBattleVsView, null, (bool _, int _) =>
		{
			PhantomArenaBattleModel.Instance.IsBattleLoading = false;
			PhantomArenaBattleModel.Instance.CurrentLoading = 0;
			UiManager.Instance.CloseView(EUiViewName.PhantomArenaBattleLoading);
		});
	}

	public string GetExtraResourceId(object param = null)
	{
		if (!PhantomArenaBattleModel.Instance.IsOldBvb)
		{
			return "UiView_DesktopLoadingNew";
		}
		return "UiView_DesktopLoading";
	}
}
