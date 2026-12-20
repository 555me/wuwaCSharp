using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Reward;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal static class DiceGameUtil
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public UniTaskCompletionSource completion;

		public CancellationTokenSource cancellation;

		public Func<bool> valid;

		public TimerSystemInstance timerSystem;

		public double startTime;

		public int durationMs;

		public bool linear;

		public Action<float> apply;

		internal void _003CPlayTweenAnimAsync_003Eb__0(float _)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			UniTask task = completion.Task;
			if ((int)task.Status != 0)
			{
				return;
			}
			try
			{
				cancellation.Token.ThrowIfCancellationRequested();
				if (!valid())
				{
					throw new OperationCanceledException();
				}
				float num = Math.Clamp((float)((timerSystem.Now - startTime) / (double)durationMs), 0f, 1f);
				float obj = num;
				if (!linear)
				{
					obj = num * num * (3f - 2f * num);
				}
				apply(obj);
				cancellation.Token.ThrowIfCancellationRequested();
				if (!valid())
				{
					throw new OperationCanceledException();
				}
				if (num >= 1f)
				{
					completion.TrySetResult();
				}
			}
			catch (OperationCanceledException ex)
			{
				completion.TrySetCanceled(ex.CancellationToken);
			}
			catch (Exception ex2)
			{
				completion.TrySetException(ex2);
			}
		}

		internal void _003CPlayTweenAnimAsync_003Eb__1()
		{
			completion.TrySetCanceled(cancellation.Token);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public UUIItem item;

		public Func<bool> valid;

		public float peak;

		public FVector original;

		internal void _003CPlayPulseAnimAsync_003Eb__1(float t)
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			float num = 1f + (peak - 1f) * MathF.Sin(t * (float)Math.PI);
			UUIItem val = item;
			FVector val2 = new FVector(original.X * num, original.Y * num, original.Z * num);
			val.SetUIRelativeScale3D(ref val2);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayFlightAnimAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem item;

		public UCurveFloat curveX;

		public UCurveFloat curveY;

		public Func<bool> valid;

		public FVector2D from;

		public FVector2D to;

		public UUIItem canvasRoot;

		public int durationMs;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UUIItem item;
				UCurveFloat curveX;
				UCurveFloat curveY;
				Func<bool> valid;
				Awaiter val2;
				if (num != 0)
				{
					item = this.item;
					curveX = this.curveX;
					curveY = this.curveY;
					valid = this.valid;
					FVector2D from = this.from;
					FVector2D to = this.to;
					UUIItem canvasRoot = this.canvasRoot;
					if (!valid())
					{
						throw new OperationCanceledException();
					}
					if (!((UnrealObject)item).IsValid() || !((UnrealObject)curveX).IsValid() || !((UnrealObject)curveY).IsValid())
					{
						throw new InvalidOperationException("Flight animation requires valid UI nodes and curves.");
					}
					float minX = 0f;
					float maxX = 1f;
					float minY = 0f;
					float maxY = 1f;
					((UCurveBase)curveX).GetTimeRange(ref minX, ref maxX);
					((UCurveBase)curveY).GetTimeRange(ref minY, ref maxY);
					UniTask val = PlayTweenAnimAsync(durationMs, IsCurrent, (float t) =>
					{
						//IL_008c: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
						FVector2D position = new FVector2D(from.X + (to.X - from.X) * curveX.GetFloatValue(minX + (maxX - minX) * t), from.Y + (to.Y - from.Y) * curveY.GetFloatValue(minY + (maxY - minY) * t));
						item.SetAnchorOffset(ConvertCanvasPositionToAnchorOffset(item, canvasRoot, position));
					}, linear: true, null, cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFlightAnimAsync_003Ed__15>(ref val2, ref this);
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
				bool IsCurrent()
				{
					if (((UnrealObject)item).IsValid() && ((UnrealObject)curveX).IsValid() && ((UnrealObject)curveY).IsValid())
					{
						return valid();
					}
					return false;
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
	private struct _003CPlayPulseAnimAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem item;

		public Func<bool> valid;

		public float peak;

		public int durationMs;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0();
					_003C_003E8__1.item = item;
					_003C_003E8__1.valid = valid;
					_003C_003E8__1.peak = peak;
					if (!_003C_003E8__1.valid())
					{
						throw new OperationCanceledException();
					}
					UUIItem val = _003C_003E8__1.item;
					if (val == null || !((UnrealObject)val).IsValid())
					{
						throw new InvalidOperationException("Pulse animation requires a valid UI node.");
					}
					_003C_003E8__1.original = ((USceneComponent)_003C_003E8__1.item).RelativeScale3D;
				}
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = PlayTweenAnimAsync(durationMs, IsCurrent, (float t) =>
						{
							//IL_004d: Unknown result type (might be due to invalid IL or missing references)
							//IL_0052: Unknown result type (might be due to invalid IL or missing references)
							float num2 = 1f + (_003C_003E8__1.peak - 1f) * MathF.Sin(t * (float)Math.PI);
							UUIItem val4 = _003C_003E8__1.item;
							FVector val5 = new FVector(_003C_003E8__1.original.X * num2, _003C_003E8__1.original.Y * num2, _003C_003E8__1.original.Z * num2);
							val4.SetUIRelativeScale3D(ref val5);
						}, linear: false, null, cancellationToken);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPulseAnimAsync_003Ed__14>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				finally
				{
					if (num < 0 && IsCurrent())
					{
						_003C_003E8__1.item.SetUIRelativeScale3D(ref _003C_003E8__1.original);
					}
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
			bool IsCurrent()
			{
				if (((UnrealObject)((_003C_003Ec__DisplayClass14_0)(object)this).item).IsValid())
				{
					return ((_003C_003Ec__DisplayClass14_0)(object)this).valid();
				}
				return false;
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
	private struct _003CPlayTweenAnimAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Func<bool> valid;

		public TimerSystemInstance timerSystem;

		public int durationMs;

		public bool linear;

		public Action<float> apply;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		private TimerHandle _003Chandle_003E5__2;

		private CancellationTokenRegistration _003CcancellationRegistration_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Expected Obj, but got Unknown
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
					_003C_003E8__1.valid = valid;
					_003C_003E8__1.timerSystem = timerSystem;
					_003C_003E8__1.durationMs = durationMs;
					_003C_003E8__1.linear = linear;
					_003C_003E8__1.apply = apply;
					cancellationToken.ThrowIfCancellationRequested();
					_003C_003E8__1.cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, (_003C_003E8__1.timerSystem == null) ? DiceGameMatchModel.Instance.GetPresentationCancellationToken() : CancellationToken.None);
				}
				try
				{
					if (num == 0)
					{
						goto IL_0218;
					}
					if (_003C_003E8__1.timerSystem == null)
					{
						_003C_003E8__1.timerSystem = DiceGameMatchModel.Instance.PresentationTimerSystem;
					}
					_003C_003E8__1.cancellation.Token.ThrowIfCancellationRequested();
					if (!_003C_003E8__1.valid())
					{
						throw new OperationCanceledException();
					}
					_003C_003E8__1.apply((_003C_003E8__1.durationMs <= 0) ? 1f : 0f);
					_003C_003E8__1.cancellation.Token.ThrowIfCancellationRequested();
					if (!_003C_003E8__1.valid())
					{
						throw new OperationCanceledException();
					}
					if (_003C_003E8__1.durationMs > 0)
					{
						_003C_003E8__1.startTime = _003C_003E8__1.timerSystem.Now;
						_003C_003E8__1.completion = new UniTaskCompletionSource();
						_003Chandle_003E5__2 = _003C_003E8__1.timerSystem.Forever((TTimerAction)((float _) =>
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_000b: Unknown result type (might be due to invalid IL or missing references)
							//IL_000e: Unknown result type (might be due to invalid IL or missing references)
							UniTask task2 = _003C_003E8__1.completion.Task;
							if ((int)task2.Status != 0)
							{
								return;
							}
							try
							{
								_003C_003E8__1.cancellation.Token.ThrowIfCancellationRequested();
								if (!_003C_003E8__1.valid())
								{
									throw new OperationCanceledException();
								}
								float num2 = Math.Clamp((float)((_003C_003E8__1.timerSystem.Now - _003C_003E8__1.startTime) / (double)_003C_003E8__1.durationMs), 0f, 1f);
								float obj = num2;
								if (!_003C_003E8__1.linear)
								{
									obj = num2 * num2 * (3f - 2f * num2);
								}
								_003C_003E8__1.apply(obj);
								_003C_003E8__1.cancellation.Token.ThrowIfCancellationRequested();
								if (!_003C_003E8__1.valid())
								{
									throw new OperationCanceledException();
								}
								if (num2 >= 1f)
								{
									_003C_003E8__1.completion.TrySetResult();
								}
							}
							catch (OperationCanceledException ex)
							{
								_003C_003E8__1.completion.TrySetCanceled(ex.CancellationToken);
							}
							catch (Exception ex2)
							{
								_003C_003E8__1.completion.TrySetException(ex2);
							}
						}), 20f, 1f, (Stat)null, "DiceGameTween", true);
						if (_003Chandle_003E5__2 == null)
						{
							throw new InvalidOperationException("Dice Tween Timer was rejected.");
						}
						_003CcancellationRegistration_003E5__3 = _003C_003E8__1.cancellation.Token.Register(() =>
						{
							_003C_003E8__1.completion.TrySetCanceled(_003C_003E8__1.cancellation.Token);
						});
						goto IL_0218;
					}
					goto end_IL_00ad;
					IL_0218:
					try
					{
						try
						{
							Awaiter val;
							if (num != 0)
							{
								UniTask task = _003C_003E8__1.completion.Task;
								val = task.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTweenAnimAsync_003Ed__13>(ref val, ref this);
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
						finally
						{
							if (num < 0 && _003Chandle_003E5__2.Valid())
							{
								_003Chandle_003E5__2.Remove();
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003CcancellationRegistration_003E5__3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					end_IL_00ad:;
				}
				finally
				{
					if (num < 0 && _003C_003E8__1.cancellation != null)
					{
						((IDisposable)_003C_003E8__1.cancellation).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Chandle_003E5__2 = null;
				_003CcancellationRegistration_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Chandle_003E5__2 = null;
			_003CcancellationRegistration_003E5__3 = default;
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

	internal static string GetPlayerPortrait(int activityId)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable activity = DiceGameConfig.Instance.GetActivity(activityId);
		DiceGameActivity valueOrDefault;
		switch (PlayerInfoModel.Instance.GetPlayerGender())
		{
		case EPlayerGender.Male:
		{
			object obj2;
			if (!activity.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = activity.GetValueOrDefault();
				obj2 = valueOrDefault.PlayerMaleStand;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			return (string)obj2;
		}
		case EPlayerGender.Female:
		{
			object obj;
			if (!activity.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = activity.GetValueOrDefault();
				obj = valueOrDefault.PlayerFemaleStand;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
		default:
			return string.Empty;
		}
	}

	internal static string GetPlayerHead()
	{
		int headPhotoId = PersonalModel.Instance.GetHeadPhotoId();
		return PersonalModel.Instance.GetPlayerHeadData(headPhotoId, needLog: false)?.GetRoleHeadIconLarge() ?? string.Empty;
	}

	internal static string GetRewardItemIcon(int itemId)
	{
		if (itemId <= 0)
		{
			return string.Empty;
		}
		string text = InventoryConfig.Instance.GetItemConfigData(itemId)?.Icon;
		if (string.IsNullOrEmpty(text))
		{
			return DiceGamePresentationConfig.GetItemIcon(itemId);
		}
		return text;
	}

	internal static string GetBetCurrencyName(int itemId)
	{
		if (itemId <= 0)
		{
			return string.Empty;
		}
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (string.IsNullOrEmpty(itemConfigData?.Name))
		{
			return string.Empty;
		}
		return ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null) ?? string.Empty;
	}

	internal static string GetDiceIcon(int diceConfigId)
	{
		string diceDetailedIcon = DiceGamePresentationConfig.GetDiceDetailedIcon(diceConfigId);
		if (string.IsNullOrEmpty(diceDetailedIcon))
		{
			return DiceGamePresentationConfig.GetItemIcon(diceConfigId);
		}
		return diceDetailedIcon;
	}

	internal static string GetSmallGridQualityBg(int rarity)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rarity2 = DiceGameConfig.Instance.GetRarity(rarity);
		object obj;
		if (!rarity2.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameRarity valueOrDefault = rarity2.GetValueOrDefault();
			obj = valueOrDefault.ItemQualityBg;
		}
		string text = (string)obj;
		if (!DiceGamePresentationConfig.IsValidAssetPath(text))
		{
			return string.Empty;
		}
		return text;
	}

	internal static string GetItemSmallGridQualityBg(int itemId)
	{
		return GetSmallGridQualityBg(InventoryConfig.Instance.GetItemConfigData(itemId)?.QualityId ?? 0);
	}

	internal static IReadOnlyList<RewardItemData> GetDropPreviewRewards(IReadOnlyList<int> dropIds)
	{
		if (dropIds.Count == 0)
		{
			return Array.Empty<RewardItemData>();
		}
		List<TItem> dropPackagePreviewItemListByIdList = RewardConfig.Instance.GetDropPackagePreviewItemListByIdList(dropIds);
		List<RewardItemData> list = new List<RewardItemData>(dropPackagePreviewItemListByIdList.Count);
		foreach (TItem item in dropPackagePreviewItemListByIdList)
		{
			list.Add(new RewardItemData(item.ItemData.ItemId, item.Count));
		}
		return list;
	}

	internal static string GetBountyPointResourceKey(int point)
	{
		switch (point)
		{
		case 2:
			return "T_DiceGameBadgeMarkDirectDamagePoint2";
		case 3:
			return "T_DiceGameBadgeMarkDirectDamagePoint3";
		case 4:
			return "T_DiceGameBadgeMarkDirectDamagePoint4";
		case 6:
			return "T_DiceGameBadgeMarkDirectDamagePoint6";
		default:
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][BountyPoint] unsupported resource point Point={point}", default(ReadOnlySpan<(string, object)>));
			return string.Empty;
		}
	}

	internal static UUIItem? FindUIItem(UUIItem? root, string name)
	{
		if (root == null || !((UnrealObject)root).IsValid())
		{
			return null;
		}
		if (root.GetDisplayName() == name)
		{
			return root;
		}
		int num = root.GetAttachUIChildren().Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem val = FindUIItem(root.GetAttachUIChild(i), name);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	internal static FVector2D ConvertItemToCanvasPosition(UUIItem item, UUIItem canvasRoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)item).IsValid() || !((UnrealObject)canvasRoot).IsValid())
		{
			throw new InvalidOperationException("Animation position requires valid UI nodes.");
		}
		FVector2D localSpaceCenter = item.GetLocalSpaceCenter();
		FTransformDouble val = ((USceneComponent)item).D_K2_GetComponentToWorld();
		FVectorDouble val2 = UKismetMathLibrary.D_TransformLocation(ref val, new FVectorDouble((double)localSpaceCenter.X, (double)localSpaceCenter.Y, 0.0));
		val = ((USceneComponent)canvasRoot).D_K2_GetComponentToWorld();
		FVectorDouble val3 = UKismetMathLibrary.D_InverseTransformLocation(ref val, val2);
		FVector2D localSpaceCenter2 = canvasRoot.GetLocalSpaceCenter();
		return new FVector2D((float)val3.X - localSpaceCenter2.X, (float)val3.Y - localSpaceCenter2.Y);
	}

	internal static FVector2D ConvertScreenToCanvasPosition(FVector2D screenPosition, UUIItem canvasRoot)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)canvasRoot).IsValid())
		{
			throw new InvalidOperationException("Animation Canvas is unavailable.");
		}
		FVector2D val = (canvasRoot.GetCanvasScaler() ?? throw new InvalidOperationException("Animation Canvas scaler is unavailable.")).ConvertPositionFromViewportToLGUICanvas(ref screenPosition);
		return new FVector2D(val.X - canvasRoot.GetWidth() * 0.5f, val.Y - canvasRoot.GetHeight() * 0.5f);
	}

	internal static FVector2D ConvertCanvasPositionToAnchorOffset(UUIItem item, UUIItem canvasRoot, FVector2D position)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)item).IsValid() || !((UnrealObject)canvasRoot).IsValid())
		{
			throw new InvalidOperationException("Animation anchor nodes are unavailable.");
		}
		USceneComponent attachParent = ((USceneComponent)item).GetAttachParent();
		UUIItem val = (UUIItem)(object)((attachParent is UUIItem) ? attachParent : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			throw new InvalidOperationException("Animation anchor parent is unavailable.");
		}
		FVector2D localSpaceCenter = canvasRoot.GetLocalSpaceCenter();
		FVectorDouble val2 = new FVectorDouble((double)(position.X + localSpaceCenter.X), (double)(position.Y + localSpaceCenter.Y), 0.0);
		FTransformDouble val3 = ((USceneComponent)canvasRoot).D_K2_GetComponentToWorld();
		FVectorDouble val4 = UKismetMathLibrary.D_TransformLocation(ref val3, val2);
		FTransformDouble val5 = ((USceneComponent)val).D_K2_GetComponentToWorld();
		FVectorDouble val6 = UKismetMathLibrary.D_InverseTransformLocation(ref val5, val4);
		FVector relativeLocation = ((USceneComponent)item).RelativeLocation;
		FVector2D anchorOffset = item.GetAnchorOffset();
		return new FVector2D(anchorOffset.X + (float)(val6.X - (double)relativeLocation.X), anchorOffset.Y + (float)(val6.Y - (double)relativeLocation.Y));
	}

	[AsyncStateMachine(typeof(_003CPlayTweenAnimAsync_003Ed__13))]
	internal static UniTask PlayTweenAnimAsync(int durationMs, Func<bool> valid, Action<float> apply, bool linear = false, TimerSystemInstance? timerSystem = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTweenAnimAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.durationMs = durationMs;
		obj.valid = valid;
		obj.apply = apply;
		obj.linear = linear;
		obj.timerSystem = timerSystem;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTweenAnimAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPulseAnimAsync_003Ed__14))]
	internal static UniTask PlayPulseAnimAsync(UUIItem? item, float peak, int durationMs, Func<bool> valid, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPulseAnimAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.item = item;
		obj.peak = peak;
		obj.durationMs = durationMs;
		obj.valid = valid;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPulseAnimAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFlightAnimAsync_003Ed__15))]
	internal static UniTask PlayFlightAnimAsync(UUIItem item, UUIItem canvasRoot, FVector2D from, FVector2D to, UCurveFloat curveX, UCurveFloat curveY, int durationMs, Func<bool> valid, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFlightAnimAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.item = item;
		obj.canvasRoot = canvasRoot;
		obj.from = from;
		obj.to = to;
		obj.curveX = curveX;
		obj.curveY = curveY;
		obj.durationMs = durationMs;
		obj.valid = valid;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFlightAnimAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
