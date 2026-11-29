using CSharpScript.Game.Common.Event;

public class UiModelTagComponent : UiModelComponentBase
{
	private readonly UiTagComponent TagComponent = new UiTagComponent();

	private UiModelAnsControllerComponent? AnsControllerComponent;

	protected override void OnInit()
	{
		AnsControllerComponent = Owner.CheckGetComponent<UiModelAnsControllerComponent>();
	}

	protected override void OnStart()
	{
		AnsControllerComponent?.RegisterAnsTrigger(typeof(UiTagAnsContext), OnAnsBegin, OnAnsEnd);
		TagComponent.AddListener(GameplayTagDefine.EGameplayTagId["UI.角色.显示属性切换预览特效"], OnShowElementChangePreviewEffect);
		TagComponent.AddListener(GameplayTagDefine.EGameplayTagId["UI.角色.葫芦灯光动画"], OnHuluLightSequenceEvent);
		TagComponent.AddListener(GameplayTagDefine.EGameplayTagId["UI.机甲.显示部件入口"], OnShowMechaPartEntrance);
	}

	protected override void OnEnd()
	{
		TagComponent.RemoveListener(GameplayTagDefine.EGameplayTagId["UI.角色.显示属性切换预览特效"], OnShowElementChangePreviewEffect);
		TagComponent.RemoveListener(GameplayTagDefine.EGameplayTagId["UI.角色.葫芦灯光动画"], OnHuluLightSequenceEvent);
		TagComponent.RemoveListener(GameplayTagDefine.EGameplayTagId["UI.机甲.显示部件入口"], OnShowMechaPartEntrance);
	}

	protected override void OnClear()
	{
		TagComponent.RemoveAllTag();
	}

	public void AddTagById(int tagId, params object[] args)
	{
		TagComponent.AddTagById(tagId, args);
	}

	public void ReduceTagById(int tagId, params object[] args)
	{
		TagComponent.ReduceTagById(tagId, args);
	}

	public bool ContainsTagById(int tagId)
	{
		return TagComponent.ContainsTagById(tagId);
	}

	public void AddTagListener(int tagId, TTagSwitchedCallback callback)
	{
		TagComponent.AddListener(tagId, callback);
	}

	public void RemoveTagListener(int tagId, TTagSwitchedCallback callback)
	{
		TagComponent.RemoveListener(tagId, callback);
	}

	public void OnAnsBegin(UiAnsContextBase ansContext)
	{
		UiTagAnsContext uiTagAnsContext = ansContext as UiTagAnsContext;
		AddTagById(uiTagAnsContext.TagId);
	}

	public void OnAnsEnd(UiAnsContextBase ansContext)
	{
		UiTagAnsContext uiTagAnsContext = ansContext as UiTagAnsContext;
		ReduceTagById(uiTagAnsContext.TagId);
	}

	private void OnShowElementChangePreviewEffect(int tagId, bool tagExist, params object[] _)
	{
		EventSystem.Instance.Emit(EEventName.ShowRoleElementChangePreviewEffect, tagExist);
	}

	private void OnHuluLightSequenceEvent(int tagId, bool tagExist, params object[] _)
	{
		UiRoleHuluLightSequenceComponent uiRoleHuluLightSequenceComponent = Owner.CheckGetComponent<UiRoleHuluLightSequenceComponent>();
		if (tagExist)
		{
			uiRoleHuluLightSequenceComponent?.PlayLightSequence();
		}
		else
		{
			uiRoleHuluLightSequenceComponent?.StopLightSequence();
		}
	}

	private void OnShowMechaPartEntrance(int tagId, bool tagExist, params object[] _)
	{
		if (tagExist)
		{
			EventSystem.Instance.Emit(EEventName.MechaShowPartEntrance);
		}
	}
}
