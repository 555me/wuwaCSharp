using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharBodyEffect : CharRenderBase
{
	protected Entity? Entity;

	private EntityHandle? Handle;

	protected bool CastShadow = true;

	protected bool Visible = true;

	protected float Opacity = 1f;

	protected bool PendingCastShadow = true;

	protected bool PendingVisible = true;

	protected float[] PendingOpacityList = new float[3];

	protected List<int> EffectHandles = new List<int>();

	protected bool NeedUpdate;

	public override string GetStatName()
	{
		return "CharBodyEffect";
	}

	public override int GetComponentId()
	{
		return 9;
	}

	public override void Awake(CharRenderingComponent renderComponent)
	{
		base.Awake(renderComponent);
	}

	private void OnEffectFinish(int handleId)
	{
		int num = EffectHandles.IndexOf(handleId);
		if (num >= 0)
		{
			EffectHandles.RemoveAt(num);
			EffectSystem.Instance.RemoveFinishCallback(handleId, OnEffectFinish);
		}
	}

	public void RegisterEffect(int handleId)
	{
		if (EffectHandles.IndexOf(handleId) >= 0)
		{
			EffectSystem.Instance.UpdateBodyEffect(handleId, Opacity, Visible, CastShadow);
			return;
		}
		EffectHandles.Add(handleId);
		if (Opacity != 1f || !Visible || !CastShadow)
		{
			EffectSystem.Instance.UpdateBodyEffect(handleId, Opacity, Visible, CastShadow);
		}
		EffectSystem.Instance.AddFinishCallback(handleId, OnEffectFinish);
	}

	public void UnregisterEffect(int handleId)
	{
		int num = EffectHandles.IndexOf(handleId);
		if (num >= 0)
		{
			EffectSystem.Instance.UpdateBodyEffect(handleId, 1f, visible: true, castShadow: true);
			EffectHandles.RemoveAt(num);
			EffectSystem.Instance.RemoveFinishCallback(handleId, OnEffectFinish);
		}
	}

	public override void Start()
	{
		Opacity = 1f;
		for (int i = 0; i < 3; i++)
		{
			PendingOpacityList[i] = 1f;
		}
		if (((UActorComponent)GetRenderingComponent()).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter && ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null) != null)
		{
			Entity = ((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity;
			Handle = CreatureModel.Instance.GetEntityById(((ObjectBase)Entity).Id);
			if (Handle != null)
			{
				EventSystem.Instance.AddWithTarget((object)Handle, EEventName.OnSetActorHidden, (Delegate)new Action<int, bool>(OnSetActorVisible));
			}
			CharRenderingComponent? renderingComponent = GetRenderingComponent();
			if (renderingComponent == null || renderingComponent.RenderType != ECharacterRenderingType.LocalPlayer)
			{
				CharRenderingComponent? renderingComponent2 = GetRenderingComponent();
				if (renderingComponent2 == null || renderingComponent2.RenderType != ECharacterRenderingType.RemotePlayer)
				{
					goto IL_0154;
				}
			}
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
			EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			EventSystem.Instance.AddWithTarget(Entity, EEventName.OnRoleGoDownFinish, OnGoDownFinish);
		}
		goto IL_0154;
		IL_0154:
		OnInitSuccess();
	}

	public override void Update()
	{
		if (!NeedUpdate)
		{
			return;
		}
		Visible = PendingVisible;
		Opacity = 1f;
		for (int i = 0; i < 3; i++)
		{
			Opacity = Math.Min(Opacity, PendingOpacityList[i]);
		}
		CastShadow = PendingCastShadow;
		foreach (int effectHandle in EffectHandles)
		{
			EffectSystem.Instance.UpdateBodyEffect(effectHandle, Opacity, Visible, CastShadow);
		}
		NeedUpdate = false;
	}

	public override void LateUpdate()
	{
	}

	public override void Destroy()
	{
		if (Handle != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)Handle, EEventName.OnSetActorHidden, (Delegate)new Action<int, bool>(OnSetActorVisible));
		}
		if (Entity == null)
		{
			return;
		}
		CharRenderingComponent? renderingComponent = GetRenderingComponent();
		if (renderingComponent == null || renderingComponent.RenderType != ECharacterRenderingType.LocalPlayer)
		{
			CharRenderingComponent? renderingComponent2 = GetRenderingComponent();
			if (renderingComponent2 == null || renderingComponent2.RenderType != ECharacterRenderingType.RemotePlayer)
			{
				return;
			}
		}
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.RemoveWithTarget(Entity, EEventName.OnRoleGoDownFinish, OnGoDownFinish);
	}

	public void SetOpacity(float opacity, ECharBodyEffectOpacityType type = ECharBodyEffectOpacityType.Default)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		if (NeedUpdate || !MathUtils.Instance.IsNearlyEqual((double)PendingOpacityList[(int)type], (double)opacity, (double?)null))
		{
			PendingOpacityList[(int)type] = opacity;
			NeedUpdate = true;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				Update();
			}), (Stat)null, (string)null);
		}
	}

	public float GetOpacityConsiderVisibility()
	{
		if (!Visible)
		{
			return 0f;
		}
		return Opacity;
	}

	private void SetVisible(bool visible)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		if (NeedUpdate || Visible != visible)
		{
			PendingVisible = visible;
			NeedUpdate = true;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				Update();
			}), (Stat)null, (string)null);
		}
	}

	public void SetCastShadow(bool castShadow)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		if (NeedUpdate || CastShadow != castShadow)
		{
			PendingCastShadow = castShadow;
			NeedUpdate = true;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				Update();
			}), (Stat)null, (string)null);
		}
	}

	protected void OnSetActorVisible(int id, bool visible)
	{
		if (Entity == null || id == ((ObjectBase)Entity).Id)
		{
			SetVisible(visible);
		}
	}

	private void OnChangeTeam()
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (teamItem.IsControl() && (object)teamItem.EntityHandle?.Entity == Entity)
			{
				return;
			}
		}
		SetVisible(visible: false);
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		_ = newEntityHandle.Entity;
		_ = Entity;
	}

	private void OnGoDownFinish()
	{
		SetVisible(visible: false);
	}
}
