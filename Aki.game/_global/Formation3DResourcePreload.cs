using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public sealed class Formation3DResourcePreload
{
	private sealed class EffectDiscovery
	{
		public required string AnimPath;

		public string? ReplacementPath;

		public int PrecreationLimit;
	}

	private readonly UiModelResourcePreload Resources = new UiModelResourcePreload(100, "Ui.FormationUi");

	private readonly UiModelResourcePreload DiscoveryResources = new UiModelResourcePreload(100, "Ui.FormationUi");

	private readonly Formation3DEffectPrecreation EffectPrecreation = new Formation3DEffectPrecreation();

	private readonly HashSet<int> Roles = new HashSet<int>();

	private readonly Queue<(int RoleId, int PrecreationLimit)> PendingRoles = new Queue<(int, int)>();

	private readonly List<EffectDiscovery> PendingEffects = new List<EffectDiscovery>();

	private readonly List<string> PendingSprites = new List<string>();

	private bool Active;

	private bool DiscoveringRole;

	private double IdleMs;

	private double DispatchMs;

	private bool CompletionReported;

	public void Start(int currentFormationId)
	{
		Clear();
		if (!Formation3DLoadSettings.IsBackgroundPreloadEnabled())
		{
			return;
		}
		GameModeModel instance = GameModeModel.Instance;
		if (instance != null && instance.IsMulti)
		{
			return;
		}
		Active = true;
		Dictionary<int, int[]> formations = FormationModel.Instance.GetAllEditingFormation();
		List<int> list = new List<int>(formations.Keys);
		list.Sort((int left, int right) =>
		{
			int num5 = ((left != currentFormationId) ? ((left > currentFormationId) ? 1 : 2) : 0);
			int value2 = ((right != currentFormationId) ? ((right > currentFormationId) ? 1 : 2) : 0);
			int num6 = num5.CompareTo(value2);
			return (num6 == 0) ? left.CompareTo(right) : num6;
		});
		int num = -1;
		int num2 = -1;
		foreach (int item in list)
		{
			if (item > currentFormationId && num == -1)
			{
				num = item;
			}
			if (item < currentFormationId && item > num2)
			{
				num2 = item;
			}
		}
		Dictionary<int, int> roleLimits = new Dictionary<int, int>();
		AddNeighbour(num);
		AddNeighbour(num2);
		if (formations.TryGetValue(currentFormationId, out int[] value))
		{
			int[] array = value;
			foreach (int key in array)
			{
				roleLimits.Remove(key);
			}
		}
		foreach (int item2 in list)
		{
			int[] array = formations[item2];
			foreach (int num4 in array)
			{
				if (num4 > 0 && Roles.Add(num4))
				{
					PendingRoles.Enqueue((num4, roleLimits.GetValueOrDefault(num4, 0)));
				}
			}
		}
		void AddNeighbour(int id)
		{
			if (formations.TryGetValue(id, out int[] value2))
			{
				int[] array2 = value2;
				foreach (int num5 in array2)
				{
					if (num5 > 0)
					{
						roleLimits.TryAdd(num5, 3);
					}
				}
			}
		}
	}

	public void Tick(float deltaMs, bool foregroundBusy)
	{
		if (!Active)
		{
			return;
		}
		if (!Formation3DLoadSettings.IsBackgroundPreloadEnabled())
		{
			Clear();
			return;
		}
		EffectPrecreation.Tick();
		if (CompletionReported)
		{
			return;
		}
		double num = Math.Max(0.0, deltaMs);
		if (foregroundBusy)
		{
			IdleMs = 0.0;
			DispatchMs = 0.0;
			return;
		}
		IdleMs += num;
		DispatchMs += num;
		float frameSeconds = GameSettingsDeviceRender.Instance.FrameSeconds;
		double num2 = Math.Max(25.0, Math.Min(50.0, (double)frameSeconds * 1500.0));
		if (num > num2)
		{
			IdleMs = 0.0;
		}
		else
		{
			if (IdleMs < 300.0 || DispatchMs < 50.0)
			{
				return;
			}
			DispatchMs = 0.0;
			if (!EffectPrecreation.IsPending && (!Resources.IsComplete || !DiscoveryResources.IsComplete || !EffectPrecreation.PrepareNext(Resources)))
			{
				if (!DiscoveringRole && Resources.IsComplete && PendingRoles.Count > 0)
				{
					(int, int) tuple = PendingRoles.Dequeue();
					AddRole(tuple.Item1, tuple.Item2);
				}
				DiscoverEffects();
				DiscoverSpriteAtlases();
				if (DiscoveringRole && PendingEffects.Count == 0 && PendingSprites.Count == 0 && DiscoveryResources.IsComplete)
				{
					DiscoveryResources.Clear();
					DiscoveringRole = false;
				}
				if (!Resources.IsComplete)
				{
					Resources.LoadNext();
				}
				else if (DiscoveringRole)
				{
					DiscoveryResources.LoadNext();
				}
				if (PendingRoles.Count == 0 && !DiscoveringRole && Resources.IsComplete && EffectPrecreation.IsComplete)
				{
					CompletionReported = true;
				}
			}
		}
	}

	private void AddRole(int roleId, int precreationLimit)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(roleId);
		if (roleDataBase == null)
		{
			return;
		}
		int roleSkinId = roleDataBase.GetRoleSkinId();
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId);
		if (!roleSkinConfig.HasValue)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleDataBase.GetRoleId());
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleSkinData roleSkinData = ((roleSkinId > 0) ? RoleSkinModel.Instance.GetRoleSkinData(roleSkinId) : null);
		if (roleSkinId > 0 && roleSkinData == null)
		{
			return;
		}
		int uiMeshId;
		if (roleSkinData == null)
		{
			RoleInfo value = roleConfig.Value;
			uiMeshId = value.UiMeshId;
		}
		else
		{
			uiMeshId = roleSkinData.GetUiMeshId();
		}
		SModelConfig modelConfig = ModelUtil.GetModelConfig(uiMeshId);
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			return;
		}
		TSoftObjectPtr<UDataTable> 特效替换表 = modelConfig.特效替换表;
		string text = ((特效替换表 != null) ? ((FSoftObjectPtr)特效替换表).ToAssetPathName() : null);
		RoleSkin value2 = roleSkinConfig.Value;
		if (!string.IsNullOrEmpty(value2.UiTeamABP))
		{
			value2 = roleSkinConfig.Value;
			if (value2.UiTeamABP != "None")
			{
				UiModelResourcePreload discoveryResources = DiscoveryResources;
				string[] array = new string[1];
				value2 = roleSkinConfig.Value;
				array[0] = value2.UiTeamABP;
				discoveryResources.Add(array);
				if (!string.IsNullOrEmpty(text))
				{
					DiscoveryResources.Add(new string[1] { text });
				}
				List<EffectDiscovery> pendingEffects = PendingEffects;
				EffectDiscovery effectDiscovery = new EffectDiscovery();
				value2 = roleSkinConfig.Value;
				effectDiscovery.AnimPath = value2.UiTeamABP;
				effectDiscovery.ReplacementPath = text;
				effectDiscovery.PrecreationLimit = precreationLimit;
				pendingEffects.Add(effectDiscovery);
			}
		}
		for (int i = 0; i < 2; i++)
		{
			string skillBranchIcon = FormationConfig.Instance.GetSkillBranchIcon(roleDataBase.GetRoleId(), i);
			if (!string.IsNullOrEmpty(skillBranchIcon) && !(skillBranchIcon == "None") && !PendingSprites.Contains(skillBranchIcon))
			{
				PendingSprites.Add(skillBranchIcon);
				DiscoveryResources.Add(new string[1] { skillBranchIcon });
			}
		}
		DiscoveringRole = true;
	}

	private void DiscoverSpriteAtlases()
	{
		for (int i = 0; i < PendingSprites.Count; i++)
		{
			string path = PendingSprites[i];
			if (!DiscoveryResources.TryGetLoadedAsset(path, out UObject asset))
			{
				continue;
			}
			PendingSprites.RemoveAt(i);
			ULGUITexturePackerSpriteData val = (ULGUITexturePackerSpriteData)(object)((asset is ULGUITexturePackerSpriteData) ? asset : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				string text = UKuroMeshDemandPredictionFunctionLibrary.FindFormationSpriteAtlasPath((UObject)(object)val);
				if (!string.IsNullOrEmpty(text) && text != "None")
				{
					Resources.Add(new string[1] { text });
				}
			}
			break;
		}
	}

	private void DiscoverEffects()
	{
		for (int i = 0; i < PendingEffects.Count; i++)
		{
			EffectDiscovery effectDiscovery = PendingEffects[i];
			if (!DiscoveryResources.TryGetLoadedAsset(effectDiscovery.AnimPath, out UObject asset))
			{
				continue;
			}
			UObject asset2 = null;
			if (string.IsNullOrEmpty(effectDiscovery.ReplacementPath) || !(effectDiscovery.ReplacementPath != "None") || DiscoveryResources.TryGetLoadedAsset(effectDiscovery.ReplacementPath, out asset2))
			{
				PendingEffects.RemoveAt(i);
				UClass val = (UClass)(object)((asset is UClass) ? asset : null);
				if (val != null)
				{
					HashSet<string> hashSet = new HashSet<string>();
					List<string> paths = Formation3DAnimationEffectResources.Collect(val, (UDataTable?)(object)((asset2 is UDataTable) ? asset2 : null), null, hashSet);
					Resources.Add(paths);
					EffectPrecreation.Add(hashSet, effectDiscovery.PrecreationLimit);
				}
				break;
			}
		}
	}

	public void Clear()
	{
		Active = false;
		EffectPrecreation.Clear();
		Resources.Clear();
		DiscoveryResources.Clear();
		DiscoveringRole = false;
		Roles.Clear();
		PendingRoles.Clear();
		PendingEffects.Clear();
		PendingSprites.Clear();
		IdleMs = (DispatchMs = 0.0);
		CompletionReported = false;
	}
}
