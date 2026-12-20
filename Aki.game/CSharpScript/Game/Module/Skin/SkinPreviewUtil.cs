using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Skin;

public static class SkinPreviewUtil
{
	public static (bool Success, string AtlasPath, string SkeletonPath) TryGetSpinePreviewResources(RoleSkin skinConfig, bool reportMissingResources = false)
	{
		string smallSpineAtlas = skinConfig.SmallSpineAtlas;
		string spineSkeletonData = skinConfig.SpineSkeletonData;
		if (string.IsNullOrWhiteSpace(smallSpineAtlas) || smallSpineAtlas == "0" || string.IsNullOrWhiteSpace(spineSkeletonData) || spineSkeletonData == "0")
		{
			if (reportMissingResources)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("Table", "RoleSkin");
				buffer[1] = ("RoleId", skinConfig.RoleId);
				buffer[2] = ("SkinId", skinConfig.Id);
				buffer[3] = ("SmallSpineAtlas", smallSpineAtlas);
				buffer[4] = ("SpineSkeletonData", spineSkeletonData);
				instance.Error((ELogModule)253, (ELogAuthor)118, "[TryGetSpinePreviewResources] Spine预览资源路径配置缺失或为默认值0", (ReadOnlySpan<(string, object)>)buffer);
			}
			return (Success: false, AtlasPath: smallSpineAtlas, SkeletonPath: spineSkeletonData);
		}
		return (Success: true, AtlasPath: smallSpineAtlas, SkeletonPath: spineSkeletonData);
	}
}
