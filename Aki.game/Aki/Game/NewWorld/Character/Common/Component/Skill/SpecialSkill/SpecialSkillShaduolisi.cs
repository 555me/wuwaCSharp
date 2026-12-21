using System;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill;

public sealed class SpecialSkillShaduolisi(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const int DUEL_BATTLE_QTE_ID = 9040004;

	private const EResourceLoadPriority PRIORITY = (EResourceLoadPriority)101;

	private bool PreloadStarted;

	private bool Ended;

	private int PrefabLoadId = -1;

	private LguiPrefabTexturePreloader? PrefabTextures;

	private LguiSpriteDataLoader? IconLoader;

	public override void OnActivate()
	{
		if (PreloadStarted || Ended)
		{
			return;
		}
		PreloadStarted = true;
		SBattleQte battleQteConfig = BattleQteModel.Instance.GetBattleQteConfig(9040004);
		if ((UnrealScriptStructProxy)(object)battleQteConfig == (UnrealScriptStructProxy)null || battleQteConfig.QteId <= 0)
		{
			return;
		}
		int qteId = battleQteConfig.QteId;
		CommonQteModel instance = CommonQteModel.Instance;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id);
		buffer[1] = ("BattleQteId", 9040004);
		buffer[2] = ("QteId", qteId);
		instance2.Info((ELogModule)200, (ELogAuthor)18, "沙多里斯决斗QTE资源预热开始", (ReadOnlySpan<(string, object)>)buffer);
		string commonQteItemName = instance.GetCommonQteItemName(qteId);
		if (!string.IsNullOrEmpty(commonQteItemName))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(commonQteItemName);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				PreloadPrefab(resourcePath);
			}
		}
		string iconPath = instance.GetQteIconPath(qteId);
		if (!Ended && !string.IsNullOrEmpty(iconPath))
		{
			LguiSpriteDataLoader lguiSpriteDataLoader = LguiSpriteDataLoader.Load(iconPath, (LguiSpriteDataLoader result) =>
			{
				SpecialSkillShaduolisi specialSkillShaduolisi = this;
				string path = iconPath;
				ULGUISpriteData_BaseObject? spriteData = result.SpriteData;
				specialSkillShaduolisi.LogPreloadResult(path, spriteData != null && ((UnrealObject)spriteData).IsValid());
			}, 101);
			if (Ended)
			{
				lguiSpriteDataLoader.Release();
			}
			else
			{
				IconLoader = lguiSpriteDataLoader;
			}
		}
	}

	private void PreloadPrefab(string path)
	{
		bool callbackInvoked = false;
		int num = ResourceSystem.Instance.LoadAsync<UPrefabAsset>(path, (Action<UPrefabAsset, string>)((UPrefabAsset? prefab, string _) =>
		{
			callbackInvoked = true;
			PrefabLoadId = -1;
			if (!Ended)
			{
				if (prefab == null || !((UnrealObject)prefab).IsValid())
				{
					LogPreloadResult(path, loaded: false);
				}
				else
				{
					LguiPrefabTexturePreloader lguiPrefabTexturePreloader = LguiPrefabTexturePreloader.Preload(prefab, (LguiPrefabTexturePreloader finished) =>
					{
						LogPreloadResult(path, loaded: true);
					}, 101);
					if (Ended)
					{
						lguiPrefabTexturePreloader.Release();
					}
					else
					{
						PrefabTextures = lguiPrefabTexturePreloader;
					}
				}
			}
		}), (EResourceLoadPriority)101, "js_undefined");
		if (!callbackInvoked && num != -1)
		{
			if (Ended)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
			else
			{
				PrefabLoadId = num;
			}
		}
	}

	private void LogPreloadResult(string path, bool loaded)
	{
		if (!Ended)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id);
			buffer[1] = ("BattleQteId", 9040004);
			buffer[2] = ("Path", path);
			buffer[3] = ("Loaded", loaded);
			instance.Info((ELogModule)200, (ELogAuthor)18, "沙多里斯决斗QTE资源预热返回", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override void OnEnd()
	{
		Ended = true;
		if (PrefabLoadId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(PrefabLoadId);
			PrefabLoadId = -1;
		}
		PrefabTextures?.Release();
		PrefabTextures = null;
		IconLoader?.Release();
		IconLoader = null;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id);
		buffer[1] = ("BattleQteId", 9040004);
		instance.Info((ELogModule)200, (ELogAuthor)18, "沙多里斯决斗QTE预热资源清理完成", (ReadOnlySpan<(string, object)>)buffer);
	}
}
