using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MovieMode;

public class MovieModeAspectView : UiPanelBase
{
	private enum EChildItem
	{
		Texture1,
		Texture2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFade_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovieModeAspectView _003C_003E4__this;

		public float blendTime;

		public bool isFadeIn;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected Obj, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeAspectView movieModeAspectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					movieModeAspectView.Enable = true;
					movieModeAspectView.BlendTime = blendTime;
					movieModeAspectView.IsFadeIn = isFadeIn;
					movieModeAspectView.FadeCompletePromise = new CustomPromise();
					movieModeAspectView.StartTransform();
					movieModeAspectView.SetAdaptUiLayerVisible(bVisible: false);
					UniTask promise = movieModeAspectView.FadeCompletePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFade_003Ed__31>(ref val, ref this);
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
				movieModeAspectView.AdaptUiLayer(isFadeIn);
				movieModeAspectView.SetAdaptUiLayerVisible(bVisible: true);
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

	private bool Enable;

	private UUITexture? Texture1;

	private UUITexture? Texture2;

	private readonly float CacheRatio = 2.3703704f;

	private float BlendTime;

	private float Duration;

	private float Speed;

	private float CurrentValue;

	private float TargetValue;

	private bool IsWidthBlend;

	private int TickHandle = -1;

	private bool IsFadeIn = true;

	private CustomPromise? FadeCompletePromise;

	private float OriginalUiWidth;

	private float OriginalUiHeight;

	private readonly IMovieModeAspectOffset AspectOffset = new MovieModeAspectOffset
	{
		IsFadeIn = true,
		IsWidthBlend = false,
		Offset = 0f,
		Progress = 0f
	};

	private float TotalOffset;

	private readonly ELayerType[] DefaultAdaptUiLayers = new ELayerType[7]
	{
		ELayerType.HUD,
		ELayerType.Normal,
		ELayerType.Plot,
		ELayerType.BattleFloat,
		ELayerType.Pop,
		ELayerType.Float,
		ELayerType.Loading
	};

	private readonly ELayerType[] RealtimeAdaptUiLayers = new ELayerType[1] { ELayerType.Loading };

	private ELayerType[]? AdaptUiLayers;

	private ELayerType[] RealtimeLayers = Array.Empty<ELayerType>();

	private ULGUICanvasScaler? CanvasScaler;

	private bool IsBanAdaptation;

	private readonly Dictionary<ELayerType, IUiLayerSafeZone> UiLayerSafeZoneInfos = new Dictionary<ELayerType, IUiLayerSafeZone>();

	public new MovieModeAspectViewParams OpenParam
	{
		get
		{
			return (MovieModeAspectViewParams)base.OpenParam;
		}
		set
		{
			base.OpenParam = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Texture1 = GetTexture(0);
		UUITexture? texture = Texture1;
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUITexture? texture2 = Texture1;
		if (texture2 != null)
		{
			((UUIItem)texture2).SetAlpha(1f);
		}
		Texture2 = GetTexture(1);
		UUITexture? texture3 = Texture2;
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(false);
		}
		UUITexture? texture4 = Texture2;
		if (texture4 != null)
		{
			((UUIItem)texture4).SetAlpha(1f);
		}
		GetRootItem().GetRenderCanvas().bPostTickUpdate = true;
		GetRootItem().SetRaycastTarget(false);
		AdaptUiLayers = OpenParam.AdaptUiLayers ?? DefaultAdaptUiLayers;
		List<ELayerType> list = new List<ELayerType>();
		ELayerType[] adaptUiLayers = AdaptUiLayers;
		foreach (ELayerType eLayerType in adaptUiLayers)
		{
			if (Array.IndexOf(RealtimeAdaptUiLayers, eLayerType) >= 0 && !list.Contains(eLayerType))
			{
				list.Add(eLayerType);
			}
		}
		RealtimeLayers = list.ToArray();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("AdaptUiLayers", Array.ConvertAll(AdaptUiLayers, (ELayerType layer) => layer.ToString()));
		buffer[1] = ("RealtimeLayers", Array.ConvertAll(RealtimeLayers, (ELayerType layer) => layer.ToString()));
		instance.Info((ELogModule)310, (ELogAuthor)88, "设置适配的UI层级", (ReadOnlySpan<(string, object)>)buffer);
		IsBanAdaptation = OpenParam.IsBanAdaptation;
		SaveUiLayerSafeZoneInfo();
	}

	protected override void OnBeforeDestroy()
	{
		CustomPromise? fadeCompletePromise = FadeCompletePromise;
		if (fadeCompletePromise != null)
		{
			fadeCompletePromise.SetResult();
		}
		RemoveTick();
		SetAdaptUiLayerVisible(bVisible: true);
		AdaptUiLayer(bAdapt: false);
	}

