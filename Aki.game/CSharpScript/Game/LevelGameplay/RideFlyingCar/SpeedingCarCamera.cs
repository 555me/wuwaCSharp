using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.RideFlyingCar;

public class SpeedingCarCamera
{
	private int FirstPersonTag;

	private int ThirdPersonTag;

	private bool IsFirstPerson;

	private bool IsInitialized;

	private int BindingRevision;

	private EntityHandle? TaggedRole;

	private BaseTagComponent? TagComponent;

	private int FirstPersonTagDelta;

	private int ThirdPersonTagDelta;

	public bool CanSwitch { get; private set; }

	public void Initialize(IEnableRideFlyingCarUiGameplay config)
	{
		Clear();
		FirstPersonTag = config.FirstPersonCameraTag.GetValueOrDefault();
		ThirdPersonTag = config.ThirdPersonCameraTag.GetValueOrDefault();
		CanSwitch = FirstPersonTag != 0 && ThirdPersonTag != 0 && FirstPersonTag != ThirdPersonTag;
		if (!CanSwitch)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("第一人称Tag", config.FirstPersonCameraTag);
			buffer[1] = ("第三人称Tag", config.ThirdPersonCameraTag);
			instance.Warn((ELogModule)109, (ELogAuthor)27, "飞车视角Tag配置缺失或重复，禁用视角切换", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			IsInitialized = true;
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			ApplyToRole(SceneTeamModel.Instance.GetCurrentEntity);
		}
	}

	public void SwitchPerspective()
	{
		if (CanSwitch)
		{
			IsFirstPerson = !IsFirstPerson;
			if (IsFirstPerson)
			{
				CameraController.Instance.MainModel.FightCamera?.LogicComponent?.ExitCameraGuideAtOnce();
			}
			ApplyToRole(SceneTeamModel.Instance.GetCurrentEntity);
		}
	}

	public void Clear()
	{
		BindingRevision++;
		if (IsInitialized)
		{
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		}
		IsInitialized = false;
		CanSwitch = false;
		RestoreTags();
		FirstPersonTag = 0;
		ThirdPersonTag = 0;
		IsFirstPerson = false;
	}

	private void OnChangeRole(EntityHandle newRole, EntityHandle? oldRole)
	{
		ApplyToRole(newRole);
	}

	private void ApplyToRole(EntityHandle? role)
	{
		if (!IsInitialized)
		{
			return;
		}
		int num = ++BindingRevision;
		object obj;
		if (role == null || !role.Valid)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = role.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (TaggedRole != role || TagComponent != baseTagComponent)
		{
			RestoreTags();
			if (!IsInitialized || num != BindingRevision)
			{
				return;
			}
			TaggedRole = role;
			TagComponent = baseTagComponent;
		}
		if (IsInitialized && baseTagComponent != null && ((EntityComponent)baseTagComponent).Valid && role != null && role.Valid)
		{
			bool isFirstPerson = IsFirstPerson;
			SetTagActive(isFirstPerson ? ThirdPersonTag : FirstPersonTag, active: false);
			if (IsInitialized && num == BindingRevision && TagComponent == baseTagComponent && TaggedRole == role && IsFirstPerson == isFirstPerson && ((EntityComponent)baseTagComponent).Valid && role.Valid)
			{
				SetTagActive(isFirstPerson ? FirstPersonTag : ThirdPersonTag, active: true);
			}
		}
	}

	private void SetTagActive(int tagId, bool active)
	{
		TagContainer tagContainer = TagComponent.TagContainer;
		int rawTagCount = tagContainer.GetRawTagCount(ETagChannel.Common, tagId);
		int num = (active ? ((rawTagCount <= 0) ? 1 : 0) : (-rawTagCount));
		if (num != 0)
		{
			if (tagId == FirstPersonTag)
			{
				FirstPersonTagDelta += num;
			}
			else
			{
				ThirdPersonTagDelta += num;
			}
			tagContainer.UpdateExactTag(ETagChannel.Common, tagId, num);
		}
	}

	private void RestoreTags()
	{
		EntityHandle taggedRole = TaggedRole;
		BaseTagComponent tagComponent = TagComponent;
		int firstPersonTag = FirstPersonTag;
		int thirdPersonTag = ThirdPersonTag;
		int firstPersonTagDelta = FirstPersonTagDelta;
		int thirdPersonTagDelta = ThirdPersonTagDelta;
		TaggedRole = null;
		TagComponent = null;
		FirstPersonTagDelta = 0;
		ThirdPersonTagDelta = 0;
		if (taggedRole != null && taggedRole.Valid && tagComponent != null && ((EntityComponent)tagComponent).Valid && (object)((EntityComponent)tagComponent).Entity == taggedRole.Entity)
		{
			if (firstPersonTagDelta > 0)
			{
				tagComponent.TagContainer.UpdateExactTag(ETagChannel.Common, firstPersonTag, -firstPersonTagDelta);
			}
			if (thirdPersonTagDelta > 0 && taggedRole.Valid && ((EntityComponent)tagComponent).Valid)
			{
				tagComponent.TagContainer.UpdateExactTag(ETagChannel.Common, thirdPersonTag, -thirdPersonTagDelta);
			}
			if (firstPersonTagDelta < 0 && taggedRole.Valid && ((EntityComponent)tagComponent).Valid)
			{
				tagComponent.TagContainer.UpdateExactTag(ETagChannel.Common, firstPersonTag, -firstPersonTagDelta);
			}
			if (thirdPersonTagDelta < 0 && taggedRole.Valid && ((EntityComponent)tagComponent).Valid)
			{
				tagComponent.TagContainer.UpdateExactTag(ETagChannel.Common, thirdPersonTag, -thirdPersonTagDelta);
			}
		}
	}
}
