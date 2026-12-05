using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolCharacterTextureItem : UiPanelBase
{
	private const int CharacterTexture = 0;

	private VisualNovelAssetCache AssetCache;

	public VisualNovelTextureCharacter Character { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Character = new VisualNovelTextureCharacter(GetRootItem(), GetTexture(0), () => AssetCache);
		return UniTask.CompletedTask;
	}

	public void SetAssetCache(VisualNovelAssetCache assetCache)
	{
		AssetCache = assetCache;
	}

	protected override void OnBeforeDestroy()
	{
		Character?.Destroy();
	}
}
