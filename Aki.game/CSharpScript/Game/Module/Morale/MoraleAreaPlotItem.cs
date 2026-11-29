using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.UI.View.Morale;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleAreaPlotItem : UiPanelBase
{
	private enum EChildType
	{
		ItemPlotRoot,
		SpriteIcon,
		ItemLight,
		UiNiagaraNewUnlock
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaPlotItem _003C_003E4__this;

		public MoraleAreaPlotData plotData;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaPlotItem moraleAreaPlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					moraleAreaPlotItem.PlotData = plotData;
					UniTask val = moraleAreaPlotItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaPlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			MoraleAreaPlotItem moraleAreaPlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)moraleAreaPlotItem).OnBeforeStartAsync();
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
				moraleAreaPlotItem.SetPlotActive(active: false);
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
	private struct _003CPlayEnterEffect_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaPlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaPlotItem moraleAreaPlotItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				if (!moraleAreaPlotItem.IsDestroyOrDestroying)
				{
					if (moraleAreaPlotItem.EnterTickPromise != null)
					{
						goto IL_007a;
					}
					moraleAreaPlotItem.EnterConfig = MoraleModel.Instance.UiEnterConfig;
					if (moraleAreaPlotItem.EnterConfig != null)
					{
						moraleAreaPlotItem.EnterTickPromise = MoraleTickPromise.Create(new MoraleTickPromiseParams
						{
							StartCallback = moraleAreaPlotItem.PlayEnterEffectStart,
							TickCallback = moraleAreaPlotItem.PlayEnterTickCallback
						});
						goto IL_007a;
					}
				}
				goto end_IL_000e;
				IL_007a:
				UniTask val2 = moraleAreaPlotItem.EnterTickPromise.PlayStart(moraleAreaPlotItem.GetCurveTime(moraleAreaPlotItem.EnterConfig.格子入场曲线));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEnterEffect_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_00e4;
				IL_00e4:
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
	private struct _003CPlayLoopEffect_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaPlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaPlotItem CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				if (!CS_0024_003C_003E8__locals11.IsDestroyOrDestroying)
				{
					if (CS_0024_003C_003E8__locals11.LoopTickPromise != null)
					{
						goto IL_008c;
					}
					CS_0024_003C_003E8__locals11.LoopConfig = MoraleModel.Instance.UiLoopConfig;
					if (CS_0024_003C_003E8__locals11.LoopConfig != null)
					{
						CS_0024_003C_003E8__locals11.LoopTickPromise = MoraleTickPromise.Create(new MoraleTickPromiseParams
						{
							StartCallback = CS_0024_003C_003E8__locals11.PlayLoopEffectStart,
							TickCallback = CS_0024_003C_003E8__locals11.PlayLoopTickCallback,
							EndCallback = () =>
							{
								CS_0024_003C_003E8__locals11.PlayLoopTickCallback(0f);
							}
						});
						goto IL_008c;
					}
				}
				goto end_IL_000e;
				IL_008c:
				UniTask val2 = CS_0024_003C_003E8__locals11.LoopTickPromise.PlayStart(CS_0024_003C_003E8__locals11.GetCurveTime(CS_0024_003C_003E8__locals11.LoopConfig.格子入场曲线));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayLoopEffect_003Ed__26>(ref val, ref this);
					return;
				}
				goto IL_00f6;
				IL_00f6:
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
	private struct _003CPlayNewUnlockEffect_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaPlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaPlotItem CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				if (!CS_0024_003C_003E8__locals9.IsDestroyOrDestroying)
				{
					if (CS_0024_003C_003E8__locals9.NewUnlockTickPromise != null)
					{
						goto IL_007a;
					}
					CS_0024_003C_003E8__locals9.EnterConfig = MoraleModel.Instance.UiEnterConfig;
					if (CS_0024_003C_003E8__locals9.EnterConfig != null)
					{
						CS_0024_003C_003E8__locals9.NewUnlockTickPromise = MoraleTickPromise.Create(new MoraleTickPromiseParams
						{
							StartCallback = CS_0024_003C_003E8__locals9.PlayNewUnlockEffectStart,
							EndCallback = () =>
							{
								CS_0024_003C_003E8__locals9.SetPlotNewUnlock(active: false);
							}
						});
						goto IL_007a;
					}
				}
				goto end_IL_000e;
				IL_007a:
				UniTask val2 = CS_0024_003C_003E8__locals9.NewUnlockTickPromise.PlayStart(CS_0024_003C_003E8__locals9.EnterConfig.解锁新格子播放所需时间);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewUnlockEffect_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_00df;
				IL_00df:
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

	public MoraleAreaPlotData PlotData;

	public BP_MoraleEffectConfig_C EnterConfig;

	public BP_MoraleEffectConfig_C LoopConfig;

	public MoraleTickPromise? EnterTickPromise;

	public MoraleTickPromise? NewUnlockTickPromise;

	public MoraleTickPromise? LoopTickPromise;

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init(UUIItem item, MoraleAreaPlotData plotData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.plotData = plotData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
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

	public void SetPlotActive(bool active)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void UpdatePlotState()
	{
		SetPlotActive(GetPlotIsActive());
	}

	public bool GetPlotIsActive()
	{
		int flagId = PlotData.FlagId;
		int areaId = PlotData.AreaId;
		return (MoraleModel.Instance.GetAreaData(areaId)?.GetFlag(flagId))?.IsActive ?? false;
	}

	public void SetPlotLight(bool active)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void SetPlotLightAlpha(float alpha)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetAlpha(alpha);
		}
	}

	public void SetPlotNewUnlock(bool active)
	{
		UUINiagara? uiNiagara = GetUiNiagara(3);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(active);
		}
	}

	private void PlayEnterEffectStart()
	{
		SetPlotActive(active: true);
		SetPlotLight(active: true);
		PlayEnterTickCallback(0f);
		SetPlotNewUnlock(active: false);
	}

	private void PlayEnterTickCallback(float addDeltaTime)
	{
		float curveValue = GetCurveValue(addDeltaTime, EnterConfig);
		SetPlotLightAlpha(curveValue);
	}

	private void PlayLoopEffectStart()
	{
		SetPlotActive(active: true);
		SetPlotLight(active: true);
		PlayLoopTickCallback(0f);
		SetPlotNewUnlock(active: false);
	}

	private void PlayLoopTickCallback(float addDeltaTime)
	{
		float curveValue = GetCurveValue(addDeltaTime, LoopConfig);
		SetPlotLightAlpha(curveValue);
	}

	private void PlayNewUnlockEffectStart()
	{
		SetPlotActive(active: true);
		SetPlotLight(active: false);
		SetPlotLightAlpha(0f);
		SetPlotNewUnlock(active: true);
	}

	private float GetCurveTime(UCurveFloat? curve)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		int num = ((curve != null) ? curve.FloatCurve.Keys.Num() : 0);
		return ((num > 0) ? curve.FloatCurve.Keys.Get(num - 1).Time : 1f) * 1000f;
	}

	private float GetCurveValue(float time, BP_MoraleEffectConfig_C? config)
	{
		UCurveFloat? obj = config?.格子入场曲线;
		if (obj == null)
		{
			return 0f;
		}
		return obj.GetFloatValue(time / 1000f);
	}

	public void OnTick(float delta)
	{
		EnterTickPromise?.Tick(delta);
		NewUnlockTickPromise?.Tick(delta);
		LoopTickPromise?.Tick(delta);
	}

	[AsyncStateMachine(typeof(_003CPlayEnterEffect_003Ed__24))]
	public UniTask PlayEnterEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEnterEffect_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEnterEffect_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayNewUnlockEffect_003Ed__25))]
	public UniTask PlayNewUnlockEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayNewUnlockEffect_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayNewUnlockEffect_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayLoopEffect_003Ed__26))]
	public UniTask PlayLoopEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLoopEffect_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLoopEffect_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EnterTickPromise?.Destroy();
		NewUnlockTickPromise?.Destroy();
		LoopTickPromise?.Destroy();
	}
}
