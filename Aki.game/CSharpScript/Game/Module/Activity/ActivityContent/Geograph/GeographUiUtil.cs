using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public static class GeographUiUtil
{
	public static FVector2D WorldToMapUi(double worldX, double worldY)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Vector val = MapUtil.WorldPosition2UiPosition(Vector.Create(worldX, worldY, 0.0));
		return new FVector2D((float)val.X, (float)val.Y);
	}

	public static (int X, int Y) MapUiToWorld(double uiX, double uiY)
	{
		Vector val = MapUtil.UiPosition2WorldPosition(Vector.Create(uiX, uiY, 0.0));
		return (X: (int)Math.Round(val.X), Y: (int)Math.Round(val.Y));
	}

	public static float WorldLengthToMapUi(double worldLength)
	{
		return (float)(worldLength * 0.009999999776482582);
	}

	public static T? FindComponentInChildren<T>(UUIItem? root, string? nameKeyword = null) where T : UActorComponent
	{
		if (root == null)
		{
			return default;
		}
		int num = root.GetAttachUIChildren().Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem attachUIChild = root.GetAttachUIChild(i);
			if (attachUIChild == null)
			{
				continue;
			}
			if (nameKeyword == null || IsNameMatch(attachUIChild, nameKeyword))
			{
				T component = GetComponent<T>(((UActorComponent)attachUIChild).GetOwner());
				if (component != null)
				{
					return component;
				}
			}
			T val = FindComponentInChildren<T>(attachUIChild, nameKeyword);
			if (val != null)
			{
				return val;
			}
		}
		return default;
	}

	public static List<UUIText> FindAllTexts(UUIItem? root)
	{
		List<UUIText> result = new List<UUIText>();
		CollectTexts(root, result);
		return result;
	}

	private static void CollectTexts(UUIItem? root, List<UUIText> result)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (root == null)
		{
			return;
		}
		int num = root.GetAttachUIChildren().Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem attachUIChild = root.GetAttachUIChild(i);
			if (attachUIChild != null)
			{
				AActor owner = ((UActorComponent)attachUIChild).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
				UUIText val = (UUIText)(object)((obj is UUIText) ? obj : null);
				if (val != null)
				{
					result.Add(val);
				}
				CollectTexts(attachUIChild, result);
			}
		}
	}

	private static bool IsNameMatch(UUIItem item, string nameKeyword)
	{
		string text = item.GetDisplayName();
		if (string.IsNullOrEmpty(text))
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			text = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
		}
		return text?.Contains(nameKeyword, StringComparison.OrdinalIgnoreCase) ?? false;
	}

	private static T? GetComponent<T>(AActor? actor) where T : UActorComponent
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null)
		{
			return default;
		}
		if (typeof(T) == typeof(UUITexture))
		{
			UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
			return (T)(object)((componentByClass is T) ? componentByClass : null);
		}
		if (typeof(T) == typeof(UUISprite))
		{
			UActorComponent componentByClass2 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISprite.StaticClass()));
			return (T)(object)((componentByClass2 is T) ? componentByClass2 : null);
		}
		if (typeof(T) == typeof(UUIText))
		{
			UActorComponent componentByClass3 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
			return (T)(object)((componentByClass3 is T) ? componentByClass3 : null);
		}
		if (typeof(T) == typeof(UUIExtendToggle))
		{
			UActorComponent componentByClass4 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
			return (T)(object)((componentByClass4 is T) ? componentByClass4 : null);
		}
		UActorComponent componentByClass5 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		return (T)(object)((componentByClass5 is T) ? componentByClass5 : null);
	}

	public static void PlaceRectOnTexture(UUIItem? indicator, UUITexture? texture, (GeographVector2DInt Min, GeographVector2DInt Max)? rect)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (indicator == null)
		{
			return;
		}
		if (texture == null || !rect.HasValue)
		{
			indicator.SetUIActive(false);
			return;
		}
		float width = ((UUIItem)texture).GetWidth();
		float height = ((UUIItem)texture).GetHeight();
		GeographVector2DInt item = rect.Value.Min;
		GeographVector2DInt item2 = rect.Value.Max;
		float num = (float)(item.X + item2.X) * 0.5f / 10000f;
		float num2 = (float)(item.Y + item2.Y) * 0.5f / 10000f;
		float num3 = (num - 0.5f) * width;
		float num4 = (0.5f - num2) * height;
		UUIItem parentAsUIItem = indicator.GetParentAsUIItem();
		if (parentAsUIItem == null || parentAsUIItem.GetDisplayName() != ((UUIItem)texture).GetDisplayName())
		{
			FVector2D anchorOffset = ((UUIItem)texture).GetAnchorOffset();
			num3 += anchorOffset.X;
			num4 += anchorOffset.Y;
		}
		indicator.SetAnchorOffset(new FVector2D(num3, num4));
		indicator.SetWidth((float)(item2.X - item.X) / 10000f * width);
		indicator.SetHeight((float)(item2.Y - item.Y) / 10000f * height);
		indicator.SetUIActive(true);
	}

	public static void ShowTextureSubRect(UUITexture? texture, (GeographVector2DInt Min, GeographVector2DInt Max)? rect)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (texture != null)
		{
			if (!rect.HasValue)
			{
				texture.SetUVRect(new FVector4(0f, 0f, 1f, 1f));
				return;
			}
			GeographVector2DInt item = rect.Value.Min;
			GeographVector2DInt item2 = rect.Value.Max;
			texture.SetUVRect(new FVector4((float)item.X / 10000f, (float)item.Y / 10000f, (float)(item2.X - item.X) / 10000f, (float)(item2.Y - item.Y) / 10000f));
		}
	}

	public static void SetTextureAutoFit(UUITexture? uiTexture, UTexture2D? texture)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (uiTexture == null || texture == null)
		{
			return;
		}
		((UUITextureBase)uiTexture).SetTexture((UTexture)(object)texture);
		float num = texture.Blueprint_GetSizeX();
		float num2 = texture.Blueprint_GetSizeY();
		float width = ((UUIItem)uiTexture).GetWidth();
		float height = ((UUIItem)uiTexture).GetHeight();
		if (!(num <= 0f) && !(num2 <= 0f) && !(width <= 0f) && !(height <= 0f))
		{
			FVector4 val = new FVector4(0f, 0f, 1f, 1f);
			if (num / num2 > width / height)
			{
				float num3 = width / (height / num2);
				val = new FVector4((num - num3) / 2f / num, 0f, num3 / num, 1f);
			}
			else
			{
				float num4 = height / (width / num);
				val = new FVector4(0f, (num2 - num4) / 2f / num2, 1f, num4 / num2);
			}
			uiTexture.SetUVRect(val);
		}
	}
}
