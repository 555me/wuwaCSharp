using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CharacterConfigComponent : EntityComponent, IStaticVariableResetter
{
	private sealed class PendingConfigTable(string path, UKuroConfigHelperNew configHelper, Action<bool>? onLoaded)
	{
		public readonly string Path = path;

		public readonly UKuroConfigHelperNew ConfigHelper = configHelper;

		public readonly Action<bool>? OnLoaded = onLoaded;

		public bool Finished;
	}

	private const string BaseMovementSettingsDtPath = "/Game/Aki/Character/BaseCharacter/Data/MovementSettings/DT_BaseMovementSettings.DT_BaseMovementSettings";

	private static Dictionary<EKuroCustomMovementMode, string>? FallbackCustomMovementDtPathMap;

	private BaseTagComponent? TagComp;

	private readonly Dictionary<int, List<CharacterConfigParams>> TagIdToConfigParams = new Dictionary<int, List<CharacterConfigParams>>();

	private readonly HashSet<int> ListenedTagIds = new HashSet<int>();

	private readonly List<PendingConfigTable> PendingConfigTables = new List<PendingConfigTable>();

	[StaticVariableRuleIgnore]
	private static readonly FName baseName;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static CharacterConfigComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		baseName = new FName("Base");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		foreach (int listenedTagId in ListenedTagIds)
		{
			TagComp?.RemoveTagAddOrRemoveListener(listenedTagId, OnTagChanged);
		}
		ListenedTagIds.Clear();
		TagIdToConfigParams.Clear();
		PendingConfigTable[] array = PendingConfigTables.ToArray();
		PendingConfigTables.Clear();
		PendingConfigTable[] array2 = array;
		foreach (PendingConfigTable obj in array2)
		{
			obj.Finished = true;
			obj.OnLoaded?.Invoke(obj: false);
		}
		return true;
	}

	public void RegisterConfig(UKuroConfigHelperNew? configHelper, UObject? targetObject, string? dataTablePath, string? baseDataPath = null, Action<bool>? onLoaded = null)
	{
		if (TagComp == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "CharacterConfig 缺少 BaseTagComponent", default(ReadOnlySpan<(string, object)>));
			onLoaded?.Invoke(obj: false);
			return;
		}
		if (configHelper == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "CharacterConfig RegisterConfig 参数无效", default(ReadOnlySpan<(string, object)>));
			onLoaded?.Invoke(obj: false);
			return;
		}
		UDataAsset val = null;
		if (!string.IsNullOrEmpty(baseDataPath))
		{
			val = ResourceSystem.Instance.Load<UDataAsset>(baseDataPath, "js_undefined");
			if (val == null)
			{
				Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "CharacterConfig BaseData 加载失败", new ReadOnlySpan<(string, object)>(("path", (object)baseDataPath)));
			}
		}
		configHelper.InitBase(targetObject, (UObject)(object)val);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		ref(string, object) reference = ref buffer[0];
		BaseActorComponent component = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		object item;
		if (component == null)
		{
			item = null;
		}
		else
		{
			AActor? owner = component.Owner;
			item = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
		}
		reference = ("Actor", item);
		buffer[1] = ("Path", baseDataPath);
		instance.Info((ELogModule)85, (ELogAuthor)6, "CharacterConfig Init成功", (ReadOnlySpan<(string, object)>)buffer);
		if (string.IsNullOrEmpty(dataTablePath))
		{
			Log.Instance.Warn((ELogModule)85, (ELogAuthor)6, "CharacterConfig DT 路径为空，仅初始化 Base", default(ReadOnlySpan<(string, object)>));
			onLoaded?.Invoke(obj: false);
			return;
		}
		PendingConfigTable pending = new PendingConfigTable(dataTablePath, configHelper, onLoaded);
		PendingConfigTables.Add(pending);
		ResourceSystem.Instance.LoadAsync<UDataTable>(dataTablePath, (Action<UDataTable, string>)((UDataTable? dataTable, string _) =>
		{
			if (!pending.Finished)
			{
				FinishPendingConfigTable(pending, dataTable);
			}
		}), 100, "js_undefined");
	}

	public bool LoadPendingConfigTableSync(UKuroConfigHelperNew? configHelper)
	{
		if (configHelper == null)
		{
			return false;
		}
		PendingConfigTable pendingConfigTable = PendingConfigTables.Find((PendingConfigTable item) => ((UnrealObject)item.ConfigHelper).NativePtr == ((UnrealObject)configHelper).NativePtr);
		if (pendingConfigTable == null)
		{
			return false;
		}
		Log.Instance.Warn((ELogModule)85, (ELogAuthor)58, "CharacterConfig DT 未加载完成，同步补加载", new ReadOnlySpan<(string, object)>(("path", (object)pendingConfigTable.Path)));
		UDataTable dataTable = ResourceSystem.Instance.Load<UDataTable>(pendingConfigTable.Path, "js_undefined");
		if (pendingConfigTable.Finished)
		{
			return true;
		}
		FinishPendingConfigTable(pendingConfigTable, dataTable);
		return true;
	}

	private void FinishPendingConfigTable(PendingConfigTable pending, UDataTable? dataTable)
	{
		pending.Finished = true;
		PendingConfigTables.Remove(pending);
		if (dataTable == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "CharacterConfig DT 加载失败", new ReadOnlySpan<(string, object)>(("path", (object)pending.Path)));
			pending.OnLoaded?.Invoke(obj: false);
			return;
		}
		BaseTagComponent tagComp = TagComp;
		if (tagComp == null)
		{
			pending.OnLoaded?.Invoke(obj: false);
			return;
		}
		ApplyConfigTable(dataTable, pending.ConfigHelper, tagComp);
		pending.OnLoaded?.Invoke(obj: true);
	}

	public void RegisterConfigByAsset(UKuroConfigHelperNew? configHelper, UObject? targetObject, UDataTable? dataTable, UDataAsset? baseData = null)
	{
		if (TagComp == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "CharacterConfig 缺少 BaseTagComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (configHelper == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "CharacterConfig RegisterConfigByAsset 参数无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		configHelper.InitBase(targetObject, (UObject)(object)baseData);
		Log instance = Log.Instance;
		BaseActorComponent component = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		object item;
		if (component == null)
		{
			item = null;
		}
		else
		{
			AActor? owner = component.Owner;
			item = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
		}
		(string, object) reference = ("Actor", item);
		instance.Info((ELogModule)85, (ELogAuthor)6, "CharacterConfig RegisterConfigByAsset Init成功", new ReadOnlySpan<(string, object)>(in reference));
		if (dataTable == null)
		{
			Log.Instance.Warn((ELogModule)85, (ELogAuthor)6, "CharacterConfig RegisterConfigByAsset DT 为空，仅初始化 Base", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ApplyConfigTable(dataTable, configHelper, TagComp);
		}
	}

	public static string? GetCustomMovementDataTablePath(CharacterMoveComponent? moveComponent, EKuroCustomMovementMode customMode)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		TSoftObjectPtr<UDataTable> obj = moveComponent?.DefaultMovementDataReadonly?.CustomMovementDTMap.GetValueOrDefault(customMode);
		string text = ((obj != null) ? ((FSoftObjectPtr)obj).ToAssetPathName() : null);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return GetFallbackCustomMovementDtPathMap().GetValueOrDefault(customMode);
	}

	private static Dictionary<EKuroCustomMovementMode, string> GetFallbackCustomMovementDtPathMap()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (FallbackCustomMovementDtPathMap != null)
		{
			return FallbackCustomMovementDtPathMap;
		}
		Dictionary<EKuroCustomMovementMode, string> dictionary = (FallbackCustomMovementDtPathMap = new Dictionary<EKuroCustomMovementMode, string>());
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Character/BaseCharacter/Data/MovementSettings/DT_BaseMovementSettings.DT_BaseMovementSettings", "js_undefined");
		if (val == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "CharacterConfig 兜底 MovementSettings 表加载失败", new ReadOnlySpan<(string, object)>(("path", (object)"/Game/Aki/Character/BaseCharacter/Data/MovementSettings/DT_BaseMovementSettings.DT_BaseMovementSettings")));
			return dictionary;
		}
		SMovementSetting_State dataTableRow = DataTableUtil.GetDataTableRow<SMovementSetting_State>(val, ((object)CharacterNameDefines.Instance.NORMAL/*cast due to constrained. prefix*/).ToString());
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "CharacterConfig 兜底 MovementSettings 表缺少 Normal 行", new ReadOnlySpan<(string, object)>(("path", (object)"/Game/Aki/Character/BaseCharacter/Data/MovementSettings/DT_BaseMovementSettings.DT_BaseMovementSettings")));
			return dictionary;
		}
		Enumerator<EKuroCustomMovementMode, TSoftObjectPtr<UDataTable>> enumerator = dataTableRow.CustomMovementDTMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (key, val4) = enumerator.Current;
				string value = ((FSoftObjectPtr)val4).ToAssetPathName();
				if (!string.IsNullOrEmpty(value))
				{
					dictionary[key] = value;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "CharacterConfig 兜底 CustomMovementDTMap 缓存完成", new ReadOnlySpan<(string, object)>(("count", (object)dictionary.Count)));
		return dictionary;
	}

	private void ApplyConfigTable(UDataTable dataTable, UKuroConfigHelperNew configHelper, BaseTagComponent tagComp)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> val = new TArray<FName>();
		UDataTableFunctionLibrary.GetDataTableRowNames(dataTable, ref val);
		int num = val.Num();
		int key2;
		for (int i = 0; i < num; i++)
		{
			FName val2 = val.Get(i);
			SCharacterConfigHelperParam dataTableRow = DataTableUtil.GetDataTableRow<SCharacterConfigHelperParam>(dataTable, ((object)val2/*cast due to constrained. prefix*/).ToString());
			if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null || val2 == baseName)
			{
				continue;
			}
			UKuroDataBag dataBag数据 = dataTableRow.DataBag数据;
			if (dataBag数据 == null)
			{
				continue;
			}
			CharacterConfigParams characterConfigParams = new CharacterConfigParams(val2, dataTableRow.Priority, dataBag数据, dataTableRow.ActivateTags, dataTableRow.附加模式, tagComp, configHelper);
			TArray<FGameplayTag> gameplayTags = dataTableRow.ActivateTags.GameplayTags;
			int num2 = gameplayTags.Num();
			for (int j = 0; j < num2; j++)
			{
				FGameplayTag val3 = gameplayTags.Get(j);
				if (!(val3.TagName == FName.op_Implicit("None")))
				{
					List<CharacterConfigParams> valueOrDefault = TagIdToConfigParams.GetValueOrDefault(GameplayTagExtensions.TagId(val3));
					if (valueOrDefault != null)
					{
						valueOrDefault.Add(characterConfigParams);
						continue;
					}
					Dictionary<int, List<CharacterConfigParams>> tagIdToConfigParams = TagIdToConfigParams;
					int key = GameplayTagExtensions.TagId(val3);
					int num3 = 1;
					List<CharacterConfigParams> list = new List<CharacterConfigParams>(num3);
					CollectionsMarshal.SetCount(list, num3);
					Span<CharacterConfigParams> span = CollectionsMarshal.AsSpan(list);
					key2 = 0;
					span[key2] = characterConfigParams;
					tagIdToConfigParams.Add(key, list);
				}
			}
			characterConfigParams.TryActivate();
		}
		foreach (KeyValuePair<int, List<CharacterConfigParams>> tagIdToConfigParam in TagIdToConfigParams)
		{
			tagIdToConfigParam.Deconstruct(out key2, out var _);
			int num4 = key2;
			if (!ListenedTagIds.Contains(num4))
			{
				ListenedTagIds.Add(num4);
				tagComp.AddTagAddOrRemoveListener(num4, OnTagChanged);
			}
		}
		Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "CharacterConfig RegisterConfig 成功", new ReadOnlySpan<(string, object)>(("rows", (object)num)));
	}

	private void OnTagChanged(int tagId, bool tagExist)
	{
		List<CharacterConfigParams> valueOrDefault = TagIdToConfigParams.GetValueOrDefault(tagId);
		if (valueOrDefault == null)
		{
			return;
		}
		if (tagExist)
		{
			foreach (CharacterConfigParams item in valueOrDefault)
			{
				item.TryActivate();
			}
			return;
		}
		foreach (CharacterConfigParams item2 in valueOrDefault)
		{
			item2.Inactivate();
		}
	}

	public static void CreateStaticDefaultValue()
	{
		FallbackCustomMovementDtPathMap = null;
	}

	public static void ResetStaticDefaultValue()
	{
		FallbackCustomMovementDtPathMap = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterConfigComponent characterConfigComponent = (CharacterConfigComponent)(object)componentTemplate;
		if (characterConfigComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterConfigComponent.TagIdToConfigParams != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagIdToConfigParams), "TagIdToConfigParams"))
		{
			return false;
		}
		if (characterConfigComponent.ListenedTagIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(ListenedTagIds), "ListenedTagIds"))
		{
			return false;
		}
		if (characterConfigComponent.PendingConfigTables != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingConfigTables), "PendingConfigTables"))
		{
			return false;
		}
		return true;
	}
}
