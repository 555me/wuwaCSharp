using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LifePoint;

public class Grid : UiPanelBase
{
	public Deque<AnimTask> AnimTask_ = new Deque<AnimTask>(4);

	public EPieceColorType ColorExpressed;

	public bool IsBlock;

	private UiBehaviorLevelSequence? UiViewSequence;

	public int X;

	public int Y;

	public EPieceColorType Color;

	public Action<int, int> Callback;

	public Grid(int x, int y, EPieceColorType color, Action<int, int> callback)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		X = x;
		Y = y;
		Color = color;
		Callback = callback;
		ColorExpressed = color;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	protected override void OnStart()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		IsBlock = (int)ColorExpressed == 5;
		LifePointModel.Instance.GridTextureMap.TryGetValue(Color, out UTexture2D value);
		((UUITextureBase)GetTexture(0)).SetTexture((UTexture)(object)value);
		bool uIActive = Color == LifePointModel.Instance.Config.ColorBoard.TargetColor;
		((UUIItem)GetTexture(2)).GetParentAsUIItem().SetUIActive(uIActive);
		LifePointModel.Instance.HitGridTextureMap.TryGetValue(Color, out UTexture2D value2);
		((UUITextureBase)GetTexture(2)).SetTexture((UTexture)(object)value2);
		((UUIItem)GetTexture(1)).GetParentAsUIItem().SetUIActive(false);
		((UUIItem)GetTexture(3)).GetParentAsUIItem().SetUIActive(false);
		((UUIItem)GetTexture(5)).SetUIActive(IsBlock);
		GetItem(4).SetUIActive(!IsBlock);
		if (!IsBlock)
		{
			UActorComponent componentByClass = GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
			((UUIButtonComponent)((componentByClass is UUIButtonComponent) ? componentByClass : null)).OnClickCallBack.Bind((Action)OnClick);
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
		((FScriptDelegate)((UUIButtonComponent)((componentByClass is UUIButtonComponent) ? componentByClass : null)).OnClickCallBack).Unbind();
		UiViewSequence.StopSequenceByKey("Change");
		UiViewSequence = null;
	}

	private void OnClick()
	{
		Callback(X, Y);
	}

