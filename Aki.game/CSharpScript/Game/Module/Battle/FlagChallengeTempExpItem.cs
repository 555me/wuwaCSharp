using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengeTempExpItem : UiPanelBase
{
	private enum EComponentType
	{
		ArrowSprite,
		TweenIn,
		TweenOut,
		TweenBreakOff,
		TweenRed
	}

	private List<ULGUIPlayTweenComponent>? TweenInComps;

	private List<ULGUIPlayTweenComponent>? TweenOutComps;

	private List<ULGUIPlayTweenComponent>? TweenRedComps;

	private UUISprite? ArrowSprite;

	private int Index;

	private float StartProgress;

	private bool IsPlayTweenIn;

	private bool IsPlayTweenOut;

	private bool IsPlayTweenRed;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		base.OnStart();
		SetUiActive(visibility: false);
		UUIItem? item = GetItem(1);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		}
		TArray<UActorComponent> val = (TArray<UActorComponent>)obj;
		if (val != null && val.Num() > 0)
		{
			if (TweenInComps == null)
			{
				TweenInComps = new List<ULGUIPlayTweenComponent>();
			}
			Enumerator<UActorComponent> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					UActorComponent current = enumerator.Current;
					TweenInComps.Add((ULGUIPlayTweenComponent)current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		UUIItem? item2 = GetItem(2);
		object obj2;
		if (item2 == null)
		{
			obj2 = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)item2).GetOwner();
			obj2 = ((owner2 != null) ? owner2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		}
		TArray<UActorComponent> val2 = (TArray<UActorComponent>)obj2;
		if (val2 != null && val2.Num() > 0)
		{
			if (TweenOutComps == null)
			{
				TweenOutComps = new List<ULGUIPlayTweenComponent>();
			}
			Enumerator<UActorComponent> enumerator = val2.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					UActorComponent current2 = enumerator.Current;
					TweenOutComps.Add((ULGUIPlayTweenComponent)current2);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		UUIItem? item3 = GetItem(4);
		object obj3;
		if (item3 == null)
		{
			obj3 = null;
		}
		else
		{
			AActor owner3 = ((UActorComponent)item3).GetOwner();
			obj3 = ((owner3 != null) ? owner3.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		}
		TArray<UActorComponent> val3 = (TArray<UActorComponent>)obj3;
		if (val3 != null && val3.Num() > 0)
		{
			if (TweenRedComps == null)
			{
				TweenRedComps = new List<ULGUIPlayTweenComponent>();
			}
			Enumerator<UActorComponent> enumerator = val3.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					UActorComponent current3 = enumerator.Current;
					TweenRedComps.Add((ULGUIPlayTweenComponent)current3);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		ArrowSprite = GetSprite(0);
	}

	public void Clean()
	{
		TweenInComps = null;
		TweenOutComps = null;
	}

	public void SetIndex(int index)
	{
		Index = index;
		StartProgress = (float)index * 0.1f;
	}

	public int GetIndex()
	{
		return Index;
	}

	public bool IsShowItem(float progress)
	{
		return progress > StartProgress;
	}

	public bool IsHideItem(float progress)
	{
		return progress <= StartProgress;
	}

	public void Reset()
	{
		if (IsPlayTweenOut)
		{
			StopTweenOut();
			UUISprite? arrowSprite = ArrowSprite;
			if (arrowSprite != null)
			{
				((UUIItem)arrowSprite).SetAlpha(1f);
			}
		}
		_ = IsPlayTweenRed;
		IsPlayTweenIn = false;
		IsPlayTweenOut = false;
		IsPlayTweenRed = false;
	}

	public void ShowItem()
	{
		SetUiActive(visibility: true);
	}

	public void HideItem(bool playAnim = true)
	{
		SetUiActive(visibility: false);
	}

	public void PlayTweenIn()
	{
		if (TweenInComps == null || IsPlayTweenIn)
		{
			return;
		}
		IsPlayTweenIn = true;
		foreach (ULGUIPlayTweenComponent tweenInComp in TweenInComps)
		{
			tweenInComp.Play();
		}
	}

	public void PlayTweenOut()
	{
		if (TweenOutComps == null || IsPlayTweenOut)
		{
			return;
		}
		IsPlayTweenOut = true;
		foreach (ULGUIPlayTweenComponent tweenOutComp in TweenOutComps)
		{
			tweenOutComp.Play();
		}
	}

	public void PlayTweenRed()
	{
		if (TweenRedComps == null)
		{
			return;
		}
		IsPlayTweenRed = true;
		foreach (ULGUIPlayTweenComponent tweenRedComp in TweenRedComps)
		{
			tweenRedComp.Play();
		}
	}

	public void StopTweenOut()
	{
		if (TweenOutComps == null || !IsPlayTweenOut)
		{
			return;
		}
		IsPlayTweenOut = false;
		foreach (ULGUIPlayTweenComponent tweenOutComp in TweenOutComps)
		{
			tweenOutComp.Stop();
		}
	}

	public void PlayTweenAnim(EFlagChallengeExpItemTweenAnimType tweenType)
	{
		switch (tweenType)
		{
		case EFlagChallengeExpItemTweenAnimType.In:
			PlayTweenIn();
			break;
		case EFlagChallengeExpItemTweenAnimType.Out:
			PlayTweenOut();
			break;
		case EFlagChallengeExpItemTweenAnimType.Red:
			PlayTweenRed();
			break;
		case EFlagChallengeExpItemTweenAnimType.Break:
			break;
		}
	}
}