	[AsyncStateMachine(typeof(_003CFade_003Ed__31))]
	public UniTask Fade(bool isFadeIn, float blendTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFade_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFadeIn = isFadeIn;
		obj.blendTime = blendTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFade_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FadeReverse()
	{
		IsFadeIn = !IsFadeIn;
		Speed = 0f - Speed;
		Duration = BlendTime - Duration;
		float num = (IsWidthBlend ? OriginalUiWidth : OriginalUiHeight);
		float num2 = (IsWidthBlend ? (OriginalUiHeight * CacheRatio) : (OriginalUiWidth / CacheRatio));
		float num3 = num / 2f + num2 / 2f;
		TargetValue = (IsFadeIn ? num3 : num);
	}

	private void OnTick(float delta)
	{
		if (Duration >= BlendTime)
		{
			OnFadeComplete();
			return;
		}
		Duration += delta;
		CurrentValue += delta * Speed;
		CurrentValue = (IsFadeIn ? Math.Max(CurrentValue, TargetValue) : Math.Min(CurrentValue, TargetValue));
		ApplyStretchValues(CurrentValue);
		AdaptRealtimeUiLayer();
		AspectOffset.IsFadeIn = IsFadeIn;
		AspectOffset.IsWidthBlend = IsWidthBlend;
		AspectOffset.Offset = (IsWidthBlend ? (OriginalUiWidth - CurrentValue) : (OriginalUiHeight - CurrentValue));
		AspectOffset.Progress = ((TotalOffset == 0f) ? 0f : (AspectOffset.Offset / TotalOffset));
		EventSystem.Instance.Emit(EEventName.MovieModeAspectOffsetUpdate, AspectOffset);
	}

	private void OnFadeComplete()
	{
		CustomPromise? fadeCompletePromise = FadeCompletePromise;
		if (fadeCompletePromise != null)
		{
			fadeCompletePromise.SetResult();
		}
		RemoveTick();
		Log.Instance.Info((ELogModule)310, (ELogAuthor)88, "电影模式黑边设置完成", default(ReadOnlySpan<(string, object)>));
	}

	private void RemoveTick()
	{
		MovieModeController.Instance.RemoveTick(TickHandle);
		TickHandle = -1;
	}

	private void StartTransform()
	{
		if (Enable)
		{
			Enable = false;
			UUITexture? texture = Texture1;
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(!IsBanAdaptation);
			}
			UUITexture? texture2 = Texture2;
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(!IsBanAdaptation);
			}
			OriginalUiWidth = UiLayer.Instance.UiRootItem.GetWidth();
			OriginalUiHeight = UiLayer.Instance.UiRootItem.GetHeight();
			float num = OriginalUiWidth / OriginalUiHeight;
			IsWidthBlend = CacheRatio < num;
			AspectOffset.IsWidthBlend = IsWidthBlend;
			float num2 = (IsWidthBlend ? OriginalUiWidth : OriginalUiHeight);
			float num3 = (IsWidthBlend ? (OriginalUiHeight * CacheRatio) : (OriginalUiWidth / CacheRatio));
			float targetValue = num2 / 2f + num3 / 2f;
			SetupAnimation(num2, targetValue);
			Duration = 0f;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("uiWidth", OriginalUiWidth);
			buffer[1] = ("uiHeight", OriginalUiHeight);
			buffer[2] = ("isFadeIn", IsFadeIn);
			buffer[3] = ("currentValue", CurrentValue);
			buffer[4] = ("targetValue", TargetValue);
			buffer[5] = ("BlendTime", BlendTime);
			instance.Info((ELogModule)310, (ELogAuthor)88, "进出电影模式，更新黑边", (ReadOnlySpan<(string, object)>)buffer);
			if (BlendTime <= 0f)
			{
				CurrentValue = TargetValue;
				ApplyStretchValues(CurrentValue);
				AdaptRealtimeUiLayer();
				AspectOffset.IsFadeIn = IsFadeIn;
				AspectOffset.IsWidthBlend = IsWidthBlend;
				AspectOffset.Offset = (IsWidthBlend ? (OriginalUiWidth - CurrentValue) : (OriginalUiHeight - CurrentValue));
				AspectOffset.Progress = 1f;
				EventSystem.Instance.Emit(EEventName.MovieModeAspectOffsetUpdate, AspectOffset);
				OnFadeComplete();
			}
			else
			{
				TickHandle = MovieModeController.Instance.AddTick(OnTick);
			}
		}
	}

