using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class GameplayCueMaterial : GameplayCueMagnitude
{
	private int MaterialId = -1;

	private EMaterial MaterialType;

	private UObject? Resource;

	private bool InChangeRole;

	protected override void OnInit()
	{
		base.OnInit();
		Resource = null;
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
	}

	protected override void OnCreate()
	{
		ResourceSystem.Instance.LoadAsync<UObject>(GetPath(), (Action<UObject, string>)((UObject? res, string _) =>
		{
			if (IsActive)
			{
				BeginCallback?.Invoke();
				Resource = res;
				AddMaterial();
				AddFinishCallback();
				base.OnCreate();
			}
		}), 100, "js_undefined");
	}

	protected override void OnDestroy()
	{
		Resource = null;
		base.OnDestroy();
		RemoveMaterialController();
		OnMaterialEnd(MaterialId);
	}

	private void RemoveMaterialController()
	{
		if (MaterialId < 0)
		{
			return;
		}
		CharRenderingComponent charRenderingComponent = GetCharRenderingComponent();
		if (charRenderingComponent == null)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)68, "RemoveMaterialController CharRenderingComponent为空", new ReadOnlySpan<(string, object)>(("Id", (object)CueConfig.Id)));
			MaterialId = -1;
			return;
		}
		charRenderingComponent.SetEffectPause(MaterialId, paused: false);
		switch (MaterialType)
		{
		case EMaterial.Data:
			charRenderingComponent.RemoveMaterialControllerDataWithEnding(MaterialId);
			break;
		case EMaterial.DataGroup:
			charRenderingComponent.RemoveMaterialControllerDataGroupWithEnding(MaterialId);
			break;
		}
		MaterialId = -1;
	}

	protected override void OnSetMagnitude(float normalizedValue)
	{
		GetCharRenderingComponent().SetEffectProgress(normalizedValue, MaterialId);
	}

	public override void OnChangeRole(EntityHandle newEntityHandle)
	{
		InChangeRole = true;
		if (Resource != null && MaterialId != -1)
		{
			RemoveMaterialController();
		}
		InChangeRole = false;
		base.OnChangeRole(newEntityHandle);
		AddMaterial();
	}

	private void AddMaterial()
	{
		if (((UnrealObject)ActorInternal).IsValid() && Resource != null)
		{
			UObject resource = Resource;
			CharRenderingComponent charRenderingComponent = GetCharRenderingComponent();
			switch (GameplayCueController.GetMaterialType(resource))
			{
			case EMaterial.Data:
				MaterialType = EMaterial.Data;
				MaterialId = charRenderingComponent.AddMaterialControllerData(resource);
				break;
			case EMaterial.DataGroup:
				MaterialType = EMaterial.DataGroup;
				MaterialId = charRenderingComponent.AddMaterialControllerDataGroup(resource);
				break;
			case EMaterial.Other:
			{
				MaterialType = EMaterial.Other;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Buff特效Id", CueConfig.Id);
				buffer[1] = ("材质路径", CueConfig.Path);
				instance.Error((ELogModule)35, (ELogAuthor)29, "附加材质类型错误:", (ReadOnlySpan<(string, object)>)buffer);
				break;
			}
			}
			if (MaterialId >= 0 && UseMagnitude())
			{
				charRenderingComponent.SetEffectPause(MaterialId, paused: true);
			}
		}
	}

	private void AddFinishCallback()
	{
		if (EndCallback != null && !IsInstant)
		{
			switch (MaterialType)
			{
			case EMaterial.Data:
				EventSystem.Instance.AddWithTarget((object)GetCharRenderingComponent(), EEventName.OnRemoveMaterialController, (Delegate)new Action<int>(OnMaterialEnd));
				break;
			case EMaterial.DataGroup:
				EventSystem.Instance.AddWithTarget((object)GetCharRenderingComponent(), EEventName.OnRemoveMaterialControllerGroup, (Delegate)new Action<int>(OnMaterialEnd));
				break;
			}
		}
	}

	private void RemoveFinishCallback()
	{
		switch (MaterialType)
		{
		case EMaterial.Data:
		{
			CharRenderingComponent charRenderingComponent2 = GetCharRenderingComponent();
			if (EventSystem.Instance.HasWithTarget<int>(charRenderingComponent2, EEventName.OnRemoveMaterialController, OnMaterialEnd))
			{
				EventSystem.Instance.RemoveWithTarget<int>(charRenderingComponent2, EEventName.OnRemoveMaterialController, OnMaterialEnd);
			}
			break;
		}
		case EMaterial.DataGroup:
		{
			CharRenderingComponent charRenderingComponent = GetCharRenderingComponent();
			if (EventSystem.Instance.HasWithTarget<int>(charRenderingComponent, EEventName.OnRemoveMaterialControllerGroup, OnMaterialEnd))
			{
				EventSystem.Instance.RemoveWithTarget<int>(charRenderingComponent, EEventName.OnRemoveMaterialControllerGroup, OnMaterialEnd);
			}
			break;
		}
		}
	}

	private void OnMaterialEnd(int mId)
	{
		if (mId == MaterialId && EndCallback != null && !InChangeRole)
		{
			RemoveFinishCallback();
			Action? endCallback = EndCallback;
			EndCallback = null;
			endCallback();
		}
	}
}
