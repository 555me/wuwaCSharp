using System;
using System.Collections.Generic;
using UnrealEngine;

public class AssetRecord : IDbAssetElement
{
	public HashSet<string> AssetSet { get; set; } = new HashSet<string>();

	public List<string> ActorClass { get; set; } = new List<string>();

	public List<string> Animations { get; set; } = new List<string>();

	public List<string> Effects { get; set; } = new List<string>();

	public List<string> Audios { get; set; } = new List<string>();

	public List<string> Meshes { get; set; } = new List<string>();

	public List<string> Materials { get; set; } = new List<string>();

	public List<string> AnimationBlueprints { get; set; } = new List<string>();

	public List<string> Others { get; set; } = new List<string>();

	public bool AddActorClass(string path)
	{
		if (!AddAsset(path))
		{
			return false;
		}
		ActorClass.Add(path);
		return true;
	}

	public void AddAnimation(string path)
	{
		if (AddAsset(path))
		{
			Animations.Add(path);
		}
	}

	public (bool, bool, UObject?) TryAddEffect(string path)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		string text = path;
		if (path.Contains("GA_"))
		{
			text = path + "_C";
		}
		UObject val = ResourceSystem.Instance.Load<UObject>(text, "js_undefined");
		if (val != null && ((UnrealObject)val).IsValid() && ((UnrealUObject)val).IsA(UEffectModelBase.StaticClass()))
		{
			bool flag = AddEffect(text);
			return (flag, flag, val);
		}
		return (AddOther(text), false, val);
	}

	public bool AddEffect(string path)
	{
		if (!AddAsset(path))
		{
			return false;
		}
		Effects.Add(path);
		return true;
	}

	public void AddAudio(string path)
	{
		if (AddAsset(path))
		{
			Audios.Add(path);
		}
	}

	public void AddMesh(string path)
	{
		if (AddAsset(path))
		{
			Meshes.Add(path);
		}
	}

	public void AddMaterial(string path)
	{
		if (AddAsset(path))
		{
			Materials.Add(path);
		}
	}

	public void AddAnimationBlueprint(string path)
	{
		if (AddAsset(path))
		{
			AnimationBlueprints.Add(path);
		}
	}

	public bool AddOther(string path)
	{
		if (!AddAsset(path))
		{
			return false;
		}
		Others.Add(path);
		return true;
	}

	private bool AddAsset(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		if (path.StartsWith("/Game/Aki/Scene/Assets/Temp"))
		{
			Log.Instance.Error((ELogModule)25, (ELogAuthor)3, "[预加载] 不能搜集该目录的资源", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			return false;
		}
		if (!AssetSet.Add(path))
		{
			return false;
		}
		return true;
	}

	public bool Copy(AssetRecord other)
	{
		foreach (string item in other.ActorClass)
		{
			AddActorClass(item);
		}
		foreach (string animation in other.Animations)
		{
			AddAnimation(animation);
		}
		foreach (string effect in other.Effects)
		{
			AddEffect(effect);
		}
		foreach (string audio in other.Audios)
		{
			AddAudio(audio);
		}
		foreach (string mesh in other.Meshes)
		{
			AddMesh(mesh);
		}
		foreach (string material in other.Materials)
		{
			AddMaterial(material);
		}
		foreach (string animationBlueprint in other.AnimationBlueprints)
		{
			AddAnimationBlueprint(animationBlueprint);
		}
		foreach (string other2 in other.Others)
		{
			AddOther(other2);
		}
		return true;
	}
}