	public void Paint(EPieceColorType color, int order, EDirection direction)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Color = color;
		float num = LifePointModel.Instance.CalcCountDownTime(order);
		AnimTask animTask = AnimTask.Get((float)Time.Instance.Now + num, color, LifePointModel.Instance.DirectionParam[direction], LifePointModel.Instance.CalPlayRate(num), order);
		while (AnimTask_.Size > 0 && !(AnimTask_.Rear.Time < animTask.Time))
		{
			AnimTask_.RemoveRear();
		}
		AnimTask_.AddRear(animTask);
	}

	public void TryBlendAnim(EPieceColorType color, int order, EDirection direction)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		double num = Time.Instance.Now + (double)LifePointModel.Instance.CalcCountDownTime(order);
		for (int i = 0; i < AnimTask_.Size; i++)
		{
			AnimTask animTask = AnimTask_.Get(i);
			if (animTask != null && animTask.Color == color && MathUtils.Instance.IsNearlyEqual(num, (double)animTask.Time, (double?)1.0))
			{
				animTask.DirectionParam = LifePointModel.Instance.BlendDirectionParam(animTask.DirectionParam, direction);
				break;
			}
		}
	}

	public void BeforeReset()
	{
		AnimTask_.Clear();
	}

	public void Reset(EPieceColorType color)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBlock)
		{
			Dictionary<EPieceColorType, UTexture2D> dictionary = ((ColorExpressed == LifePointModel.Instance.Config.ColorBoard.TargetColor) ? LifePointModel.Instance.HitGridTextureMap : LifePointModel.Instance.GridTextureMap);
			UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
			UUITexture? texture = GetTexture(1);
			UUITexture texture2 = GetTexture(3);
			((UUITextureBase)texture).SetTexture((UTexture)(object)dictionary[ColorExpressed]);
			((UUITextureBase)texture2).SetTexture((UTexture)(object)dictionary[ColorExpressed]);
			((UUIItem)texture).GetParentAsUIItem().SetUIActive(true);
			((UUIItem)texture2).GetParentAsUIItem().SetUIActive(true);
			bool isHit = color == LifePointModel.Instance.Config.ColorBoard.TargetColor;
			UTexture2D baseTexture = LifePointModel.Instance.GridTextureMap[color];
			UTexture2D spTexture = LifePointModel.Instance.HitGridTextureMap[color];
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				((UUITextureBase)GetTexture(0)).SetTexture((UTexture)(object)baseTexture);
				((UUIItem)GetTexture(2)).GetParentAsUIItem().SetUIActive(isHit);
				((UUITextureBase)GetTexture(2)).SetTexture((UTexture)(object)spTexture);
			}), (Stat)null, (string)null);
			Color = color;
			ColorExpressed = Color;
		}
	}

	public void AfterReset()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(1)).GetParentAsUIItem().SetUIActive(false);
		((UUIItem)GetTexture(3)).GetParentAsUIItem().SetUIActive(false);
		((UUIItem)GetTexture(1)).SetColor(LifePointModel.Instance.InitColor);
		((UUIItem)GetTexture(3)).SetColor(LifePointModel.Instance.InitColor);
	}

	public bool CheckAnim()
	{
		if (AnimTask_.Size == 0)
		{
			return UiViewSequence.IsInSequence();
		}
		if ((double)AnimTask_.Front.Time > Time.Instance.Now)
		{
			return true;
		}
		AnimTask animTask = AnimTask_.RemoveFront();
		PlayAnim(animTask);
		animTask.Recycle();
		return true;
	}

	private void PlayAnim(AnimTask animTask)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		bool isHit = animTask.Color == LifePointModel.Instance.Config.ColorBoard.TargetColor;
		Dictionary<EPieceColorType, UTexture2D> dictionary = ((ColorExpressed == LifePointModel.Instance.Config.ColorBoard.TargetColor) ? LifePointModel.Instance.HitGridTextureMap : LifePointModel.Instance.GridTextureMap);
		UTexture2D baseTexture = LifePointModel.Instance.GridTextureMap[animTask.Color];
		UTexture2D spTexture = LifePointModel.Instance.HitGridTextureMap[animTask.Color];
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			((UUITextureBase)GetTexture(0)).SetTexture((UTexture)(object)baseTexture);
			((UUIItem)GetTexture(2)).GetParentAsUIItem().SetUIActive(isHit);
			((UUITextureBase)GetTexture(2)).SetTexture((UTexture)(object)spTexture);
		}), (Stat)null, (string)null);
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(3);
		((UUITextureBase)texture).SetTexture((UTexture)(object)dictionary[ColorExpressed]);
		((UUITextureBase)texture2).SetTexture((UTexture)(object)dictionary[ColorExpressed]);
		((UUIItem)texture).GetParentAsUIItem().SetUIActive(true);
		((UUIItem)texture2).GetParentAsUIItem().SetUIActive(true);
		if (animTask.DirectionParam < 0f)
		{
			if (UiViewSequence.HasSequenceNameInPlaying("PointChange"))
			{
				UiViewSequence.ReplaySequence("PointChange");
			}
			else
			{
				UiViewSequence.PlaySequence("PointChange");
			}
		}
		else
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(LifePointModel.Instance.ParamName, animTask.DirectionParam);
			((UUIBatchGeometryRenderable)texture2).SetCustomMaterialScalarParameter(LifePointModel.Instance.ParamName, animTask.DirectionParam);
			if (UiViewSequence.HasSequenceNameInPlaying("Change"))
			{
				UiViewSequence.ReplaySequence("Change");
			}
			else
			{
				UiViewSequence.PlaySequence("Change", blockClick: false, animTask.PlayRate);
			}
		}
		ColorExpressed = animTask.Color;
		if (!LifePointModel.Instance.AudioMap.TryGetValue(animTask.Order, out float[] value))
		{
			value = new float[2];
		}
		value[0]++;
		value[1] = animTask.PlayRate;
		LifePointModel.Instance.AudioMap[animTask.Order] = value;
	}
}