	private void SetupAnimation(float screenSize, float targetValue)
	{
		CurrentValue = (IsFadeIn ? screenSize : targetValue);
		TargetValue = (IsFadeIn ? targetValue : screenSize);
		TotalOffset = Math.Abs(TargetValue - CurrentValue);
		Speed = ((BlendTime == 0f) ? 0f : ((TargetValue - CurrentValue) / BlendTime));
		ApplyStretchValues(CurrentValue);
	}

	private void ApplyStretchValues(float value)
	{
		if (IsWidthBlend)
		{
			UUITexture? texture = Texture1;
			if (texture != null)
			{
				((UUIItem)texture).SetStretchRight(value);
			}
			UUITexture? texture2 = Texture2;
			if (texture2 != null)
			{
				((UUIItem)texture2).SetStretchLeft(value);
			}
			UUITexture? texture3 = Texture1;
			if (texture3 != null)
			{
				((UUIItem)texture3).SetStretchTop(0f);
			}
			UUITexture? texture4 = Texture2;
			if (texture4 != null)
			{
				((UUIItem)texture4).SetStretchBottom(0f);
			}
		}
		else
		{
			UUITexture? texture5 = Texture1;
			if (texture5 != null)
			{
				((UUIItem)texture5).SetStretchTop(value);
			}
			UUITexture? texture6 = Texture2;
			if (texture6 != null)
			{
				((UUIItem)texture6).SetStretchBottom(value);
			}
			UUITexture? texture7 = Texture1;
			if (texture7 != null)
			{
				((UUIItem)texture7).SetStretchRight(0f);
			}
			UUITexture? texture8 = Texture2;
			if (texture8 != null)
			{
				((UUIItem)texture8).SetStretchLeft(0f);
			}
		}
	}

	private void AdaptUiLayer(bool bAdapt)
	{
		if (AdaptUiLayers != null)
		{
			if (IsBanAdaptation)
			{
				Log.Instance.Info((ELogModule)310, (ELogAuthor)88, "没有黑边,不需要适配UI", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				ApplyLayerAdaptation(AdaptUiLayers, bAdapt ? GetAspectOffsetValue() : 0f);
			}
		}
	}

	private float GetAspectOffsetValue()
	{
		if (!IsWidthBlend)
		{
			return OriginalUiHeight - CurrentValue;
		}
		return OriginalUiWidth - CurrentValue;
	}

	private void ApplyLayerAdaptation(ELayerType[] layers, float offset)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (uiRootItem == null)
		{
			return;
		}
		float num = (IsWidthBlend ? offset : 0f);
		float num2 = (IsWidthBlend ? 0f : offset);
		float num3 = uiRootItem.GetWidth() - num * 2f;
		float num4 = uiRootItem.GetHeight() - num2 * 2f;
		float width = 0f;
		float height = 0f;
		float num5 = 0f;
		if (CanvasScaler == null)
		{
			CanvasScaler = uiRootItem.GetCanvasScaler();
		}
		ULGUICanvasScaler? canvasScaler = CanvasScaler;
		if (canvasScaler != null)
		{
			canvasScaler.CalculateAdaptedSizeAndScale(num3, num4, ref width, ref height, ref num5);
		}
		FVector relativeScale3D = ((USceneComponent)uiRootItem).RelativeScale3D;
		FVector uIItemScale = new FVector(relativeScale3D.X * num5, relativeScale3D.Y * num5, relativeScale3D.Z * num5);
		for (int i = 0; i < layers.Length; i++)
		{
			ELayerType eLayerType = layers[i];
			UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(eLayerType);
			if (layerRootUiItem == null)
			{
				Log.Instance.Error((ELogModule)310, (ELogAuthor)88, "获取UI层失败", new ReadOnlySpan<(string, object)>(("layer", (object)eLayerType.ToString())));
				continue;
			}
			layerRootUiItem.SetAnchorOffset(Vector2D.ZeroVector);
			layerRootUiItem.SetWidth(width);
			layerRootUiItem.SetHeight(height);
			layerRootUiItem.SetUIItemScale(uIItemScale);
			float stretchTop = layerRootUiItem.GetStretchTop();
			float stretchBottom = layerRootUiItem.GetStretchBottom();
			float stretchLeft = layerRootUiItem.GetStretchLeft();
			float stretchRight = layerRootUiItem.GetStretchRight();
			layerRootUiItem.SetStretchTop(stretchTop + UiLayerSafeZoneInfos[eLayerType].StretchTop);
			layerRootUiItem.SetStretchBottom(stretchBottom + UiLayerSafeZoneInfos[eLayerType].StretchBottom);
			layerRootUiItem.SetStretchLeft(stretchLeft + UiLayerSafeZoneInfos[eLayerType].StretchLeft);
			layerRootUiItem.SetStretchRight(stretchRight + UiLayerSafeZoneInfos[eLayerType].StretchRight);
		}
	}

