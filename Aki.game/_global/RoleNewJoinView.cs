using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleNewJoinView : UiViewBase
{
	private enum ERoleNewJoinComponents
	{
		NameText,
		AttributesItem,
		AttributesTexture,
		AttributesBoxSprite,
		StarParentItem,
		TxtDetail,
		BtnConfirm,
		BtnBack
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClickDetail_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleNewJoinView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleNewJoinView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = BlackScreenController.Instance.AddBlackScreenAsync("Start", EUiViewName.RoleNewJoinView);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClickDetail_003Ed__36>(ref val2, ref this);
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
				List<int> roleIdList = new List<int> { CS_0024_003C_003E8__locals4.RoleId };
				RoleController.Instance.CloseAndOpenRoleMainView(CS_0024_003C_003E8__locals4.ViewInfo.Name, ERoleAgentType.Normal, CS_0024_003C_003E8__locals4.RoleId, roleIdList, null, (bool _) =>
				{
					BlackScreenController.Instance.RemoveBlackScreen("Close", EUiViewName.RoleNewJoinView);
					CS_0024_003C_003E8__locals4.Finish();
				});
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleNewJoinView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleNewJoinView roleNewJoinView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				if (roleNewJoinView.GachaSequence != null)
				{
					UniTask val2 = roleNewJoinView.GachaSequence.PreLoadLevelSequence(roleNewJoinView.RoleId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				goto end_IL_000e;
				IL_0078:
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
	private struct _003COnCreateAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[1] { BlackScreenController.Instance.AddBlackScreenAsync("Start", EUiViewName.RoleNewJoinView) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__16>(ref val2, ref this);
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

	private int RoleId;

	protected UiCameraHandleData? UiCameraHandleData;

	private ANiagaraActor? CameraEffect;

	private ANiagaraActor? EffectGold;

	private ANiagaraActor? EffectPurple;

	private ANiagaraActor? EffectWhite;

	private AActor? SceneCamera;

	private BP_UpdateInteract_C? UpdateInteractBP;

	private SimpleGenericLayout? StarLayout;

	private UiBehaviorGachaSequence? GachaSequence;

	private int CurQuality;

	private bool IsDetail;

	public RoleNewJoinView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(DetailBtn)),
			(7, new Action(CloseBtn))
		};
	}

	protected override void OnBeforeCreate()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		RoleId = (int)(OpenParam ?? ((object)0));
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(RoleId);
		if (roleInfoById.HasValue)
		{
			RoleInfo value = roleInfoById.Value;
			CurQuality = value.QualityId;
		}
		GachaSequence = new UiBehaviorGachaSequence();
		AddUiBehavior(GachaSequence);
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__16))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnStart()
	{
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(4));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.PlaySequenceEventByStringParam, OnSequenceEventByStringParam);
		EventSystem.Instance.Add(EEventName.CloseGachaSceneView, (Action)CloseViewEvent);
	}

	protected override void OnHandleLoadScene()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		SceneCamera = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("SceneCamera1").Value, (ECollectActorType)0);
		if (GachaSequence != null && SceneCamera != null)
		{
			GachaSequence.BindSceneSequenceCamera(SceneCamera);
		}
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("Flash1").Value, (ECollectActorType)0);
		CameraEffect = (ANiagaraActor?)(object)((actorWithTag is ANiagaraActor) ? actorWithTag : null);
		AActor actorWithTag2 = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("BurstGold").Value, (ECollectActorType)0);
		EffectGold = (ANiagaraActor?)(object)((actorWithTag2 is ANiagaraActor) ? actorWithTag2 : null);
		AActor actorWithTag3 = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("BurstPurple").Value, (ECollectActorType)0);
		EffectPurple = (ANiagaraActor?)(object)((actorWithTag3 is ANiagaraActor) ? actorWithTag3 : null);
		AActor actorWithTag4 = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("BurstWhite").Value, (ECollectActorType)0);
		EffectWhite = (ANiagaraActor?)(object)((actorWithTag4 is ANiagaraActor) ? actorWithTag4 : null);
		UpdateInteractBP = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("UpdateInteractBP").Value, (ECollectActorType)0) as BP_UpdateInteract_C;
		if (UpdateInteractBP != null)
		{
			((AActor)UpdateInteractBP).SetTickableWhenPaused(true);
			if (GachaSequence != null)
			{
				GachaSequence.BindUpdateInteractBp(UpdateInteractBP);
			}
		}
		if (CameraEffect != null && SceneCamera != null)
		{
			((AActor)CameraEffect).K2_AttachToActor(SceneCamera, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
		}
		if (EffectGold != null && SceneCamera != null)
		{
			((AActor)EffectGold).K2_AttachToActor(SceneCamera, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
		}
		if (EffectPurple != null && SceneCamera != null)
		{
			((AActor)EffectPurple).K2_AttachToActor(SceneCamera, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
		}
		if (EffectWhite != null && SceneCamera != null)
		{
			((AActor)EffectWhite).K2_AttachToActor(SceneCamera, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
		}
		FVectorDouble val = new FVectorDouble(200.0, 0.0, 0.0);
		FVectorDouble val2 = new FVectorDouble(60.0, 0.0, 0.0);
		FRotator val3 = new FRotator(0f, 90f, 0f);
		FHitResult val4 = new FHitResult();
		FHitResult val5 = new FHitResult();
		if (CameraEffect != null)
		{
			((AActor)CameraEffect).D_K2_SetActorRelativeLocation(val2, false, ref val4, false);
			((AActor)CameraEffect).K2_SetActorRelativeRotation(val3, false, ref val5, false);
		}
		if (EffectGold != null)
		{
			((AActor)EffectGold).D_K2_SetActorRelativeLocation(val, false, ref val4, false);
			((AActor)EffectGold).K2_SetActorRelativeRotation(val3, false, ref val5, false);
		}
		if (EffectPurple != null)
		{
			((AActor)EffectPurple).D_K2_SetActorRelativeLocation(val, false, ref val4, false);
			((AActor)EffectPurple).K2_SetActorRelativeRotation(val3, false, ref val5, false);
		}
		if (EffectWhite != null)
		{
			((AActor)EffectWhite).D_K2_SetActorRelativeLocation(val, false, ref val4, false);
			((AActor)EffectWhite).K2_SetActorRelativeRotation(val3, false, ref val5, false);
		}
		UiCameraHandleData = UiCameraModel.Instance.PushCameraHandleByHandleName("1041_New", blend: true, playSequence: true, "10007");
	}

	protected override void OnAfterShow()
	{
		IsDetail = false;
		Refresh();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlaySequenceEventByStringParam, (Delegate)new Action<string>(OnSequenceEventByStringParam));
		EventSystem.Instance.Remove(EEventName.CloseGachaSceneView, (Action)CloseViewEvent);
	}

	protected override void OnBeforeDestroy()
	{
		if (UiCameraHandleData != null)
		{
			UiCameraModel.Instance.PopCameraHandle(UiCameraHandleData, "10007");
		}
	}

	protected void OnSequenceEventByStringParam(string param)
	{
		if (!(param == "Flash1"))
		{
			if (!(param == "Flash2"))
			{
				return;
			}
			if (CurQuality == 5)
			{
				if (EffectGold != null)
				{
					((AActor)EffectGold).SetActorHiddenInGame(false);
					UNiagaraComponent niagaraComponent = EffectGold.NiagaraComponent;
					if (niagaraComponent != null)
					{
						niagaraComponent.ReinitializeSystem();
					}
				}
			}
			else if (CurQuality == 4)
			{
				if (EffectPurple != null)
				{
					((AActor)EffectPurple).SetActorHiddenInGame(false);
					UNiagaraComponent niagaraComponent2 = EffectPurple.NiagaraComponent;
					if (niagaraComponent2 != null)
					{
						niagaraComponent2.ReinitializeSystem();
					}
				}
			}
			else if (CurQuality == 3 && EffectWhite != null)
			{
				((AActor)EffectWhite).SetActorHiddenInGame(false);
				UNiagaraComponent niagaraComponent3 = EffectWhite.NiagaraComponent;
				if (niagaraComponent3 != null)
				{
					niagaraComponent3.ReinitializeSystem();
				}
			}
			return;
		}
		ANiagaraActor? cameraEffect = CameraEffect;
		if (cameraEffect != null)
		{
			UNiagaraComponent niagaraComponent4 = cameraEffect.NiagaraComponent;
			if (niagaraComponent4 != null)
			{
				niagaraComponent4.ReinitializeSystem();
			}
		}
	}

	private void Refresh()
	{
		HideBackgroundEffects();
		RefreshView();
		PlayGachaSequence();
		UiViewSequence.StopPrevSequence(needEvent: false);
		UiViewSequence.PlaySequence("Show", blockClick: true);
	}

	private void RefreshView()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		int roleId = RoleId;
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(roleId);
		if (!roleInfoById.HasValue)
		{
			return;
		}
		CommonConfig instance = CommonConfig.Instance;
		RoleInfo value = roleInfoById.Value;
		Nullable elementConfig = instance.GetElementConfig(value.ElementId);
		if (elementConfig.HasValue)
		{
			UUITexture? texture = GetTexture(3);
			ElementInfo value2 = elementConfig.Value;
			((UUIItem)texture).SetColor(FColor.FromHex(value2.ElementColor));
			UUITexture texture2 = GetTexture(2);
			value2 = elementConfig.Value;
			SetTextureByPath(value2.Icon, texture2);
			value2 = elementConfig.Value;
			FColor color = FColor.FromHex(value2.ElementColor);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetColor(color);
			}
		}
		UUIText? text = GetText(0);
		value = roleInfoById.Value;
		text.ShowTextNew(value.Name);
		UUIText? text2 = GetText(5);
		value = roleInfoById.Value;
		text2.ShowTextNew(value.Introduction);
		StarLayout.RebuildLayout(CurQuality);
		BlackScreenController.Instance.RemoveBlackScreen("Close", EUiViewName.RoleNewJoinView);
	}

	protected void PlayGachaSequence()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		if (GachaSequence != null)
		{
			FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
			val.bRestoreState = true;
			val.bPauseAtEnd = true;
			GachaSequence.SetSequencePlayBackSetting(RoleId, val);
			GachaSequence.PlayRoleSequence(RoleId);
			ShowRole();
		}
	}

	private void ShowRole()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(RoleId);
		if (!roleInfoById.HasValue)
		{
			return;
		}
		RoleInfo value = roleInfoById.Value;
		if (value.Id == 1302)
		{
			UpdateInteractBP?.Yinlin();
			return;
		}
		value = roleInfoById.Value;
		if (value.Id == 1404)
		{
			UpdateInteractBP?.Jiyan();
			return;
		}
		value = roleInfoById.Value;
		if (value.Id == 1203)
		{
			UpdateInteractBP?.Anke();
			return;
		}
		value = roleInfoById.Value;
		if (value.Id == 1503)
		{
			UpdateInteractBP?.Jueyuan();
			return;
		}
		value = roleInfoById.Value;
		if (value.Id == 1301)
		{
			UpdateInteractBP?.Kakaluo();
			return;
		}
		value = roleInfoById.Value;
		if (value.Id == 1603)
		{
			UpdateInteractBP?.Chun();
			return;
		}
		value = roleInfoById.Value;
		if (value.Id == 1104)
		{
			UpdateInteractBP?.Awu();
			return;
		}
		value = roleInfoById.Value;
		if (value.QualityId == 5)
		{
			UpdateInteractBP?.CharacterGolden();
			return;
		}
		value = roleInfoById.Value;
		if (value.QualityId == 4)
		{
			UpdateInteractBP?.CharacterPurple();
		}
	}

	private void HideBackgroundEffects()
	{
		if (EffectGold != null)
		{
			((AActor)EffectGold).SetActorHiddenInGame(true);
			UNiagaraComponent niagaraComponent = EffectGold.NiagaraComponent;
			if (niagaraComponent != null)
			{
				((UActorComponent)niagaraComponent).Deactivate();
			}
		}
		if (EffectPurple != null)
		{
			((AActor)EffectPurple).SetActorHiddenInGame(true);
			UNiagaraComponent niagaraComponent2 = EffectPurple.NiagaraComponent;
			if (niagaraComponent2 != null)
			{
				((UActorComponent)niagaraComponent2).Deactivate();
			}
		}
		if (EffectWhite != null)
		{
			((AActor)EffectWhite).SetActorHiddenInGame(true);
			UNiagaraComponent niagaraComponent3 = EffectWhite.NiagaraComponent;
			if (niagaraComponent3 != null)
			{
				((UActorComponent)niagaraComponent3).Deactivate();
			}
		}
	}

	private void Finish()
	{
		EventSystem.Instance.Emit(EEventName.CloseGachaSceneView);
	}

	protected void CloseViewEvent()
	{
		BindCloseUiScene();
	}

	private void BindCloseUiScene()
	{
		AfterCloseUiScene(ret: true);
	}

	private void AfterCloseUiScene(bool ret)
	{
		if (ret)
		{
			if (UiManager.Instance.IsViewShow(ViewInfo.Name))
			{
				CloseMe();
			}
			EventSystem.Instance.Emit(EEventName.AfterCloseGachaScene);
		}
	}

	private void CloseBtn()
	{
		Finish();
	}

	private void DetailBtn()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDetail)
		{
			IsDetail = true;
			UniTaskExtensions.Forget(ClickDetail());
		}
	}

	[AsyncStateMachine(typeof(_003CClickDetail_003Ed__36))]
	private UniTask ClickDetail()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClickDetail_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClickDetail_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
