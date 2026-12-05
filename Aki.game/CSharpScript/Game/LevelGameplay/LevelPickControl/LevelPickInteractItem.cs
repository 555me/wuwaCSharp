using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelPickControl;

public class LevelPickInteractItem : IStaticVariableResetter
{
	private static FVector2D ScreenMinRef;

	private static FVector2D ScreenMaxRef;

	private readonly Vector2D ScreenBoundingBoxMin = Vector2D.Create();

	private readonly Vector2D ScreenBoundingBoxMax = Vector2D.Create();

	private AActor? Owner;

	private Action<AActor>? OnClickCallback;

	private Action<AActor>? OnPickCallback;

	public bool IsValid => !ScreenBoundingBoxMin.Equals(ScreenBoundingBoxMax, 9.999999747378752E-05);

	static LevelPickInteractItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Init(AActor actor, Action<AActor> onClick, Action<AActor>? onPick = null)
	{
		RefreshBox(actor);
		OnClickCallback = onClick;
		OnPickCallback = onPick;
	}

	public void RefreshBox(AActor actor)
	{
		if (UKuroLevelPlayLibrary.GetActorScreenBoundingBox((APlayerController)(object)Global.CharacterController, actor, ref ScreenMinRef, ref ScreenMaxRef))
		{
			ScreenBoundingBoxMin.X = ScreenMinRef.X;
			ScreenBoundingBoxMin.Y = ScreenMinRef.Y;
			ScreenBoundingBoxMax.X = ScreenMaxRef.X;
			ScreenBoundingBoxMax.Y = ScreenMaxRef.Y;
			Owner = actor;
		}
		else
		{
			ScreenBoundingBoxMin.X = 0.0;
			ScreenBoundingBoxMin.Y = 0.0;
			ScreenBoundingBoxMax.X = 0.0;
			ScreenBoundingBoxMax.Y = 0.0;
		}
	}

	public bool CheckInside(Vector2D mousePosition)
	{
		if (mousePosition.X > ScreenBoundingBoxMin.X && mousePosition.Y > ScreenBoundingBoxMin.Y && mousePosition.X < ScreenBoundingBoxMax.X && mousePosition.Y < ScreenBoundingBoxMax.Y)
		{
			return true;
		}
		return false;
	}

	public void OnPick()
	{
		if (Owner == null)
		{
			Log.Instance.Info((ELogModule)130, (ELogAuthor)37, "[LevelPick]Owner is undefined when pick", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)130, (ELogAuthor)37, "Pick Item", new ReadOnlySpan<(string, object)>(("actorName", (object)Owner)));
		if (OnPickCallback != null)
		{
			OnPickCallback(Owner);
		}
	}

	public void OnClick()
	{
		if (Owner == null)
		{
			Log.Instance.Info((ELogModule)130, (ELogAuthor)37, "[LevelPick]Owner is undefined when click", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)130, (ELogAuthor)37, "Click Item", new ReadOnlySpan<(string, object)>(("actorName", (object)Owner)));
		if (OnClickCallback != null)
		{
			OnClickCallback(Owner);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ScreenMinRef = default;
		ScreenMaxRef = default;
	}
}
