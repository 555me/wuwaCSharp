using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseSeqCharacter;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Data.GaCha.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Gacha.Data;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaScanView(UiViewInfo viewInfo) : GachaSceneView(viewInfo)
{
	private enum EGachaScanCom
	{
		SkipBtn,
		NextBtn,
		NameText,
		AttributesItem,
		AttributeTexture,
		AttributeBoxTexture,
		StarLayout,
		ConvertParentItem,
		ConvertItem,
		ExtraParentItem,
		ExtraItem,
		NewItem,
		FiveStarPanel,
		InfoPanel,
		BottomExtraRewardParentItem,
		BottomExtraRewardTexture,
		BottomExtraRewardCountText,
		BottomExtraRewardNameText,
		ShareInfo,
		ShareBtn,
		ShareReward,
		ShareRewardTip,
		PanelMask
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFinishAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaScanView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaScanView CS_0024_003C_003E8__locals3 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = BlackScreenController.Instance.AddBlackScreenAsync("Start", "GachaSkip");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishAsync_003Ed__67>(ref val2, ref this);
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
				CameraController.Instance.SetViewTarget(CS_0024_003C_003E8__locals3.OriginalCamera, "GachaScanView.Finish", 0f, (EViewTargetBlendFunction)0);
				UiManager.Instance.OpenView(EUiViewName.GachaResultView, CS_0024_003C_003E8__locals3.OpenParam, (bool _1, int _2) =>
				{
					UiManager.Instance.CloseView(CS_0024_003C_003E8__locals3.ViewInfo.Name);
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
	private struct _003COnBeforeStartAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaScanView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<AActor?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaScanView CS_0024_003C_003E8__locals21 = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<AActor> val;
				bool flag;
				GachaResult[] curGachaResult;
				AActor result;
				switch (num)
				{
				default:
					RenderUtil.BeginPSOSyncMode();
					CS_0024_003C_003E8__locals21.NeedProcessSkyBlending = UKismetSystemLibrary.GetConsoleVariableIntValue("r.SkyBlending.AllowSettingLerpPerFrame") == 0;
					if (CS_0024_003C_003E8__locals21.NeedProcessSkyBlending)
					{
						UKuroSequencePerformanceManager.SimpleExecuteCommand("r.SkyBlending.AllowSettingLerpPerFrame 1");
					}
					if (Info.Instance.IsLowMemoryDevice)
					{
						CS_0024_003C_003E8__locals21.OriginDepthOfFieldQuality = UKismetSystemLibrary.GetConsoleVariableIntValue("r.DepthOfFieldQuality");
						if (CS_0024_003C_003E8__locals21.OriginDepthOfFieldQuality != 0)
						{
							UKuroSequencePerformanceManager.SimpleExecuteCommand("r.DepthOfFieldQuality 0");
						}
					}
					if (CS_0024_003C_003E8__locals21.OpenParam is IGachaViewOpenData { SkipOnLoadResourceFinish: not false })
					{
						List<int> list = new List<int>();
						curGachaResult = GachaModel.Instance.CurGachaResult;
						foreach (GachaResult gachaResult in curGachaResult)
						{
							list.Add(gachaResult.Proto_GachaReward.ItemId);
						}
						val3 = GachaModel.Instance.PreloadGachaSequence(list.ToArray());
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__44>(ref val2, ref this);
							return;
						}
						goto IL_013b;
					}
					goto IL_0142;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02c2;
					}
					IL_01bc:
					val2.GetResult();
					CS_0024_003C_003E8__locals21.AddChild(CS_0024_003C_003E8__locals21.ShareRewardInfo);
					CS_0024_003C_003E8__locals21.GachaResult = GachaModel.Instance.CurGachaResult;
					if (CS_0024_003C_003E8__locals21.GachaResult == null)
					{
						CS_0024_003C_003E8__locals21.GachaResult = Array.Empty<GachaResult>();
					}
					CS_0024_003C_003E8__locals21.GetItem(12).SetUIActive(false);
					flag = false;
					curGachaResult = CS_0024_003C_003E8__locals21.GachaResult;
					for (int i = 0; i < curGachaResult.Length; i++)
					{
						GachaReward? proto_GachaReward = curGachaResult[i].Proto_GachaReward;
						int itemId = ((proto_GachaReward != null) ? proto_GachaReward.ItemId : 0);
						if (GachaModel.Instance.GetGachaQuality(itemId) == GachaDefine.EItemQuality.Gold)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						break;
					}
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_FiveStar", CS_0024_003C_003E8__locals21.GetItem(12), null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnBeforeStartAsync_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_02c2;
					IL_013b:
					val2.GetResult();
					goto IL_0142;
					IL_0142:
					CS_0024_003C_003E8__locals21.ShareRewardInfo = new ShareRewardInfo();
					val3 = CS_0024_003C_003E8__locals21.ShareRewardInfo.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(21)).GetOwner());
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__44>(ref val2, ref this);
						return;
					}
					goto IL_01bc;
					IL_02c2:
					result = val.GetResult();
					if (result != null)
					{
						UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
						UUIItem uiItem = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
						CS_0024_003C_003E8__locals21.FiveStarLevelSequencePlayer = new LevelSequencePlayer(uiItem);
						CS_0024_003C_003E8__locals21.FiveStarLevelSequencePlayer.BindSequenceCloseEvent((string _) =>
						{
							CS_0024_003C_003E8__locals21.GetItem(12).SetUIActive(false);
							CS_0024_003C_003E8__locals21.AfterFiveStarAnimation();
						});
						break;
					}
					goto end_IL_000e;
				}
				CS_0024_003C_003E8__locals21.OriginalCamera = CameraController.Instance.MainModel.CurrentCameraActor;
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

	public static readonly FName SCENE_CAMERA_TAG = FNameUtil.GetDynamicFName("SequenceCamera").Value;

	public static readonly FName SCENE_ROLE_TAG = FNameUtil.GetDynamicFName("Role").Value;

	protected GachaResult[]? GachaResult;

	protected int CurIndex;

	protected int LastIndex = -1;

	private SmallItemGrid? ConvertItem;

	private SmallItemGrid? ExtraItem;

	private ULevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? FiveStarLevelSequencePlayer;

	private LevelSequencePlayer? UiLevelSequencePlayer;

	private ALevelSequenceActor? SequenceActor;

	private ANiagaraActor? CameraEffect;

	private ANiagaraActor? EffectGold;

	private ANiagaraActor? EffectPurple;

	private ANiagaraActor? EffectWhite;

	private AActor? SceneCamera;

	private SimpleGenericLayout? StarLayout;

	private ShareRewardInfo? ShareRewardInfo;

	private int MaterialId;

	private int ScabbardMaterialId;

	private int WeaponColorMaterialId;

	private int WeaponColorScabbardMaterialId;

	private BP_UpdateInteract_C? UpdateInteractBP;

	private int CurQuality;

	private bool IsOnlyShowGold;

	private UDataTable? WeaponDataTable;

	private TimerHandle? PlayUiSequenceTimerId;

	private int RoleBeforeEndFrame = 190;

	private int WeaponBeforeEndFrame = 190;

	private bool IsCanContinue;

	private bool IsWeaponToEnd;

	private bool IsUiShowFinished;

	private AActor? OriginalCamera;

	private bool NeedProcessSkyBlending;

	private int OriginDepthOfFieldQuality;

	private const string NIAGARA_TICK_OPTIMIZE_CVAR = "Kuro.Niagara.SystemSimulation.TickOptimizeEnable";

	private int? NiagaraTickOptimizeBeforeGacha;

	private SkeletalObserverHandle? GachaItemObserver;

	private SkeletalObserverHandle? GachaWeaponScabbardObserver;

	private GachaResult GetCurResult()
	{
		return GachaResult[CurIndex];
	}

	private GachaResult? GetLastResult()
	{
		if (LastIndex < 0)
		{
			return null;
		}
		return GachaResult[LastIndex];
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIText)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIButtonComponent)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(SkipBtn)),
			(1, new Action(NextBtn)),
			(19, new Action(ShareBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__44))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterOpenUiScene()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		SceneCamera = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("SceneCamera1").Value, (ECollectActorType)0);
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
	}

	private void HideBackgroundEffects()
	{
		ANiagaraActor? effectGold = EffectGold;
		if (effectGold != null)
		{
			((AActor)effectGold).SetActorHiddenInGame(true);
		}
		ANiagaraActor? effectPurple = EffectPurple;
		if (effectPurple != null)
		{
			((AActor)effectPurple).SetActorHiddenInGame(true);
		}
		ANiagaraActor? effectWhite = EffectWhite;
		if (effectWhite != null)
		{
			((AActor)effectWhite).SetActorHiddenInGame(true);
		}
		ANiagaraActor? effectGold2 = EffectGold;
		if (effectGold2 != null)
		{
			UNiagaraComponent niagaraComponent = effectGold2.NiagaraComponent;
			if (niagaraComponent != null)
			{
				((UActorComponent)niagaraComponent).Deactivate();
			}
		}
		ANiagaraActor? effectPurple2 = EffectPurple;
		if (effectPurple2 != null)
		{
			UNiagaraComponent niagaraComponent2 = effectPurple2.NiagaraComponent;
			if (niagaraComponent2 != null)
			{
				((UActorComponent)niagaraComponent2).Deactivate();
			}
		}
		ANiagaraActor? effectWhite2 = EffectWhite;
		if (effectWhite2 != null)
		{
			UNiagaraComponent niagaraComponent3 = effectWhite2.NiagaraComponent;
			if (niagaraComponent3 != null)
			{
				((UActorComponent)niagaraComponent3).Deactivate();
			}
		}
	}

	private void InitProduct()
	{
		ConvertItem = new SmallItemGrid();
		ConvertItem.Initialize(((UActorComponent)GetItem(8)).GetOwner());
		ExtraItem = new SmallItemGrid();
		ExtraItem.Initialize(((UActorComponent)GetItem(10)).GetOwner());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.PlaySequenceEventByStringParam, OnSequenceEventByStringParam);
		EventSystem.Instance.Add(EEventName.OnFirstShare, (Action)RefreshShare);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlaySequenceEventByStringParam, (Delegate)new Action<string>(OnSequenceEventByStringParam));
		EventSystem.Instance.Remove(EEventName.OnFirstShare, (Action)RefreshShare);
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected void Refresh()
	{
		HideBackgroundEffects();
		GachaReward? proto_GachaReward = GetCurResult().Proto_GachaReward;
		int num = ((proto_GachaReward != null) ? proto_GachaReward.ItemId : 0);
		if (num <= 0)
		{
			Log.Instance.Error((ELogModule)160, (ELogAuthor)44, "抽卡获得物品为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GachaDefine.EItemQuality gachaQuality = GachaModel.Instance.GetGachaQuality(num);
		switch (gachaQuality)
		{
		case GachaDefine.EItemQuality.Blue:
			AudioSystem.Instance.SetState("ui_gacha_quality", "normal", true);
			break;
		case GachaDefine.EItemQuality.Purple:
			AudioSystem.Instance.SetState("ui_gacha_quality", "purple", true);
			break;
		case GachaDefine.EItemQuality.Gold:
			AudioSystem.Instance.SetState("ui_gacha_quality", "golden", true);
			break;
		}
		AudioSystem.Instance.PostEvent("ui_gacha_scan_next");
		if (gachaQuality == GachaDefine.EItemQuality.Gold)
		{
			GetItem(12).SetUIActive(true);
			FiveStarLevelSequencePlayer?.PlayLevelSequenceByName("Start", blockClick: true);
		}
		else
		{
			AfterFiveStarAnimation();
		}
	}

	private void RefreshShare()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurQuality >= 5 && ChannelController.Instance.CouldShare();
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		Nullable config = ConfigShareRewardById.GetConfig((GachaConfig.Instance.GetItemIdType(GetCurResult().Proto_GachaReward.ItemId) == InventoryDefine.EItemDataType.WeaponItem) ? 4 : 3, true);
		if (!config.HasValue)
		{
			return;
		}
		ChannelModel instance = ChannelModel.Instance;
		ShareReward value = config.Value;
		bool flag2 = instance.CouldGetShareReward((EShareActionId)value.Id);
		UUIItem? item2 = GetItem(20);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		if (!flag2)
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>();
		value = config.Value;
		foreach (KeyValuePair<int, int> item3 in value.Reward())
		{
			list.Add((item3.Key, item3.Value));
		}
		(int, int) tuple = list[0];
		ShareRewardInfo?.SetItemInfo(tuple.Item1, tuple.Item2);
	}

	protected void AfterFiveStarAnimation()
	{
		RefreshModel();
		RefreshView();
		RefreshShare();
	}

	protected void RefreshView()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		GachaResult curResult = GetCurResult();
		int itemId = curResult.Proto_GachaReward.ItemId;
		InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(curResult.Proto_GachaReward.ItemId);
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return;
		}
		Nullable val = null;
		int num = 0;
		if (UiLevelSequencePlayer.IsPlayingSequence("Show"))
		{
			UiLevelSequencePlayer.StopSequenceByKey("Show");
		}
		UiLevelSequencePlayer?.StopSequenceByKey("ConvertShow");
		GetItem(13).SetAlpha(0f);
		GetItem(22).SetAlpha(0f);
		GetItem(18).GetParentAsUIItem().SetUIActive(false);
		switch (itemIdType)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			GetItem(3).SetUIActive(true);
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(itemId);
			if (!roleInfoById.HasValue)
			{
				return;
			}
			val = roleInfoById.Value;
			RoleInfo value3 = val.Value;
			num = value3.QualityId;
			value3 = val.Value;
			int elementId = value3.ElementId;
			Nullable elementConfig = CommonConfig.Instance.GetElementConfig(elementId);
			if (elementConfig.HasValue)
			{
				UUITexture? texture = GetTexture(5);
				ElementInfo value4 = elementConfig.Value;
				((UUIItem)texture).SetColor(FColor.FromHex(value4.ElementColor));
				UUITexture texture2 = GetTexture(4);
				value4 = elementConfig.Value;
				SetTextureByPath(value4.Icon, texture2);
				value4 = elementConfig.Value;
				FColor color = FColor.FromHex(value4.ElementColor);
				((UUIItem)texture2).SetColor(color);
			}
			UUIText? text = GetText(2);
			value3 = val.Value;
			text.ShowTextNew(value3.Name);
			break;
		}
		default:
		{
			GetItem(3).SetUIActive(true);
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId);
			if (!weaponConfigByItemId.HasValue)
			{
				return;
			}
			GachaConfig instance = GachaConfig.Instance;
			WeaponConf value = weaponConfigByItemId.Value;
			Nullable gachaWeaponTransformConfig = instance.GetGachaWeaponTransformConfig(value.WeaponType);
			if (gachaWeaponTransformConfig.HasValue)
			{
				GachaWeaponTransform value2 = gachaWeaponTransformConfig.Value;
				SetTextureByPath(value2.WeaponTypeTexture, GetTexture(4));
			}
			FVector uIItemScale = new FVector(0.8f, 0.8f, 0.8f);
			((UUIItem)GetTexture(4)).SetUIItemScale(uIItemScale);
			((UUIItem)GetTexture(4)).SetColor(ColorUtils.ColorWhile);
			num = itemConfigData.QualityId;
			GetText(2).ShowTextNew(itemConfigData.Name);
			break;
		}
		}
		bool flag = num switch
		{
			4 => curResult.IsNew, 
			5 => true, 
			_ => false, 
		};
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(!flag);
		StarLayout.RebuildLayout(num);
		IReadOnlyList<GachaReward> proto_TransformRewards = curResult.Proto_TransformRewards;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(curResult.IsNew);
		}
		GetItem(7).SetUIActive(proto_TransformRewards != null && proto_TransformRewards.Count > 0);
		if (curResult.Proto_TransformRewards != null && curResult.Proto_TransformRewards.Count > 0)
		{
			ConvertItem.SetActive(visibility: true);
			GachaReward reward = curResult.Proto_TransformRewards[0];
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				ItemConfigId = reward.ItemId,
				BottomText = reward.ItemCount.ToString(),
				Data = null
			};
			ConvertItem.Apply(parameters);
			ConvertItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
			ConvertItem.BindOnExtendToggleRelease((MediumItemGridExtendCallback _) =>
			{
				ItemController.Instance.OpenItemTipsByItemId(reward.ItemId);
			});
		}
		else
		{
			ConvertItem.SetActive(visibility: false);
		}
		IReadOnlyList<GachaReward> proto_ExtraRewards = curResult.Proto_ExtraRewards;
		GetItem(9).SetUIActive((proto_ExtraRewards?.Count ?? 0) > 0);
		if (proto_ExtraRewards != null && proto_ExtraRewards.Count > 0)
		{
			ExtraItem.SetActive(visibility: true);
			GachaReward reward2 = proto_ExtraRewards[0];
			PropSmallItemGrid parameters2 = new PropSmallItemGrid
			{
				ItemConfigId = reward2.ItemId,
				BottomText = reward2.ItemCount.ToString(),
				Data = null
			};
			ExtraItem.Apply(parameters2);
			ExtraItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
			ExtraItem.BindOnExtendToggleRelease((MediumItemGridExtendCallback _) =>
			{
				ItemController.Instance.OpenItemTipsByItemId(reward2.ItemId);
			});
		}
		else
		{
			ExtraItem.SetActive(visibility: false);
		}
		if ((proto_ExtraRewards?.Count ?? 0) > 1)
		{
			GachaReward val2 = proto_ExtraRewards[1];
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("itemId", val2.ItemId);
			buffer[1] = ("itemCount", val2.ItemCount);
			instance2.Error((ELogModule)160, (ELogAuthor)8, "转换奖励只能有一个!, 请检查配置表", (ReadOnlySpan<(string, object)>)buffer);
		}
		GachaReward proto_BottomExtraReward = curResult.Proto_BottomExtraReward;
		GetItem(14).GetParentAsUIItem().SetUIActive(false);
		if (proto_BottomExtraReward != null && proto_BottomExtraReward.ItemId > 0 && proto_BottomExtraReward.ItemCount > 0)
		{
			SetItemIcon(GetTexture(15), proto_BottomExtraReward.ItemId);
			UUIText? text2 = GetText(16);
			if (text2 != null)
			{
				text2.SetText(proto_BottomExtraReward.ItemCount.ToString(), true);
			}
			GetItem(14).SetUIActive(true);
		}
		else
		{
			GetItem(14).SetUIActive(false);
		}
	}

	protected void RefreshModel()
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Expected Obj, but got Unknown
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected Obj, but got Unknown
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Expected Obj, but got Unknown
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		IsUiShowFinished = false;
		GachaResult lastResult = GetLastResult();
		if (lastResult != null)
		{
			int itemId = lastResult.Proto_GachaReward.ItemId;
			switch (GachaConfig.Instance.GetItemIdType(itemId))
			{
			case InventoryDefine.EItemDataType.RoleItem:
				HideRoleSequence();
				break;
			case InventoryDefine.EItemDataType.WeaponItem:
				HideWeaponObserver();
				break;
			}
		}
		GachaResult curResult = GetCurResult();
		if (curResult == null)
		{
			return;
		}
		int itemId2 = curResult.Proto_GachaReward.ItemId;
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(itemId2);
		if (!gachaTextureInfo.HasValue)
		{
			return;
		}
		string gachaSequencePath = GachaModel.Instance.GetGachaSequencePath(itemId2);
		InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(itemId2);
		ULevelSequence loadedSequence = GachaModel.Instance.GetLoadedSequence(gachaSequencePath);
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("RefreshModel");
		UKuroSequencePerformanceManager.OpenKuroPerformanceMode(loadedSequence);
		DestroySequence();
		CameraController.Instance.SetViewTarget(SceneCamera, "GachaScanView.RefreshModel", 0f, (EViewTargetBlendFunction)0);
		FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
		val.bRestoreState = true;
		val.bPauseAtEnd = true;
		AActor val2 = ActorSystem.Instance.Spawn(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null);
		SequenceActor = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
		if (SequenceActor == null)
		{
			return;
		}
		SequenceActor.PlaybackSettings = val;
		LevelSequencePlayer = SequenceActor.SequencePlayer;
		SequenceActor.SetSequence(loadedSequence);
		UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)loadedSequence, true);
		((AActor)SequenceActor).SetTickableWhenPaused(true);
		SequenceActor.AddBindingByTag(SCENE_CAMERA_TAG, SceneCamera, false, true);
		GachaTextureInfo value = gachaTextureInfo.Value;
		bool flag = !string.IsNullOrEmpty(value.BindPoint);
		if (itemIdType == InventoryDefine.EItemDataType.WeaponItem)
		{
			bool flag2 = GachaModel.Instance.ShouldUseWeaponGachaAnim();
			flag &= flag2;
		}
		if (RenderModuleController.Instance.DebugNewUiSceneWorkflow)
		{
			if (flag)
			{
				SequenceActor.bOverrideInstanceData = true;
				UObject defaultInstanceData = SequenceActor.DefaultInstanceData;
				UDefaultLevelSequenceInstanceData val3 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
				if (val3 != null)
				{
					value = gachaTextureInfo.Value;
					val3.TransformOriginActor = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(value.BindPoint).Value, (ECollectActorType)1);
				}
			}
			else
			{
				SequenceActor.bOverrideInstanceData = true;
				UObject defaultInstanceData2 = SequenceActor.DefaultInstanceData;
				UDefaultLevelSequenceInstanceData val4 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData2 is UDefaultLevelSequenceInstanceData) ? defaultInstanceData2 : null);
				if (val4 != null)
				{
					AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("KuroUiSceneRoot").Value, (ECollectActorType)1);
					if (actorWithTag != null)
					{
						val4.TransformOriginActor = actorWithTag;
					}
				}
			}
		}
		else if (flag)
		{
			SequenceActor.bOverrideInstanceData = true;
			UObject defaultInstanceData3 = SequenceActor.DefaultInstanceData;
			UDefaultLevelSequenceInstanceData val5 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData3 is UDefaultLevelSequenceInstanceData) ? defaultInstanceData3 : null);
			if (val5 != null)
			{
				value = gachaTextureInfo.Value;
				val5.TransformOriginActor = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(value.BindPoint).Value, (ECollectActorType)1);
			}
		}
		TArray<UObject> bindingByTagInTemplate = SequenceActor.GetBindingByTagInTemplate(SCENE_ROLE_TAG, true);
		int num = bindingByTagInTemplate.Num();
		for (int i = 0; i < num; i++)
		{
			UObject val6 = bindingByTagInTemplate.Get(i);
			AActor val7 = (AActor)(object)((val6 is AActor) ? val6 : null);
			if (val7 == null)
			{
				continue;
			}
			TArray<UActorComponent> val8 = val7.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			int num2 = val8.Num();
			for (int j = 0; j < num2; j++)
			{
				UActorComponent val9 = val8.Get(j);
				if (val9 != null)
				{
					val9.SetTickableWhenPaused(true);
				}
			}
			if (num2 == 0)
			{
				ASkeletalMeshActor val10 = (ASkeletalMeshActor)(object)((val7 is ASkeletalMeshActor) ? val7 : null);
				if (val10 != null)
				{
					USkeletalMeshComponent skeletalMeshComponent = val10.SkeletalMeshComponent;
					if (skeletalMeshComponent != null)
					{
						((UActorComponent)skeletalMeshComponent).SetTickableWhenPaused(true);
					}
				}
			}
			if (val7 is BP_BaseRole_Seq_V2_C)
			{
				val7.SetTickableWhenPaused(true);
				((FTickFunction)val7.PrimaryActorTick).bTickEvenWhenPaused = true;
			}
			if (val7 is BP_NpcCombinedMesh_C bP_NpcCombinedMesh_C)
			{
				((AActor)bP_NpcCombinedMesh_C).SetTickableWhenPaused(true);
				bP_NpcCombinedMesh_C.SetSkelTickableWhenPaused(bTickableWhenPaused: true);
				((FTickFunction)((AActor)bP_NpcCombinedMesh_C).PrimaryActorTick).bTickEvenWhenPaused = true;
			}
		}
		IsCanContinue = false;
		if (itemIdType == InventoryDefine.EItemDataType.RoleItem)
		{
			((UMovieSceneSequencePlayer)LevelSequencePlayer).OnPause.Add((Action)(() =>
			{
				IsCanContinue = true;
			}));
			FFrameTime time = ((UMovieSceneSequencePlayer)LevelSequencePlayer).GetStartTime().Time;
			((UMovieSceneSequencePlayer)LevelSequencePlayer).PlayToWithEventSweep(new FMovieSceneSequencePlaybackParams
			{
				Frame = time,
				Time = 0f,
				MarkedFrame = "A",
				PositionType = (EMovieScenePositionType)2,
				UpdateMethod = (EUpdatePositionMethod)0
			});
		}
		else
		{
			((UMovieSceneSequencePlayer)LevelSequencePlayer).OnPause.Add((Action)(() =>
			{
				if (!IsWeaponToEnd)
				{
					IsWeaponToEnd = true;
					IsCanContinue = IsUiShowFinished;
					ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
					if (levelSequencePlayer != null)
					{
						((UMovieSceneSequencePlayer)levelSequencePlayer).Play();
					}
				}
			}));
			IsWeaponToEnd = false;
			FFrameTime time2 = ((UMovieSceneSequencePlayer)LevelSequencePlayer).GetStartTime().Time;
			((UMovieSceneSequencePlayer)LevelSequencePlayer).PlayToWithEventSweep(new FMovieSceneSequencePlaybackParams
			{
				Frame = time2,
				MarkedFrame = "A",
				PositionType = (EMovieScenePositionType)2,
				UpdateMethod = (EUpdatePositionMethod)0
			});
		}
		PersonalUtil.ApplyTickableWhenPausedOnRuntimeBindings(SequenceActor);
		if (PlayUiSequenceTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(PlayUiSequenceTimerId);
			PlayUiSequenceTimerId = null;
		}
		int beforeEndFrame = 120;
		switch (itemIdType)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(itemId2);
			if (roleInfoById.HasValue)
			{
				RoleInfo value3 = roleInfoById.Value;
				CurQuality = value3.QualityId;
			}
			beforeEndFrame = RoleBeforeEndFrame;
			ShowRole();
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			ShowItemObserver(itemId2);
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId2);
			if (weaponConfigByItemId.HasValue)
			{
				WeaponConf value2 = weaponConfigByItemId.Value;
				CurQuality = value2.QualityId;
			}
			beforeEndFrame = GachaModel.Instance.GetGachaSequenceEndFrame(itemId2);
			break;
		}
		}
		if (UiLevelSequencePlayer.IsPlayingSequence("Show"))
		{
			UiLevelSequencePlayer.StopSequenceByKey("Show");
		}
		PlayUiSequenceTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			int value4 = ((UMovieSceneSequencePlayer)LevelSequencePlayer).GetCurrentTime().Time.FrameNumber.Value;
			if (((UMovieSceneSequencePlayer)LevelSequencePlayer).GetEndTime().Time.FrameNumber.Value - value4 < beforeEndFrame)
			{
				UiLevelSequencePlayer.PlayLevelSequenceByName("Show");
				TimerSystem.GameplayTimeInstance.Remove(PlayUiSequenceTimerId);
				PlayUiSequenceTimerId = null;
			}
		}), 100f, 1f, (Stat)null, (string)null, true);
	}

	private void HideWeaponObserver()
	{
		UiModelBase uiModelBase = GachaItemObserver?.Model;
		UiModelBase uiModelBase2 = GachaWeaponScabbardObserver?.Model;
		if (uiModelBase != null)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase, visible: false);
		}
		if (uiModelBase2 != null)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase2, visible: false);
		}
		DestroySequence();
	}

	private void ShowRole()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetCurResult().Proto_GachaReward.ItemId;
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(itemId);
		if (!roleInfoById.HasValue)
		{
			return;
		}
		RoleInfo value = roleInfoById.Value;
		if (value.QualityId == 5)
		{
			BP_UpdateInteract_C? updateInteractBP = UpdateInteractBP;
			if (updateInteractBP != null)
			{
				value = roleInfoById.Value;
				updateInteractBP.UpdateGachaShowItem(value.Id, 4);
			}
		}
		else
		{
			BP_UpdateInteract_C? updateInteractBP2 = UpdateInteractBP;
			if (updateInteractBP2 != null)
			{
				value = roleInfoById.Value;
				updateInteractBP2.UpdateGachaShowItem(value.Id, 3);
			}
		}
	}

	private void HideRoleSequence()
	{
		DestroySequence();
	}

	private void DestroySequence()
	{
		if (LevelSequencePlayer != null)
		{
			((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)LevelSequencePlayer).OnStop).Clear();
			((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)LevelSequencePlayer).OnPause).Clear();
			((UMovieSceneSequencePlayer)LevelSequencePlayer).Stop();
			LevelSequencePlayer = null;
		}
		ALevelSequenceActor? sequenceActor = SequenceActor;
		if (sequenceActor != null && ((UnrealObject)sequenceActor).IsValid())
		{
			SequenceActor.ResetBindings();
			SequenceActor.SetSequence((ULevelSequence)null);
			((AActor)SequenceActor).K2_DestroyActor();
			SequenceActor = null;
		}
	}

	private void ShowItemObserver(int itemId)
	{
		if (GachaConfig.Instance.GetItemIdType(itemId) == InventoryDefine.EItemDataType.WeaponItem)
		{
			HandleWeapon(itemId);
		}
	}

	private void HandleWeapon(int itemId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		SkeletalObserverHandle gachaItemObserver = GachaItemObserver;
		if (gachaItemObserver == null)
		{
			return;
		}
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId);
		if (!weaponConfigByItemId.HasValue)
		{
			return;
		}
		WeaponConf value2;
		TGachaWeaponTransform tGachaWeaponTransform;
		if (!DataTableUtil.TryGetDataTableRowStruct<SGachaWeaponTransform>(WeaponDataTable, itemId.ToString(), out SGachaWeaponTransform? value))
		{
			GachaConfig instance = GachaConfig.Instance;
			value2 = weaponConfigByItemId.Value;
			tGachaWeaponTransform = instance.GetGachaWeaponTransformConfig(value2.WeaponType);
		}
		else
		{
			tGachaWeaponTransform = value;
		}
		TGachaWeaponTransform transformData = tGachaWeaponTransform;
		UiModelBase weaponModel = gachaItemObserver.Model;
		if (weaponModel == null)
		{
			return;
		}
		UiModelLoadComponent? uiModelLoadComponent = weaponModel.CheckGetComponent<UiModelLoadComponent>();
		UiModelActorComponent weaponActorComponent = weaponModel.CheckGetComponent<UiModelActorComponent>();
		Action loadFinishCallBack = () =>
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Expected Obj, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			if (transformData == null || !transformData.ShowScabbard)
			{
				UiModelUtil.Instance.SetVisible(weaponModel, visible: true);
			}
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("WeaponCase").Value, (ECollectActorType)1);
			if (weaponActorComponent?.Actor != null && actorWithTag != null)
			{
				weaponActorComponent.Actor.K2_AttachToActor(actorWithTag, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
			}
			if (transformData != null)
			{
				Transform val = Transform.Create();
				Vector rotation = transformData.Rotation;
				Rotator val2 = Rotator.Create((float)rotation.Y, (float)rotation.Z, (float)rotation.X);
				float size = transformData.Size;
				Vector val3 = Vector.Create((double)size, (double)size, (double)size);
				val.SetLocation((IVector)(object)new FVector((float)transformData.Location.X, (float)transformData.Location.Y, (float)transformData.Location.Z));
				val.SetRotation((IQuat)(object)val2.Quaternion((Quat)null));
				val.SetScale3D((IVector)(object)val3.ToUeVector(false));
				FHitResult val4 = new FHitResult();
				UiModelActorComponent uiModelActorComponent = weaponActorComponent;
				if (uiModelActorComponent != null)
				{
					USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
					if (mainMeshComponent != null)
					{
						FTransformDouble val5 = val.ToUeTransform();
						((USceneComponent)mainMeshComponent).D_K2_SetRelativeTransform(ref val5, false, ref val4, false);
					}
				}
				UiModelRotateComponent? uiModelRotateComponent = weaponModel.CheckGetComponent<UiModelRotateComponent>();
				uiModelRotateComponent?.SetRotateParam(transformData.RotateTime);
				FRotator val6 = new FRotator((float)transformData.AxisRotate.Y, (float)transformData.AxisRotate.Z, (float)transformData.AxisRotate.X);
				UiModelActorComponent uiModelActorComponent2 = weaponActorComponent;
				if (uiModelActorComponent2 != null)
				{
					AActor? actor = uiModelActorComponent2.Actor;
					if (actor != null)
					{
						actor.K2_SetActorRotation(val6, false);
					}
				}
				uiModelRotateComponent?.StartRotate();
			}
		};
		WeaponModel instance2 = WeaponModel.Instance;
		value2 = weaponConfigByItemId.Value;
		int weaponBreachMaxLevel = instance2.GetWeaponBreachMaxLevel(value2.BreachId);
		UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(weaponModel, weaponBreachMaxLevel);
		if (uiModelLoadComponent != null)
		{
			value2 = weaponConfigByItemId.Value;
			uiModelLoadComponent.LoadModelByModelId(value2.ModelId, waitMeshStreaming: false, loadFinishCallBack);
		}
		value2 = weaponConfigByItemId.Value;
		if (value2.QualityId == 5)
		{
			UpdateInteractBP?.WeaponGolden();
		}
		else
		{
			value2 = weaponConfigByItemId.Value;
			if (value2.QualityId == 4)
			{
				UpdateInteractBP?.WeaponPurple();
			}
			else
			{
				value2 = weaponConfigByItemId.Value;
				if (value2.QualityId == 3)
				{
					UpdateInteractBP?.WeaponNormal();
				}
			}
		}
		UiModelBase scabbardModel = GachaWeaponScabbardObserver?.Model;
		if (scabbardModel == null)
		{
			return;
		}
		value2 = weaponConfigByItemId.Value;
		int[] array = value2.Models();
		if (transformData != null && transformData.ShowScabbard && array != null && array.Length > 1)
		{
			int modelId = array[1];
			UiModelLoadComponent? uiModelLoadComponent2 = scabbardModel.CheckGetComponent<UiModelLoadComponent>();
			Action loadFinishCallBack2 = () =>
			{
				//IL_0091: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a6: Expected Obj, but got Unknown
				//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				UiModelActorComponent uiModelActorComponent = scabbardModel.CheckGetComponent<UiModelActorComponent>();
				if (uiModelActorComponent?.Actor != null && weaponActorComponent?.Actor != null)
				{
					uiModelActorComponent.Actor.K2_AttachToActor(weaponActorComponent.Actor, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
				}
				if (transformData != null)
				{
					Transform val = Transform.Create();
					val.SetLocation((IVector)(object)new FVector((float)transformData.ScabbardOffset.X, (float)transformData.ScabbardOffset.Y, (float)transformData.ScabbardOffset.Z));
					FHitResult val2 = new FHitResult();
					if (uiModelActorComponent != null)
					{
						USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
						if (mainMeshComponent != null)
						{
							FTransformDouble val3 = val.ToUeTransform();
							((USceneComponent)mainMeshComponent).D_K2_SetRelativeTransform(ref val3, false, ref val2, false);
						}
					}
				}
				UiModelUtil.Instance.SetVisible(scabbardModel, visible: true);
			};
			UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(scabbardModel, weaponBreachMaxLevel);
			uiModelLoadComponent2?.LoadModelByModelId(modelId, waitMeshStreaming: false, loadFinishCallBack2);
		}
		else
		{
			UiModelUtil.Instance.SetVisible(scabbardModel, visible: false);
		}
	}

	private void ShareBtn()
	{
		ChannelController.Instance.ShareGacha(new GachaResult[1] { GetCurResult() });
	}

	private void SkipBtn()
	{
		IsOnlyShowGold = true;
		AddIndex();
	}

	private void NextBtn()
	{
		if (IsCanContinue)
		{
			AddIndex();
		}
	}

	protected void AddIndex()
	{
		if (CurIndex >= GachaResult.Length - 1)
		{
			Finish();
			return;
		}
		if (IsOnlyShowGold)
		{
			int num = FindNextGoldIndex();
			if (num <= 0)
			{
				Finish();
				return;
			}
			LastIndex = CurIndex;
			CurIndex = num;
		}
		else
		{
			LastIndex = CurIndex;
			CurIndex++;
		}
		Refresh();
	}

	private int FindNextGoldIndex()
	{
		for (int i = CurIndex + 1; i < GachaResult.Length; i++)
		{
			GachaResult gachaResult = GachaResult[i];
			int itemId = gachaResult.Proto_GachaReward.ItemId;
			GachaDefine.EItemQuality gachaQuality = GachaModel.Instance.GetGachaQuality(itemId);
			if (gachaQuality == GachaDefine.EItemQuality.Gold || (gachaQuality >= GachaDefine.EItemQuality.Purple && gachaResult.IsNew))
			{
				return i;
			}
		}
		return -1;
	}

	protected void Finish()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GachaModel.Instance.CanCloseView = true;
		UniTaskExtensions.Forget(FinishAsync());
		GachaModel.Instance.CanCloseView = false;
	}

	[AsyncStateMachine(typeof(_003CFinishAsync_003Ed__67))]
	private UniTask FinishAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishAsync_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishAsync_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DisableNiagaraDownSamplingForGacha()
	{
		if (!NiagaraTickOptimizeBeforeGacha.HasValue)
		{
			NiagaraTickOptimizeBeforeGacha = UKismetSystemLibrary.GetConsoleVariableIntValue("Kuro.Niagara.SystemSimulation.TickOptimizeEnable");
			EffectSystem.Instance.DisableNiagaraDownSampling();
		}
	}

	private void RestoreNiagaraDownSamplingAfterGacha()
	{
		if (NiagaraTickOptimizeBeforeGacha.HasValue)
		{
			int value = NiagaraTickOptimizeBeforeGacha.Value;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{"Kuro.Niagara.SystemSimulation.TickOptimizeEnable"} {value}", (APlayerController)null);
			NiagaraTickOptimizeBeforeGacha = null;
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		BlackScreenController.Instance.RemoveBlackScreen("Close", "GachaSkip");
		UiSceneManager.Instance.InitGachaItemObserver();
		GachaItemObserver = UiSceneManager.Instance.GetGachaItemObserver();
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.GachaScanView);
		GachaWeaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
		if (UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("GachaBP").Value, (ECollectActorType)0) is BP_GachaInteract_C { IsSkip: false } bP_GachaInteract_C)
		{
			bP_GachaInteract_C.WhiteScreenOff();
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroBloomEnable 1", (APlayerController)null);
		WeaponDataTable = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/GaCha/GachaWeaponTransform.GachaWeaponTransform", MemoryTag);
		InitProduct();
		IsOnlyShowGold = (OpenParam as IGachaViewOpenData)?.IsOnlyShowGold ?? false;
		if (IsOnlyShowGold)
		{
			CurIndex = -1;
			int num = FindNextGoldIndex();
			if (num > 0)
			{
				CurIndex = num;
			}
			else
			{
				CurIndex = 0;
			}
		}
		else
		{
			CurIndex = 0;
		}
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(6));
		UiLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UiLevelSequencePlayer.BindSequenceCloseEvent(OnUiLevelSequenceStop);
		int? intConfig = ConfigCommonParamById.GetIntConfig("GachaRoleBeforeEndFrame");
		if (intConfig.HasValue)
		{
			RoleBeforeEndFrame = intConfig.Value;
		}
		int? intConfig2 = ConfigCommonParamById.GetIntConfig("GachaWeaponBeforeEndFrame");
		if (intConfig2.HasValue)
		{
			WeaponBeforeEndFrame = intConfig2.Value;
		}
		try
		{
			DisableNiagaraDownSamplingForGacha();
			Refresh();
		}
		catch
		{
			RestoreNiagaraDownSamplingAfterGacha();
			throw;
		}
	}

	protected override void OnBeforeHideImplement()
	{
		RestoreNiagaraDownSamplingAfterGacha();
		GameSettingsManager.Instance.ReApply(EFunction.BLOOM);
		BP_UpdateInteract_C? updateInteractBP = UpdateInteractBP;
		if (updateInteractBP != null && ((UnrealObject)updateInteractBP).IsValid())
		{
			UpdateInteractBP?.EndGachaScene();
		}
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.None);
	}

	protected override void OnBeforeDestroyImplementImplement()
	{
		WeaponDataTable = null;
		FiveStarLevelSequencePlayer?.Clear();
		FiveStarLevelSequencePlayer = null;
		UiLevelSequencePlayer?.Clear();
		UiLevelSequencePlayer = null;
		UiSceneManager.Instance.DestroyGachaItemObserver();
		UiSceneManager.Instance.DestroyWeaponScabbardObserver(GachaWeaponScabbardObserver);
		GachaItemObserver = null;
		GachaWeaponScabbardObserver = null;
		if (PlayUiSequenceTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(PlayUiSequenceTimerId);
			PlayUiSequenceTimerId = null;
		}
	}

	protected void OnSequenceEventByStringParam(string param)
	{
		SkeletalObserverHandle? gachaItemObserver = GachaItemObserver;
		SkeletalObserverHandle gachaWeaponScabbardObserver = GachaWeaponScabbardObserver;
		UiModelBase uiModelBase = gachaItemObserver?.Model;
		UiModelBase uiModelBase2 = gachaWeaponScabbardObserver?.Model;
		switch (param)
		{
		case "Flash1":
			CameraEffect.NiagaraComponent.ReinitializeSystem();
			break;
		case "Flash2":
			AudioSystem.Instance.PostEvent("ui_gacha_scan_burst");
			if (CurQuality == 5)
			{
				((AActor)EffectGold).SetActorHiddenInGame(false);
				ANiagaraActor? effectGold = EffectGold;
				if (effectGold != null)
				{
					effectGold.NiagaraComponent.ReinitializeSystem();
				}
			}
			else if (CurQuality == 4)
			{
				((AActor)EffectPurple).SetActorHiddenInGame(false);
				ANiagaraActor? effectPurple = EffectPurple;
				if (effectPurple != null)
				{
					effectPurple.NiagaraComponent.ReinitializeSystem();
				}
			}
			else if (CurQuality == 3)
			{
				((AActor)EffectWhite).SetActorHiddenInGame(false);
				ANiagaraActor? effectWhite = EffectWhite;
				if (effectWhite != null)
				{
					effectWhite.NiagaraComponent.ReinitializeSystem();
				}
			}
			break;
		case "WeaponDA":
			if (uiModelBase != null)
			{
				MaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase, "GachaMaterialController");
			}
			if (uiModelBase2 != null)
			{
				ScabbardMaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase2, "GachaMaterialController");
			}
			break;
		case "WeaponEffect":
			if (CurQuality == 5)
			{
				if (uiModelBase != null)
				{
					WeaponColorMaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase, "GachaBurstGoldController");
				}
				if (uiModelBase2 != null)
				{
					WeaponColorScabbardMaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase2, "GachaBurstGoldController");
				}
			}
			else if (CurQuality == 4)
			{
				if (uiModelBase != null)
				{
					WeaponColorMaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase, "GachaBurstPurpleController");
				}
				if (uiModelBase2 != null)
				{
					WeaponColorScabbardMaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase2, "GachaBurstPurpleController");
				}
			}
			else if (CurQuality == 3)
			{
				if (uiModelBase != null)
				{
					WeaponColorMaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase, "GachaBurstWhiteController");
				}
				if (uiModelBase2 != null)
				{
					WeaponColorScabbardMaterialId = UiModelUtil.Instance.SetRenderingMaterial(uiModelBase2, "GachaBurstWhiteController");
				}
			}
			break;
		case "RemoveWeaponDA":
			if (uiModelBase != null)
			{
				UiModelUtil.Instance.RemoveRenderingMaterial(uiModelBase, MaterialId);
				UiModelUtil.Instance.RemoveRenderingMaterial(uiModelBase, WeaponColorMaterialId);
			}
			if (uiModelBase2 != null)
			{
				UiModelUtil.Instance.RemoveRenderingMaterial(uiModelBase2, ScabbardMaterialId);
				UiModelUtil.Instance.RemoveRenderingMaterial(uiModelBase2, WeaponColorScabbardMaterialId);
			}
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RestoreNiagaraDownSamplingAfterGacha();
		AddChild(ConvertItem);
		AddChild(ExtraItem);
		HideRoleSequence();
		GachaModel.Instance.ReleaseLoadGachaSequence();
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("RefreshModel");
		UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
		if (NeedProcessSkyBlending)
		{
			UKuroSequencePerformanceManager.SimpleExecuteCommand("r.SkyBlending.AllowSettingLerpPerFrame 0");
		}
		if (Info.Instance.IsLowMemoryDevice && OriginDepthOfFieldQuality != 0)
		{
			UKuroSequencePerformanceManager.SimpleExecuteCommand($"r.DepthOfFieldQuality {OriginDepthOfFieldQuality}");
		}
		if (Info.Instance.IsMacPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion 1", (APlayerController)null);
		}
		RenderUtil.EndPSOSyncMode();
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (StarLayout != null && param == "GachaStart")
		{
			UActorComponent componentByClass = ((UActorComponent)GetHorizontalLayout(6)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
			UUIInturnAnimController val = (UUIInturnAnimController)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
			if (val != null)
			{
				val.Play("", StarLayout.GetDisplayCount(), false);
			}
		}
	}

	private void OnUiLevelSequenceStop(string seqName)
	{
		if (seqName == "Show")
		{
			IsUiShowFinished = true;
			int itemId = GetCurResult().Proto_GachaReward.ItemId;
			InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(itemId);
			if (IsWeaponToEnd)
			{
				IsCanContinue = true;
			}
			else if (itemIdType == InventoryDefine.EItemDataType.WeaponItem)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("itemId", itemId);
				buffer[1] = ("beforeEndFrame", GachaModel.Instance.GetGachaSequenceEndFrame(itemId));
				buffer[2] = ("sequencePath", GachaModel.Instance.GetGachaSequencePath(itemId));
				ref(string, object) reference = ref buffer[3];
				ULevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
				reference = ("currentFrame", (levelSequencePlayer != null) ? new int?(((UMovieSceneSequencePlayer)levelSequencePlayer).GetCurrentTime().Time.FrameNumber.Value) : ((int?)null));
				ref(string, object) reference2 = ref buffer[4];
				ULevelSequencePlayer? levelSequencePlayer2 = LevelSequencePlayer;
				reference2 = ("endFrame", (levelSequencePlayer2 != null) ? new int?(((UMovieSceneSequencePlayer)levelSequencePlayer2).GetEndTime().Time.FrameNumber.Value) : ((int?)null));
				instance.Error((ELogModule)160, (ELogAuthor)44, "武器抽卡UI展示动画已结束，但武器演出尚未触发暂停回调。请检查beforeEndFrame配置是否过大及Sequence的A标记；beforeEndFrame越大，UI展示越早", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	static GachaScanView()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
