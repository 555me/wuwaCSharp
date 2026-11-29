using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TopBuffItemBuLing : TopBuffItem
{
	private enum EChildType
	{
		IconTexture,
		AniIn,
		AniUsable,
		AniUsedRight,
		AniUsedLeft,
		AniPunish,
		AniUsableOut,
		OrangeNode,
		BlueNode
	}

	private const double HIDE_ANIM_TIME = 500.0;

	[StaticVariableRuleIgnore]
	private static readonly string[] IconList = new string[4] { "T_BulingBuffBlueNor", "T_BulingBuffBlueA", "T_BulingBuffOrangeNor", "T_BulingBuffOrangeA" };

	private int IconIndex;

	private int CurId;

	private int CurState;

	private int LastAni = -1;

	private int LoadIconId;

	private double HideTime;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitTweenAnim(1);
		InitTweenAnim(2);
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
		InitTweenAnim(6);
		GetItem(8).SetUIActive(false);
		GetItem(7).SetUIActive(false);
	}

	public void Refresh(int id, int state, int usedType, bool playAnim = false)
	{
		if (CurId != id)
		{
			if (id == 0)
			{
				if (CurState == 1)
				{
					switch (usedType)
					{
					case 1:
						PlayTweenAnimOnly(4);
						break;
					case 2:
						PlayTweenAnimOnly(3);
						break;
					}
				}
				else
				{
					PlayTweenAnimOnly(5);
				}
			}
			else
			{
				if (CurId == 0)
				{
					PlayTweenAnimOnly(1);
				}
				GetItem(8).SetUIActive(id == 1);
				GetItem(7).SetUIActive(id == 2);
			}
			CurId = id;
		}
		if (CurState != state)
		{
			if (CurState != 1 && state == 1)
			{
				StopTweenAnim(6);
				PlayTweenAnim(2);
			}
			else if (CurState == 1 && state != 1)
			{
				StopTweenAnim(2);
				PlayTweenAnim(6);
			}
			CurState = state;
		}
		if (id == 0)
		{
			if (HideTime == 0.0)
			{
				if (playAnim)
				{
					HideTime = Time.Instance.Now + 500.0;
				}
				else
				{
					SetVisible(1, bVisible: false);
				}
			}
			return;
		}
		HideTime = 0.0;
		SetVisible(1, bVisible: true);
		int num = (id - 1) * 2 + ((state == 1) ? 1 : 0);
		if (IconIndex != num)
		{
			IconIndex = num;
			string resourceId = default;
			if (ListExtensions.TryGetValue<string>((IReadOnlyList<string>)IconList, num, ref resourceId))
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
				SetIcon(resourcePath);
			}
		}
	}

	public void SetIcon(string? iconPath)
	{
		((UUIItem)GetTexture(0)).SetUIActive(false);
		if (string.IsNullOrEmpty(iconPath))
		{
			return;
		}
		LoadIconId = ResourceSystem.Instance.LoadAsync<UTexture>(iconPath, (Action<UTexture, string>)((UTexture? skillIconTexture, string _) =>
		{
			LoadIconId = -1;
			if (skillIconTexture != null)
			{
				UUITexture texture = GetTexture(0);
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(true);
					((UUITextureBase)texture).SetTexture(skillIconTexture);
				}
			}
		}), 103, "js_undefined");
	}

	protected override void OnBeforeDestroyImplement()
	{
		base.OnBeforeDestroyImplement();
		if (LoadIconId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadIconId);
			LoadIconId = -1;
		}
	}

	protected void PlayTweenAnimOnly(int componentType)
	{
		if (LastAni >= 0)
		{
			StopTweenAnim(LastAni);
		}
		LastAni = componentType;
		PlayTweenAnim(componentType);
	}

	public void TickHiding(float delta)
	{
		if (!(HideTime <= 0.0) && !(HideTime > Time.Instance.Now))
		{
			SetVisible(1, bVisible: false);
			HideTime = 0.0;
		}
	}
}
