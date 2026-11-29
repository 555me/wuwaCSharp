using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Effect;
using CSharpScript.Game.KuroSimpleCombat;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace KuroSimpleCombat.KscAction;

public class KscActionEntityAdd : KscActionBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public KscActionEntityAdd _003C_003E4__this;

		public UniTaskCompletionSource waitPromise;

		internal void _003CPlayAppearWarning_003Eb__0(float _)
		{
			_003C_003E4__this.WarningTimerHandle = null;
			waitPromise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddEntitySafe_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AKSC_Entity> _003C_003Et__builder;

		public KscActionEntityAdd _003C_003E4__this;

		public IKscEntityParam params_;

		public UKSC_DA_Entity asset;

		private int[] _003CbuffKeys_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<Dictionary<int, UKSC_DA_Buff>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionEntityAdd kscActionEntityAdd = _003C_003E4__this;
			AKSC_Entity result;
			try
			{
				UniTask val4;
				Awaiter val2;
				Awaiter<Dictionary<int, UKSC_DA_Buff>> val;
				switch (num)
				{
				default:
				{
					AKSC_Entity val3 = kscActionEntityAdd.KscCtrl.CurSubModel?.KscPlayerEntity;
					if (params_.WaitToBegin.HasValue && val3 == null)
					{
						val4 = params_.WaitToBegin.Value;
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddEntitySafe_003Ed__9>(ref val2, ref this);
							return;
						}
						goto IL_00ba;
					}
					goto IL_00c1;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00c1:
					val4 = kscActionEntityAdd.PlayAppearWarning(asset, params_);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddEntitySafe_003Ed__9>(ref val2, ref this);
						return;
					}
					goto IL_0128;
					IL_0128:
					val2.GetResult();
					if (kscActionEntityAdd.IsCancel || !kscActionEntityAdd.KscCtrl.WorldInit)
					{
						result = null;
					}
					else
					{
						if (params_.Buffs != null && params_.Buffs.Count != 0)
						{
							List<int> list = new List<int>();
							Dictionary<int, int>.KeyCollection.Enumerator enumerator = params_.Buffs.Keys.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									list.Add(current);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							_003CbuffKeys_003E5__2 = list.ToArray();
							val = kscActionEntityAdd.KscCtrl.LoadBuffAssets(_003CbuffKeys_003E5__2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<int, UKSC_DA_Buff>>, _003CAddEntitySafe_003Ed__9>(ref val, ref this);
								return;
							}
							break;
						}
						AKSC_Entity val5 = kscActionEntityAdd.KscCtrl.AddEntityImpl(asset, params_);
						if (val5 == null)
						{
							throw new Exception($"战斗实体{asset}外部关联资产安全加载正常,但后续加入异常");
						}
						params_.OnEntityAdd?.Invoke(val5);
						result = val5;
					}
					goto end_IL_000e;
					IL_00ba:
					val2.GetResult();
					goto IL_00c1;
				}
				Dictionary<int, UKSC_DA_Buff> result2 = val.GetResult();
				if (!kscActionEntityAdd.KscCtrl.WorldInit)
				{
					result = null;
				}
				else if (kscActionEntityAdd.IsCancel)
				{
					result = null;
				}
				else
				{
					AKSC_Entity val6 = kscActionEntityAdd.KscCtrl.AddEntityImpl(asset, params_);
					if (val6 == null)
					{
						throw new Exception($"战斗实体{asset}外部关联资产安全加载正常,但后续加入异常");
					}
					params_.OnEntityAdd?.Invoke(val6);
					int[] array = _003CbuffKeys_003E5__2;
					foreach (int num2 in array)
					{
						int key = num2;
						if (result2.TryGetValue(key, out var value))
						{
							int num3 = params_.Buffs[num2];
							val6.ApplyBuffSelf(value);
							if (num3 > 1)
							{
								val6.UpdateBuffWithStackNumSelf(value, num3);
							}
						}
					}
					result = val6;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbuffKeys_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbuffKeys_003E5__2 = null;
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
	private struct _003CPlayAppearWarning_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionEntityAdd _003C_003E4__this;

		public UKSC_DA_Entity asset;

		public IKscEntityParam params_;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected Obj, but got Unknown
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			KscActionEntityAdd kscActionEntityAdd = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0148;
				}
				_003C_003Ec__DisplayClass10_0 obj = new _003C_003Ec__DisplayClass10_0();
				obj._003C_003E4__this = _003C_003E4__this;
				float appearDelay = asset.AppearDelay;
				if (!(appearDelay <= 0f))
				{
					TSoftObjectPtr<UEffectModelBase> appearWarningFX = asset.AppearWarningFX;
					string text = ((appearWarningFX != null) ? ((FSoftObjectPtr)appearWarningFX).ToAssetPathName() : null);
					if (!string.IsNullOrEmpty(text))
					{
						_ = params_.Transform;
						FTransformDouble appearWarningFX_Offset = asset.AppearWarningFX_Offset;
						FTransformDouble transform = params_.Transform;
						FTransformDouble value = UKismetMathLibrary.D_ComposeTransforms(ref appearWarningFX_Offset, ref transform);
						kscActionEntityAdd.WarningEffectId = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), text, "KSC_AppearWarning");
					}
					if (kscActionEntityAdd.IsCancel)
					{
						kscActionEntityAdd.StopWarningEffect();
					}
					else
					{
						obj.waitPromise = new UniTaskCompletionSource();
						kscActionEntityAdd.WarningPromise = obj.waitPromise;
						kscActionEntityAdd.WarningTimerHandle = TimerSystem.Instance.Delay((TTimerAction)obj._003CPlayAppearWarning_003Eb__0, (float)(int)(appearDelay * 1000f), (Stat)null, "KSC_AppearDelay", true, 1f);
						if (kscActionEntityAdd.WarningTimerHandle != null)
						{
							kscActionEntityAdd.KscCtrl.RegisterPendingAdd(kscActionEntityAdd.EntityId, kscActionEntityAdd);
							goto IL_0148;
						}
						kscActionEntityAdd.WarningPromise = null;
						kscActionEntityAdd.StopWarningEffect();
					}
				}
				goto end_IL_000e;
				IL_0148:
				try
				{
					Awaiter val;
					if (num != 0)
					{
						UniTask task = obj.waitPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAppearWarning_003Ed__10>(ref val, ref this);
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
					if (num < 0)
					{
						kscActionEntityAdd.KscCtrl.UnregisterPendingAdd(kscActionEntityAdd.EntityId, kscActionEntityAdd);
						kscActionEntityAdd.WarningPromise = null;
						kscActionEntityAdd.StopWarningEffect();
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunContent_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionEntityAdd _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionEntityAdd kscActionEntityAdd = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LoadAssetParams<UKSC_DA_Entity> loadAssetParams = new LoadAssetParams<UKSC_DA_Entity>
					{
						Context = (UObject?)(object)KscEnv.Instance.KscWorld,
						Id = kscActionEntityAdd.Params.SimpleCombatId,
						Path = kscActionEntityAdd.Params.AssetPath
					};
					UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
					loadAssetParams.NativeContainer = ((kscWorld != null) ? kscWorld.LoadedEntityDa : null);
					loadAssetParams.Callback = kscActionEntityAdd.LoadKscAssetCallback;
					loadAssetParams.FailCallback = kscActionEntityAdd.LoadKscAssetFailCallback;
					loadAssetParams.KscWorldHandle = KscEnv.Instance.KscWorldHandle;
					KscUtil.AsyncLoadKscAsset<UKSC_DA_Entity>(loadAssetParams);
					UniTaskCompletionSource? promiseInternal = kscActionEntityAdd.PromiseInternal;
					UniTask val = ((promiseInternal != null) ? promiseInternal.Task : UniTask.CompletedTask);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunContent_003Ed__6>(ref val2, ref this);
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

	public IKscEntityParam Params;

	private UniTaskCompletionSource? WarningPromise;

	private TimerHandle? WarningTimerHandle;

	private int WarningEffectId;

	public KscActionEntityAdd(IKscEntityParam params_)
		: base(params_.CreatureId)
	{
		Params = params_;
	}

	protected override void CancelContent()
	{
		if (WarningTimerHandle != null)
		{
			TimerSystem.Instance.Remove(WarningTimerHandle);
			WarningTimerHandle = null;
		}
		StopWarningEffect();
		UniTaskCompletionSource? warningPromise = WarningPromise;
		if (warningPromise != null)
		{
			warningPromise.TrySetResult();
		}
	}

	[AsyncStateMachine(typeof(_003CRunContent_003Ed__6))]
	protected override UniTask RunContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunContent_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunContent_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LoadKscAssetCallback(UKSC_DA_Entity resultAsset)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (!KscCtrl.WorldInit)
		{
			Warn(KscLog.EModule.Load, "战斗实体加载失败，KSC世界已清理", default(ReadOnlySpan<(string, object)>));
			SetResult();
			return;
		}
		if (resultAsset == null || !((UnrealObject)resultAsset).IsValid())
		{
			Warn(KscLog.EModule.Load, "战斗实体加载失败", ("Path", (object)Params.AssetPath));
			SetResult();
			return;
		}
		if (IsCancel)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", EntityId);
			buffer[1] = ("Class", GetType().Name);
			Warn(KscLog.EModule.Load, "战斗实体加载完成任务被取消", buffer);
			SetResult();
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtension.Finally(UniTaskExtension.Then<AKSC_Entity>(AddEntitySafe(resultAsset, Params), (Action<AKSC_Entity>)((AKSC_Entity kscEntity) =>
		{
			if (Params.FinishCallback != null && kscEntity != null)
			{
				Params.FinishCallback(kscEntity);
			}
		})), (Action)SetResult), (Action<Exception>)((Exception error) =>
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Path", Params.AssetPath);
			buffer2[1] = ("reason", error.Message);
			Warn(KscLog.EModule.Load, "安全加入战斗实体失败", buffer2);
		}), true);
	}

	private void LoadKscAssetFailCallback(string error)
	{
		SetResult();
	}

	[AsyncStateMachine(typeof(_003CAddEntitySafe_003Ed__9))]
	private UniTask<AKSC_Entity?> AddEntitySafe(UKSC_DA_Entity asset, IKscEntityParam params_)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CAddEntitySafe_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AKSC_Entity>.Create();
		obj._003C_003E4__this = this;
		obj.asset = asset;
		obj.params_ = params_;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddEntitySafe_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAppearWarning_003Ed__10))]
	private UniTask PlayAppearWarning(UKSC_DA_Entity asset, IKscEntityParam params_)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAppearWarning_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.asset = asset;
		obj.params_ = params_;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAppearWarning_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopWarningEffect()
	{
		if (WarningEffectId != 0)
		{
			EffectSystem.Instance.StopEffectById(WarningEffectId, "KSC_AppearWarning_Stop", immediately: true, true);
			WarningEffectId = 0;
		}
	}
}
