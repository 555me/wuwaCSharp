using System;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

namespace CSharpScript.Game.Module.PhantomArena;

[Controller(0)]
public class PhantomArenaGuideController : ActivityControllerBase
{
	private static PhantomArenaGuideController? _Instance;

	public static PhantomArenaGuideController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_SoundRemnantArenaMainNew";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new PhantomArenaGuideSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new PhantomArenaGuideActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static PhantomArenaGuideController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PhantomArenaGuideController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomArenaGuideController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
