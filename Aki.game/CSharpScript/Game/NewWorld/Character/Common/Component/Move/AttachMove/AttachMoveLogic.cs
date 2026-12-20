using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.AttachMove;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;

public class AttachMoveLogic : IMoveLogic
{
	protected bool InState;

	protected Action? ExitCallback;

	protected AttachMoveParams? Params;

	protected BaseTagComponent? TagComp;

	protected FollowerAttachHelper? AttachHelper;

	public Action? OnStopped { get; set; }

	public bool IsRunning => IsMoving();

	public virtual bool IsMoving()
	{
		return InState;
	}

	public virtual void UpdateMove(float deltaSeconds)
	{
	}

	public virtual void StopMoveWithCallback(ELevelEventState result)
	{
		StopMove();
	}

	public virtual void StopMove()
	{
		if (InState)
		{
			if (AttachHelper != null)
			{
				AttachHelper.DetachFromLeader();
			}
			RemoveTags(TagComp, Params?.GameplayTagList);
			InState = false;
			Params = null;
			TagComp = null;
			AttachHelper = null;
			Action? exitCallback = ExitCallback;
			ExitCallback = null;
			Action? onStopped = OnStopped;
			OnStopped = null;
			onStopped?.Invoke();
			exitCallback?.Invoke();
		}
	}

	public virtual void Dispose()
	{
		StopMove();
	}

	public void StartHelpedAttachMoveWithData(Entity entity, CharacterActorComponent leader, BP_AttachMoveConfig_C data, Action? endCallback = null)
	{
		if (InState)
		{
			StopMove();
		}
		PrepareAttachMove(entity, data, endCallback);
		AddTags(TagComp, Params.GameplayTagList);
		ExecuteAttach(entity, leader);
	}

	protected void PrepareAttachMove(Entity entity, BP_AttachMoveConfig_C data, Action? endCallback = null)
	{
		Params = new AttachMoveParams(data);
		TagComp = entity.GetComponent<BaseTagComponent>();
		ExitCallback = endCallback;
		InState = true;
		Log instance = Log.Instance;
		(string, object) reference = ("PbDataId", entity.GetComponent<CharacterActorComponent>()?.CreatureData.GetPbDataId());
		instance.Info((ELogModule)85, (ELogAuthor)43, "[AttachMove] PrepareAttachMove", new ReadOnlySpan<(string, object)>(in reference));
	}

	protected bool ExecuteAttach(Entity entity, CharacterActorComponent leader)
	{
		if (Params == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)43, "[AttachMove] ExecuteAttach 未 Prepare", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		AttachHelper = new FollowerAttachHelper();
		AttachHelper.Init(entity);
		if (!AttachHelper.AttachToLeader(leader, Params.AttachSocket, Params.AttachTransform))
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)43, "[AttachMove] ExecuteAttach Attach 失败", default(ReadOnlySpan<(string, object)>));
			RemoveTags(TagComp, Params.GameplayTagList);
			AttachHelper = null;
			Params = null;
			TagComp = null;
			InState = false;
			return false;
		}
		Log instance = Log.Instance;
		(string, object) reference = ("PbDataId", entity.GetComponent<CharacterActorComponent>()?.CreatureData.GetPbDataId());
		instance.Info((ELogModule)85, (ELogAuthor)43, "[AttachMove] ExecuteAttach", new ReadOnlySpan<(string, object)>(in reference));
		return true;
	}

	public virtual void StartAssistedWalk()
	{
	}

	public virtual void EnterAssistedWalkIdle()
	{
	}

	public virtual void EnterAssistedWalking()
	{
	}

	public virtual void LeftAssistedWalking()
	{
	}

	protected void AddTags(BaseTagComponent? tagComp, List<int>? tagList)
	{
		if (tagComp == null || Params == null || tagList == null || tagList.Count == 0)
		{
			return;
		}
		foreach (int tag in tagList)
		{
			SetOnlyTag(tagComp, tag, add: true, "AddTags");
		}
	}

	protected void RemoveTags(BaseTagComponent? tagComp, List<int>? tagList)
	{
		if (tagComp == null || Params == null || tagList == null || tagList.Count == 0)
		{
			return;
		}
		foreach (int tag in tagList)
		{
			SetOnlyTag(tagComp, tag, add: false, "RemoveTags");
		}
	}

	protected void SetOnlyTag(BaseTagComponent? tagComp, int tagId, bool add, string context)
	{
		if (tagComp == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)43, "[AttachMove] SetOnlyTag tagComp 无效", new ReadOnlySpan<(string, object)>(("Context", (object)context)));
		}
		else if (add && !tagComp.HasTag(tagId))
		{
			tagComp.AddTag(tagId);
		}
		else if (!add && tagComp.HasTag(tagId))
		{
			tagComp.RemoveTag(tagId);
		}
	}
}
