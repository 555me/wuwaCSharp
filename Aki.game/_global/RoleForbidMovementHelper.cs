using System;
using System.Collections.Generic;

public class RoleForbidMovementHelper
{
	public BaseTagComponent? TagComp;

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	public List<LimitTagHandler> CurrentActiveHandlers = new List<LimitTagHandler>();

	public Dictionary<int, LimitTagHandler> Handlers = new Dictionary<int, LimitTagHandler>();

	public void RegisterMutuallyTags(List<int> mutuallyTags)
	{
		foreach (int mutuallyTag in mutuallyTags)
		{
			if (!Handlers.TryGetValue(mutuallyTag, out LimitTagHandler value))
			{
				continue;
			}
			foreach (int mutuallyTag2 in mutuallyTags)
			{
				if (mutuallyTag2 != value.TagId)
				{
					value.MutuallyTags.Add(mutuallyTag2);
				}
			}
		}
	}

	public void Awake()
	{
		foreach (KeyValuePair<int, LimitTagHandler> handler in Handlers)
		{
			bool gameplayTagExist = TagComp.HasTag(handler.Key);
			TagCallback(handler.Key, gameplayTagExist);
		}
	}

	public void ActiveHandler(LimitTagHandler activeHandler, bool active)
	{
		activeHandler.Active = active;
		activeHandler.CallBack(active);
		if (active)
		{
			CurrentActiveHandlers.Add(activeHandler);
			return;
		}
		int num = CurrentActiveHandlers.IndexOf(activeHandler);
		if (num >= 0)
		{
			CurrentActiveHandlers.RemoveAt(num);
		}
	}

	private void TagCallback(int addOrRemoveTagId, bool gameplayTagExist)
	{
		LimitTagHandler valueOrDefault = Handlers.GetValueOrDefault(addOrRemoveTagId);
		if (valueOrDefault == null)
		{
			return;
		}
		valueOrDefault.TagExist = gameplayTagExist;
		if ((valueOrDefault != null && valueOrDefault.TagExist && valueOrDefault.Active) || (valueOrDefault != null && !valueOrDefault.TagExist && !valueOrDefault.Active))
		{
			return;
		}
		if (gameplayTagExist)
		{
			LimitTagHandler limitTagHandler = null;
			LimitTagHandler limitTagHandler2 = null;
			foreach (int mutuallyTag in valueOrDefault.MutuallyTags)
			{
				LimitTagHandler valueOrDefault2 = Handlers.GetValueOrDefault(mutuallyTag);
				if (valueOrDefault2 != null)
				{
					if (valueOrDefault2.Priority > valueOrDefault.Priority && valueOrDefault2.Active)
					{
						limitTagHandler = valueOrDefault2;
						break;
					}
					if (valueOrDefault2.Priority <= valueOrDefault.Priority && valueOrDefault2.Active)
					{
						limitTagHandler2 = valueOrDefault2;
						break;
					}
				}
			}
			if (limitTagHandler == null)
			{
				if (limitTagHandler2 != null)
				{
					ActiveHandler(limitTagHandler2, active: false);
					ActiveHandler(valueOrDefault, active: true);
				}
				else
				{
					ActiveHandler(valueOrDefault, active: true);
				}
			}
			return;
		}
		ActiveHandler(valueOrDefault, active: false);
		LimitTagHandler limitTagHandler3 = null;
		foreach (int mutuallyTag2 in valueOrDefault.MutuallyTags)
		{
			LimitTagHandler valueOrDefault3 = Handlers.GetValueOrDefault(mutuallyTag2);
			if (valueOrDefault3 != null && valueOrDefault3.Priority <= valueOrDefault.Priority && valueOrDefault3.TagExist)
			{
				limitTagHandler3 = valueOrDefault3;
				break;
			}
		}
		if (limitTagHandler3 != null)
		{
			ActiveHandler(limitTagHandler3, active: true);
		}
	}

	public void CreateTagHandler(int tagId, int priority, Action<bool> callBack)
	{
		bool tagExist = TagComp.HasTag(tagId);
		Handlers[tagId] = new LimitTagHandler(tagId, priority, tagExist, callBack);
		TagListeners.Add(TagComp.ListenForTagAddOrRemove(tagId, TagCallback));
	}

	public void Clear()
	{
		CurrentActiveHandlers.Clear();
		Handlers.Clear();
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
		TagListeners.Clear();
	}
}
