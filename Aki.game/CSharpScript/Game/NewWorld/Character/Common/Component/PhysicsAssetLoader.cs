using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class PhysicsAssetLoader
{
	public List<string> BoneNames = new List<string>();

	public bool LoadSuccess;

	public CharacterActorComponent? ActorComp;

	public bool SetDataAndLoadAsset(CharacterActorComponent? actorComp, PhysicsAssetConfig config, Action callBack)
	{
		LoadSuccess = false;
		if (config.BoneNamesLength == 0)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "该角色未在角色物理资产配置表中配置骨骼名 /Config/j.角色物理资产", new ReadOnlySpan<(string, object)>(("默认值Id", (object)config.Id)));
			return false;
		}
		string path = config.PhysicsAssetPath;
		if (string.IsNullOrEmpty(path))
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "该角色未在角色物理资产配置表中骨骼路径配置为空 /Config/j.角色物理资产", new ReadOnlySpan<(string, object)>(("默认值Id", (object)config.Id)));
			return false;
		}
		ActorComp = actorComp;
		ResourceSystem.Instance.LoadAsync<UPhysicsAsset>(path, (Action<UPhysicsAsset, string>)((UPhysicsAsset? result, string _) =>
		{
			if (result == null)
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "该角色未在角色物理资产配置表中骨骼路径配置加载失败 /Config/j.角色物理资产", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			}
			((USkinnedMeshComponent)((ACharacter)ActorComp.Actor).Mesh).SetPhysicsAsset(result, true);
			LoadSuccess = true;
			callBack();
		}), 100, "js_undefined");
		int boneNamesLength = config.BoneNamesLength;
		for (int num = 0; num < boneNamesLength; num++)
		{
			BoneNames.Add(config.BoneNames(num));
		}
		return true;
	}

	public void ClearData()
	{
		BoneNames.Clear();
		ActorComp = null;
		LoadSuccess = false;
	}
}
