using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInteractAudioMaterialByCollisionMaterial : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_interactaudiomaterial.db";

	private const string FILE = "k.可视化编辑/c.Csv/y.音频/j.交互材质音频/*.csv*";

	private const string TABLE = "InteractAudioMaterial";

	private const string COMMAND = "select BinData from `InteractAudioMaterial` where CollisionMaterial=?";

	private const string KEY_PREFIX = "InteractAudioMaterialByCollisionMaterial";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInteractAudioMaterialByCollisionMaterial()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_interactaudiomaterial.db"),
			("文件", "k.可视化编辑/c.Csv/y.音频/j.交互材质音频/*.csv*"),
			("表名", "InteractAudioMaterial"),
			("语句", "select BinData from `InteractAudioMaterial` where CollisionMaterial=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_interactaudiomaterial.db", "select BinData from `InteractAudioMaterial` where CollisionMaterial=?");
	}

	public static InteractAudioMaterial? GetConfig(string p0CollisionMaterial, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("InteractAudioMaterialByCollisionMaterial#" + p0CollisionMaterial);
			if (configBuffer != null)
			{
				return InteractAudioMaterial.GetRootAsInteractAudioMaterial(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CollisionMaterial", (object)p0CollisionMaterial));
		if (!ConfigCommon.BindString(HandleId, 1, p0CollisionMaterial, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		InteractAudioMaterial rootAsInteractAudioMaterial = InteractAudioMaterial.GetRootAsInteractAudioMaterial(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("InteractAudioMaterialByCollisionMaterial#" + p0CollisionMaterial, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsInteractAudioMaterial;
	}
}
