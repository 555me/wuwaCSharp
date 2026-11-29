using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class KingShipCardItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int LeftText = 0;

		public const int RightText = 1;

		public const int CardNameText = 2;

		public const int CardDesText = 3;

		public const int LeftBarTexture = 4;

		public const int RightBarTexture = 5;

		public const int OldItem = 6;

		public const int LeftItem = 7;

		public const int RightItem = 8;

		public const int CallCardItem = 9;

		public const int CallCardItemIconItem = 10;

		public const int CallCardItemIconSprite = 11;

		public const int CallCardItemText = 12;

		public const int LayerDTexture = 13;

		public const int LayerCTexture = 14;

		public const int LayerBTexture = 15;

		public const int LayerATexture = 16;

		public const int LayerFTexture = 17;

		public const int LocationItem = 18;

		public const int RotatorItem = 19;

		public const int LayerETexture = 20;

		public const int LayerGTexture = 21;

		public const int GreenItem = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KingShipCardItem _003C_003E4__this;

		private Awaiter<(UCurveVector, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KingShipCardItem kingShipCardItem = _003C_003E4__this;
			try
			{
				Awaiter<(UCurveVector, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat)> val;
				if (num != 0)
				{
					LoadAsyncPromise<UCurveVector> loadAsyncPromise = new LoadAsyncPromise<UCurveVector>(UiResourceConfig.Instance.GetResourcePath("ReginsCard_RotatorA"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise2 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("ReignsCardMouseMoveCurve"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise3 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("ReginsCard_Offset"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise4 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("ReginsSelect_Alpha"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise5 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("ReginsSelect_OffsetA"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise6 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("ReginsSelect_OffsetB"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise7 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("ReginsCard_YAxial"), (EResourceLoadPriority)100);
					val = UniTask.WhenAll<UCurveVector, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat>(loadAsyncPromise.Promise, loadAsyncPromise2.Promise, loadAsyncPromise3.Promise, loadAsyncPromise4.Promise, loadAsyncPromise5.Promise, loadAsyncPromise6.Promise, loadAsyncPromise7.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UCurveVector, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat)>, _003COnBeforeStartAsync_003Ed__52>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(UCurveVector, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat) result = val.GetResult();
				kingShipCardItem.ReignsCardRotatorCurve = result.Item1;
				kingShipCardItem.ReignsCardMouseMoveCurve = result.Item2;
				kingShipCardItem.ReignsCardOffsetCurve = result.Item3;
				kingShipCardItem.ReignsBarRootAlphaCurve = result.Item4;
				kingShipCardItem.ReignsBarRootOffsetCurve = result.Item5;
				kingShipCardItem.ReignsBarOffsetCurve = result.Item6;
				UCurveFloat item = result.Item7;
				kingShipCardItem.MaxCardPitch = ((item != null) ? item.GetFloatValue(0f) : 10f);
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
	private struct _003CSetCardBackGroudAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KingShipCardItem _003C_003E4__this;

		public string backGroundPath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KingShipCardItem kingShipCardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						kingShipCardItem.SetTextureAsync(backGroundPath, kingShipCardItem.LayerTextureA),
						kingShipCardItem.SetTextureAsync(backGroundPath.Replace("_A", "_B").Replace("_A", "_B"), kingShipCardItem.LayerTextureB),
						kingShipCardItem.SetTextureAsync(backGroundPath.Replace("_A", "_C").Replace("_A", "_C"), kingShipCardItem.LayerTextureC),
						kingShipCardItem.SetTextureAsync(backGroundPath.Replace("_A", "_D").Replace("_A", "_D"), kingShipCardItem.LayerTextureD),
						kingShipCardItem.SetTextureAsync(backGroundPath.Replace("_A", "_E").Replace("_A", "_E"), kingShipCardItem.LayerTextureE),
						kingShipCardItem.SetTextureAsync(backGroundPath.Replace("_A", "_F").Replace("_A", "_F"), kingShipCardItem.LayerTextureF)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCardBackGroudAsync_003Ed__59>(ref val2, ref this);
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

	private const float MATERIAL_LAYA = -0.001f;

	private const float MATERIAL_LAYB = 0.0025f;

	private const float MATERIAL_LAYC = 0.0075f;

	private const float MATERIAL_LAYD = 0.01f;

	private const float MATERIAL_LAYG = -0.01f;

	private const string CLICK_AUDIO_EVENT = "play_ui_com_slider_tick";

	private readonly Rotator CacheRotator = Rotator.Create();

	private readonly Rotator CacheContentRotator = Rotator.Create();

	private readonly Vector CacheCardVector = Vector.Create();

	private readonly Vector CacheBarVector = Vector.Create();

	private readonly Vector CacheBarRootVector = Vector.Create();

	private float GamepadInputRate = 1f;

	private float MobileRotateInputRate = 1f;

	private float SensitivityPitch;

	private float ViewPortPercentage;

	private float MaxCardPitch;

	private float LocationWhenPitch;

	private float KingShipCardContentTextRotateRate;

	private UUIItem? RotationItem;

	private UUIItem? LocationItem;

	private UUIItem? RightItem;

	private UUIItem? LeftItem;

	private UUITexture? RightTexture;

	private UUITexture? LeftTexture;

	private UCurveFloat? ReignsCardMouseMoveCurve;

	private UCurveVector? ReignsCardRotatorCurve;

	private UCurveFloat? ReignsCardOffsetCurve;

	private UCurveFloat? ReignsBarRootOffsetCurve;

	private UCurveFloat? ReignsBarRootAlphaCurve;

	private UCurveFloat? ReignsBarOffsetCurve;

	private UUITexture? LayerTextureA;

	private UUITexture? LayerTextureB;

	private UUITexture? LayerTextureC;

	private UUITexture? LayerTextureD;

	private UUITexture? LayerTextureE;

	private UUITexture? LayerTextureF;

	private UUITexture? LayerTextureG;

	private float PitchInput;

	private float TargetPitch;

	public bool RightEnd;

	public bool LeftEnd;

	public Action<bool>? OnPostionMaxCallBack;

	public Action? OnClearPostionMax;

	public UUIItem? ContentItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int CardSequencePlayering;

	private readonly FName CardMaterialParamOffsetX = new FName("OffsetX");

	private readonly FName CardMaterialParamOffsetY = new FName("OffsetY");

	public Action<bool>? OnCallBackDropSequence;

	private bool IsShowBuffCard;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(18, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIText)),
			(13, typeof(UUITexture)),
			(14, typeof(UUITexture)),
			(15, typeof(UUITexture)),
			(16, typeof(UUITexture)),
			(20, typeof(UUITexture)),
			(17, typeof(UUITexture)),
			(21, typeof(UUITexture)),
			(19, typeof(UUIItem)),
			(22, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__52))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	protected override void OnStart()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		RotationItem = GetItem(19);
		LocationItem = GetItem(18);
		UUIItem? rotationItem = RotationItem;
		if (rotationItem != null)
		{
			FRotator val = CacheRotator.ToUeRotator();
			rotationItem.SetUIRelativeRotation(ref val);
		}
		RightItem = GetItem(8);
		LeftItem = GetItem(7);
		RightTexture = GetTexture(5);
		LeftTexture = GetTexture(4);
		LayerTextureA = GetTexture(16);
		LayerTextureB = GetTexture(15);
		LayerTextureC = GetTexture(14);
		LayerTextureD = GetTexture(13);
		LayerTextureE = GetTexture(20);
		LayerTextureF = GetTexture(17);
		LayerTextureG = GetTexture(21);
		GetItem(9).SetUIActive(false);
		CacheBarVector.Y = ((USceneComponent)RightTexture).RelativeLocation.Y;
		ViewPortPercentage = ConfigCommonParamById.GetFloatConfig("KingShipViewPortPercentage").GetValueOrDefault();
		SensitivityPitch = ConfigCommonParamById.GetFloatConfig("KingShipSensitivityPitch").GetValueOrDefault();
		GamepadInputRate = ConfigCommonParamById.GetFloatConfig("KingShipGamepadInputRate").GetValueOrDefault();
		MobileRotateInputRate = ConfigCommonParamById.GetFloatConfig("KingShipMobileRotateInputRate").GetValueOrDefault();
		LocationWhenPitch = ConfigCommonParamById.GetFloatConfig("KingShipXLocationWhenPitch").GetValueOrDefault();
		KingShipCardContentTextRotateRate = ConfigCommonParamById.GetFloatConfig("KingShipCardContentTextRotateRate").GetValueOrDefault();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string name) =>
		{
			if (name == "DropL" || name == "DropR")
			{
				OnCallBackDropSequence?.Invoke(name == "DropR");
				CardSequencePlayering++;
				if (!IsShowBuffCard)
				{
					GetItem(9).SetUIActive(false);
					GetItem(22).SetUIActive(false);
					LevelSequencePlayer?.PlayLevelSequenceByName("Flip");
				}
				else
				{
					LevelSequencePlayer?.PlayLevelSequenceByName("FlipB");
				}
				ClearCardItemRotation();
			}
			if (name == "ResetL" || name == "ResetR")
			{
				ClearCardItemRotation();
			}
			CardSequencePlayering--;
		});
	}

	public void RefreshCardItemByShowTalk(int whoId, string backGroundPath)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		IsShowBuffCard = false;
		if (!string.IsNullOrEmpty(backGroundPath))
		{
			SetCardBackGroud(backGroundPath);
		}
		Nullable val = ((whoId != 0) ? ConfigSpeakerById.GetConfig(whoId, true) : ((Nullable)null));
		if (!val.HasValue)
		{
			return;
		}
		PublicUtil instance = PublicUtil.Instance;
		Speaker value = val.Value;
		string text = instance.GetConfigTextByTable(ETableText.SpeakerName, value.Id) ?? "";
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		value = val.Value;
		if (value.Title == 0)
		{
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
		}
		UUIText? text4 = GetText(3);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(true);
		}
		PublicUtil instance2 = PublicUtil.Instance;
		value = val.Value;
		string text5 = instance2.GetConfigTextByTable(ETableText.SpeakerTitle, value.Id) ?? "";
		UUIText? text6 = GetText(3);
		if (text6 != null)
		{
			text6.SetText(text5, true);
		}
		((UUIItem)GetText(0)).SetUIActive(true);
		((UUIItem)GetText(1)).SetUIActive(true);
	}

	public void RefreshCardItemByCallCard(int cardId)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		IsShowBuffCard = false;
		GetItem(9).SetUIActive(true);
		((UUIItem)GetText(0)).SetUIActive(false);
		((UUIItem)GetText(1)).SetUIActive(false);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		GetItem(22).SetUIActive(false);
		ReignsCard reignsCallCard = KingShipConfig.Instance.GetReignsCallCard(cardId);
		if (!string.IsNullOrEmpty(reignsCallCard.CardBackground))
		{
			SetCardBackGroud(reignsCallCard.CardBackground);
		}
		((UUIItem)GetText(12)).SetUIActive(false);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardTitle");
		GetText(2).SetText(configTextByKey, true);
		((UUIItem)GetSprite(11)).SetUIActive(false);
	}

	public void RefreshCardItemByBuffCard(int cardId)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		IsShowBuffCard = true;
		GetItem(9).SetUIActive(true);
		((UUIItem)GetText(0)).SetUIActive(false);
		((UUIItem)GetText(1)).SetUIActive(false);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(22).SetUIActive(true);
		ReignsCard reignsCallCard = KingShipConfig.Instance.GetReignsCallCard(cardId);
		if (!string.IsNullOrEmpty(reignsCallCard.CardBackground))
		{
			SetCardBackGroud(reignsCallCard.CardBackground);
		}
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardDesc");
		GetText(12).SetText(configTextByKey, true);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardTitle");
		GetText(2).SetText(configTextByKey2, true);
		((UUIItem)GetSprite(11)).SetUIActive(!StringUtils.IsEmpty(reignsCallCard.CardIcon));
		if (!string.IsNullOrEmpty(reignsCallCard.CardIcon))
		{
			SetSpriteByPath(reignsCallCard.CardIcon, GetSprite(11), setSize: false);
		}
	}

	private void SetCardBackGroud(string backGroundPath)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? layerTextureA = LayerTextureA;
		if (layerTextureA != null)
		{
			((UUIItem)layerTextureA).SetUIActive(false);
		}
		UUITexture? layerTextureB = LayerTextureB;
		if (layerTextureB != null)
		{
			((UUIItem)layerTextureB).SetUIActive(false);
		}
		UUITexture? layerTextureC = LayerTextureC;
		if (layerTextureC != null)
		{
			((UUIItem)layerTextureC).SetUIActive(false);
		}
		UUITexture? layerTextureD = LayerTextureD;
		if (layerTextureD != null)
		{
			((UUIItem)layerTextureD).SetUIActive(false);
		}
		UUITexture? layerTextureE = LayerTextureE;
		if (layerTextureE != null)
		{
			((UUIItem)layerTextureE).SetUIActive(false);
		}
		UUITexture? layerTextureF = LayerTextureF;
		if (layerTextureF != null)
		{
			((UUIItem)layerTextureF).SetUIActive(false);
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SetCardBackGroudAsync(backGroundPath), (Action)(() =>
		{
			UUITexture? layerTextureA2 = LayerTextureA;
			if (layerTextureA2 != null)
			{
				((UUIItem)layerTextureA2).SetUIActive(true);
			}
			UUITexture? layerTextureB2 = LayerTextureB;
			if (layerTextureB2 != null)
			{
				((UUIItem)layerTextureB2).SetUIActive(true);
			}
			UUITexture? layerTextureC2 = LayerTextureC;
			if (layerTextureC2 != null)
			{
				((UUIItem)layerTextureC2).SetUIActive(true);
			}
			UUITexture? layerTextureD2 = LayerTextureD;
			if (layerTextureD2 != null)
			{
				((UUIItem)layerTextureD2).SetUIActive(true);
			}
			UUITexture? layerTextureE2 = LayerTextureE;
			if (layerTextureE2 != null)
			{
				((UUIItem)layerTextureE2).SetUIActive(true);
			}
			UUITexture? layerTextureF2 = LayerTextureF;
			if (layerTextureF2 != null)
			{
				((UUIItem)layerTextureF2).SetUIActive(true);
			}
		})));
	}

	[AsyncStateMachine(typeof(_003CSetCardBackGroudAsync_003Ed__59))]
	private UniTask SetCardBackGroudAsync(string backGroundPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCardBackGroudAsync_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.backGroundPath = backGroundPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCardBackGroudAsync_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCardItemInputPitch(float pitch)
	{
		PitchInput = pitch;
	}

	public void SetCardItemPitchByPercentage(float percentage)
	{
		float num = MathUtils.Instance.Clamp(percentage, 0f - ViewPortPercentage, ViewPortPercentage);
		TargetPitch = (0f - num / ViewPortPercentage) * MaxCardPitch;
	}

	public void ClearCardItemRotation()
	{
		CacheRotator.Pitch = 0f;
		CacheRotator.Yaw = 0f;
		CacheRotator.Roll = 0f;
		PitchInput = 0f;
		TargetPitch = 0f;
		RightEnd = false;
		LeftEnd = false;
		OnClearPostionMax?.Invoke();
		UpdateRotator();
		UpdateBarSprite();
	}

	public void ClearTargetRotation()
	{
		TargetPitch = 0f;
	}

	public void Update(float deltaTime)
	{
		if (CardSequencePlayering <= 0 && IsShowOrShowing)
		{
			if (MathUtils.Instance.IsNearlyZero((double)TargetPitch, (double?)null))
			{
				UpdateInput(deltaTime);
			}
			else
			{
				UpdateTarget(deltaTime);
			}
			UpdatePitch();
			UpdateRotator();
			UpdateBarSprite();
		}
	}

	private void UpdateInput(float deltaTime)
	{
		float num = PitchInput;
		PitchInput = 0f;
		if (Info.Instance.IsInGamepad())
		{
			num *= GamepadInputRate;
		}
		else if (Info.Instance.IsInTouch())
		{
			num *= MobileRotateInputRate;
		}
		num = num * SensitivityPitch * deltaTime;
		if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null))
		{
			Rotator cacheRotator = CacheRotator;
			cacheRotator.Pitch -= num;
		}
	}

	private void UpdateTarget(float deltaTime)
	{
		if (MathUtils.Instance.IsNearlyEqual((double)TargetPitch, (double)CacheRotator.Pitch, (double?)null))
		{
			return;
		}
		float num = Math.Abs(CacheRotator.Pitch - TargetPitch);
		float num2 = Math.Abs(CacheRotator.Pitch);
		float num3 = Math.Sign(CacheRotator.Pitch);
		float num4 = Math.Abs(TargetPitch);
		float num5 = Math.Sign(TargetPitch);
		UCurveFloat? reignsCardMouseMoveCurve = ReignsCardMouseMoveCurve;
		float num6 = ((reignsCardMouseMoveCurve != null) ? reignsCardMouseMoveCurve.GetFloatValue(num2 / num4) : 0f);
		if (num5 >= 0f)
		{
			if (num2 < num4)
			{
				if (num <= num6)
				{
					CacheRotator.Pitch = TargetPitch;
				}
				else
				{
					Rotator cacheRotator = CacheRotator;
					cacheRotator.Pitch += num6;
				}
			}
			else if (num <= num6)
			{
				CacheRotator.Pitch = TargetPitch;
			}
			else
			{
				Rotator cacheRotator2 = CacheRotator;
				cacheRotator2.Pitch -= (float)((num3 >= 0f) ? 1 : (-1)) * num6;
			}
		}
		else if (num2 < num4)
		{
			if (num <= num6)
			{
				CacheRotator.Pitch = TargetPitch;
			}
			else
			{
				Rotator cacheRotator3 = CacheRotator;
				cacheRotator3.Pitch -= num6;
			}
		}
		else if (num <= num6)
		{
			CacheRotator.Pitch = TargetPitch;
		}
		else
		{
			Rotator cacheRotator4 = CacheRotator;
			cacheRotator4.Pitch += (float)((!(num3 >= 0f)) ? 1 : (-1)) * num6;
		}
		TargetPitch = 0f;
	}

	private void UpdatePitch()
	{
		float pitch = CacheRotator.Pitch;
		pitch %= 360f;
		pitch = ((pitch > 180f) ? (pitch - 360f) : pitch);
		pitch = MathUtils.Instance.Clamp(pitch, 0f - MaxCardPitch, MaxCardPitch);
		CacheRotator.Pitch = pitch;
	}

	private void UpdateRotator()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		float num = CacheRotator.Pitch / MaxCardPitch;
		UCurveVector? reignsCardRotatorCurve = ReignsCardRotatorCurve;
		Nullable val = ((reignsCardRotatorCurve != null) ? new Nullable(reignsCardRotatorCurve.GetVectorValue(num)) : ((Nullable)null));
		CacheRotator.Roll = val?.X ?? 0f;
		CacheRotator.Yaw = val?.Z ?? 0f;
		Vector cacheCardVector = CacheCardVector;
		UCurveFloat? reignsCardOffsetCurve = ReignsCardOffsetCurve;
		cacheCardVector.X = ((reignsCardOffsetCurve != null) ? reignsCardOffsetCurve.GetFloatValue(num) : 0f) * LocationWhenPitch;
		UUIItem? locationItem = LocationItem;
		if (locationItem != null)
		{
			locationItem.SetUIRelativeLocation(CacheCardVector.ToUeVectorOld());
		}
		UUIItem? rotationItem = RotationItem;
		if (rotationItem != null)
		{
			FRotator val2 = CacheRotator.ToUeRotator();
			rotationItem.SetUIRelativeRotation(ref val2);
		}
		CacheContentRotator.Pitch = CacheRotator.Pitch * KingShipCardContentTextRotateRate;
		UUIItem? contentItem = ContentItem;
		if (contentItem != null)
		{
			FRotator val2 = CacheContentRotator.ToUeRotator();
			contentItem.SetUIRelativeRotation(ref val2);
		}
		UUITexture? layerTextureA = LayerTextureA;
		if (layerTextureA != null)
		{
			((UUIBatchGeometryRenderable)layerTextureA).SetCustomMaterialScalarParameter(CardMaterialParamOffsetX, CacheRotator.Pitch * -0.001f);
		}
		UUITexture? layerTextureA2 = LayerTextureA;
		if (layerTextureA2 != null)
		{
			((UUIBatchGeometryRenderable)layerTextureA2).SetCustomMaterialScalarParameter(CardMaterialParamOffsetY, CacheRotator.Roll * -0.001f);
		}
		UUITexture? layerTextureB = LayerTextureB;
		if (layerTextureB != null)
		{
			((UUIBatchGeometryRenderable)layerTextureB).SetCustomMaterialScalarParameter(CardMaterialParamOffsetX, CacheRotator.Pitch * 0.0025f);
		}
		UUITexture? layerTextureB2 = LayerTextureB;
		if (layerTextureB2 != null)
		{
			((UUIBatchGeometryRenderable)layerTextureB2).SetCustomMaterialScalarParameter(CardMaterialParamOffsetY, CacheRotator.Roll * 0.0025f);
		}
		UUITexture? layerTextureC = LayerTextureC;
		if (layerTextureC != null)
		{
			((UUIBatchGeometryRenderable)layerTextureC).SetCustomMaterialScalarParameter(CardMaterialParamOffsetX, CacheRotator.Pitch * 0.0075f);
		}
		UUITexture? layerTextureC2 = LayerTextureC;
		if (layerTextureC2 != null)
		{
			((UUIBatchGeometryRenderable)layerTextureC2).SetCustomMaterialScalarParameter(CardMaterialParamOffsetY, CacheRotator.Roll * 0.0075f);
		}
		UUITexture? layerTextureD = LayerTextureD;
		if (layerTextureD != null)
		{
			((UUIBatchGeometryRenderable)layerTextureD).SetCustomMaterialScalarParameter(CardMaterialParamOffsetX, CacheRotator.Pitch * 0.01f);
		}
		UUITexture? layerTextureD2 = LayerTextureD;
		if (layerTextureD2 != null)
		{
			((UUIBatchGeometryRenderable)layerTextureD2).SetCustomMaterialScalarParameter(CardMaterialParamOffsetY, CacheRotator.Roll * 0.01f);
		}
		UUITexture? layerTextureG = LayerTextureG;
		if (layerTextureG != null)
		{
			((UUIBatchGeometryRenderable)layerTextureG).SetCustomMaterialScalarParameter(CardMaterialParamOffsetX, CacheRotator.Pitch * -0.01f);
		}
		UUITexture? layerTextureG2 = LayerTextureG;
		if (layerTextureG2 != null)
		{
			((UUIBatchGeometryRenderable)layerTextureG2).SetCustomMaterialScalarParameter(CardMaterialParamOffsetY, CacheRotator.Roll * -0.01f);
		}
	}

	private void UpdateBarSprite()
	{
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		float pitch = CacheRotator.Pitch;
		if (Math.Abs(pitch) < 1f)
		{
			UUIItem? rightItem = RightItem;
			if (rightItem != null)
			{
				rightItem.SetUIActive(false);
			}
			UUIItem? leftItem = LeftItem;
			if (leftItem != null)
			{
				leftItem.SetUIActive(false);
			}
			return;
		}
		if (pitch > 0f)
		{
			UUIItem? rightItem2 = RightItem;
			if (rightItem2 != null)
			{
				rightItem2.SetUIActive(false);
			}
			UUIItem? leftItem2 = LeftItem;
			if (leftItem2 != null)
			{
				leftItem2.SetUIActive(true);
			}
			float num = pitch / MaxCardPitch;
			Vector cacheBarVector = CacheBarVector;
			UCurveFloat? reignsBarOffsetCurve = ReignsBarOffsetCurve;
			cacheBarVector.X = ((reignsBarOffsetCurve != null) ? reignsBarOffsetCurve.GetFloatValue(num) : 0f);
			UUITexture? leftTexture = LeftTexture;
			if (leftTexture != null)
			{
				((UUIItem)leftTexture).SetUIRelativeLocation(CacheBarVector.ToUeVectorOld());
			}
			UUIItem? leftItem3 = LeftItem;
			if (leftItem3 != null)
			{
				UCurveFloat? reignsBarRootAlphaCurve = ReignsBarRootAlphaCurve;
				leftItem3.SetAlpha((reignsBarRootAlphaCurve != null) ? reignsBarRootAlphaCurve.GetFloatValue(num) : 0f);
			}
			Vector cacheBarRootVector = CacheBarRootVector;
			UCurveFloat? reignsBarRootOffsetCurve = ReignsBarRootOffsetCurve;
			cacheBarRootVector.X = ((reignsBarRootOffsetCurve != null) ? reignsBarRootOffsetCurve.GetFloatValue(num) : 0f);
			UUIItem? leftItem4 = LeftItem;
			if (leftItem4 != null)
			{
				leftItem4.SetUIRelativeLocation(CacheBarRootVector.ToUeVectorOld());
			}
			if (pitch >= MaxCardPitch)
			{
				if (!LeftEnd)
				{
					OnPostionMaxCallBack?.Invoke(obj: false);
					AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
				}
				LeftEnd = true;
				RightEnd = false;
			}
			else
			{
				RightEnd = false;
				LeftEnd = false;
				OnClearPostionMax?.Invoke();
			}
			return;
		}
		UUIItem? rightItem3 = RightItem;
		if (rightItem3 != null)
		{
			rightItem3.SetUIActive(true);
		}
		UUIItem? leftItem5 = LeftItem;
		if (leftItem5 != null)
		{
			leftItem5.SetUIActive(false);
		}
		float num2 = pitch / MaxCardPitch;
		Vector cacheBarVector2 = CacheBarVector;
		UCurveFloat? reignsBarOffsetCurve2 = ReignsBarOffsetCurve;
		cacheBarVector2.X = ((reignsBarOffsetCurve2 != null) ? reignsBarOffsetCurve2.GetFloatValue(num2) : 0f);
		UUITexture? rightTexture = RightTexture;
		if (rightTexture != null)
		{
			((UUIItem)rightTexture).SetUIRelativeLocation(CacheBarVector.ToUeVectorOld());
		}
		UUIItem? rightItem4 = RightItem;
		if (rightItem4 != null)
		{
			UCurveFloat? reignsBarRootAlphaCurve2 = ReignsBarRootAlphaCurve;
			rightItem4.SetAlpha((reignsBarRootAlphaCurve2 != null) ? reignsBarRootAlphaCurve2.GetFloatValue(num2) : 0f);
		}
		Vector cacheBarRootVector2 = CacheBarRootVector;
		UCurveFloat? reignsBarRootOffsetCurve2 = ReignsBarRootOffsetCurve;
		cacheBarRootVector2.X = ((reignsBarRootOffsetCurve2 != null) ? reignsBarRootOffsetCurve2.GetFloatValue(num2) : 0f);
		UUIItem? rightItem5 = RightItem;
		if (rightItem5 != null)
		{
			rightItem5.SetUIRelativeLocation(CacheBarRootVector.ToUeVectorOld());
		}
		if (pitch <= 0f - MaxCardPitch)
		{
			if (!RightEnd)
			{
				OnPostionMaxCallBack?.Invoke(obj: true);
				AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
			}
			RightEnd = true;
			LeftEnd = false;
		}
		else
		{
			RightEnd = false;
			LeftEnd = false;
			OnClearPostionMax?.Invoke();
		}
	}

	public void SetLeftAndRight(string leftText, string rightText)
	{
		string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(leftText);
		GetText(0).SetText(flowConfigLocalText ?? "", true);
		string flowConfigLocalText2 = PublicUtil.Instance.GetFlowConfigLocalText(rightText);
		GetText(1).SetText(flowConfigLocalText2 ?? "", true);
	}

	public void PlaySequenceByName(string name)
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName(name);
		CardSequencePlayering++;
		LeftEnd = false;
		RightEnd = false;
	}

	public void PlayReSetSequence()
	{
		UUIItem? rightItem = RightItem;
		if (rightItem != null && rightItem.IsUIActiveSelf())
		{
			CardSequencePlayering++;
			LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
			LevelSequencePlayer?.PlayLevelSequenceByName("ResetR");
			return;
		}
		UUIItem? leftItem = LeftItem;
		if (leftItem != null && leftItem.IsUIActiveSelf())
		{
			CardSequencePlayering++;
			LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
			LevelSequencePlayer?.PlayLevelSequenceByName("ResetL");
		}
	}

	public KingShipCardItem()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
	}
}
