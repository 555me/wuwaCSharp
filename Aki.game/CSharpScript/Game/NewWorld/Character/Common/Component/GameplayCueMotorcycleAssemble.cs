using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class GameplayCueMotorcycleAssemble : GameplayCueBase
{
	private UObject? Resource;

	protected override void OnInit()
	{
		base.OnInit();
		Resource = null;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		ResourceSystem.Instance.LoadAsync<UObject>(GetPath(), (Action<UObject, string>)((UObject? res, string _) =>
		{
			if (IsActive)
			{
				Resource = res;
				AddMotorcycleAssemble();
			}
		}), 100, "js_undefined");
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Resource = null;
		RemoveMotorcycleAssemble();
	}

	private void AddMotorcycleAssemble()
	{
		if (ActorInternal != null && ((UnrealObject)ActorInternal).IsValid() && Resource != null)
		{
			if (Resource is PD_MotorExtraComponentData_C data)
			{
				GetCharRenderingComponent()?.AddMotorExtraComp((UObject?)(object)data);
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Buff特效Id", CueConfig.Id);
			buffer[1] = ("DA路径", CueConfig.Path);
			instance.Error((ELogModule)35, (ELogAuthor)103, "摩托车拼装传入DA类型错误:", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void RemoveMotorcycleAssemble()
	{
		CharRenderingComponent charRenderingComponent = GetCharRenderingComponent();
		if (charRenderingComponent == null)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)103, "RemoveMaterialController CharRenderingComponent为空", new ReadOnlySpan<(string, object)>(("Id", (object)CueConfig.Id)));
		}
		else
		{
			charRenderingComponent.RemoveMotorExtraComp();
		}
	}
}
