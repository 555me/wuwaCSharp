using System;
using System.Reflection;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public abstract class PhotoCameraComponentBase
{
	protected IPhotoCameraHost? Host;

	private bool InitedFlag;

	private bool ActiveFlag;

	private bool DestroyedFlag;

	public bool IsInited => InitedFlag;

	public bool IsActive => ActiveFlag;

	public bool IsDestroyed => DestroyedFlag;

	public static EPhotoCameraComponent GetId(Type type)
	{
		return type.GetCustomAttribute<RegisterPhotoCameraComponentAttribute>()?.Id ?? ((EPhotoCameraComponent)(-1));
	}

	public void Init(IPhotoCameraHost host)
	{
		if (!DestroyedFlag && !InitedFlag)
		{
			Host = host;
			InitedFlag = true;
			OnInit();
		}
	}

	public void Activate()
	{
		if (InitedFlag && !ActiveFlag && !DestroyedFlag)
		{
			ActiveFlag = true;
			OnActivate();
		}
	}

	public void Deactivate()
	{
		if (ActiveFlag)
		{
			ActiveFlag = false;
			OnDeactivate();
		}
	}

	public void Tick(float deltaTime)
	{
		if (ActiveFlag)
		{
			OnTick(deltaTime);
		}
	}

	public void ModeChangeStart(PhotoCameraType? prev, PhotoCameraType next)
	{
		if (ActiveFlag)
		{
			OnModeChangeStart(prev, next);
		}
	}

	public void ModeChangeFinish(PhotoCameraType? prev, PhotoCameraType next)
	{
		if (ActiveFlag)
		{
			OnModeChangeFinish(prev, next);
		}
	}

	public void CharacterChanged(TsBaseCharacter? character)
	{
		if (ActiveFlag)
		{
			OnCharacterChanged(character);
		}
	}

	public void Destroy()
	{
		if (!DestroyedFlag)
		{
			if (ActiveFlag)
			{
				Deactivate();
			}
			DestroyedFlag = true;
			OnDestroy();
			Host = null;
		}
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnActivate()
	{
	}

	protected virtual void OnDeactivate()
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void OnModeChangeStart(PhotoCameraType? prev, PhotoCameraType next)
	{
	}

	protected virtual void OnModeChangeFinish(PhotoCameraType? prev, PhotoCameraType next)
	{
	}

	protected virtual void OnCharacterChanged(TsBaseCharacter? character)
	{
	}

	protected virtual void OnDestroy()
	{
	}
}
