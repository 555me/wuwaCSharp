using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.Plot.PlotView;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotPortraitItem : PlotPortraitItemBase
{
	private static class EPlotPortraitItem
	{
		public const int Name = 0;

		public const int HeadIcon = 1;

		public const int Frame = 2;

		public const int NormalCall = 3;

		public const int VideoCall = 4;

		public const int AudioCall = 5;

		public const int InterferenceCall = 6;

		public const int EmergencyCall = 7;

		public const int HeadIconNiagara = 8;

		public const int MonsterDisplayCall = 9;

		public const int CommonBg = 10;

		public const int MonsterDisplayTexture = 11;

		public const int MonsterIconNiagara = 12;

		public const int MonsterName = 13;

		public const int MonsterIntroduce = 14;

		public const int AudioCallLine = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHideAsyncImplementImplement_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItem plotPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AudioController.Instance.PostEventByUi(PlotModel.Instance.PlotGlobalConfig.CallHideAudioEvent, plotPortraitItem.AudioPlayResult, (int?)null, (FOnAkPostEventCallback)null);
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = plotPortraitItem.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__28>(ref val2, ref this);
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
				plotPortraitItem.IsShowingPlotPortraitItem = false;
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
	private struct _003COnShowAsyncImplementImplement_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItem plotPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				}
				plotPortraitItem.IsShowingPlotPortraitItem = true;
				CustomPromise<bool> stopPromise = new CustomPromise<bool>();
				if (plotPortraitItem.AudioPlayResult.PlayingIds.Count != 0)
				{
					AudioController.Instance.StopEvent(plotPortraitItem.AudioPlayResult, true, (int?)null);
				}
				AudioController.Instance.SetSwitch("phone_call", plotPortraitItem.AudioSwitchMap[plotPortraitItem.OwnedSetHeadIcon.Type], (AActor)(object)plotPortraitItem.RootActor);
				AudioController.Instance.PostEventByUi(PlotModel.Instance.PlotGlobalConfig.CallShowAudioEvent, plotPortraitItem.AudioPlayResult, (int?)null, (FOnAkPostEventCallback)null);
				if (plotPortraitItem.SequenceMap.TryGetValue(plotPortraitItem.OwnedSetHeadIcon.Type, out string value))
				{
					UniTask val2 = plotPortraitItem.LevelSequencePlayer.PlaySequenceAsync(value, stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0129;
				}
				goto end_IL_000e;
				IL_0129:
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
	private struct _003CSwitchAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchAsync_003Ed__24>(ref val, ref this);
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

	private const float VELOCITY_FOLLOW = 0.01f;

	private const float ARM_LENGTH_MIN = 100f;

	private const float ARM_LENGTH_MAX = 350f;

	private const float HORI_DEC_RATIO = 4f;

	private const float HORI_INC_RATIO = 0.3f;

	private const float SCALE_RATIO = 0.002f;

	private const float VO_RTPC_VALUE_MIN = -48f;

	private const float VO_RTPC_VALUE_MAX = 0f;

	private const string AUDIO_GROUP_NAME = "phone_call";

	private int TickId;

	private FVector2D TargetOffset;

	private Nullable TargetScale;

	private readonly float TargetRefreshInterval;

	private float CurTime;

	private FVector4 MatParam;

	private float VoRtpcValue;

	private bool IsShowingPlotPortraitItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly PlayResult AudioPlayResult = new PlayResult();

	private readonly Dictionary<EHeadStyle, string> AudioSwitchMap = new Dictionary<EHeadStyle, string>
	{
		{
			(EHeadStyle)0,
			"call_01"
		},
		{
			(EHeadStyle)1,
			"call_02"
		},
		{
			(EHeadStyle)2,
			"call_03"
		},
		{
			(EHeadStyle)3,
			"call_04"
		}
	};

	private readonly Dictionary<EHeadStyle, string> SequenceMap = new Dictionary<EHeadStyle, string>
	{
		{
			(EHeadStyle)0,
			"Start01"
		},
		{
			(EHeadStyle)1,
			"Start01"
		},
		{
			(EHeadStyle)2,
			"Start02"
		},
		{
			(EHeadStyle)3,
			"Start03"
		}
	};

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUINiagara));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override UniTask CreateAndShowAsync(UUIItem parentItem)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return CreateThenShowByResourceIdAsync("UiItem_PlotCall_Prefab", parentItem, usePool: true);
	}

	[AsyncStateMachine(typeof(_003CSwitchAsync_003Ed__24))]
	public UniTask SwitchAsync(IHeadStyle param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected I4, but got Unknown
		HideAll();
		TickId = PlotController.Instance.AddTick(OnTick);
		EHeadStyle type = OwnedSetHeadIcon.Type;
		switch ((int)type)
		{
		case 0:
			ShowVideoCall();
			break;
		case 1:
			ShowAudioCall();
			break;
		case 2:
			ShowInterferenceCall();
			break;
		case 3:
			ShowEmergencyCall();
			break;
		case 5:
			ShowMonsterDispalyCall();
			break;
		case 4:
			break;
		}
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__27))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__28))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		PlotController.Instance.RemoveTick(TickId);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		CurTime = 0f;
		TickId = 0;
	}

	private void ShowVideoCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(true);
		GetItem(2).SetUIActive(true);
		GetText(0).ShowTextNew(string.IsNullOrEmpty(Name) ? "" : Name);
		UUITexture texture = GetTexture(1);
		UUINiagara? uiNiagara = GetUiNiagara(8);
		((UUITextureBase)texture).SetTexture(Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("head_portrait_01", "Mask", Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("head_portrait_02", "Mask", Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("head_portrait_03", "Mask", Texture);
		uiNiagara.SetNiagaraVarFloat("Size X", ((UUIItem)texture).Width);
		uiNiagara.SetNiagaraVarFloat("Size Y", ((UUIItem)texture).Height);
	}

	private void ShowAudioCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(3).SetUIActive(true);
		GetItem(5).SetUIActive(true);
		GetText(0).ShowTextNew(string.IsNullOrEmpty(Name) ? "" : Name);
	}

	private void ShowInterferenceCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(6).SetUIActive(true);
		GetItem(2).SetUIActive(true);
	}

	private void ShowEmergencyCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(7).SetUIActive(true);
		GetItem(2).SetUIActive(true);
	}

	private void ShowMonsterDispalyCall()
	{
		GetItem(9).SetUIActive(true);
		((UUITextureBase)GetTexture(11)).SetTexture(Texture);
		UUINiagara? uiNiagara = GetUiNiagara(12);
		uiNiagara.SetNiagaraEmitterCustomTexture("Frame001", "BaseTexture", Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("Frame001", "BackgroundTexture", Texture);
		GetText(13).ShowTextNew(string.IsNullOrEmpty(Name) ? "" : Name);
		GetText(14).ShowTextNew(string.IsNullOrEmpty(Intro) ? "" : Intro);
	}

	private void HideAll()
	{
		GetItem(2).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(10).SetUIActive(false);
	}

	public void OnTick(float delta)
	{
		if (CanRefresh())
		{
			CurTime += delta;
			if (!(CurTime < TargetRefreshInterval))
			{
				CurTime = 0f;
				RefreshTargetParams();
				RefreshAnchorOffset(delta);
				RefreshScale();
				RefreshWaveMatParams();
			}
		}
	}

	private void RefreshTargetParams()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)Global.BaseCharacter).D_K2_GetActorLocation();
		FVector val2 = FVectorDouble.op_Implicit(ref val);
		FVector2D val3 = new FVector2D();
		TsCharacterController? characterController = Global.CharacterController;
		val = FVectorDouble.op_Implicit(ref val2);
		UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref val3, true);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		TargetOffset = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val3);
		TargetOffset.Y = UiLayer.Instance.UiRootItem.Height / 2f;
		Vector cameraLocation = CameraModel.Instance.MainModel.CameraLocation;
		if (cameraLocation != null)
		{
			double d = Math.Pow(cameraLocation.X - (double)val2.X, 2.0) + Math.Pow(cameraLocation.Y - (double)val2.Y, 2.0) + Math.Pow(cameraLocation.Z - (double)val2.Z, 2.0);
			d = (float)Math.Sqrt(d);
			if (d < 100.0)
			{
				TargetOffset.X -= (100f - (float)d) * 4f;
			}
			else if (d > 350.0)
			{
				TargetOffset.X += ((float)d - 350f) * 0.3f;
				float num = MathUtils.Instance.Clamp(1f - ((float)d - 350f) * 0.002f, 0.5f, 1f);
				TargetScale = new FVector(num);
			}
		}
	}

	private void RefreshAnchorOffset(float delta)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		FVector2D anchorOffset = RootItem.GetAnchorOffset();
		float num = MathUtils.Instance.Clamp(delta * 0.01f, 0f, 1f);
		float anchorOffsetX = MathUtils.Instance.Lerp(anchorOffset.X, TargetOffset.X, num);
		float anchorOffsetY = MathUtils.Instance.Lerp(anchorOffset.Y, TargetOffset.Y, num);
		RootItem.SetAnchorOffsetX(anchorOffsetX);
		RootItem.SetAnchorOffsetY(anchorOffsetY);
	}

	private void RefreshScale()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (TargetScale.HasValue)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIItemScale(TargetScale.GetValueOrDefault());
			}
		}
	}

	private void RefreshWaveMatParams()
	{
	}

	private bool CanRefresh()
	{
		if (IsShowingPlotPortraitItem && GetActive())
		{
			return Global.BaseCharacter != null;
		}
		return false;
	}

	public PlotPortraitItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
