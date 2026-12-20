using System;
using CSharpScript.Game.Common.Event;

public class AiTaunt
{
	private const long TAUNT_VALUE = 1000000000L;

	private AiHateList? HateList;

	private int? CurrentInstigatorEntityId;

	private int? ActiveHandleId;

	private readonly AiController AiController;

	public AiTaunt(AiController AiController)
	{
		this.AiController = AiController;
	}

	private void OnAiTauntAddOrRemoveHandler(bool addOrRemove, int instigatorEntityId, int handleId)
	{
		if (addOrRemove)
		{
			if (CurrentInstigatorEntityId != -1)
			{
				HateList.RemoveHateListForTaunt(CurrentInstigatorEntityId.Value, 1E+09f);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("被嘲讽者", ((ObjectBase)((EntityComponent)AiController.CharAiDesignComp).Entity).Id);
			buffer[1] = ("嘲讽者", instigatorEntityId);
			instance.Info((ELogModule)97, (ELogAuthor)58, "[AiTaunt]设置新的嘲讽对象：", (ReadOnlySpan<(string, object)>)buffer);
			HateList.AddNewHateListForTaunt(instigatorEntityId, 1E+09f);
			CurrentInstigatorEntityId = instigatorEntityId;
			ActiveHandleId = handleId;
		}
		else if (handleId == ActiveHandleId)
		{
			ClearCurrentTaunt();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("被嘲讽者", ((ObjectBase)((EntityComponent)AiController.CharAiDesignComp).Entity).Id);
			buffer2[1] = ("嘲讽者", instigatorEntityId);
			instance2.Info((ELogModule)97, (ELogAuthor)58, "[AiTaunt]嘲讽时效结束：", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private void OnAiHateTargetChangedHandler(int? newId, int? preId)
	{
		if (CurrentInstigatorEntityId != -1 && newId != CurrentInstigatorEntityId)
		{
			ClearCurrentTauntAndGe();
			Log.Instance.Info((ELogModule)97, (ELogAuthor)58, "[AiTaunt]更高机制使之仇恨目标更改，嘲讽结束：", new ReadOnlySpan<(string, object)>(("被嘲讽者", (object)((ObjectBase)((EntityComponent)AiController.CharAiDesignComp).Entity).Id)));
		}
	}

	public void Init(AiHateList hateList)
	{
		HateList = hateList;
		CurrentInstigatorEntityId = -1;
		ActiveHandleId = null;
		BindEvent();
	}

	public void Tick()
	{
		if (!CurrentInstigatorEntityId.HasValue || CurrentInstigatorEntityId == -1)
		{
			return;
		}
		bool flag = true;
		Entity val = EntitySystem.Instance.Get<Entity>(CurrentInstigatorEntityId.Value);
		if (val != null && val.Active)
		{
			CharacterUnifiedStateComponent component = val.GetComponent<CharacterUnifiedStateComponent>();
			if (component != null && ((EntityComponent)component).Valid && component.IsInGame != true)
			{
				flag = false;
			}
			BaseTagComponent component2 = val.GetComponent<BaseTagComponent>();
			if (component2 == null || !((EntityComponent)component2).Valid)
			{
				flag = false;
			}
			if (component2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		if (!flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("被嘲讽者", ((ObjectBase)((EntityComponent)AiController.CharAiDesignComp).Entity).Id);
			buffer[1] = ("嘲讽者", CurrentInstigatorEntityId);
			instance.Info((ELogModule)97, (ELogAuthor)58, "[AiTaunt]嘲讽施加者目前失效或者死亡，导致嘲讽结束：", (ReadOnlySpan<(string, object)>)buffer);
			ClearCurrentTauntAndGe();
		}
	}

	public void Clear()
	{
		ClearCurrentTauntAndGe();
		HateList = null;
		CurrentInstigatorEntityId = null;
		ActiveHandleId = null;
		UnBindEvent();
	}

	private void ClearCurrentTaunt()
	{
		if (CurrentInstigatorEntityId.HasValue && HateList != null)
		{
			HateList.RemoveHateListForTaunt(CurrentInstigatorEntityId.Value, 1E+09f);
		}
		CurrentInstigatorEntityId = -1;
		ActiveHandleId = null;
	}

	public void Reset(AiHateList hateList)
	{
		Clear();
		Init(hateList);
	}

	public void ClearCurrentTauntAndGe()
	{
		if (ActiveHandleId.HasValue)
		{
			((EntityComponent)AiController.CharAiDesignComp).Entity.GetComponent<CharacterBuffComponent>()?.RemoveBuffByHandle(ActiveHandleId.Value);
		}
		ClearCurrentTaunt();
	}

	public void BindEvent()
	{
		if (((EntityComponent)AiController.CharAiDesignComp).Valid)
		{
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)AiController.CharAiDesignComp).Entity, EEventName.AiTauntAddOrRemove, (Delegate)new Action<bool, int, int>(OnAiTauntAddOrRemoveHandler));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)AiController.CharAiDesignComp).Entity, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChangedHandler));
		}
	}

	public void UnBindEvent()
	{
		CharacterAiComponent? charAiDesignComp = AiController.CharAiDesignComp;
		Entity val = ((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity : null);
		if (val != null)
		{
			if (EventSystem.Instance.HasWithTarget((object)val, EEventName.AiTauntAddOrRemove, (Delegate)new Action<bool, int, int>(OnAiTauntAddOrRemoveHandler)))
			{
				EventSystem.Instance.RemoveWithTarget((object)val, EEventName.AiTauntAddOrRemove, (Delegate)new Action<bool, int, int>(OnAiTauntAddOrRemoveHandler));
			}
			if (EventSystem.Instance.HasWithTarget((object)val, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChangedHandler)))
			{
				EventSystem.Instance.RemoveWithTarget((object)val, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChangedHandler));
			}
		}
	}
}