	private void AdaptRealtimeUiLayer()
	{
		if (RealtimeLayers.Length != 0 && !IsBanAdaptation)
		{
			ApplyLayerAdaptation(RealtimeLayers, GetAspectOffsetValue());
		}
	}

	private void SetAdaptUiLayerVisible(bool bVisible)
	{
		if (AdaptUiLayers == null || OpenParam.IsIgnoreUiLayerVisible == true)
		{
			return;
		}
		ELayerType[] adaptUiLayers = AdaptUiLayers;
		for (int i = 0; i < adaptUiLayers.Length; i++)
		{
			ELayerType eLayerType = adaptUiLayers[i];
			if (Array.IndexOf(RealtimeLayers, eLayerType) < 0)
			{
				UUIItem? layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(eLayerType);
				if (layerRootUiItem != null)
				{
					layerRootUiItem.SetUIActive(bVisible);
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("layer", eLayerType.ToString());
				buffer[1] = ("bVisible", bVisible);
				instance.Info((ELogModule)310, (ELogAuthor)88, "设置UI层可见状态", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void SaveUiLayerSafeZoneInfo()
	{
		if (AdaptUiLayers != null)
		{
			ELayerType[] adaptUiLayers = AdaptUiLayers;
			foreach (ELayerType eLayerType in adaptUiLayers)
			{
				UUIItem? layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(eLayerType);
				float num = ((layerRootUiItem != null) ? layerRootUiItem.GetStretchLeft() : 0f);
				float num2 = ((layerRootUiItem != null) ? layerRootUiItem.GetStretchRight() : 0f);
				float num3 = ((layerRootUiItem != null) ? layerRootUiItem.GetStretchTop() : 0f);
				float num4 = ((layerRootUiItem != null) ? layerRootUiItem.GetStretchBottom() : 0f);
				UiLayerSafeZoneInfos[eLayerType] = new UiLayerSafeZone
				{
					StretchLeft = num,
					StretchRight = num2,
					StretchTop = num3,
					StretchBottom = num4
				};
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("layer", eLayerType);
				buffer[1] = ("stretchLeft", num);
				buffer[2] = ("stretchRight", num2);
				buffer[3] = ("stretchTop", num3);
				buffer[4] = ("stretchBottom", num4);
				instance.Info((ELogModule)310, (ELogAuthor)88, "保存UI层安全区信息", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public bool IsHorizontalBlackBarsVisible()
	{
		if (!IsBanAdaptation && !AspectOffset.IsWidthBlend)
		{
			return AspectOffset.Offset > 0f;
		}
		return false;
	}

	public IMovieModeAspectOffset GetAspectOffset()
	{
		return AspectOffset;
	}

	public void UpdateTransform()
	{
		OriginalUiWidth = UiLayer.Instance.UiRootItem.GetWidth();
		OriginalUiHeight = UiLayer.Instance.UiRootItem.GetHeight();
		float num = OriginalUiWidth / OriginalUiHeight;
		IsWidthBlend = CacheRatio < num;
		AspectOffset.IsWidthBlend = IsWidthBlend;
		float num2 = (IsWidthBlend ? OriginalUiWidth : OriginalUiHeight);
		float num3 = (IsWidthBlend ? (OriginalUiHeight * CacheRatio) : (OriginalUiWidth / CacheRatio));
		float num4 = num2 / 2f + num3 / 2f;
		float num5 = (IsFadeIn ? num2 : num4);
		float num6 = (IsFadeIn ? num4 : num2);
		float num7 = MathUtils.Instance.Clamp(Duration / BlendTime, 0f, 1f);
		CurrentValue = num5 + (num6 - num5) * num7;
		TargetValue = num6;
		TotalOffset = Math.Abs(num6 - num5);
		Speed = ((BlendTime == 0f) ? 0f : ((num6 - num5) / BlendTime));
		ApplyStretchValues(CurrentValue);
		AdaptUiLayer(bAdapt: true);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("uiWidth", OriginalUiWidth);
		buffer[1] = ("uiHeight", OriginalUiHeight);
		buffer[2] = ("isFadeIn", IsFadeIn);
		buffer[3] = ("currentValue", CurrentValue);
		buffer[4] = ("targetValue", TargetValue);
		instance.Info((ELogModule)310, (ELogAuthor)88, "屏幕分辨率有改变，更新黑边", (ReadOnlySpan<(string, object)>)buffer);
	}
}
