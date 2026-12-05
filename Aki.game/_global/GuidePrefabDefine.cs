using System;
using System.Collections.Generic;
using System.Text;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class GuidePrefabDefine : IStaticVariableResetter
{
	public interface IPrefabSettingValue
	{
		Func<string[], string[]> GetPrefabPathFunc { get; set; }

		Action<AActor[], string[]> Callback { get; set; }
	}

	public class PrefabSettingValue : IPrefabSettingValue
	{
		public Func<string[], string[]> GetPrefabPathFunc { get; set; }

		public Action<AActor[], string[]> Callback { get; set; }
	}

	public interface IPrefabConf
	{
		string PrefabKey { get; set; }

		string[] Args { get; set; }
	}

	public class PrefabConf : IPrefabConf
	{
		public string PrefabKey { get; set; }

		public string[] Args { get; set; }
	}

	public const string NEW_TAG = "New:";

	public static Dictionary<string, IPrefabSettingValue> predefPrefabSetting;

	static GuidePrefabDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		predefPrefabSetting = new Dictionary<string, IPrefabSettingValue> { 
		{
			"FightConcertoStateGuide",
			new PrefabSettingValue
			{
				GetPrefabPathFunc = (string[] args) =>
				{
					List<string> list = new List<string>();
					foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
					{
						_ = teamEntity;
						list.Add("/Game/Aki/UI/UIResources/UiFight/Prefabs/FightConcertoState.FightConcertoState");
					}
					return list.ToArray();
				},
				Callback = (AActor[] actors, string[] args) =>
				{
					//IL_008d: Unknown result type (might be due to invalid IL or missing references)
					//IL_009e: Unknown result type (might be due to invalid IL or missing references)
					List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true);
					for (int index = 0; index < teamEntities.Count; index++)
					{
						EntityHandle roleEntity = teamEntities[index];
						if (index < actors.Length)
						{
							ConcertoResponseItem item = new ConcertoResponseItem();
							UniTaskExtensions.ContinueWith(item.CreateByActorAsync(actors[index]), (Action)(() =>
							{
								//IL_0037: Unknown result type (might be due to invalid IL or missing references)
								//IL_003c: Unknown result type (might be due to invalid IL or missing references)
								item.Refresh(BattleUiModel.Instance.GetRoleData(roleEntity.Id));
								UActorComponent componentByClass = actors[index].GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
								((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(true);
							}));
						}
					}
				}
			}
		} };
	}

	public static void ResetStaticDefaultValue()
	{
		predefPrefabSetting = null;
	}

	public static void setPrefabText(UUIText text, string content)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<IPrefabConf> prefabas = new List<IPrefabConf>();
		List<string> list = new List<string>();
		List<int> prefabSlice = new List<int>();
		int num = 0;
		int num2 = 0;
		while (num2 < content.Length)
		{
			int num3 = content.IndexOf('[', num2);
			if (num3 == -1)
			{
				stringBuilder.Append(content.Substring(num2, content.Length - num2));
				break;
			}
			stringBuilder.Append(content.Substring(num2, num3 - num2));
			int num4 = content.IndexOf(']', num3);
			if (num4 > num3)
			{
				string[] array = content.Substring(num3 + 1, num4 - num3 - 1).Split(',');
				if (array.Length != 0)
				{
					prefabas.Add(new PrefabConf
					{
						PrefabKey = array[0],
						Args = array
					});
					if (predefPrefabSetting.TryGetValue(array[0], out IPrefabSettingValue value))
					{
						string[] array2 = value.GetPrefabPathFunc(array);
						prefabSlice.Add(array2.Length);
						list.AddRange(array2);
						num2 = num4 + 1;
						for (int i = 0; i < array2.Length; i++)
						{
							stringBuilder.Append("<snidx=");
							stringBuilder.Append(num);
							stringBuilder.Append("/>");
							num++;
						}
						continue;
					}
					return;
				}
				return;
			}
			stringBuilder.Append(content.Substring(num3 + 1, content.Length - num3 - 1));
			break;
		}
		LguiUtil.Instance.LoadAndSetText(text, stringBuilder.ToString(), list.ToArray(), (AActor[] objects) =>
		{
			int num5 = 0;
			for (int j = 0; j < prefabas.Count; j++)
			{
				IPrefabConf prefabConf = prefabas[j];
				if (predefPrefabSetting.TryGetValue(prefabConf.PrefabKey, out IPrefabSettingValue value2) && value2 != null && value2.Callback != null)
				{
					int num6 = ((num5 < objects.Length) ? num5 : objects.Length);
					int num7 = prefabSlice[j];
					if (num7 > objects.Length - num6)
					{
						num7 = objects.Length - num6;
					}
					if (num7 < 0)
					{
						num7 = 0;
					}
					AActor[] array3 = new AActor[num7];
					Array.Copy(objects, num6, array3, 0, num7);
					value2.Callback(array3, prefabConf.Args);
				}
				num5 += prefabSlice[j];
			}
		});
	}
}
