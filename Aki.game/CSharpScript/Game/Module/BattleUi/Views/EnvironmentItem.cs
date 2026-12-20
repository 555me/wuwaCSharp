using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Fight.UI;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class EnvironmentItem : UiPanelBase
{
	private enum EChildType
	{
		Bg,
		Frame,
		OutLine,
		Bar,
		Icon,
		IconFull,
		AnimStart,
		AnimWarningA,
		AnimWarningB,
		AnimBurst,
		AnimClose,
		AnimBurstSprite
	}

	private enum ESprite
	{
		Frame,
		Icon,
		IconFull
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSprite_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public EnvironmentItem _003C_003E4__this;

		public int index;

		private Awaiter<ULGUISpriteData_BaseObject?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EnvironmentItem environmentItem = _003C_003E4__this;
			try
			{
				Awaiter<ULGUISpriteData_BaseObject> val;
				if (num != 0)
				{
					UniTaskCompletionSource<ULGUISpriteData_BaseObject?> promise = new UniTaskCompletionSource<ULGUISpriteData_BaseObject>();
					LguiSpriteManager.Instance.LoadAsync(path, (ULGUISpriteData_BaseObject? spriteData) =>
					{
						promise.TrySetResult(spriteData);
					}, 100);
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULGUISpriteData_BaseObject>, _003CLoadSprite_003Ed__18>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ULGUISpriteData_BaseObject result = val.GetResult();
				if (result != null && ((UnrealObject)result).IsValid())
				{
					while (environmentItem.SpriteDataList.Count <= index)
					{
						environmentItem.SpriteDataList.Add(null);
					}
					environmentItem.SpriteDataList[index] = result;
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
	private struct _003COnCreateAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EnvironmentItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EnvironmentItem environmentItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				if (!((UnrealScriptStructProxy)(object)environmentItem.PropertyConfig == (UnrealScriptStructProxy)null))
				{
					string path = ((object)environmentItem.PropertyConfig.IconFrame.AssetPathName/*cast due to constrained. prefix*/).ToString();
					string path2 = ((object)environmentItem.PropertyConfig.Icon.AssetPathName/*cast due to constrained. prefix*/).ToString();
					string path3 = ((object)environmentItem.PropertyConfig.IconFull.AssetPathName/*cast due to constrained. prefix*/).ToString();
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						environmentItem.LoadSprite(path, 0),
						environmentItem.LoadSprite(path2, 1),
						environmentItem.LoadSprite(path3, 2)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				goto end_IL_000e;
				IL_0113:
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

	private readonly List<ULGUISpriteData_BaseObject?> SpriteDataList = new List<ULGUISpriteData_BaseObject>();

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	private SUiEnvironmentProperty? PropertyConfig;

	private float Percent;

	private int Stage = -1;

	private bool IsActive;

	private EffectScreenPlayData_C? EffectData;

	private string? EffectPath;

	private int LoadingEffectId;

	private int CurWarningAnim = -1;

	private float WarningPercent = 0.8f;

	private float CurrentValue;

	private float MaxValue;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void InitPropertyId(int propertyId)
	{
		PropertyConfig = BattleUiModel.Instance.FormationData.GetUiEnvironmentProperty(propertyId);
		WarningPercent = PropertyConfig.WarningPercent;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__17))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSprite_003Ed__18))]
	private UniTask LoadSprite(string path, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSprite_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSprite_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		SetSpriteData(EChildType.Frame, ESprite.Frame);
		SetSpriteData(EChildType.Icon, ESprite.Icon);
		SetSpriteData(EChildType.IconFull, ESprite.IconFull);
		SpriteDataList.Clear();
		SUiEnvironmentProperty? propertyConfig = PropertyConfig;
		string text = ((propertyConfig != null) ? ((FSoftObjectPtr)propertyConfig.SceneEffect).ToAssetPathName() : null);
		if (EffectPath != text)
		{
			DestroyCurSceneEffect();
			EffectPath = text;
			LoadSceneEffect();
		}
		UUISprite sprite = GetSprite(2);
		UUISprite sprite2 = GetSprite(11);
		if ((UnrealScriptStructProxy)(object)PropertyConfig != (UnrealScriptStructProxy)null)
		{
			TArray<FColor> colors = PropertyConfig.Colors;
			if (colors.Num() >= 2)
			{
				if (sprite != null)
				{
					((UUIItem)sprite).SetColor(colors.Get(0));
				}
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetColor(colors.Get(1));
				}
			}
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		InitTweenAnim(EChildType.AnimStart);
		InitTweenAnim(EChildType.AnimWarningA);
		InitTweenAnim(EChildType.AnimWarningB);
		InitTweenAnim(EChildType.AnimBurst);
		InitTweenAnim(EChildType.AnimClose);
	}

	private void SetSpriteData(EChildType childIndex, ESprite spriteIndex)
	{
		UUISprite sprite = GetSprite((int)childIndex);
		ULGUISpriteData_BaseObject valueOrDefault = ListExtensions.GetValueOrDefault<ULGUISpriteData_BaseObject>((IReadOnlyList<ULGUISpriteData_BaseObject>)SpriteDataList, (int)spriteIndex);
		if (valueOrDefault != null && sprite != null)
		{
			((UUISpriteBase)sprite).SetSprite(valueOrDefault, false);
		}
	}

	protected override void OnBeforeShow()
	{
		SetPercentInner(CurrentValue, MaxValue);
	}

	public void SetPercent(float currentValue, float maxValue)
	{
		CurrentValue = currentValue;
		MaxValue = maxValue;
		if (IsShowOrShowing)
		{
			SetPercentInner(currentValue, maxValue);
		}
	}

	private void SetPercentInner(float currentValue, float maxValue)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (currentValue <= 0f || maxValue <= 0f)
		{
			Percent = 0f;
			TrySetActive(visibility: false);
		}
		else
		{
			if ((UnrealScriptStructProxy)(object)PropertyConfig == (UnrealScriptStructProxy)null)
			{
				return;
			}
			float num = Math.Min(1f, Math.Max(0f, currentValue / maxValue));
			if (Percent == num)
			{
				return;
			}
			Percent = num;
			TrySetActive(visibility: true);
			int num2 = -1;
			int num3;
			if (num < WarningPercent)
			{
				num3 = 0;
			}
			else if (num < 1f)
			{
				num3 = 1;
				num2 = 7;
			}
			else
			{
				num3 = 2;
				num2 = 8;
			}
			UUISprite sprite = GetSprite(3);
			if (sprite != null)
			{
				sprite.SetFillAmount(num);
			}
			if (Stage != num3)
			{
				Stage = num3;
				TArray<FColor> bgColors = PropertyConfig.BgColors;
				if (bgColors.Num() > num3)
				{
					UUISprite? sprite2 = GetSprite(0);
					if (sprite2 != null)
					{
						((UUIItem)sprite2).SetColor(bgColors.Get(num3));
					}
				}
				TArray<FColor> barColors = PropertyConfig.BarColors;
				if (barColors.Num() > num3 && sprite != null)
				{
					((UUIItem)sprite).SetColor(barColors.Get(num3));
				}
				UUISprite sprite3 = GetSprite(4);
				UUISprite sprite4 = GetSprite(5);
				if (num3 == 2)
				{
					if (sprite3 != null)
					{
						((UUIItem)sprite3).SetUIActive(false);
					}
					if (sprite4 != null)
					{
						((UUIItem)sprite4).SetUIActive(true);
					}
				}
				else
				{
					if (sprite3 != null)
					{
						((UUIItem)sprite3).SetUIActive(true);
					}
					if (sprite4 != null)
					{
						((UUIItem)sprite4).SetUIActive(false);
					}
				}
			}
			if (CurWarningAnim != num2)
			{
				if (CurWarningAnim >= 0)
				{
					StopTweenAnim((EChildType)CurWarningAnim);
				}
				CurWarningAnim = num2;
				if (num2 >= 0)
				{
					PlayTweenAnim((EChildType)CurWarningAnim);
					UUISprite? sprite5 = GetSprite(2);
					if (sprite5 != null)
					{
						((UUIItem)sprite5).SetAlpha(0f);
					}
					UUISprite? sprite6 = GetSprite(2);
					if (sprite6 != null)
					{
						((UUIItem)sprite6).SetUIActive(true);
					}
				}
				else
				{
					UUISprite? sprite7 = GetSprite(2);
					if (sprite7 != null)
					{
						((UUIItem)sprite7).SetUIActive(false);
					}
				}
				if (num3 == 2)
				{
					PlayTweenAnim(EChildType.AnimBurst);
				}
			}
			UpdateSceneEffect();
		}
	}

	private void TrySetActive(bool visibility)
	{
		if (visibility == IsActive)
		{
			return;
		}
		IsActive = visibility;
		if (EffectData == null)
		{
			return;
		}
		if (IsActive)
		{
			ScreenEffectSystem.GetInstance().PlayScreenEffect(EffectData);
			StopTweenAnim(EChildType.AnimClose);
			PlayTweenAnim(EChildType.AnimStart);
			return;
		}
		ScreenEffectSystem.GetInstance().EndScreenEffect(EffectData);
		StopTweenAnim(EChildType.AnimStart);
		if (CurWarningAnim >= 0)
		{
			StopTweenAnim((EChildType)CurWarningAnim);
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			CurWarningAnim = -1;
		}
		PlayTweenAnim(EChildType.AnimClose);
	}

	private void LoadSceneEffect()
	{
		if (string.IsNullOrEmpty(EffectPath))
		{
			return;
		}
		bool isLoading = true;
		LoadingEffectId = ResourceSystem.Instance.LoadAsync<EffectScreenPlayData_C>(EffectPath, (Action<EffectScreenPlayData_C, string>)((EffectScreenPlayData_C? res, string _) =>
		{
			LoadingEffectId = 0;
			isLoading = false;
			EffectData = res;
			if (IsActive)
			{
				ScreenEffectSystem.GetInstance().PlayScreenEffect(EffectData);
				UpdateSceneEffect();
			}
		}), 102, "js_undefined");
		if (!isLoading)
		{
			LoadingEffectId = 0;
		}
	}

	private void UpdateSceneEffect()
	{
		if (EffectData != null)
		{
			ScreenEffectSystem.GetInstance().UpdateSEEnvironmentFactor(EffectData, Percent);
		}
	}

	private void DestroyCurSceneEffect()
	{
		if (LoadingEffectId > 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadingEffectId);
			LoadingEffectId = 0;
		}
		if (EffectData != null)
		{
			ScreenEffectSystem.GetInstance().EndScreenEffect(EffectData);
			EffectData = null;
		}
		EffectPath = null;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		DestroyCurSceneEffect();
	}

	private void InitTweenAnim(EChildType componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		TArray<UActorComponent> val = ((UActorComponent)GetItem((int)componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			list.Add((ULGUIPlayTweenComponent)val.Get(i));
		}
		TweenAnimMap[(int)componentType] = list;
	}

	private void PlayTweenAnim(EChildType componentType)
	{
		if (!TweenAnimMap.TryGetValue((int)componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	private void StopTweenAnim(EChildType componentType)
	{
		if (!TweenAnimMap.TryGetValue((int)componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}
}
