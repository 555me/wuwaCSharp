using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TrackedMarkForTower(ITrackData trackData) : TrackedMark(trackData)
{
	private enum EUiComponent
	{
		BarBaseSprite,
		DirectionItem,
		BarLightSprite,
		BarYellowSprite,
		AniStartItem,
		AniHitItem,
		AniCloseItem
	}

	private const float SUB_SCALE = 0.8f;

	private BaseAttributeComponent? AttributeComponent;

	private ULTweener? Tweener;

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	private float LastHp = float.MaxValue;

	public override void Initialize(UUIItem parent)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_TowerBar", parent, usePool: true));
	}

	public override void OnUiShow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			FVector val = new FVector(IsSubTrack ? 0.8f : 1f);
			((USceneComponent)rootItem).D_SetRelativeScale3D(FVectorDouble.op_Implicit(ref val));
		}
		StopTweenAnim(6);
		PlayTweenAnim(4);
	}

	public override void OnUiHide()
	{
		StopTweenAnim(4);
		PlayTweenAnim(6);
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DirectionComp = GetItem(1);
		DirectionComp.SetUIActive(!IsInTrackRange && !IsForceHideDirection);
		InitAllTweenAnim();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		AttributeComponent = null;
		DisposeTweener();
		StopTweenAnim(4);
		StopTweenAnim(5);
		StopTweenAnim(6);
		TweenAnimMap.Clear();
	}

	public override void Update(float delta)
	{
		if (GlobalData.World == null)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)50, "【疑难杂症】标记固定在屏幕中心，GameWorld为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (UiLayer.Instance.UiRootItem == null)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)50, "【疑难杂症】标记固定在屏幕中心，RootItem为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (RootItem != null)
		{
			CurShowTime += delta / 1000f;
			RootItem.SetUIActive(true);
			UpdatePositionAndRotation(delta);
			UpdateHealth();
		}
	}

	protected override void UpdatePositionAndRotation(float delta)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		FVectorDouble val = TempTrackPosition.ToUeVector(false);
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
		if (!flag)
		{
			FTransformDouble value = CameraModel.Instance.MainModel.CameraTransform.Value;
			FVectorDouble val2 = value.InverseTransformPositionNoScale(ref val);
			val2.X = 0.0 - val2.X;
			FVectorDouble val3 = value.TransformPositionNoScale(ref val2);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val3, ref ScreenPositionRef, false);
		}
		FVector2D screenPositionRef = ScreenPositionRef;
		ScreenPosition.Set((double)screenPositionRef.X, (double)screenPositionRef.Y);
		if (!LastScreenPosition.Equals(ScreenPosition, 1.0) || NiagaraNeedActivateNextTick)
		{
			LastScreenPosition.DeepCopy(ScreenPosition);
			BattleUiModel instance = BattleUiModel.Instance;
			ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
			InRange = ClampToEllipse(ScreenPosition, flag);
			Vector2D val4 = ScreenPosition.AdditionEqual(TrackDefine.center);
			RootItem.SetAnchorOffset(val4.ToUeVector2D(false));
			if (!InRange && !IsInTrackRange && !IsForceHideDirection)
			{
				TempRotator.Reset();
				TempRotator.Yaw = (float)(Math.Atan2(ScreenPosition.Y, ScreenPosition.X) * 57.2957763671875 - 90.0);
				UUIItem? directionComp = DirectionComp;
				FRotator val5 = TempRotator.ToUeRotator();
				directionComp.SetUIRelativeRotation(ref val5);
				DirectionComp.SetUIActive(true);
			}
			else
			{
				DirectionComp.SetUIActive(false);
			}
		}
	}

	private void UpdateHealth()
	{
		if (AttributeComponent == null)
		{
			if (!(TrackTarget is TTrackTarget_Int tTrackTarget_Int))
			{
				throw new InvalidCastException();
			}
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(tTrackTarget_Int.Value);
			if (entityByPbDataId == null)
			{
				return;
			}
			WorldEntity entity = entityByPbDataId.Entity;
			if (entity == null)
			{
				return;
			}
			AttributeComponent = ((Entity)entity).GetComponent<BaseAttributeComponent>();
			if (AttributeComponent == null)
			{
				return;
			}
		}
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)3);
		if (!(currentValue >= LastHp))
		{
			float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)2);
			float num = currentValue / currentValue2;
			GetSprite(0).SetFillAmount(num);
			PlayTweenAnim(5);
			float fillAmount = GetSprite(3).GetFillAmount();
			DisposeTweener();
			PlayTweener(fillAmount, num);
			LastHp = currentValue;
		}
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(4);
		InitTweenAnim(5);
		InitTweenAnim(6);
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		Enumerator<UActorComponent> enumerator = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				ULGUIPlayTweenComponent val = (ULGUIPlayTweenComponent)(object)((current is ULGUIPlayTweenComponent) ? current : null);
				if (val != null)
				{
					list.Add(val);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		TweenAnimMap[componentType] = list;
	}

	private void PlayTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	private void StopTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}

	private void DisposeTweener()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(SetChangeBar));
		ULTweener? tweener = Tweener;
		if (tweener != null)
		{
			tweener.Kill(false);
		}
		Tweener = null;
		StopTweenAnim(5);
	}

	private void PlayTweener(float from, float to)
	{
		Tweener = ULTweenBPLibrary.FloatTo((UObject)(object)RootActor, DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(SetChangeBar)), from, to, 0.5f, 0f, (LTweenEase)5);
		Tweener.OnCompleteCallBack.Bind((Action)DisposeTweener);
	}

	private void SetChangeBar(float value)
	{
		GetSprite(2).SetFillAmount(value);
		GetSprite(3).SetFillAmount(value);
	}
}
