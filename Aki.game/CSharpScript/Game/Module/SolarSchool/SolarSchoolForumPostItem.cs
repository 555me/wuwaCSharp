using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolForumPostItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int PnlItem = 0;

		public const int TxtName = 1;

		public const int PnlPic = 2;

		public const int TexPic = 3;

		public const int PnlTxt = 4;

		public const int TxtDetails = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int postId, bool isSelected, int gridIndex)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Nullable forumPost = SolarSchoolConfig.Instance.GetForumPost(postId);
		if (!forumPost.HasValue)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Forum] 论坛楼层配置缺失", new ReadOnlySpan<(string, object)>(("postId", (object)postId)));
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		SolarSchoolForumPost value = forumPost.Value;
		instance.SetLocalTextNew(text, value.UserName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(5);
		value = forumPost.Value;
		instance2.SetLocalTextNew(text2, value.Content);
		value = forumPost.Value;
		string contentImage = value.ContentImage;
		if (string.IsNullOrEmpty(contentImage))
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		TrySetTextureByPath(contentImage, GetTexture(3));
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}
}
