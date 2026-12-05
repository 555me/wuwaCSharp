using System;
using CSharpScript.Game.Common.Event;

public class SpecialSkillXigelika(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const int QUEUE_MAX_LENGTH = 2;

	private const string BEAN_A = "A";

	private const string BEAN_B = "B";

	private const long FUDU_BUFF = 1412301005L;

	private const long SUDU_BUFF = 1412401001L;

	private const int AA = 1;

	private const int BB = 2;

	private const int AB = 3;

	private readonly int resetTag = GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.两符文已使用"];

	private readonly int[] locTagA = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记4"]
	};

	private readonly int[] locTagB = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记4"]
	};

	private readonly int[] locUsedTagA = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记4"]
	};

	private readonly int[] locUsedTagB = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记4"]
	};

	private readonly Queue<string> BeanQueue = new Queue<string>(4);

	private bool BeanUsing;

	private bool BeanFull;

	private Entity? Entity;

	private RoleTagComponent? TagComponent;

	private RoleBuffComponent? BuffComponent;

	private ITagTask? ResetTagListener;

	public override void OnStart()
	{
		Entity = ((EntityComponent)SpecialSkillComponent).Entity;
		TagComponent = Entity.GetComponent<RoleTagComponent>();
		BuffComponent = Entity.GetComponent<RoleBuffComponent>();
		EventSystem.Instance.AddWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		ResetTagListener = TagComponent?.ListenForTagAddOrRemove(resetTag, OnTagChange);
	}

	public override void OnEnd()
	{
		if (Entity != null)
		{
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		}
		ResetTagListener?.EndTask();
		ResetTagListener = null;
	}

	public override void OnDisable()
	{
	}

	private void OnRoleDead()
	{
		ResetBean();
	}

	private void OnTagChange(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			ResetBean();
		}
	}

	public int AddBean(string bean)
	{
		if (BeanFull)
		{
			return 0;
		}
		if (bean != "A" && bean != "B")
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)36, "[SpecialSkillXigelika]印记名字错误", new ReadOnlySpan<(string, object)>(("Name", (object)bean)));
			return 0;
		}
		int size = BeanQueue.Size;
		PushBean(bean);
		Log.Instance.Info((ELogModule)35, (ELogAuthor)36, "[SpecialSkillXigelika]普通加印记", new ReadOnlySpan<(string, object)>(("印记", (object)bean)));
		RoleTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.复读"]))
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)36, "[SpecialSkillXigelika]复读加印记", new ReadOnlySpan<(string, object)>(("印记", (object)bean)));
			PushBean(bean);
			BuffComponent?.RemoveBuff(1412301005L, -1, "Xigelika复读消耗");
		}
		else
		{
			RoleTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.速读"]))
			{
				string text = ((bean == "A") ? "B" : "A");
				Log.Instance.Info((ELogModule)35, (ELogAuthor)36, "[SpecialSkillXigelika]速读加印记", new ReadOnlySpan<(string, object)>(("印记", (object)text)));
				PushBean(text);
				BuffComponent?.RemoveBuff(1412401001L, -1, "Xigelika速读消耗");
			}
		}
		RefreshBeanTag();
		return BeanQueue.Size - size;
	}

	private void PushBean(string bean)
	{
		if (BeanQueue.Size == 2)
		{
			BeanQueue.Pop();
		}
		BeanQueue.Push(bean);
	}

	public int GetBeanResultant()
	{
		RoleTagComponent? tagComponent = TagComponent;
		int num;
		if (tagComponent == null || !tagComponent.HasAllTag(new _003C_003Ez__ReadOnlyArray<int>(new int[2]
		{
			locTagA[0],
			locTagA[1]
		})))
		{
			RoleTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 == null || !tagComponent2.HasAllTag(new _003C_003Ez__ReadOnlyArray<int>(new int[2]
			{
				locTagA[2],
				locTagA[3]
			})))
			{
				RoleTagComponent? tagComponent3 = TagComponent;
				if (tagComponent3 == null || !tagComponent3.HasAllTag(new _003C_003Ez__ReadOnlyArray<int>(new int[2]
				{
					locTagB[0],
					locTagB[1]
				})))
				{
					RoleTagComponent? tagComponent4 = TagComponent;
					if (tagComponent4 == null || !tagComponent4.HasAllTag(new _003C_003Ez__ReadOnlyArray<int>(new int[2]
					{
						locTagB[2],
						locTagB[3]
					})))
					{
						num = 3;
						goto IL_00de;
					}
				}
				num = 2;
				goto IL_00de;
			}
		}
		num = 1;
		goto IL_00de;
		IL_00de:
		Log.Instance.Info((ELogModule)35, (ELogAuthor)36, "[SpecialSkillXigelika]印记组合结果", new ReadOnlySpan<(string, object)>(("结果", (object)num)));
		return num;
	}

	public void ConsumeBean()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)36, "[SpecialSkillXigelika]消耗印记", default(ReadOnlySpan<(string, object)>));
		int[] array = locTagA;
		foreach (int num in array)
		{
			RoleTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(num))
			{
				TagComponent.RemoveTag(num);
			}
		}
		array = locTagB;
		foreach (int num2 in array)
		{
			RoleTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(num2))
			{
				TagComponent.RemoveTag(num2);
			}
		}
		int num3 = (BeanUsing ? 2 : 0);
		for (int j = 0; j < 2; j++)
		{
			if (BeanQueue.Size <= j)
			{
				continue;
			}
			string text = BeanQueue.Get(j);
			if (text != null)
			{
				int num4 = ((text == "A") ? locUsedTagA[j + num3] : locUsedTagB[j + num3]);
				RoleTagComponent? tagComponent3 = TagComponent;
				if (tagComponent3 == null || !tagComponent3.HasTag(num4))
				{
					TagComponent?.AddTag(num4);
				}
			}
		}
		BeanQueue.Clear();
		if (BeanUsing)
		{
			BeanFull = true;
		}
		BeanUsing = true;
	}

	private void RefreshBeanTag()
	{
		int num = (BeanUsing ? 2 : 0);
		for (int i = 0; i < BeanQueue.Size; i++)
		{
			string text = BeanQueue.Get(i);
			if (text != null)
			{
				int num2 = ((text == "A") ? locTagA[i + num] : locTagB[i + num]);
				int num3 = ((text == "A") ? locTagB[i + num] : locTagA[i + num]);
				RoleTagComponent? tagComponent = TagComponent;
				if (tagComponent != null && tagComponent.HasTag(num3))
				{
					TagComponent.RemoveTag(num3);
				}
				RoleTagComponent? tagComponent2 = TagComponent;
				if (tagComponent2 == null || !tagComponent2.HasTag(num2))
				{
					TagComponent?.AddTag(num2);
				}
			}
		}
	}

	public void ResetBean()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)36, "[SpecialSkillXigelika]重置印记", default(ReadOnlySpan<(string, object)>));
		int[] array = locTagA;
		foreach (int num in array)
		{
			RoleTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(num))
			{
				TagComponent.RemoveTag(num);
			}
		}
		array = locTagB;
		foreach (int num2 in array)
		{
			RoleTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(num2))
			{
				TagComponent.RemoveTag(num2);
			}
		}
		array = locUsedTagA;
		foreach (int num3 in array)
		{
			RoleTagComponent? tagComponent3 = TagComponent;
			if (tagComponent3 != null && tagComponent3.HasTag(num3))
			{
				TagComponent.RemoveTag(num3);
			}
		}
		array = locUsedTagB;
		foreach (int num4 in array)
		{
			RoleTagComponent? tagComponent4 = TagComponent;
			if (tagComponent4 != null && tagComponent4.HasTag(num4))
			{
				TagComponent.RemoveTag(num4);
			}
		}
		BeanQueue.Clear();
		BeanFull = false;
		BeanUsing = false;
	}
}
